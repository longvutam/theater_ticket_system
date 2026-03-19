Imports Npgsql
Imports System.Configuration

Namespace Helpers
    ''' <summary>
    ''' Helper class quan ly ket noi va cac thao tac co so du lieu PostgreSQL
    ''' </summary>
    Public Class DatabaseHelper

        ' -------------------------------------------------------
        ' Connection string - co the chinh sua trong app.config
        ' -------------------------------------------------------
        Private Shared ReadOnly _connectionString As String =
            "Host=localhost;Port=5432;Database=theater_db;Username=postgres;Password=postgres;"

        ''' <summary>
        ''' Lay connection string hien tai (co the override tu App.config)
        ''' </summary>
        Public Shared ReadOnly Property ConnectionString As String
            Get
                ' Thu lay tu App.config truoc
                Dim cs = ConfigurationManager.ConnectionStrings("TheaterDB")
                If cs IsNot Nothing Then
                    Return cs.ConnectionString
                End If
                Return _connectionString
            End Get
        End Property

        ''' <summary>
        ''' Tao va mo mot ket noi moi toi PostgreSQL
        ''' </summary>
        Public Shared Function GetConnection() As NpgsqlConnection
            Dim conn As New NpgsqlConnection(ConnectionString)
            conn.Open()
            Return conn
        End Function

        ''' <summary>
        ''' Kiem tra ket noi co hoat dong khong
        ''' </summary>
        Public Shared Function TestConnection() As Boolean
            Try
                Using conn = GetConnection()
                    Return conn.State = System.Data.ConnectionState.Open
                End Using
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Thuc thi lenh SQL khong tra ve du lieu (INSERT, UPDATE, DELETE)
        ''' Tra ve so dong bi anh huong
        ''' </summary>
        Public Shared Function ExecuteNonQuery(sql As String,
                                               ParamArray parameters() As NpgsqlParameter) As Integer
            Using conn = GetConnection()
                Using cmd As New NpgsqlCommand(sql, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Thuc thi lenh SQL tra ve gia tri scalar (vd: COUNT, MAX, INSERT...RETURNING id)
        ''' </summary>
        Public Shared Function ExecuteScalar(sql As String,
                                             ParamArray parameters() As NpgsqlParameter) As Object
            Using conn = GetConnection()
                Using cmd As New NpgsqlCommand(sql, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Thuc thi lenh SELECT va tra ve DataTable
        ''' </summary>
        Public Shared Function ExecuteQuery(sql As String,
                                            ParamArray parameters() As NpgsqlParameter) As System.Data.DataTable
            Using conn = GetConnection()
                Using cmd As New NpgsqlCommand(sql, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    Dim dt As New System.Data.DataTable()
                    Using adapter As New NpgsqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                    Return dt
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Tao NpgsqlParameter nhanh
        ''' </summary>
        Public Shared Function Param(name As String, value As Object) As NpgsqlParameter
            Return New NpgsqlParameter(name, If(value Is Nothing, DBNull.Value, value))
        End Function

    End Class
End Namespace
