<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aboutUs
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(aboutUs))
        Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        btnAboutUs = New Guna.UI2.WinForms.Guna2Button()
        pbAboutUs = New PictureBox()
        Guna2GradientPanel1.SuspendLayout()
        CType(pbAboutUs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Guna2GradientPanel1
        ' 
        Guna2GradientPanel1.BackColor = Color.Transparent
        Guna2GradientPanel1.BackgroundImageLayout = ImageLayout.None
        Guna2GradientPanel1.BorderRadius = 20
        Guna2GradientPanel1.Controls.Add(btnAboutUs)
        Guna2GradientPanel1.Controls.Add(pbAboutUs)
        Guna2GradientPanel1.CustomizableEdges = CustomizableEdges3
        Guna2GradientPanel1.Dock = DockStyle.Fill
        Guna2GradientPanel1.FillColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        Guna2GradientPanel1.FillColor2 = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        Guna2GradientPanel1.Location = New Point(10, 10)
        Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Guna2GradientPanel1.ShadowDecoration.CustomizableEdges = CustomizableEdges4
        Guna2GradientPanel1.Size = New Size(753, 526)
        Guna2GradientPanel1.TabIndex = 0
        ' 
        ' btnAboutUs
        ' 
        btnAboutUs.BackColor = Color.Transparent
        btnAboutUs.BackgroundImageLayout = ImageLayout.Center
        btnAboutUs.BorderRadius = 12
        btnAboutUs.CustomizableEdges = CustomizableEdges1
        btnAboutUs.DisabledState.BorderColor = Color.DarkGray
        btnAboutUs.DisabledState.CustomBorderColor = Color.DarkGray
        btnAboutUs.DisabledState.FillColor = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        btnAboutUs.DisabledState.ForeColor = Color.FromArgb(CByte(141), CByte(141), CByte(141))
        btnAboutUs.FillColor = Color.Transparent
        btnAboutUs.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        btnAboutUs.ForeColor = Color.White
        btnAboutUs.HoverState.FillColor = Color.Red
        btnAboutUs.Image = CType(resources.GetObject("btnAboutUs.Image"), Image)
        btnAboutUs.ImageSize = New Size(30, 30)
        btnAboutUs.Location = New Point(716, 0)
        btnAboutUs.Name = "btnAboutUs"
        btnAboutUs.PressedColor = Color.Red
        btnAboutUs.ShadowDecoration.CustomizableEdges = CustomizableEdges2
        btnAboutUs.Size = New Size(37, 33)
        btnAboutUs.TabIndex = 5
        ' 
        ' pbAboutUs
        ' 
        pbAboutUs.Dock = DockStyle.Bottom
        pbAboutUs.Image = CType(resources.GetObject("pbAboutUs.Image"), Image)
        pbAboutUs.Location = New Point(0, 32)
        pbAboutUs.Name = "pbAboutUs"
        pbAboutUs.Size = New Size(753, 494)
        pbAboutUs.SizeMode = PictureBoxSizeMode.StretchImage
        pbAboutUs.TabIndex = 0
        pbAboutUs.TabStop = False
        ' 
        ' aboutUs
        ' 
        AutoScaleDimensions = New SizeF(11F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(57), CByte(63), CByte(87))
        ClientSize = New Size(773, 546)
        Controls.Add(Guna2GradientPanel1)
        Font = New Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point)
        ForeColor = Color.Transparent
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 3, 4, 3)
        Name = "aboutUs"
        Padding = New Padding(10)
        StartPosition = FormStartPosition.CenterScreen
        Text = "aboutUs"
        Guna2GradientPanel1.ResumeLayout(False)
        CType(pbAboutUs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents pbAboutUs As PictureBox
    Friend WithEvents btnAboutUs As Guna.UI2.WinForms.Guna2Button
End Class
