<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoadingForm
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
        Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Guna2ProgressBar1 = New Guna.UI2.WinForms.Guna2ProgressBar()
        SuspendLayout()
        ' 
        ' Guna2ProgressBar1
        ' 
        Guna2ProgressBar1.BackColor = Color.Transparent
        Guna2ProgressBar1.CustomizableEdges = CustomizableEdges1
        Guna2ProgressBar1.Dock = DockStyle.Fill
        Guna2ProgressBar1.FillColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        Guna2ProgressBar1.Location = New Point(0, 0)
        Guna2ProgressBar1.Name = "Guna2ProgressBar1"
        Guna2ProgressBar1.ShadowDecoration.CustomizableEdges = CustomizableEdges2
        Guna2ProgressBar1.Size = New Size(437, 39)
        Guna2ProgressBar1.TabIndex = 0
        Guna2ProgressBar1.Text = "Loading"
        Guna2ProgressBar1.TextRenderingHint = Drawing.Text.TextRenderingHint.SystemDefault
        ' 
        ' LoadingForm
        ' 
        AutoScaleDimensions = New SizeF(12F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(27), CByte(31), CByte(44))
        ClientSize = New Size(437, 39)
        Controls.Add(Guna2ProgressBar1)
        Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 3, 4, 3)
        Name = "LoadingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LoadingForm"
        ResumeLayout(False)
    End Sub

    Friend WithEvents Guna2ProgressBar1 As Guna.UI2.WinForms.Guna2ProgressBar
End Class
