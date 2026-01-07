Public Class loginFrm
    Private Structure UserInfo
        Public Username As String
        Public Password As String
        Public Balance As Double
    End Structure

    Private validCredentials As New List(Of UserInfo) From
    {
        New UserInfo With {.Username = "aeronPogi", .Password = "password1", .Balance = 5000.0},
        New UserInfo With {.Username = "eyNathaniel", .Password = "password2", .Balance = 4000.0},
        New UserInfo With {.Username = "crisBading", .Password = "password3", .Balance = 100.0},
        New UserInfo With {.Username = "FranzelGwapo", .Password = "pogiako", .Balance = 10000.0}
    }


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Async Sub btnLgn_Click_1(sender As Object, e As EventArgs) Handles btnLgn.Click
        Dim result As UserInfo = Nothing

        Try
            ' Hide the login form
            Me.Hide()

            ' Show the loading screen
            Dim loadingForm As LoadingForm = LoadingForm.GetInstance()
            loadingForm.Show()

            ' Start a background task for the login process
            result = Await Task.Run(Function()
                                        ' Simulate a time-consuming login process
                                        For i As Integer = 1 To 100
                                            ' Update the loading screen progress
                                            Me.Invoke(Sub() loadingForm.SetProgress(i))
                                            Threading.Thread.Sleep(50) ' Simulate work
                                        Next

                                        ' Check if the credentials match a valid account
                                        Dim enteredUsername As String = txtUser.Text.Trim()
                                        Dim enteredPassword As String = txtPW.Text.Trim()

                                        ' Check if the entered credentials match any valid account
                                        Return validCredentials.FirstOrDefault(
                                        Function(cred) cred.Username = enteredUsername AndAlso cred.Password = enteredPassword
                                    )
                                    End Function)

            If Not result.Equals(New UserInfo()) Then
                ' If credentials match, create an instance of the Home form
                Dim homeForm As New Home()

                ' Set the account information in the Home form
                homeForm.SetAccountInfo(result.Username, result.Balance)

                ' Show the Home form
                homeForm.Show()

                ' Optionally, hide the login form
                Me.Hide()
            Else
                ' Display an error message if credentials don't match any account
                MessageBox.Show("Invalid credentials. Please check your username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            ' Close the loading screen in the finally block to ensure it's closed even if an exception occurs
            LoadingForm.Close()

            ' Show the login form if the credentials were not matched
            If result.Equals(New UserInfo()) Then
                Me.Show()
            End If
        End Try
    End Sub

    Private Sub cbShow_CheckedChanged(sender As Object, e As EventArgs) Handles cbShow.CheckedChanged
        ' Toggle the PasswordChar property based on checkbox state
        If cbShow.Checked Then
            txtPW.PasswordChar = New Char()
        Else
            txtPW.PasswordChar = "•"c
        End If
    End Sub
End Class
