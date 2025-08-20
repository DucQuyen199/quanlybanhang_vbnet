Imports System.Data.SqlClient
Imports System.Data

Public Class DatabaseConnection
    Private Shared connectionString As String = "Server=localhost;Database=master;Trusted_Connection=True;"

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(connectionString)
    End Function

    Public Shared Function ExecuteQuery(query As String, Optional parameters As SqlParameter() = Nothing) As DataTable
        Dim dataTable As New DataTable()
        
        Try
            Using connection As SqlConnection = GetConnection()
                Using command As New SqlCommand(query, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    
                    connection.Open()
                    Using adapter As New SqlDataAdapter(command)
                        adapter.Fill(dataTable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
        Return dataTable
    End Function

    Public Shared Function ExecuteNonQuery(query As String, Optional parameters As SqlParameter() = Nothing) As Integer
        Dim result As Integer = 0
        
        Try
            Using connection As SqlConnection = GetConnection()
                Using command As New SqlCommand(query, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    
                    connection.Open()
                    result = command.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi thực thi câu lệnh: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
        Return result
    End Function

    Public Shared Function ExecuteScalar(query As String, Optional parameters As SqlParameter() = Nothing) As Object
        Dim result As Object = Nothing
        
        Try
            Using connection As SqlConnection = GetConnection()
                Using command As New SqlCommand(query, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    
                    connection.Open()
                    result = command.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi thực thi câu lệnh: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
        Return result
    End Function
End Class
