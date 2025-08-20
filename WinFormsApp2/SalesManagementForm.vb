Imports System.Data.SqlClient
Imports System.Data

Public Class SalesManagementForm
    Private Sub SalesManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
        LoadProducts()
        LoadSales()
    End Sub

    Private Sub LoadCustomers()
        Try
            Dim query As String = "SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            
            cmbCustomer.DataSource = dataTable
            cmbCustomer.DisplayMember = "CustomerName"
            cmbCustomer.ValueMember = "CustomerID"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadProducts()
        Try
            Dim query As String = "SELECT ProductID, ProductName, Price, StockQuantity FROM Products WHERE StockQuantity > 0 ORDER BY ProductName"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            
            cmbProduct.DataSource = dataTable
            cmbProduct.DisplayMember = "ProductName"
            cmbProduct.ValueMember = "ProductID"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadSales()
        Try
            Dim query As String = "SELECT s.SaleID, c.CustomerName, s.SaleDate, s.TotalAmount, s.Status " &
                                 "FROM Sales s INNER JOIN Customers c ON s.CustomerID = c.CustomerID " &
                                 "ORDER BY s.SaleDate DESC"
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            dgvSales.DataSource = dataTable
            
            ' Định dạng cột
            dgvSales.Columns("SaleID").HeaderText = "Mã HĐ"
            dgvSales.Columns("CustomerName").HeaderText = "Khách hàng"
            dgvSales.Columns("SaleDate").HeaderText = "Ngày bán"
            dgvSales.Columns("TotalAmount").HeaderText = "Tổng tiền"
            dgvSales.Columns("Status").HeaderText = "Trạng thái"
            
            dgvSales.Columns("SaleDate").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
            dgvSales.Columns("TotalAmount").DefaultCellStyle.Format = "N0"
        Catch ex As Exception
            MessageBox.Show("Lỗi tải hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged
        If cmbProduct.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbProduct.SelectedValue) Then
            Try
                Dim query As String = "SELECT Price, StockQuantity FROM Products WHERE ProductID = @ProductID"
                Dim parameters() As SqlParameter = {New SqlParameter("@ProductID", cmbProduct.SelectedValue)}
                Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
                
                If dataTable.Rows.Count > 0 Then
                    txtUnitPrice.Text = dataTable.Rows(0)("Price").ToString()
                    lblStockInfo.Text = "Tồn kho: " & dataTable.Rows(0)("StockQuantity").ToString()
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi lấy thông tin sản phẩm: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        CalculateTotal()
    End Sub

    Private Sub txtUnitPrice_TextChanged(sender As Object, e As EventArgs) Handles txtUnitPrice.TextChanged
        CalculateTotal()
    End Sub

    Private Sub CalculateTotal()
        Try
            If IsNumeric(txtQuantity.Text) AndAlso IsNumeric(txtUnitPrice.Text) Then
                Dim quantity As Integer = CInt(txtQuantity.Text)
                Dim unitPrice As Decimal = CDec(txtUnitPrice.Text)
                Dim total As Decimal = quantity * unitPrice
                
                txtTotalPrice.Text = total.ToString("N0")
            Else
                txtTotalPrice.Text = "0"
            End If
        Catch ex As Exception
            txtTotalPrice.Text = "0"
        End Try
    End Sub

    Private Sub btnCreateSale_Click(sender As Object, e As EventArgs) Handles btnCreateSale.Click
        Try
            If ValidateInput() Then
                ' Kiểm tra tồn kho
                Dim stockQuery As String = "SELECT StockQuantity FROM Products WHERE ProductID = @ProductID"
                Dim stockParams() As SqlParameter = {New SqlParameter("@ProductID", cmbProduct.SelectedValue)}
                Dim stockResult As Object = DatabaseConnection.ExecuteScalar(stockQuery, stockParams)
                
                If stockResult IsNot Nothing AndAlso CInt(stockResult) >= CInt(txtQuantity.Text) Then
                    ' Tạo hóa đơn
                    Dim saleQuery As String = "INSERT INTO Sales (CustomerID, TotalAmount) VALUES (@CustomerID, @TotalAmount); SELECT SCOPE_IDENTITY()"
                    Dim saleParams() As SqlParameter = {
                        New SqlParameter("@CustomerID", cmbCustomer.SelectedValue),
                        New SqlParameter("@TotalAmount", CDec(txtTotalPrice.Text.Replace(",", "")))
                    }
                    
                    Dim saleID As Integer = CInt(DatabaseConnection.ExecuteScalar(saleQuery, saleParams))
                    
                    ' Thêm chi tiết hóa đơn
                    Dim detailQuery As String = "INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice) VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice)"
                    Dim detailParams() As SqlParameter = {
                        New SqlParameter("@SaleID", saleID),
                        New SqlParameter("@ProductID", cmbProduct.SelectedValue),
                        New SqlParameter("@Quantity", CInt(txtQuantity.Text)),
                        New SqlParameter("@UnitPrice", CDec(txtUnitPrice.Text))
                    }
                    
                    DatabaseConnection.ExecuteNonQuery(detailQuery, detailParams)
                    
                    ' Cập nhật tồn kho
                    Dim updateStockQuery As String = "UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductID = @ProductID"
                    Dim updateStockParams() As SqlParameter = {
                        New SqlParameter("@Quantity", CInt(txtQuantity.Text)),
                        New SqlParameter("@ProductID", cmbProduct.SelectedValue)
                    }
                    
                    DatabaseConnection.ExecuteNonQuery(updateStockQuery, updateStockParams)
                    
                    MessageBox.Show("Tạo hóa đơn thành công! Mã HĐ: " & saleID, "Thông báo")
                    ClearFields()
                    LoadProducts()
                    LoadSales()
                Else
                    MessageBox.Show("Không đủ hàng trong kho!")
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi tạo hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Sub btnViewDetails_Click(sender As Object, e As EventArgs) Handles btnViewDetails.Click
        If dgvSales.SelectedRows.Count > 0 Then
            Dim saleID As Integer = CInt(dgvSales.SelectedRows(0).Cells("SaleID").Value)
            ShowSaleDetails(saleID)
        Else
            MessageBox.Show("Vui lòng chọn hóa đơn để xem chi tiết!")
        End If
    End Sub

    Private Sub ShowSaleDetails(saleID As Integer)
        Try
            Dim query As String = "SELECT p.ProductName, sd.Quantity, sd.UnitPrice, sd.TotalPrice " &
                                 "FROM SaleDetails sd INNER JOIN Products p ON sd.ProductID = p.ProductID " &
                                 "WHERE sd.SaleID = @SaleID"
            Dim parameters() As SqlParameter = {New SqlParameter("@SaleID", saleID)}
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            
            dgvSaleDetails.DataSource = dataTable
            
            ' Định dạng cột
            dgvSaleDetails.Columns("ProductName").HeaderText = "Sản phẩm"
            dgvSaleDetails.Columns("Quantity").HeaderText = "Số lượng"
            dgvSaleDetails.Columns("UnitPrice").HeaderText = "Đơn giá"
            dgvSaleDetails.Columns("TotalPrice").HeaderText = "Thành tiền"
            
            dgvSaleDetails.Columns("UnitPrice").DefaultCellStyle.Format = "N0"
            dgvSaleDetails.Columns("TotalPrice").DefaultCellStyle.Format = "N0"
        Catch ex As Exception
            MessageBox.Show("Lỗi hiển thị chi tiết hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Function ValidateInput() As Boolean
        If cmbCustomer.SelectedValue Is Nothing Then
            MessageBox.Show("Vui lòng chọn khách hàng!")
            cmbCustomer.Focus()
            Return False
        End If

        If cmbProduct.SelectedValue Is Nothing Then
            MessageBox.Show("Vui lòng chọn sản phẩm!")
            cmbProduct.Focus()
            Return False
        End If

        If Not IsNumeric(txtQuantity.Text) OrElse CInt(txtQuantity.Text) <= 0 Then
            MessageBox.Show("Vui lòng nhập số lượng hợp lệ!")
            txtQuantity.Focus()
            Return False
        End If

        If Not IsNumeric(txtUnitPrice.Text) OrElse CDec(txtUnitPrice.Text) <= 0 Then
            MessageBox.Show("Vui lòng nhập đơn giá hợp lệ!")
            txtUnitPrice.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearFields()
        If cmbCustomer.Items.Count > 0 Then cmbCustomer.SelectedIndex = 0
        If cmbProduct.Items.Count > 0 Then cmbProduct.SelectedIndex = 0
        txtQuantity.Text = "1"
        txtUnitPrice.Clear()
        txtTotalPrice.Text = "0"
        lblStockInfo.Text = "Tồn kho: 0"
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub dgvSales_SelectionChanged(sender As Object, e As EventArgs) Handles dgvSales.SelectionChanged
        If dgvSales.SelectedRows.Count > 0 Then
            Dim saleID As Integer = CInt(dgvSales.SelectedRows(0).Cells("SaleID").Value)
            ShowSaleDetails(saleID)
        End If
    End Sub
End Class
