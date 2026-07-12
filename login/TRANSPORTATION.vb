Imports System.Data
Imports System.Data.SqlClient
Public Class TRANSPORTATION
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If selectedType.SelectedItem Is Nothing Then
            Errorlb1.Text = "Please select a transport mode"
            Return
        End If
        Dim selectedmode As String = selectedType.Text.Trim()
        Dim numofunits As String = num_units.Text.Trim()

        If Not cod.Checked Then
            Errorlb1.Text = "Please Check COD checkbox to Proceed."
            Return
        End If
        If String.IsNullOrEmpty(selectedmode) Or String.IsNullOrEmpty(numofunits) Then
            Errorlb1.Text = "Please Fill all Fields."
            Return
        End If
        Dim baseCost As Decimal
        If selectedmode = "Standard Truck" Then
            baseCost = 587.71D
        ElseIf selectedmode = "Feefer Truck" Then
            baseCost = 785.71D
        ElseIf selectedmode = "Flatbed Truck flat" Then
            baseCost = 987.71D
        ElseIf selectedmode = "Tanker Truck" Then
            baseCost = 999.71D
        ElseIf selectedmode = "Freight Train" Then
            baseCost = 587.21D
        ElseIf selectedmode = "Intermodal Train" Then
            baseCost = 987.21D
        ElseIf selectedmode = "Specialized Train" Then
            baseCost = 999.71D
        Else
            MessageBox.Show("Invalid transport type Selected.")
        End If
        Dim totalCost As Decimal = baseCost * numofunits
        lblTotalCost.Text = totalCost.ToString("C")
        Using con As New SqlConnection(connectionString)

            con.Open()
            Dim query As String
            query = "INSERT INTO TRANSPORT (SelectType,NumberOfUnits,TotalCost) values(@SelectType,@NumberOfUnits,@TotalCost)"
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@SelectType", selectedmode)
            cmd.Parameters.AddWithValue("@NumberOfUnits", numofunits)
            cmd.Parameters.AddWithValue("@TotalCost", totalCost)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show(" Your Message was received.")
            Catch ex As Exception

            End Try
            con.Close()
        End Using
    End Sub

    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        CARGO.Show()
        Me.Hide()
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTotalCost.TextChanged

    End Sub

    Private Sub cod_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cod.CheckedChanged

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TRACKING.Show()
        Me.Hide()
    End Sub

    Private Sub TRANSPORTATION_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class