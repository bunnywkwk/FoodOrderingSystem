<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class loginFrm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(loginFrm))
        Dim CustomizableEdges9 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges10 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges3 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges4 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges5 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges6 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges7 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges8 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        pnl = New Guna.UI2.WinForms.Guna2GradientPanel()
        PictureBox3 = New PictureBox()
        cbShow = New Guna.UI2.WinForms.Guna2CheckBox()
        btnExit = New Guna.UI2.WinForms.Guna2Button()
        btnLgn = New Guna.UI2.WinForms.Guna2Button()
        txtPW = New Guna.UI2.WinForms.Guna2TextBox()
        txtUser = New Guna.UI2.WinForms.Guna2TextBox()
        Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(components)
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pnl.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(38, 292)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(56, 52)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 11
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(38, 390)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(56, 52)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' pnl
        ' 
        pnl.BackColor = Color.Transparent
        pnl.BorderRadius = 30
        pnl.Controls.Add(PictureBox3)
        pnl.Controls.Add(cbShow)
        pnl.Controls.Add(btnExit)
        pnl.Controls.Add(btnLgn)
        pnl.Controls.Add(txtPW)
        pnl.Controls.Add(txtUser)
        pnl.Controls.Add(PictureBox1)
        pnl.Controls.Add(PictureBox2)
        pnl.CustomizableEdges = CustomizableEdges9
        pnl.Dock = DockStyle.Fill
        pnl.FillColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        pnl.FillColor2 = Color.FromArgb(CByte(37), CByte(42), CByte(60))
        pnl.Location = New Point(8, 8)
        pnl.Name = "pnl"
        pnl.ShadowDecoration.CustomizableEdges = CustomizableEdges10
        pnl.Size = New Size(605, 633)
        pnl.TabIndex = 12
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(38, 59)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(567, 227)
        PictureBox3.TabIndex = 14
        PictureBox3.TabStop = False
        ' 
        ' cbShow
        ' 
        cbShow.AutoSize = True
        cbShow.CheckedState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        cbShow.CheckedState.BorderRadius = 0
        cbShow.CheckedState.BorderThickness = 0
        cbShow.CheckedState.FillColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        cbShow.ForeColor = Color.White
        cbShow.Location = New Point(385, 447)
        cbShow.Name = "cbShow"
        cbShow.Size = New Size(158, 23)
        cbShow.TabIndex = 13
        cbShow.Text = "Show Password"
        cbShow.UncheckedState.BorderColor = Color.FromArgb(CByte(125), CByte(137), CByte(149))
        cbShow.UncheckedState.BorderRadius = 0
        cbShow.UncheckedState.BorderThickness = 0
        cbShow.UncheckedState.FillColor = Color.FromArgb(CByte(125), CByte(137), CByte(149))
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Transparent
        btnExit.BackgroundImageLayout = ImageLayout.Center
        btnExit.BorderRadius = 12
        btnExit.CustomizableEdges = CustomizableEdges1
        btnExit.DisabledState.BorderColor = Color.DarkGray
        btnExit.DisabledState.CustomBorderColor = Color.DarkGray
        btnExit.DisabledState.FillColor = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        btnExit.DisabledState.ForeColor = Color.FromArgb(CByte(141), CByte(141), CByte(141))
        btnExit.FillColor = Color.Transparent
        btnExit.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        btnExit.ForeColor = Color.White
        btnExit.HoverState.FillColor = Color.Red
        btnExit.Image = CType(resources.GetObject("btnExit.Image"), Image)
        btnExit.ImageSize = New Size(50, 50)
        btnExit.Location = New Point(552, 3)
        btnExit.Name = "btnExit"
        btnExit.PressedColor = Color.Red
        btnExit.ShadowDecoration.CustomizableEdges = CustomizableEdges2
        btnExit.Size = New Size(50, 50)
        btnExit.TabIndex = 4
        ' 
        ' btnLgn
        ' 
        btnLgn.BorderRadius = 18
        btnLgn.CheckedState.FillColor = Color.FromArgb(CByte(235), CByte(87), CByte(87))
        btnLgn.CustomBorderThickness = New Padding(0, 2, 0, 0)
        btnLgn.CustomizableEdges = CustomizableEdges3
        btnLgn.DisabledState.BorderColor = Color.DarkGray
        btnLgn.DisabledState.CustomBorderColor = Color.DarkGray
        btnLgn.DisabledState.FillColor = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        btnLgn.DisabledState.ForeColor = Color.FromArgb(CByte(141), CByte(141), CByte(141))
        btnLgn.FillColor = Color.FromArgb(CByte(235), CByte(87), CByte(87))
        btnLgn.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point)
        btnLgn.ForeColor = Color.White
        btnLgn.Location = New Point(50, 483)
        btnLgn.Name = "btnLgn"
        btnLgn.PressedColor = SystemColors.ActiveBorder
        btnLgn.ShadowDecoration.CustomizableEdges = CustomizableEdges4
        btnLgn.Size = New Size(505, 54)
        btnLgn.TabIndex = 12
        btnLgn.Text = "Login"
        ' 
        ' txtPW
        ' 
        txtPW.BorderColor = Color.White
        txtPW.BorderRadius = 20
        txtPW.CustomizableEdges = CustomizableEdges5
        txtPW.DefaultText = ""
        txtPW.DisabledState.BorderColor = Color.FromArgb(CByte(208), CByte(208), CByte(208))
        txtPW.DisabledState.FillColor = Color.FromArgb(CByte(226), CByte(226), CByte(226))
        txtPW.DisabledState.ForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        txtPW.DisabledState.PlaceholderForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        txtPW.FillColor = Color.FromArgb(CByte(47), CByte(54), CByte(76))
        txtPW.FocusedState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        txtPW.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point)
        txtPW.ForeColor = Color.White
        txtPW.HoverState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        txtPW.Location = New Point(101, 390)
        txtPW.Margin = New Padding(4, 5, 4, 5)
        txtPW.Name = "txtPW"
        txtPW.PasswordChar = "•"c
        txtPW.PlaceholderForeColor = Color.Silver
        txtPW.PlaceholderText = "password"
        txtPW.SelectedText = ""
        txtPW.ShadowDecoration.CustomizableEdges = CustomizableEdges6
        txtPW.Size = New Size(442, 52)
        txtPW.TabIndex = 2
        ' 
        ' txtUser
        ' 
        txtUser.BorderColor = Color.White
        txtUser.BorderRadius = 20
        txtUser.CustomizableEdges = CustomizableEdges7
        txtUser.DefaultText = ""
        txtUser.DisabledState.BorderColor = Color.FromArgb(CByte(208), CByte(208), CByte(208))
        txtUser.DisabledState.FillColor = Color.FromArgb(CByte(226), CByte(226), CByte(226))
        txtUser.DisabledState.ForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        txtUser.DisabledState.PlaceholderForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        txtUser.FillColor = Color.FromArgb(CByte(47), CByte(54), CByte(76))
        txtUser.FocusedState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        txtUser.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point)
        txtUser.ForeColor = Color.White
        txtUser.HoverState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        txtUser.Location = New Point(101, 292)
        txtUser.Margin = New Padding(4, 5, 4, 5)
        txtUser.Name = "txtUser"
        txtUser.PasswordChar = ChrW(0)
        txtUser.PlaceholderForeColor = Color.Silver
        txtUser.PlaceholderText = "username"
        txtUser.SelectedText = ""
        txtUser.ShadowDecoration.CustomizableEdges = CustomizableEdges8
        txtUser.Size = New Size(442, 52)
        txtUser.TabIndex = 1
        ' 
        ' Guna2DragControl1
        ' 
        Guna2DragControl1.DockIndicatorTransparencyValue = 0.6R
        Guna2DragControl1.TargetControl = pnl
        Guna2DragControl1.UseTransparentDrag = True
        ' 
        ' loginFrm
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(57), CByte(63), CByte(87))
        ClientSize = New Size(621, 649)
        Controls.Add(pnl)
        Font = New Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        Name = "loginFrm"
        Padding = New Padding(8)
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pnl.ResumeLayout(False)
        pnl.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents pnl As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents txtUser As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPW As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnLgn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cbShow As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
End Class
