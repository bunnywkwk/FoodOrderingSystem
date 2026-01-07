
Imports System.Runtime.CompilerServices

Public Enum Categories
    Food
    Alcohol
    ColdDrinks
    Dessert
End Enum
Partial Public Class itemHolder
    Inherits UserControl

    Private _belongs As Categories
    Public Event OnSelect As EventHandler


    Private Sub imgImage_Click_1(sender As Object, e As EventArgs) Handles imgImage.Click, lblPrice.Click, lblItem.Click
        RaiseEvent OnSelect(Me, e)
    End Sub

    Public Property Category As Categories
        Get
            Return _belongs
        End Get
        Set(value As Categories)
            _belongs = value
        End Set
    End Property

    Public Property Item As String
        Get
            Return lblItem.Text
        End Get
        Set(value As String)
            lblItem.Text = value
        End Set
    End Property

    Public Property Price As Double
        Get
            Return lblPrice.Text
        End Get
        Set(value As Double)
            lblPrice.Text = value
        End Set
    End Property

    Public Property Icon As Image
        Get
            Return imgImage.Image
        End Get
        Set(value As Image)
            imgImage.Image = value
        End Set
    End Property


End Class
