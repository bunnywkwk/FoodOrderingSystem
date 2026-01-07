Public Class aboutUs
    Private Sub btnAboutUs_Click(sender As Object, e As EventArgs) Handles btnAboutUs.Click
        ' Open the Home form
        Dim homeForm As New Home()
        homeForm.Show()

        ' Optionally, hide the AboutUs form
        Me.Hide()
    End Sub
End Class