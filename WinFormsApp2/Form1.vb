Public Class Form1

    Private Sub btnProductManagement_Click(sender As Object, e As EventArgs) Handles btnProductManagement.Click
        Dim productForm As New ProductManagementForm()
        productForm.Show()
    End Sub

    Private Sub btnCustomerManagement_Click(sender As Object, e As EventArgs) Handles btnCustomerManagement.Click
        Dim customerForm As New CustomerManagementForm()
        customerForm.Show()
    End Sub

    Private Sub btnSalesManagement_Click(sender As Object, e As EventArgs) Handles btnSalesManagement.Click
        Dim salesForm As New SalesManagementForm()
        salesForm.Show()
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Dim reportForm As New ReportsForm()
        reportForm.Show()
    End Sub

End Class
