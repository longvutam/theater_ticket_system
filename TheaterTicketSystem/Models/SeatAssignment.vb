Namespace Models
    Public Class SeatAssignment
        Public Property Id As Integer
        Public Property BookingId As Integer
        Public Property PerformanceId As Integer
        Public Property SeatRow As String = ""   ' A-J
        Public Property SeatCol As Integer       ' 1-10
        Public Property AssignedAt As DateTime

        Public ReadOnly Property SeatLabel As String
            Get
                Return $"{SeatRow}{SeatCol}"
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return SeatLabel
        End Function
    End Class
End Namespace
