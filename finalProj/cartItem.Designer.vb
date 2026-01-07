<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class cartItem
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Panel1 = New Panel()
        lblItemPrice = New Label()
        lblItem = New Label()
        btnQuantity = New Guna.UI2.WinForms.Guna2CircleButton()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        Panel1.Controls.Add(lblItemPrice)
        Panel1.Controls.Add(lblItem)
        Panel1.Controls.Add(btnQuantity)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(395, 64)
        Panel1.TabIndex = 1
        ' 
        ' lblItemPrice
        ' 
        lblItemPrice.AutoSize = True
        lblItemPrice.Font = New Font("Century Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point)
        lblItemPrice.Location = New Point(320, 19)
        lblItemPrice.Name = "lblItemPrice"
        lblItemPrice.Size = New Size(59, 23)
        lblItemPrice.TabIndex = 3
        lblItemPrice.Text = "20.80"
        ' 
        ' lblItem
        ' 
        lblItem.AutoSize = True
        lblItem.Font = New Font("Century Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point)
        lblItem.Location = New Point(92, 19)
        lblItem.Name = "lblItem"
        lblItem.Size = New Size(113, 23)
        lblItem.TabIndex = 3
        lblItem.Text = "Item Name"
        ' 
        ' btnQuantity
        ' 
        btnQuantity.DisabledState.BorderColor = Color.DarkGray
        btnQuantity.DisabledState.CustomBorderColor = Color.DarkGray
        btnQuantity.DisabledState.FillColor = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        btnQuantity.DisabledState.ForeColor = Color.FromArgb(CByte(141), CByte(141), CByte(141))
        btnQuantity.FillColor = Color.FromArgb(CByte(47), CByte(54), CByte(76))
        btnQuantity.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point)
        btnQuantity.ForeColor = Color.White
        btnQuantity.Location = New Point(23, 6)
        btnQuantity.Name = "btnQuantity"
        btnQuantity.ShadowDecoration.CustomizableEdges = CustomizableEdges1
        btnQuantity.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        btnQuantity.Size = New Size(53, 51)
        btnQuantity.TabIndex = 0
        btnQuantity.Text = "1"
        ' 
        ' cartItem
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.Transparent
        Controls.Add(Panel1)
        Font = New Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.White
        Name = "cartItem"
        Padding = New Padding(0, 0, 0, 3)
        Size = New Size(395, 67)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Public WithEvents Panel1 As Panel
    Public WithEvents btnQuantity As Guna.UI2.WinForms.Guna2CircleButton
    Public WithEvents lblItem As Label
    Public WithEvents lblItemPrice As Label
End Class
