<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportsForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblFromDate = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.lblToDate = New System.Windows.Forms.Label()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.btnGenerateReport = New System.Windows.Forms.Button()
        Me.tabReports = New System.Windows.Forms.TabControl()
        Me.tabSales = New System.Windows.Forms.TabPage()
        Me.btnExportSales = New System.Windows.Forms.Button()
        Me.lblTotalOrders = New System.Windows.Forms.Label()
        Me.lblTotalRevenue = New System.Windows.Forms.Label()
        Me.dgvSalesReport = New System.Windows.Forms.DataGridView()
        Me.tabProducts = New System.Windows.Forms.TabPage()
        Me.btnLowStock = New System.Windows.Forms.Button()
        Me.btnTopProducts = New System.Windows.Forms.Button()
        Me.btnExportProducts = New System.Windows.Forms.Button()
        Me.dgvProductReport = New System.Windows.Forms.DataGridView()
        Me.tabCustomers = New System.Windows.Forms.TabPage()
        Me.btnExportCustomers = New System.Windows.Forms.Button()
        Me.dgvCustomerReport = New System.Windows.Forms.DataGridView()
        Me.tabReports.SuspendLayout()
        Me.tabSales.SuspendLayout()
        CType(Me.dgvSalesReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabProducts.SuspendLayout()
        CType(Me.dgvProductReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabCustomers.SuspendLayout()
        CType(Me.dgvCustomerReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblTitle.Location = New System.Drawing.Point(400, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(150, 26)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "BÁO CÁO"
        '
        'lblFromDate
        '
        Me.lblFromDate.AutoSize = True
        Me.lblFromDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblFromDate.Location = New System.Drawing.Point(30, 70)
        Me.lblFromDate.Name = "lblFromDate"
        Me.lblFromDate.Size = New System.Drawing.Size(61, 17)
        Me.lblFromDate.TabIndex = 1
        Me.lblFromDate.Text = "Từ ngày:"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFromDate.Location = New System.Drawing.Point(100, 67)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(120, 23)
        Me.dtpFromDate.TabIndex = 2
        '
        'lblToDate
        '
        Me.lblToDate.AutoSize = True
        Me.lblToDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblToDate.Location = New System.Drawing.Point(250, 70)
        Me.lblToDate.Name = "lblToDate"
        Me.lblToDate.Size = New System.Drawing.Size(72, 17)
        Me.lblToDate.TabIndex = 3
        Me.lblToDate.Text = "Đến ngày:"
        '
        'dtpToDate
        '
        Me.dtpToDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpToDate.Location = New System.Drawing.Point(330, 67)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(120, 23)
        Me.dtpToDate.TabIndex = 4
        '
        'btnGenerateReport
        '
        Me.btnGenerateReport.BackColor = System.Drawing.Color.LightGreen
        Me.btnGenerateReport.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnGenerateReport.Location = New System.Drawing.Point(480, 60)
        Me.btnGenerateReport.Name = "btnGenerateReport"
        Me.btnGenerateReport.Size = New System.Drawing.Size(120, 35)
        Me.btnGenerateReport.TabIndex = 5
        Me.btnGenerateReport.Text = "Tạo báo cáo"
        Me.btnGenerateReport.UseVisualStyleBackColor = False
        '
        'tabReports
        '
        Me.tabReports.Controls.Add(Me.tabSales)
        Me.tabReports.Controls.Add(Me.tabProducts)
        Me.tabReports.Controls.Add(Me.tabCustomers)
        Me.tabReports.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.tabReports.Location = New System.Drawing.Point(30, 110)
        Me.tabReports.Name = "tabReports"
        Me.tabReports.SelectedIndex = 0
        Me.tabReports.Size = New System.Drawing.Size(950, 450)
        Me.tabReports.TabIndex = 6
        '
        'tabSales
        '
        Me.tabSales.Controls.Add(Me.btnExportSales)
        Me.tabSales.Controls.Add(Me.lblTotalOrders)
        Me.tabSales.Controls.Add(Me.lblTotalRevenue)
        Me.tabSales.Controls.Add(Me.dgvSalesReport)
        Me.tabSales.Location = New System.Drawing.Point(4, 26)
        Me.tabSales.Name = "tabSales"
        Me.tabSales.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSales.Size = New System.Drawing.Size(942, 420)
        Me.tabSales.TabIndex = 0
        Me.tabSales.Text = "Báo cáo Bán hàng"
        Me.tabSales.UseVisualStyleBackColor = True
        '
        'btnExportSales
        '
        Me.btnExportSales.BackColor = System.Drawing.Color.LightBlue
        Me.btnExportSales.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnExportSales.Location = New System.Drawing.Point(820, 10)
        Me.btnExportSales.Name = "btnExportSales"
        Me.btnExportSales.Size = New System.Drawing.Size(100, 30)
        Me.btnExportSales.TabIndex = 3
        Me.btnExportSales.Text = "Xuất Excel"
        Me.btnExportSales.UseVisualStyleBackColor = False
        '
        'lblTotalOrders
        '
        Me.lblTotalOrders.AutoSize = True
        Me.lblTotalOrders.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalOrders.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblTotalOrders.Location = New System.Drawing.Point(250, 17)
        Me.lblTotalOrders.Name = "lblTotalOrders"
        Me.lblTotalOrders.Size = New System.Drawing.Size(139, 17)
        Me.lblTotalOrders.TabIndex = 2
        Me.lblTotalOrders.Text = "Tổng số đơn hàng: 0"
        '
        'lblTotalRevenue
        '
        Me.lblTotalRevenue.AutoSize = True
        Me.lblTotalRevenue.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalRevenue.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblTotalRevenue.Location = New System.Drawing.Point(20, 17)
        Me.lblTotalRevenue.Name = "lblTotalRevenue"
        Me.lblTotalRevenue.Size = New System.Drawing.Size(146, 17)
        Me.lblTotalRevenue.TabIndex = 1
        Me.lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ"
        '
        'dgvSalesReport
        '
        Me.dgvSalesReport.AllowUserToAddRows = False
        Me.dgvSalesReport.AllowUserToDeleteRows = False
        Me.dgvSalesReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSalesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSalesReport.Location = New System.Drawing.Point(20, 50)
        Me.dgvSalesReport.Name = "dgvSalesReport"
        Me.dgvSalesReport.ReadOnly = True
        Me.dgvSalesReport.Size = New System.Drawing.Size(900, 350)
        Me.dgvSalesReport.TabIndex = 0
        '
        'tabProducts
        '
        Me.tabProducts.Controls.Add(Me.btnLowStock)
        Me.tabProducts.Controls.Add(Me.btnTopProducts)
        Me.tabProducts.Controls.Add(Me.btnExportProducts)
        Me.tabProducts.Controls.Add(Me.dgvProductReport)
        Me.tabProducts.Location = New System.Drawing.Point(4, 26)
        Me.tabProducts.Name = "tabProducts"
        Me.tabProducts.Padding = New System.Windows.Forms.Padding(3)
        Me.tabProducts.Size = New System.Drawing.Size(942, 420)
        Me.tabProducts.TabIndex = 1
        Me.tabProducts.Text = "Báo cáo Sản phẩm"
        Me.tabProducts.UseVisualStyleBackColor = True
        '
        'btnLowStock
        '
        Me.btnLowStock.BackColor = System.Drawing.Color.LightCoral
        Me.btnLowStock.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLowStock.Location = New System.Drawing.Point(150, 10)
        Me.btnLowStock.Name = "btnLowStock"
        Me.btnLowStock.Size = New System.Drawing.Size(120, 30)
        Me.btnLowStock.TabIndex = 3
        Me.btnLowStock.Text = "Sắp hết hàng"
        Me.btnLowStock.UseVisualStyleBackColor = False
        '
        'btnTopProducts
        '
        Me.btnTopProducts.BackColor = System.Drawing.Color.LightYellow
        Me.btnTopProducts.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnTopProducts.Location = New System.Drawing.Point(20, 10)
        Me.btnTopProducts.Name = "btnTopProducts"
        Me.btnTopProducts.Size = New System.Drawing.Size(120, 30)
        Me.btnTopProducts.TabIndex = 2
        Me.btnTopProducts.Text = "Top bán chạy"
        Me.btnTopProducts.UseVisualStyleBackColor = False
        '
        'btnExportProducts
        '
        Me.btnExportProducts.BackColor = System.Drawing.Color.LightBlue
        Me.btnExportProducts.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnExportProducts.Location = New System.Drawing.Point(820, 10)
        Me.btnExportProducts.Name = "btnExportProducts"
        Me.btnExportProducts.Size = New System.Drawing.Size(100, 30)
        Me.btnExportProducts.TabIndex = 1
        Me.btnExportProducts.Text = "Xuất Excel"
        Me.btnExportProducts.UseVisualStyleBackColor = False
        '
        'dgvProductReport
        '
        Me.dgvProductReport.AllowUserToAddRows = False
        Me.dgvProductReport.AllowUserToDeleteRows = False
        Me.dgvProductReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProductReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductReport.Location = New System.Drawing.Point(20, 50)
        Me.dgvProductReport.Name = "dgvProductReport"
        Me.dgvProductReport.ReadOnly = True
        Me.dgvProductReport.Size = New System.Drawing.Size(900, 350)
        Me.dgvProductReport.TabIndex = 0
        '
        'tabCustomers
        '
        Me.tabCustomers.Controls.Add(Me.btnExportCustomers)
        Me.tabCustomers.Controls.Add(Me.dgvCustomerReport)
        Me.tabCustomers.Location = New System.Drawing.Point(4, 26)
        Me.tabCustomers.Name = "tabCustomers"
        Me.tabCustomers.Padding = New System.Windows.Forms.Padding(3)
        Me.tabCustomers.Size = New System.Drawing.Size(942, 420)
        Me.tabCustomers.TabIndex = 2
        Me.tabCustomers.Text = "Báo cáo Khách hàng"
        Me.tabCustomers.UseVisualStyleBackColor = True
        '
        'btnExportCustomers
        '
        Me.btnExportCustomers.BackColor = System.Drawing.Color.LightBlue
        Me.btnExportCustomers.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnExportCustomers.Location = New System.Drawing.Point(820, 10)
        Me.btnExportCustomers.Name = "btnExportCustomers"
        Me.btnExportCustomers.Size = New System.Drawing.Size(100, 30)
        Me.btnExportCustomers.TabIndex = 1
        Me.btnExportCustomers.Text = "Xuất Excel"
        Me.btnExportCustomers.UseVisualStyleBackColor = False
        '
        'dgvCustomerReport
        '
        Me.dgvCustomerReport.AllowUserToAddRows = False
        Me.dgvCustomerReport.AllowUserToDeleteRows = False
        Me.dgvCustomerReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCustomerReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCustomerReport.Location = New System.Drawing.Point(20, 50)
        Me.dgvCustomerReport.Name = "dgvCustomerReport"
        Me.dgvCustomerReport.ReadOnly = True
        Me.dgvCustomerReport.Size = New System.Drawing.Size(900, 350)
        Me.dgvCustomerReport.TabIndex = 0
        '
        'ReportsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1000, 580)
        Me.Controls.Add(Me.tabReports)
        Me.Controls.Add(Me.btnGenerateReport)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.lblToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.lblFromDate)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "ReportsForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Báo cáo"
        Me.tabReports.ResumeLayout(False)
        Me.tabSales.ResumeLayout(False)
        Me.tabSales.PerformLayout()
        CType(Me.dgvSalesReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabProducts.ResumeLayout(False)
        CType(Me.dgvProductReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabCustomers.ResumeLayout(False)
        CType(Me.dgvCustomerReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFromDate As Label
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents lblToDate As Label
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents tabReports As TabControl
    Friend WithEvents tabSales As TabPage
    Friend WithEvents tabProducts As TabPage
    Friend WithEvents tabCustomers As TabPage
    Friend WithEvents dgvSalesReport As DataGridView
    Friend WithEvents dgvProductReport As DataGridView
    Friend WithEvents dgvCustomerReport As DataGridView
    Friend WithEvents lblTotalRevenue As Label
    Friend WithEvents lblTotalOrders As Label
    Friend WithEvents btnExportSales As Button
    Friend WithEvents btnExportProducts As Button
    Friend WithEvents btnExportCustomers As Button
    Friend WithEvents btnTopProducts As Button
    Friend WithEvents btnLowStock As Button
End Class
