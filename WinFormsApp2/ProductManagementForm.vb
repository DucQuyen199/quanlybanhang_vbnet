Imports System.Data.SqlClient
Imports System.Data

Public Class ProductManagementForm
    Private Sub ProductManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategories()
        LoadProducts()
    End Sub

    Private Sub LoadCategories()
        Try
            Dim query As String = "SELECT CategoryID, CategoryName FROM Categories"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            
            cmbCategory.DataSource = dataTable
            cmbCategory.DisplayMember = "CategoryName"
            cmbCategory.ValueMember = "CategoryID"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải danh mục: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadProducts()
        Try
            Dim query As String = "SELECT p.ProductID, p.ProductName, c.CategoryName, p.Price, p.StockQuantity, p.Description " &
                                 "FROM Products p INNER JOIN Categories c ON p.CategoryID = c.CategoryID " &
                                 "ORDER BY p.ProductName"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            dgvProducts.DataSource = dataTable
            
            ' Định dạng cột
            dgvProducts.Columns("ProductID").HeaderText = "Mã SP"
            dgvProducts.Columns("ProductName").HeaderText = "Tên sản phẩm"
            dgvProducts.Columns("CategoryName").HeaderText = "Danh mục"
            dgvProducts.Columns("Price").HeaderText = "Giá"
            dgvProducts.Columns("StockQuantity").HeaderText = "Tồn kho"
            dgvProducts.Columns("Description").HeaderText = "Mô tả"
            
            dgvProducts.Columns("Price").DefaultCellStyle.Format = "N0"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            If ValidateInput() Then
                Dim query As String = "INSERT INTO Products (ProductName, CategoryID, Price, StockQuantity, Description) " &
                                     "VALUES (@ProductName, @CategoryID, @Price, @StockQuantity, @Description)"
                
                Dim parameters() As SqlParameter = {
                    New SqlParameter("@ProductName", txtProductName.Text.Trim()),
                    New SqlParameter("@CategoryID", cmbCategory.SelectedValue),
                    New SqlParameter("@Price", CDec(txtPrice.Text)),
                    New SqlParameter("@StockQuantity", CInt(txtStockQuantity.Text)),
                    New SqlParameter("@Description", txtDescription.Text.Trim())
                }
                
                DatabaseConnection.ExecuteNonQuery(query, parameters)
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo")
                ClearFields()
                LoadProducts()
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi thêm sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If dgvProducts.SelectedRows.Count > 0 AndAlso ValidateInput() Then
                Dim productID As Integer = CInt(dgvProducts.SelectedRows(0).Cells("ProductID").Value)
                
                Dim query As String = "UPDATE Products SET ProductName = @ProductName, CategoryID = @CategoryID, " &
                                     "Price = @Price, StockQuantity = @StockQuantity, Description = @Description " &
                                     "WHERE ProductID = @ProductID"
                
                Dim parameters() As SqlParameter = {
                    New SqlParameter("@ProductName", txtProductName.Text.Trim()),
                    New SqlParameter("@CategoryID", cmbCategory.SelectedValue),
                    New SqlParameter("@Price", CDec(txtPrice.Text)),
                    New SqlParameter("@StockQuantity", CInt(txtStockQuantity.Text)),
                    New SqlParameter("@Description", txtDescription.Text.Trim()),
                    New SqlParameter("@ProductID", productID)
                }
                
                DatabaseConnection.ExecuteNonQuery(query, parameters)
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo")
                ClearFields()
                LoadProducts()
            Else
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi cập nhật sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If dgvProducts.SelectedRows.Count > 0 Then
                If MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", 
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    
                    Dim productID As Integer = CInt(dgvProducts.SelectedRows(0).Cells("ProductID").Value)
                    Dim query As String = "DELETE FROM Products WHERE ProductID = @ProductID"
                    Dim parameters() As SqlParameter = {New SqlParameter("@ProductID", productID)}
                    
                    DatabaseConnection.ExecuteNonQuery(query, parameters)
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo")
                    ClearFields()
                    LoadProducts()
                End If
            Else
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvProducts_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProducts.SelectionChanged
        If dgvProducts.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvProducts.SelectedRows(0)
            txtProductName.Text = row.Cells("ProductName").Value.ToString()
            txtPrice.Text = row.Cells("Price").Value.ToString()
            txtStockQuantity.Text = row.Cells("StockQuantity").Value.ToString()
            txtDescription.Text = row.Cells("Description").Value.ToString()
            
            ' Set selected category
            For i As Integer = 0 To cmbCategory.Items.Count - 1
                Dim rowView As DataRowView = DirectCast(cmbCategory.Items(i), DataRowView)
                If rowView("CategoryName").ToString() = row.Cells("CategoryName").Value.ToString() Then
                    cmbCategory.SelectedIndex = i
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtProductName.Text) Then
            MessageBox.Show("Vui lòng nhập tên sản phẩm!")
            txtProductName.Focus()
            Return False
        End If

        If cmbCategory.SelectedValue Is Nothing Then
            MessageBox.Show("Vui lòng chọn danh mục!")
            cmbCategory.Focus()
            Return False
        End If

        If Not IsNumeric(txtPrice.Text) OrElse CDec(txtPrice.Text) <= 0 Then
            MessageBox.Show("Vui lòng nhập giá hợp lệ!")
            txtPrice.Focus()
            Return False
        End If

        If Not IsNumeric(txtStockQuantity.Text) OrElse CInt(txtStockQuantity.Text) < 0 Then
            MessageBox.Show("Vui lòng nhập số lượng tồn kho hợp lệ!")
            txtStockQuantity.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearFields()
        txtProductName.Clear()
        txtPrice.Clear()
        txtStockQuantity.Clear()
        txtDescription.Clear()
        If cmbCategory.Items.Count > 0 Then
            cmbCategory.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Try
            Dim searchText As String = txtSearch.Text.Trim()
            Dim query As String = "SELECT p.ProductID, p.ProductName, c.CategoryName, p.Price, p.StockQuantity, p.Description " &
                                 "FROM Products p INNER JOIN Categories c ON p.CategoryID = c.CategoryID " &
                                 "WHERE p.ProductName LIKE @SearchText OR c.CategoryName LIKE @SearchText " &
                                 "ORDER BY p.ProductName"
            
            Dim parameters() As SqlParameter = {New SqlParameter("@SearchText", "%" & searchText & "%")}
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvProducts.DataSource = dataTable
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub
End Class
