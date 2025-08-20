<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.btnProductManagement = New System.Windows.Forms.Button()
        Me.btnCustomerManagement = New System.Windows.Forms.Button()
        Me.btnSalesManagement = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnProductManagement
        '
        Me.btnProductManagement.BackColor = System.Drawing.Color.LightBlue
        Me.btnProductManagement.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnProductManagement.Location = New System.Drawing.Point(100, 120)
        Me.btnProductManagement.Name = "btnProductManagement"
        Me.btnProductManagement.Size = New System.Drawing.Size(200, 60)
        Me.btnProductManagement.TabIndex = 0
        Me.btnProductManagement.Text = "Quản lý Sản phẩm"
        Me.btnProductManagement.UseVisualStyleBackColor = False
        '
        'btnCustomerManagement
        '
        Me.btnCustomerManagement.BackColor = System.Drawing.Color.LightGreen
        Me.btnCustomerManagement.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnCustomerManagement.Location = New System.Drawing.Point(400, 120)
        Me.btnCustomerManagement.Name = "btnCustomerManagement"
        Me.btnCustomerManagement.Size = New System.Drawing.Size(200, 60)
        Me.btnCustomerManagement.TabIndex = 1
        Me.btnCustomerManagement.Text = "Quản lý Khách hàng"
        Me.btnCustomerManagement.UseVisualStyleBackColor = False
        '
        'btnSalesManagement
        '
        Me.btnSalesManagement.BackColor = System.Drawing.Color.LightCoral
        Me.btnSalesManagement.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnSalesManagement.Location = New System.Drawing.Point(100, 220)
        Me.btnSalesManagement.Name = "btnSalesManagement"
        Me.btnSalesManagement.Size = New System.Drawing.Size(200, 60)
        Me.btnSalesManagement.TabIndex = 2
        Me.btnSalesManagement.Text = "Quản lý Bán hàng"
        Me.btnSalesManagement.UseVisualStyleBackColor = False
        '
        'btnReports
        '
        Me.btnReports.BackColor = System.Drawing.Color.LightYellow
        Me.btnReports.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnReports.Location = New System.Drawing.Point(400, 220)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Size = New System.Drawing.Size(200, 60)
        Me.btnReports.TabIndex = 3
        Me.btnReports.Text = "Báo cáo"
        Me.btnReports.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblTitle.Location = New System.Drawing.Point(250, 50)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(300, 29)
        Me.lblTitle.TabIndex = 4
        Me.lblTitle.Text = "HỆ THỐNG QUẢN LÝ BÁN HÀNG"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.btnReports)
        Me.Controls.Add(Me.btnSalesManagement)
        Me.Controls.Add(Me.btnCustomerManagement)
        Me.Controls.Add(Me.btnProductManagement)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Quản lý Bán hàng - Menu Chính"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnProductManagement As Button
    Friend WithEvents btnCustomerManagement As Button
    Friend WithEvents btnSalesManagement As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents lblTitle As Label

End Class
