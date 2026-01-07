Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Class RoundedPanel
    Inherits Panel

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim path As New GraphicsPath()
        Dim rect As New Rectangle(0, 0, Width, Height)
        Dim radius As Integer = 10 ' Adjust the radius to control roundness

        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()

        Me.Region = New Region(path)

        MyBase.OnPaint(e)
    End Sub
End Class
