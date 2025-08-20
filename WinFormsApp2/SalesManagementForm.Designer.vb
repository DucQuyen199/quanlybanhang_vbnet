<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SalesManagementForm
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
        lblTitle = New Label()
        lblCustomer = New Label()
        cmbCustomer = New ComboBox()
        lblProduct = New Label()
        cmbProduct = New ComboBox()
        lblQuantity = New Label()
        txtQuantity = New TextBox()
        lblUnitPrice = New Label()
        txtUnitPrice = New TextBox()
        lblTotalPrice = New Label()
        txtTotalPrice = New TextBox()
        lblStockInfo = New Label()
        btnCreateSale = New Button()
        btnClear = New Button()
        dgvSales = New DataGridView()
        dgvSaleDetails = New DataGridView()
        lblSales = New Label()
        lblSaleDetails = New Label()
        btnViewDetails = New Button()
        CType(dgvSales, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvSaleDetails, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Microsoft Sans Serif", 16F, FontStyle.Bold)
        lblTitle.ForeColor = Color.DarkBlue
        lblTitle.Location = New Point(450, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(248, 26)
        lblTitle.TabIndex = 0
        lblTitle.Text = "QUẢN LÝ BÁN HÀNG"
        ' 
        ' lblCustomer
        ' 
        lblCustomer.AutoSize = True
        lblCustomer.Font = New Font("Microsoft Sans Serif", 10F)
        lblCustomer.Location = New Point(30, 80)
        lblCustomer.Name = "lblCustomer"
        lblCustomer.Size = New Size(88, 17)
        lblCustomer.TabIndex = 1
        lblCustomer.Text = "Khách hàng:"
        ' 
        ' cmbCustomer
        ' 
        cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCustomer.Font = New Font("Microsoft Sans Serif", 10F)
        cmbCustomer.FormattingEnabled = True
        cmbCustomer.Location = New Point(130, 77)
        cmbCustomer.Name = "cmbCustomer"
        cmbCustomer.Size = New Size(200, 24)
        cmbCustomer.TabIndex = 2
        ' 
        ' lblProduct
        ' 
        lblProduct.AutoSize = True
        lblProduct.Font = New Font("Microsoft Sans Serif", 10F)
        lblProduct.Location = New Point(30, 120)
        lblProduct.Name = "lblProduct"
        lblProduct.Size = New Size(76, 17)
        lblProduct.TabIndex = 3
        lblProduct.Text = "Sản phẩm:"
        ' 
        ' cmbProduct
        ' 
        cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProduct.Font = New Font("Microsoft Sans Serif", 10F)
        cmbProduct.FormattingEnabled = True
        cmbProduct.Location = New Point(130, 117)
        cmbProduct.Name = "cmbProduct"
        cmbProduct.Size = New Size(200, 24)
        cmbProduct.TabIndex = 4
        ' 
        ' lblQuantity
        ' 
        lblQuantity.AutoSize = True
        lblQuantity.Font = New Font("Microsoft Sans Serif", 10F)
        lblQuantity.Location = New Point(30, 160)
        lblQuantity.Name = "lblQuantity"
        lblQuantity.Size = New Size(68, 17)
        lblQuantity.TabIndex = 5
        lblQuantity.Text = "Số lượng:"
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Font = New Font("Microsoft Sans Serif", 10F)
        txtQuantity.Location = New Point(130, 157)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(100, 23)
        txtQuantity.TabIndex = 6
        txtQuantity.Text = "1"
        ' 
        ' lblUnitPrice
        ' 
        lblUnitPrice.AutoSize = True
        lblUnitPrice.Font = New Font("Microsoft Sans Serif", 10F)
        lblUnitPrice.Location = New Point(30, 200)
        lblUnitPrice.Name = "lblUnitPrice"
        lblUnitPrice.Size = New Size(61, 17)
        lblUnitPrice.TabIndex = 7
        lblUnitPrice.Text = "Đơn giá:"
        ' 
        ' txtUnitPrice
        ' 
        txtUnitPrice.Font = New Font("Microsoft Sans Serif", 10F)
        txtUnitPrice.Location = New Point(130, 197)
        txtUnitPrice.Name = "txtUnitPrice"
        txtUnitPrice.ReadOnly = True
        txtUnitPrice.Size = New Size(150, 23)
        txtUnitPrice.TabIndex = 8
        ' 
        ' lblTotalPrice
        ' 
        lblTotalPrice.AutoSize = True
        lblTotalPrice.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
        lblTotalPrice.Location = New Point(30, 240)
        lblTotalPrice.Name = "lblTotalPrice"
        lblTotalPrice.Size = New Size(91, 17)
        lblTotalPrice.TabIndex = 9
        lblTotalPrice.Text = "Thành tiền:"
        ' 
        ' txtTotalPrice
        ' 
        txtTotalPrice.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
        txtTotalPrice.Location = New Point(130, 237)
        txtTotalPrice.Name = "txtTotalPrice"
        txtTotalPrice.ReadOnly = True
        txtTotalPrice.Size = New Size(150, 23)
        txtTotalPrice.TabIndex = 10
        txtTotalPrice.Text = "0"
        ' 
        ' lblStockInfo
        ' 
        lblStockInfo.AutoSize = True
        lblStockInfo.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Italic)
        lblStockInfo.ForeColor = Color.DarkGreen
        lblStockInfo.Location = New Point(240, 160)
        lblStockInfo.Name = "lblStockInfo"
        lblStockInfo.Size = New Size(64, 15)
        lblStockInfo.TabIndex = 11
        lblStockInfo.Text = "Tồn kho: 0"
        ' 
        ' btnCreateSale
        ' 
        btnCreateSale.BackColor = Color.LightGreen
        btnCreateSale.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
        btnCreateSale.Location = New Point(30, 280)
        btnCreateSale.Name = "btnCreateSale"
        btnCreateSale.Size = New Size(114, 35)
        btnCreateSale.TabIndex = 12
        btnCreateSale.Text = "Tạo hóa đơn"
        btnCreateSale.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.LightYellow
        btnClear.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
        btnClear.Location = New Point(150, 280)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 35)
        btnClear.TabIndex = 13
        btnClear.Text = "Làm mới"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' dgvSales
        ' 
        dgvSales.AllowUserToAddRows = False
        dgvSales.AllowUserToDeleteRows = False
        dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSales.Location = New Point(350, 100)
        dgvSales.MultiSelect = False
        dgvSales.Name = "dgvSales"
        dgvSales.ReadOnly = True
        dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSales.Size = New Size(650, 200)
        dgvSales.TabIndex = 14
        ' 
        ' dgvSaleDetails
        ' 
        dgvSaleDetails.AllowUserToAddRows = False
        dgvSaleDetails.AllowUserToDeleteRows = False
        dgvSaleDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSaleDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSaleDetails.Location = New Point(350, 340)
        dgvSaleDetails.Name = "dgvSaleDetails"
        dgvSaleDetails.ReadOnly = True
        dgvSaleDetails.Size = New Size(650, 150)
        dgvSaleDetails.TabIndex = 15
        ' 
        ' lblSales
        ' 
        lblSales.AutoSize = True
        lblSales.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold)
        lblSales.Location = New Point(350, 77)
        lblSales.Name = "lblSales"
        lblSales.Size = New Size(199, 20)
        lblSales.TabIndex = 16
        lblSales.Text = "DANH SÁCH HÓA ĐƠN"
        ' 
        ' lblSaleDetails
        ' 
        lblSaleDetails.AutoSize = True
        lblSaleDetails.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold)
        lblSaleDetails.Location = New Point(350, 317)
        lblSaleDetails.Name = "lblSaleDetails"
        lblSaleDetails.Size = New Size(169, 20)
        lblSaleDetails.TabIndex = 17
        lblSaleDetails.Text = "CHI TIẾT HÓA ĐƠN"
        ' 
        ' btnViewDetails
        ' 
        btnViewDetails.BackColor = Color.LightBlue
        btnViewDetails.Font = New Font("Microsoft Sans Serif", 10F, FontStyle.Bold)
        btnViewDetails.Location = New Point(870, 310)
        btnViewDetails.Name = "btnViewDetails"
        btnViewDetails.Size = New Size(130, 25)
        btnViewDetails.TabIndex = 18
        btnViewDetails.Text = "Xem chi tiết"
        btnViewDetails.UseVisualStyleBackColor = False
        ' 
        ' SalesManagementForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1020, 520)
        Controls.Add(btnViewDetails)
        Controls.Add(lblSaleDetails)
        Controls.Add(lblSales)
        Controls.Add(dgvSaleDetails)
        Controls.Add(dgvSales)
        Controls.Add(btnClear)
        Controls.Add(btnCreateSale)
        Controls.Add(lblStockInfo)
        Controls.Add(txtTotalPrice)
        Controls.Add(lblTotalPrice)
        Controls.Add(txtUnitPrice)
        Controls.Add(lblUnitPrice)
        Controls.Add(txtQuantity)
        Controls.Add(lblQuantity)
        Controls.Add(cmbProduct)
        Controls.Add(lblProduct)
        Controls.Add(cmbCustomer)
        Controls.Add(lblCustomer)
        Controls.Add(lblTitle)
        Name = "SalesManagementForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Quản lý Bán hàng"
        CType(dgvSales, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvSaleDetails, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblCustomer As Label
    Friend WithEvents cmbCustomer As ComboBox
    Friend WithEvents lblProduct As Label
    Friend WithEvents cmbProduct As ComboBox
    Friend WithEvents lblQuantity As Label
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents lblUnitPrice As Label
    Friend WithEvents txtUnitPrice As TextBox
    Friend WithEvents lblTotalPrice As Label
    Friend WithEvents txtTotalPrice As TextBox
    Friend WithEvents lblStockInfo As Label
    Friend WithEvents btnCreateSale As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvSales As DataGridView
    Friend WithEvents dgvSaleDetails As DataGridView
    Friend WithEvents lblSales As Label
    Friend WithEvents lblSaleDetails As Label
    Friend WithEvents btnViewDetails As Button
End Class
