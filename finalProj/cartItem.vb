Public Class cartItem

    Public Property ItemName As String
        Get
            Return lblItem.Text
        End Get
        Set(value As String)
            lblItem.Text = value
        End Set
    End Property

    Public Property PerItemPrice As Double
        Get
            Return lblItemPrice.Text
        End Get
        Set(value As Double)
            lblItemPrice.Text = value
        End Set
    End Property

    Public Property Quantity As String
        Get
            Return btnQuantity.Text
        End Get
        Set(value As String)
            btnQuantity.Text = value
        End Set
    End Property

End Class
