Imports System.Text
Imports System.IO
Imports System.Drawing.Printing


Public Class Home
    Private Structure ItemInfo
        Public Name As String
        Public Price As Double
    End Structure

    Private undoStack As New Stack(Of ItemInfo)()

    Public Sub SetAccountInfo(accountName As String, balance As Double)
        lblAccount.Text = "Account: " & accountName
        lblBalance.Text = "Balance: " & balance.ToString("C2")
    End Sub

    Private Sub UpdateDateTime()
        ' Set the text of lblDate to the current date and time
        lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub


    Private Sub Home_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

    Public Sub AddItem(name As String, cost As Double, category As Categories, icon As String)
        Dim w As New itemHolder()

        With w
            .Item = name
            .Price = cost
            .Icon = System.Drawing.Image.FromFile(Path.Combine("icons", icon))
            .Category = category
            .Tag = category.ToString()
        End With

        pnl.Controls.Add(w)
        AddHandler w.OnSelect, Sub(ss, ee)
                                   Dim wdg As itemHolder = DirectCast(ss, itemHolder)

                                   Dim itemName As String = wdg.lblItem.Text
                                   Dim itemPrice As Double

                                   ' Try to parse the price
                                   If Not Double.TryParse(wdg.lblPrice.Text.Replace("Php", "").Trim(), itemPrice) Then
                                       ' Handle the case where the price cannot be parsed
                                       MessageBox.Show("Invalid price format for item: " & itemName, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                       Return
                                   End If

                                   ' Check if the item is already in the DataGridView
                                   For Each item As DataGridViewRow In grid.Rows
                                       If item.Cells(0).Value.ToString() = itemName Then
                                           ' Increment quantity
                                           item.Cells(1).Value = Convert.ToInt32(item.Cells(1).Value) + 1

                                           ' Update total price
                                           item.Cells(2).Value = (Convert.ToInt32(item.Cells(1).Value) * itemPrice).ToString("C2")

                                           ' Push the item info to the undo stack
                                           undoStack.Push(New ItemInfo With {.Name = itemName, .Price = itemPrice})

                                           ' Update the overall total
                                           CalculateTotal()



                                           Return
                                       End If
                                   Next

                                   ' If the item is not found, add a new row
                                   grid.Rows.Add(New Object() {itemName, 1, itemPrice.ToString("C2")})

                                   ' Push the item info to the undo stack
                                   undoStack.Push(New ItemInfo With {.Name = itemName, .Price = itemPrice})

                                   CalculateTotal()
                               End Sub
    End Sub

    Function CalculateTotal() As Double
        Dim tot As Double = 0

        For Each item As DataGridViewRow In grid.Rows
            Dim cellValue As String = item.Cells(2).Value.ToString().Replace("Php", "").Trim()

            ' Remove non-numeric characters (except for decimal point)
            cellValue = New String(cellValue.Where(Function(c) Char.IsDigit(c) OrElse c = "."c).ToArray())

            ' Parse the numeric value
            Dim numericValue As Double
            If Double.TryParse(cellValue, numericValue) Then
                tot += numericValue
            End If
        Next

        lblTot.Text = tot.ToString("C2")

        ' Return the total value
        Return tot
    End Function



    Private Sub Home_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'food
        AddItem("Burger", 25.5, Categories.Food, "burger.png")
        AddItem("Fried Chicken", 85, Categories.Food, "Fried Chicken.png")
        AddItem("Pizza", 30, Categories.Food, "Pizza.png")
        AddItem("Chicken Wings", 105, Categories.Food, "Chciken Wings.png")
        AddItem("Fries", 75, Categories.Food, "Fries.png")


        'alcohol
        AddItem("Captain Morgan", 350, Categories.Alcohol, "captainmorgan.png")
        AddItem("Hennesy", 450, Categories.Alcohol, "hennesy.png")
        AddItem("Jack Daniel", 300, Categories.Alcohol, "jackdaniel.png")
        AddItem("Merlet", 400, Categories.Alcohol, "merlet.png")
        AddItem("Vermouth", 500.5, Categories.Alcohol, "vermouth.png")
        AddItem("Yellow Rose", 900, Categories.Alcohol, "yellowrose.png")
        AddItem("Smirnoff", 1000, Categories.Alcohol, "smifnoff.png")

        'cold drinks
        AddItem("Coca Cola", 20, Categories.ColdDrinks, "regularcoke.png")
        AddItem("Pepsi", 22.2, Categories.ColdDrinks, "pepsi.png")
        AddItem("Mountain Dew", 21, Categories.ColdDrinks, "mountaindew.png")
        AddItem("Royal", 25, Categories.ColdDrinks, "royal.png")
        AddItem("Sprite", 24.7, Categories.ColdDrinks, "sprite.png")
        AddItem("Coke Zero", 45.8, Categories.ColdDrinks, "cokezero.png")
        AddItem("Orange Juice", 15, Categories.ColdDrinks, "orangejuice.png")
        AddItem("Water", 18, Categories.ColdDrinks, "water.png")
        AddItem("Buko Juice", 30, Categories.ColdDrinks, "bukojuice.png")

        'dessert
        AddItem("Halo Halo", 110, Categories.Dessert, "halohalo.png")
        AddItem("Letche Flan", 170, Categories.Dessert, "letcheflan.png")
        AddItem("Sapin Sapin", 55, Categories.Dessert, "sapinsapin.png")
        AddItem("Mais Con Yelo", 85, Categories.Dessert, "maisconyelo.png")
        AddItem("Turon", 20, Categories.Dessert, "turon.png")
        AddItem("Maja Blanca", 45, Categories.Dessert, "majablanca.png")
        AddItem("Bilo Bilo", 50, Categories.Dessert, "bilobilo.png")
        AddItem("Buko Pie", 89, Categories.Dessert, "bukopie.png")
        AddItem("Buko Pandan", 75, Categories.Dessert, "bukopandan.png")


    End Sub


    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)
                wdg.Visible = wdg.lblItem.Text.ToLower().Contains(txtSearch.Text.Trim().ToLower())
            End If
        Next
    End Sub

    Private Sub btnFood_Click(sender As Object, e As EventArgs) Handles btnFood.Click
        lblIndicator.Text = "Food"

        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)
                Dim category As String = wdg.Tag.ToString().Replace(" ", "")


                wdg.Visible = category = "Food"
            End If
        Next
    End Sub

    Private Sub btnAlcohol_Click(sender As Object, e As EventArgs) Handles btnAlcohol.Click
        lblIndicator.Text = "Alcohol"

        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)
                Dim category As String = wdg.Tag.ToString().Replace(" ", "")


                wdg.Visible = category = "Alcohol"
            End If
        Next
    End Sub

    Private Sub btnColdDrinks_Click(sender As Object, e As EventArgs) Handles btnColdDrinks.Click
        lblIndicator.Text = "Cold Drinks"
        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)
                Dim category As String = wdg.Tag.ToString().Replace(" ", "")


                wdg.Visible = category = "ColdDrinks"
            End If
        Next
    End Sub

    Private Sub btnDessert_Click(sender As Object, e As EventArgs) Handles btnDessert.Click
        lblIndicator.Text = "Dessert"
        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)
                Dim category As String = wdg.Tag.ToString().Replace(" ", "")


                wdg.Visible = category = "Dessert"
            End If
        Next
    End Sub

    Private Sub btnAllItem_Click(sender As Object, e As EventArgs) Handles btnAllItem.Click
        lblIndicator.Text = "All Categories"
        For Each item As Control In pnl.Controls
            If TypeOf item Is itemHolder Then
                Dim wdg As itemHolder = DirectCast(item, itemHolder)


                wdg.Visible = True
            End If
        Next
    End Sub



    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        grid.Rows.Clear()
        CalculateTotal()
    End Sub

    Private Sub btnUndo_Click(sender As Object, e As EventArgs) Handles btnUndo.Click
        ' Check if there are any items to undo
        If undoStack.Count > 0 Then
            ' Pop the last item info from the undo stack
            Dim itemInfo As ItemInfo = undoStack.Pop()

            ' Check if the item is in the DataGridView
            For Each item As DataGridViewRow In grid.Rows
                If item.Cells(0).Value.ToString() = itemInfo.Name Then
                    ' Decrement quantity
                    Dim itemQuantity As Integer = Convert.ToInt32(item.Cells(1).Value)
                    If itemQuantity > 1 Then
                        item.Cells(1).Value = itemQuantity - 1
                        ' Update total price
                        item.Cells(2).Value = (itemQuantity - 1) * itemInfo.Price.ToString("C2")
                    Else
                        ' Remove the row if the item was added only once
                        grid.Rows.Remove(item)
                    End If

                    ' Update the overall total
                    CalculateTotal()

                    Return
                End If
            Next
        Else
            ' Display a message if there are no items to undo
            MessageBox.Show("No items to undo.", "Undo Failed", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        ' Calculate the total amount to pay
        Dim totalToPay As Double = CalculateTotal()

        ' Extract the numeric part of the balance string
        Dim balanceText As String = lblBalance.Text
        Dim numericBalanceText As String = New String(balanceText.Where(Function(c) Char.IsDigit(c) OrElse c = "."c).ToArray())

        ' Parse the numeric value of the balance
        Dim currentBalance As Double
        If Double.TryParse(numericBalanceText, currentBalance) Then
            ' Check if the user has enough balance
            If totalToPay > currentBalance Then
                MessageBox.Show("Insufficient balance. Please add funds.", "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Display a message box with the items and total amount
            Dim items As New StringBuilder("Items to pay:" & Environment.NewLine)

            For Each item As DataGridViewRow In grid.Rows
                Dim itemName As String = item.Cells(0).Value.ToString()
                Dim quantity As Integer = Convert.ToInt32(item.Cells(1).Value)

                ' Extract the numeric part of the item's total amount
                Dim itemTotalText As String = item.Cells(2).Value.ToString().Replace("Php", "").Trim()
                Dim numericItemTotalText As String = New String(itemTotalText.Where(Function(c) Char.IsDigit(c) OrElse c = "."c).ToArray())

                ' Parse the numeric value of the item's total amount
                Dim itemTotal As Double
                If Double.TryParse(numericItemTotalText, itemTotal) Then
                    items.AppendLine($"{quantity} {itemName} - {itemTotal.ToString("C2")}")
                Else
                    ' Handle the case where parsing the item's total amount fails
                    MessageBox.Show($"Invalid total amount format for item: {itemName} - {itemTotalText}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
            Next

            items.AppendLine($"Total to pay: {totalToPay.ToString("C2")}")

            Dim confirmationMessage As String = items.ToString()

            ' Confirm payment with the user
            Dim confirmResult As DialogResult = MessageBox.Show(confirmationMessage, "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            ' If the user confirms, deduct the total amount from the balance
            If confirmResult = DialogResult.Yes Then
                ' Deduct the total amount from the user's balance
                lblBalance.Text = (currentBalance - totalToPay).ToString("C2")

                ' Display a message indicating the successful payment
                MessageBox.Show($"Payment successful! Remaining balance: {lblBalance.Text}", "Payment Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Clear the grid and undo stack
                grid.Rows.Clear()
                undoStack.Clear()

                ' Recalculate and display the total
                CalculateTotal()
            End If
        Else
            ' Handle the case where parsing the balance fails
            MessageBox.Show("Invalid balance format: " & balanceText, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateDateTime()

        ' If you want to update the label every second, you can use a Timer
        Dim timer As New Timer()
        timer.Interval = 1000 ' 1000 milliseconds = 1 second
        AddHandler timer.Tick, AddressOf Timer_Tick
        timer.Start()
    End Sub
    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        UpdateDateTime()

        AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage

    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        ' Implement the logic to draw the content on the printed page.
        ' This is where you'll draw the items from your DataGridView and the total.

        ' Example: Draw the item names and prices from DataGridView
        Dim yPos As Single = 100 ' Set the starting y-position
        For Each item As DataGridViewRow In grid.Rows
            Dim itemName As String = item.Cells(0).Value.ToString()
            Dim quantity As Integer = Convert.ToInt32(item.Cells(1).Value)
            Dim itemTotal As Double

            ' Try to parse the currency-formatted string
            If Double.TryParse(item.Cells(2).Value.ToString().Replace("Php", "").Trim(), itemTotal) Then
                ' Example: Draw the item details on the page
                e.Graphics.DrawString($"{quantity} {itemName} - {itemTotal.ToString("C2")}", New Font("Arial", 12), Brushes.Black, 100, yPos)

                ' Increment y-position for the next item
                yPos += 20
            Else
                ' Parsing failed, handle the error (e.g., display an error message)
                e.Graphics.DrawString($"Error parsing item total for {itemName}", New Font("Arial", 12), Brushes.Red, 100, yPos)
            End If
        Next

        ' Example: Draw the total
        Dim totalToPay As Double = CalculateTotal() ' Make sure you have a function to calculate the total
        e.Graphics.DrawString($"Total to pay: {totalToPay.ToString("C2")}", New Font("Arial", 12, FontStyle.Bold), Brushes.Black, 100, yPos + 20)
    End Sub


    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Create an instance of the login form
        Dim loginForm As New loginFrm()

        ' Show the login form
        loginForm.Show()

        ' Hide the current form (assuming the current form is the Home form)
        Me.Hide()
    End Sub

    Private Sub btnAboutUs_Click(sender As Object, e As EventArgs) Handles btnAboutUs.Click
        ' Open the AboutUs form
        Dim aboutUsForm As New aboutUs()
        aboutUsForm.Show()

        ' Optionally, hide the Home form
        Me.Hide()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Display the PrintDialog and proceed with printing if the user clicks OK
        If printDialog.ShowDialog = DialogResult.OK Then
            printDocument.Print()
        End If
    End Sub
End Class