Namespace Models
    Public Class Performance
        Public Property Id As Integer
        Public Property PlayName As String = ""
        Public Property StartTime As DateTime
        Public Property DurationMinutes As Integer
        Public Property Venue As String = ""
        Public Property Description As String = ""
        Public Property TotalSeats As Integer = 100
        Public Property CreatedAt As DateTime

        Public Overrides Function ToString() As String
            Return $"{PlayName} - {StartTime:dd/MM/yyyy HH:mm}"
        End Function
    End Class
End Namespace
