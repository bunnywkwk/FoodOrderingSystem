<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class itemHolder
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
        Dim CustomizableEdges3 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges4 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(itemHolder))
        Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        imgImage = New Guna.UI2.WinForms.Guna2Button()
        lblPrice = New Label()
        lblItem = New Label()
        Guna2GradientPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Guna2GradientPanel1
        ' 
        Guna2GradientPanel1.BorderRadius = 10
        Guna2GradientPanel1.Controls.Add(imgImage)
        Guna2GradientPanel1.Controls.Add(lblPrice)
        Guna2GradientPanel1.Controls.Add(lblItem)
        Guna2GradientPanel1.CustomizableEdges = CustomizableEdges3
        Guna2GradientPanel1.Dock = DockStyle.Fill
        Guna2GradientPanel1.FillColor = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        Guna2GradientPanel1.FillColor2 = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        Guna2GradientPanel1.Location = New Point(4, 4)
        Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Guna2GradientPanel1.ShadowDecoration.CustomizableEdges = CustomizableEdges4
        Guna2GradientPanel1.Size = New Size(185, 142)
        Guna2GradientPanel1.TabIndex = 0
        ' 
        ' imgImage
        ' 
        imgImage.BackColor = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        imgImage.BorderColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        imgImage.BorderRadius = 20
        imgImage.CustomizableEdges = CustomizableEdges1
        imgImage.DisabledState.BorderColor = Color.DarkGray
        imgImage.DisabledState.CustomBorderColor = Color.DarkGray
        imgImage.DisabledState.FillColor = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        imgImage.DisabledState.ForeColor = Color.FromArgb(CByte(141), CByte(141), CByte(141))
        imgImage.FillColor = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        imgImage.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        imgImage.ForeColor = Color.White
        imgImage.Image = CType(resources.GetObject("imgImage.Image"), Image)
        imgImage.ImageSize = New Size(125, 86)
        imgImage.Location = New Point(0, 31)
        imgImage.Name = "imgImage"
        imgImage.PressedColor = SystemColors.GradientActiveCaption
        imgImage.ShadowDecoration.CustomizableEdges = CustomizableEdges2
        imgImage.Size = New Size(185, 80)
        imgImage.TabIndex = 5
        ' 
        ' lblPrice
        ' 
        lblPrice.BackColor = Color.Transparent
        lblPrice.Dock = DockStyle.Bottom
        lblPrice.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point)
        lblPrice.Location = New Point(0, 114)
        lblPrice.Name = "lblPrice"
        lblPrice.Padding = New Padding(0, 0, 5, 3)
        lblPrice.Size = New Size(185, 28)
        lblPrice.TabIndex = 3
        lblPrice.Text = "Price"
        lblPrice.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblItem
        ' 
        lblItem.BackColor = Color.Transparent
        lblItem.Dock = DockStyle.Top
        lblItem.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point)
        lblItem.Location = New Point(0, 0)
        lblItem.Name = "lblItem"
        lblItem.Size = New Size(185, 28)
        lblItem.TabIndex = 2
        lblItem.Text = "Category"
        lblItem.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' itemHolder
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        Controls.Add(Guna2GradientPanel1)
        Cursor = Cursors.Hand
        Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.White
        Name = "itemHolder"
        Padding = New Padding(4)
        Size = New Size(193, 150)
        Guna2GradientPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Public WithEvents lblPrice As Label
    Public WithEvents lblItem As Label
    Friend WithEvents imgImage As Guna.UI2.WinForms.Guna2Button
End Class
