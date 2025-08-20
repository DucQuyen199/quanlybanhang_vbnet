Imports System.Data.SqlClient
Imports System.Data

Public Class ReportsForm
    Private Sub ReportsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFromDate.Value = DateTime.Now.AddMonths(-1)
        dtpToDate.Value = DateTime.Now
        LoadSalesReport()
        LoadProductReport()
        LoadCustomerReport()
    End Sub

    Private Sub LoadSalesReport()
        Try
            Dim query As String = "SELECT s.SaleID as [Mã HĐ], c.CustomerName as [Khách hàng], " &
                                 "s.SaleDate as [Ngày bán], s.TotalAmount as [Tổng tiền], s.Status as [Trạng thái] " &
                                 "FROM Sales s INNER JOIN Customers c ON s.CustomerID = c.CustomerID " &
                                 "WHERE s.SaleDate BETWEEN @FromDate AND @ToDate " &
                                 "ORDER BY s.SaleDate DESC"
            
            Dim parameters() As SqlParameter = {
                New SqlParameter("@FromDate", dtpFromDate.Value.Date),
                New SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            }
            
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvSalesReport.DataSource = dataTable
            
            ' Định dạng cột
            If dgvSalesReport.Columns.Contains("Ngày bán") Then
                dgvSalesReport.Columns("Ngày bán").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
            End If
            If dgvSalesReport.Columns.Contains("Tổng tiền") Then
                dgvSalesReport.Columns("Tổng tiền").DefaultCellStyle.Format = "N0"
            End If
            
            ' Tính tổng doanh thu
            Dim totalRevenue As Decimal = 0
            For Each row As DataRow In dataTable.Rows
                totalRevenue += CDec(row("Tổng tiền"))
            Next
            
            lblTotalRevenue.Text = "Tổng doanh thu: " & totalRevenue.ToString("N0") & " VNĐ"
            lblTotalOrders.Text = "Tổng số đơn hàng: " & dataTable.Rows.Count
            
        Catch ex As Exception
            MessageBox.Show("Lỗi tải báo cáo bán hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadProductReport()
        Try
            Dim query As String = "SELECT p.ProductName as [Sản phẩm], " &
                                 "ISNULL(SUM(sd.Quantity), 0) as [Đã bán], " &
                                 "p.StockQuantity as [Tồn kho], " &
                                 "ISNULL(SUM(sd.TotalPrice), 0) as [Doanh thu] " &
                                 "FROM Products p " &
                                 "LEFT JOIN SaleDetails sd ON p.ProductID = sd.ProductID " &
                                 "LEFT JOIN Sales s ON sd.SaleID = s.SaleID AND s.SaleDate BETWEEN @FromDate AND @ToDate " &
                                 "GROUP BY p.ProductID, p.ProductName, p.StockQuantity " &
                                 "ORDER BY [Doanh thu] DESC"
            
            Dim parameters() As SqlParameter = {
                New SqlParameter("@FromDate", dtpFromDate.Value.Date),
                New SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            }
            
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvProductReport.DataSource = dataTable
            
            ' Định dạng cột
            If dgvProductReport.Columns.Contains("Doanh thu") Then
                dgvProductReport.Columns("Doanh thu").DefaultCellStyle.Format = "N0"
            End If
            
        Catch ex As Exception
            MessageBox.Show("Lỗi tải báo cáo sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadCustomerReport()
        Try
            Dim query As String = "SELECT c.CustomerName as [Khách hàng], " &
                                 "COUNT(s.SaleID) as [Số đơn hàng], " &
                                 "ISNULL(SUM(s.TotalAmount), 0) as [Tổng mua] " &
                                 "FROM Customers c " &
                                 "LEFT JOIN Sales s ON c.CustomerID = s.CustomerID AND s.SaleDate BETWEEN @FromDate AND @ToDate " &
                                 "GROUP BY c.CustomerID, c.CustomerName " &
                                 "HAVING COUNT(s.SaleID) > 0 " &
                                 "ORDER BY [Tổng mua] DESC"
            
            Dim parameters() As SqlParameter = {
                New SqlParameter("@FromDate", dtpFromDate.Value.Date),
                New SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            }
            
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvCustomerReport.DataSource = dataTable
            
            ' Định dạng cột
            If dgvCustomerReport.Columns.Contains("Tổng mua") Then
                dgvCustomerReport.Columns("Tổng mua").DefaultCellStyle.Format = "N0"
            End If
            
        Catch ex As Exception
            MessageBox.Show("Lỗi tải báo cáo khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click
        If dtpFromDate.Value > dtpToDate.Value Then
            MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc!")
            Return
        End If
        
        LoadSalesReport()
        LoadProductReport()
        LoadCustomerReport()
    End Sub

    Private Sub btnExportSales_Click(sender As Object, e As EventArgs) Handles btnExportSales.Click
        ExportToCSV(dgvSalesReport, "BaoCaoBanHang_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv")
    End Sub

    Private Sub btnExportProducts_Click(sender As Object, e As EventArgs) Handles btnExportProducts.Click
        ExportToCSV(dgvProductReport, "BaoCaoSanPham_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv")
    End Sub

    Private Sub btnExportCustomers_Click(sender As Object, e As EventArgs) Handles btnExportCustomers.Click
        ExportToCSV(dgvCustomerReport, "BaoCaoKhachHang_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv")
    End Sub

    Private Sub ExportToCSV(dgv As DataGridView, fileName As String)
        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "CSV files (*.csv)|*.csv"
            saveDialog.FileName = fileName
            
            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim csv As New System.Text.StringBuilder()
                
                ' Header
                For i As Integer = 0 To dgv.Columns.Count - 1
                    csv.Append(dgv.Columns(i).HeaderText)
                    If i < dgv.Columns.Count - 1 Then
                        csv.Append(",")
                    End If
                Next
                csv.AppendLine()
                
                ' Data
                For Each row As DataGridViewRow In dgv.Rows
                    If Not row.IsNewRow Then
                        For i As Integer = 0 To dgv.Columns.Count - 1
                            Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString().Replace(",", ";"), "")
                            csv.Append(cellValue)
                            If i < dgv.Columns.Count - 1 Then
                                csv.Append(",")
                            End If
                        Next
                        csv.AppendLine()
                    End If
                Next
                
                System.IO.File.WriteAllText(saveDialog.FileName, csv.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("Xuất file thành công!", "Thông báo")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi xuất file: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTopProducts_Click(sender As Object, e As EventArgs) Handles btnTopProducts.Click
        Try
            Dim query As String = "SELECT TOP 10 p.ProductName as [Sản phẩm], " &
                                 "SUM(sd.Quantity) as [Số lượng bán], " &
                                 "SUM(sd.TotalPrice) as [Doanh thu] " &
                                 "FROM Products p " &
                                 "INNER JOIN SaleDetails sd ON p.ProductID = sd.ProductID " &
                                 "INNER JOIN Sales s ON sd.SaleID = s.SaleID " &
                                 "WHERE s.SaleDate BETWEEN @FromDate AND @ToDate " &
                                 "GROUP BY p.ProductID, p.ProductName " &
                                 "ORDER BY SUM(sd.TotalPrice) DESC"
            
            Dim parameters() As SqlParameter = {
                New SqlParameter("@FromDate", dtpFromDate.Value.Date),
                New SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1).AddSeconds(-1))
            }
            
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query, parameters)
            dgvProductReport.DataSource = dataTable
            
            If dgvProductReport.Columns.Contains("Doanh thu") Then
                dgvProductReport.Columns("Doanh thu").DefaultCellStyle.Format = "N0"
            End If
            
        Catch ex As Exception
            MessageBox.Show("Lỗi tải top sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLowStock_Click(sender As Object, e As EventArgs) Handles btnLowStock.Click
        Try
            Dim query As String = "SELECT ProductName as [Sản phẩm], " &
                                 "StockQuantity as [Tồn kho], " &
                                 "Price as [Giá bán] " &
                                 "FROM Products " &
                                 "WHERE StockQuantity <= 10 " &
                                 "ORDER BY StockQuantity ASC"
            
            Dim dataTable As DataTable = DatabaseConnection.ExecuteQuery(query)
            dgvProductReport.DataSource = dataTable
            
            If dgvProductReport.Columns.Contains("Giá bán") Then
                dgvProductReport.Columns("Giá bán").DefaultCellStyle.Format = "N0"
            End If
            
        Catch ex As Exception
            MessageBox.Show("Lỗi tải sản phẩm sắp hết hàng: " & ex.Message)
        End Try
    End Sub
End Class
