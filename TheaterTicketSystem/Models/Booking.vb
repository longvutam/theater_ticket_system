Namespace Models
    Public Class Booking
        Public Property Id As Integer
        Public Property PerformanceId As Integer
        Public Property PlayName As String = ""
        Public Property CustomerName As String = ""
        Public Property CustomerPhone As String = ""
        Public Property SeatTypeId As Integer
        Public Property SeatTypeName As String = ""
        Public Property Quantity As Integer
        Public Property TotalAmount As Decimal
        Public Property BookingDate As DateTime
        Public Property Status As String = "pending"

        ' So ghe da duoc gan
        Public Property AssignedSeats As Integer = 0

        Public Overrides Function ToString() As String
            Return $"#{Id} - {CustomerName} ({PlayName})"
        End Function
    End Class
End Namespace
