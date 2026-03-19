Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace Helpers

    ''' <summary>
    ''' Client HTTP duy nhat cua WinForms gui request toi TheaterTicketSystem.API.
    ''' Thay the hoan toan DatabaseHelper - khong con ket noi DB truc tiep.
    ''' </summary>
    Public Class ApiClient

        ' -------------------------------------------------------
        ' Cau hinh: doi chieu voi appsettings.json cua API
        ' -------------------------------------------------------
        Private Shared ReadOnly _baseUrl As String = "http://localhost:5000/api"

        Private Shared ReadOnly _http As New HttpClient() With {
            .Timeout = TimeSpan.FromSeconds(30)
        }

        Private Shared ReadOnly _jsonOptions As New JsonSerializerOptions() With {
            .PropertyNameCaseInsensitive = True,
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        }

        ' -------------------------------------------------------
        ' Generic helpers
        ' -------------------------------------------------------
        Public Shared Async Function GetAsync(Of T)(path As String) As Task(Of T)
            Dim resp = Await _http.GetAsync($"{_baseUrl}/{path}")
            resp.EnsureSuccessStatusCode()
            Dim json = Await resp.Content.ReadAsStringAsync()
            Return JsonSerializer.Deserialize(Of T)(json, _jsonOptions)
        End Function

        Public Shared Async Function PostAsync(Of TBody, TResult)(path As String, body As TBody) As Task(Of TResult)
            Dim content = New StringContent(
                JsonSerializer.Serialize(body, _jsonOptions),
                Encoding.UTF8, "application/json")
            Dim resp = Await _http.PostAsync($"{_baseUrl}/{path}", content)
            Await EnsureSuccessOrThrowAsync(resp)
            Dim json = Await resp.Content.ReadAsStringAsync()
            Return JsonSerializer.Deserialize(Of TResult)(json, _jsonOptions)
        End Function

        Public Shared Async Function PostNoResultAsync(Of TBody)(path As String, body As TBody) As Task
            Dim content = New StringContent(
                JsonSerializer.Serialize(body, _jsonOptions),
                Encoding.UTF8, "application/json")
            Dim resp = Await _http.PostAsync($"{_baseUrl}/{path}", content)
            Await EnsureSuccessOrThrowAsync(resp)
        End Function

        Public Shared Async Function PutAsync(Of TBody, TResult)(path As String, body As TBody) As Task(Of TResult)
            Dim content = New StringContent(
                JsonSerializer.Serialize(body, _jsonOptions),
                Encoding.UTF8, "application/json")
            Dim resp = Await _http.PutAsync($"{_baseUrl}/{path}", content)
            Await EnsureSuccessOrThrowAsync(resp)
            Dim json = Await resp.Content.ReadAsStringAsync()
            Return JsonSerializer.Deserialize(Of TResult)(json, _jsonOptions)
        End Function

        Public Shared Async Function DeleteAsync(path As String) As Task(Of Boolean)
            Dim resp = Await _http.DeleteAsync($"{_baseUrl}/{path}")
            If resp.StatusCode = Net.HttpStatusCode.NotFound Then Return False
            resp.EnsureSuccessStatusCode()
            Return True
        End Function

        ''' <summary>Lay thong bao loi tu body JSON neu co, fallback sang HTTP status.</summary>
        Private Shared Async Function EnsureSuccessOrThrowAsync(resp As HttpResponseMessage) As Task
            If resp.IsSuccessStatusCode Then Return
            Dim body = Await resp.Content.ReadAsStringAsync()
            Dim msg As String
            Try
                Dim doc = JsonDocument.Parse(body)
                msg = If(doc.RootElement.TryGetProperty("error", Nothing),
                         doc.RootElement.GetProperty("error").GetString(),
                         $"HTTP {CInt(resp.StatusCode)}: {resp.ReasonPhrase}")
            Catch
                msg = If(String.IsNullOrWhiteSpace(body),
                         $"HTTP {CInt(resp.StatusCode)}: {resp.ReasonPhrase}",
                         body)
            End Try
            Throw New HttpRequestException(msg)
        End Function

        ' -------------------------------------------------------
        ' Kiem tra API co san sang khong
        ' -------------------------------------------------------
        Public Shared Async Function TestConnectionAsync() As Task(Of Boolean)
            Try
                Dim resp = Await _http.GetAsync($"{_baseUrl}/seattypes")
                Return resp.IsSuccessStatusCode
            Catch
                Return False
            End Try
        End Function

    End Class

    ' =======================================================
    ' DTO classes phan anh response tu API
    ' (mirror cac class trong TheaterTicketSystem.API)
    ' =======================================================
    Public Class PerformanceDto
        Public Property Id As Integer
        Public Property PlayName As String = ""
        Public Property StartTime As DateTime
        Public Property DurationMinutes As Integer
        Public Property Venue As String = ""
        Public Property Description As String = ""
        Public Property TotalSeats As Integer
        Public Property CreatedAt As DateTime
    End Class

    Public Class SeatTypeDto
        Public Property Id As Integer
        Public Property Name As String = ""
        Public Property Price As Decimal
        Public Property Description As String = ""
    End Class

    Public Class BookingDto
        Public Property Id As Integer
        Public Property PerformanceId As Integer
        Public Property PlayName As String = ""
        Public Property StartTimeFormatted As String = ""
        Public Property CustomerName As String = ""
        Public Property CustomerPhone As String = ""
        Public Property SeatTypeId As Integer
        Public Property SeatTypeName As String = ""
        Public Property Quantity As Integer
        Public Property TotalAmount As Decimal
        Public Property BookingDate As DateTime
        Public Property Status As String = ""
        Public Property AssignedSeats As Integer
    End Class

    Public Class SeatMapResponse
        Public Property BookingId As Integer
        Public Property PerformanceId As Integer
        Public Property CustomerName As String = ""
        Public Property PlayName As String = ""
        Public Property StartTime As String = ""
        Public Property SeatTypeName As String = ""
        Public Property Quantity As Integer
        Public Property TakenSeats As List(Of String) = New List(Of String)()
        Public Property AssignedSeats As List(Of String) = New List(Of String)()
    End Class

    Public Class SeatAssignmentDto
        Public Property Id As Integer
        Public Property BookingId As Integer
        Public Property PerformanceId As Integer
        Public Property SeatRow As String = ""
        Public Property SeatCol As Integer
        Public Property AssignedAt As DateTime
        Public ReadOnly Property SeatLabel As String
            Get
                Return $"{SeatRow}{SeatCol}"
            End Get
        End Property
    End Class

    Public Class ReportRowDto
        Public Property PlayName As String = ""
        Public Property StartTime As String = ""
        Public Property SeatTypeName As String = ""
        Public Property TotalBooked As Integer
        Public Property TotalAssigned As Integer
        Public Property Revenue As Decimal
    End Class

    Public Class BookingDetailRowDto
        Public Property BookingId As Integer
        Public Property PlayName As String = ""
        Public Property CustomerName As String = ""
        Public Property CustomerPhone As String = ""
        Public Property SeatTypeName As String = ""
        Public Property Quantity As Integer
        Public Property TotalAmount As Decimal
        Public Property Status As String = ""
        Public Property AssignedSeats As String = ""
    End Class

    ' Request bodies
    Public Class CreatePerformanceRequest
        Public Property PlayName As String = ""
        Public Property StartTime As DateTime
        Public Property DurationMinutes As Integer
        Public Property Venue As String = ""
        Public Property Description As String = ""
        Public Property TotalSeats As Integer = 100
    End Class

    Public Class CreateBookingRequest
        Public Property PerformanceId As Integer
        Public Property CustomerName As String = ""
        Public Property CustomerPhone As String = ""
        Public Property SeatTypeId As Integer
        Public Property Quantity As Integer
    End Class

    Public Class SaveSeatsRequest
        Public Property BookingId As Integer
        Public Property Seats As List(Of String) = New List(Of String)()
    End Class

End Namespace
