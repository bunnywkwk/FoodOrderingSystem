Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class LoadingForm
    ' Create an instance variable to hold the instance of the form
    Private Shared _instance As LoadingForm

    ' Create a shared (static) method to get or create the instance of the form
    Public Shared Function GetInstance() As LoadingForm
        If _instance Is Nothing OrElse _instance.IsDisposed Then
            _instance = New LoadingForm()
        End If
        Return _instance
    End Function

    ' Instance method to set the progress
    Public Sub SetProgress(percentage As Integer)
        If Guna2ProgressBar1.InvokeRequired Then
            Guna2ProgressBar1.Invoke(Sub() Guna2ProgressBar1.Value = percentage)
        Else
            Guna2ProgressBar1.Value = percentage
        End If
    End Sub
End Class
