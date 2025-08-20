Imports System.Data.SqlClient
Imports System.Data

Public Class CustomerManagementForm
    Private Sub CustomerManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
    End Sub

    Private Sub LoadCustomers()
        Try
            Dim query As String = "SELECT CustomerID, CustomerName, Phone, Email, Address, CreatedDate " &
                                 "FROM Customers ORDER BY CustomerName"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            dgvCustomers.DataSource = dataTable
            
            ' Định dạng cột
            dgvCustomers.Columns("CustomerID").HeaderText = "Mã KH"
            dgvCustomers.Columns("CustomerName").HeaderText = "Tên khách hàng"
            dgvCustomers.Columns("Phone").HeaderText = "Điện thoại"
            dgvCustomers.Columns("Email").HeaderText = "Email"
            dgvCustomers.Columns("Address").HeaderText = "Địa chỉ"
            dgvCustomers.Columns("CreatedDate").HeaderText = "Ngày tạo"
            
            dgvCustomers.Columns("CreatedDate").DefaultCellStyle.Format = "dd/MM/yyyy"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            If ValidateInput() Then
                Dim query As String = "INSERT INTO Customers (CustomerName, Phone, Email, Address) " &
                                     "VALUES (@CustomerName, @Phone, @Email, @Address)"
                
                Dim parameters() As SqlParameter = {
                    New SqlParameter("@CustomerName", txtCustomerName.Text.Trim()),
                    New SqlParameter("@Phone", txtPhone.Text.Trim()),
                    New SqlParameter("@Email", txtEmail.Text.Trim()),
                    New SqlParameter("@Address", txtAddress.Text.Trim())
                }
                
                DatabaseConnection.ExecuteNonQuery(query, parameters)
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo")
                ClearFields()
                LoadCustomers()
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi thêm khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If dgvCustomers.SelectedRows.Count > 0 AndAlso ValidateInput() Then
                Dim customerID As Integer = CInt(dgvCustomers.SelectedRows(0).Cells("CustomerID").Value)
                
                Dim query As String = "UPDATE Customers SET CustomerName = @CustomerName, Phone = @Phone, " &
                                     "Email = @Email, Address = @Address WHERE CustomerID = @CustomerID"
                
                Dim parameters() As SqlParameter = {
                    New SqlParameter("@CustomerName", txtCustomerName.Text.Trim()),
                    New SqlParameter("@Phone", txtPhone.Text.Trim()),
                    New SqlParameter("@Email", txtEmail.Text.Trim()),
                    New SqlParameter("@Address", txtAddress.Text.Trim()),
                    New SqlParameter("@CustomerID", customerID)
                }
                
                DatabaseConnection.ExecuteNonQuery(query, parameters)
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo")
                ClearFields()
                LoadCustomers()
            Else
                MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi cập nhật khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvCustomers.SelectedRows.Count > 0 Then
                If MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", 
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    
                    Dim customerID As Integer = CInt(dgvCustomers.SelectedRows(0).Cells("CustomerID").Value)
                    Dim query As String = "DELETE FROM Customers WHERE CustomerID = @CustomerID"
                    Dim parameters() As SqlParameter = {New SqlParameter("@CustomerID", customerID)}
                    
                    DatabaseConnection.ExecuteNonQuery(query, parameters)
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo")
                    ClearFields()
                    LoadCustomers()
                End If
            Else
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvCustomers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCustomers.SelectionChanged
        If dgvCustomers.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvCustomers.SelectedRows(0)
            txtCustomerName.Text = If(row.Cells("CustomerName").Value IsNot Nothing, row.Cells("CustomerName").Value.ToString(), "")
            txtPhone.Text = If(row.Cells("Phone").Value IsNot Nothing, row.Cells("Phone").Value.ToString(), "")
            txtEmail.Text = If(row.Cells("Email").Value IsNot Nothing, row.Cells("Email").Value.ToString(), "")
            txtAddress.Text = If(row.Cells("Address").Value IsNot Nothing, row.Cells("Address").Value.ToString(), "")
        End If
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
            MessageBox.Show("Vui lòng nhập tên khách hàng!")
            txtCustomerName.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtEmail.Text) AndAlso Not IsValidEmail(txtEmail.Text) Then
            MessageBox.Show("Email không hợp lệ!")
            txtEmail.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function IsValidEmail(email As String) As Boolean
        Try
            Dim addr As New System.Net.Mail.MailAddress(email)
            Return addr.Address = email
        Catch
            Return False
        End Try
    End Function

    Private Sub ClearFields()
        txtCustomerName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Try
            Dim searchText As String = txtSearch.Text.Trim()
            Dim query As String = "SELECT CustomerID, CustomerName, Phone, Email, Address, CreatedDate " &
                                 "FROM Customers " &
                                 "WHERE CustomerName LIKE @SearchText OR Phone LIKE @SearchText OR Email LIKE @SearchText " &
                                 "ORDER BY CustomerName"
            
            Dim parameters() As SqlParameter = {New SqlParameter("@SearchText", "%" & searchText & "%")}
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvCustomers.DataSource = dataTable
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub
End Class
