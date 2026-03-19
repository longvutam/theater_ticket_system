Namespace Models
    Public Class SeatType
        Public Property Id As Integer
        Public Property Name As String = ""
        Public Property Price As Decimal
        Public Property Description As String = ""

        Public Overrides Function ToString() As String
            Return $"{Name} - {Price:N0} VND"
        End Function
    End Class
End Namespace
