Imports System.Data
Imports System.Data.SqlClient
Public Class TRUCKTRANSPORTATION
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If basecost_txt.SelectedItem Is Nothing Then
            Errorlb1.Text = "Please select a transport mode"
            Return
        End If
        Dim selectedmode As String = basecost_txt.Text.Trim()
        Dim numofunits As String = num_units.Text.Trim()
        If String.IsNullOrEmpty(selectedmode) Or String.IsNullOrEmpty(numofunits) Then
            Errorlb1.Text = "Please Fill all Fields."
            Return
        End If
        Dim baseCost As Decimal
        If selectedmode = "Standard Truck" Then
            baseCost = 587.71D
        ElseIf selectedmode = "Feefer Truck" Then
            baseCost = 987.71D
        ElseIf selectedmode = "Flatbed Truck flat" Then
            baseCost = 755D
        ElseIf selectedmode = "Tanker Truck" Then
            baseCost = 1259.21D
        ElseIf selectedmode = "Curtain-SideTruck Truck" Then
            baseCost = 1259.21D
        End If
        Dim totalCost As Decimal = baseCost * numofunits
        lblTotalCost.Text = "Road Transport Cost: " & totalCost.ToString("C")
        Using con As New SqlConnection(connectionString)

            con.Open()
            Dim query As String
            query = "INSERT INTO TRUCKTRANSPORT (SelectTruck,NumberOfUnits) values(@SelectTruck,@NumberOfUnits)"
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@SelectTruck", selectedmode)
            cmd.Parameters.AddWithValue("@NumberOfUnits", numofunits)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show(" Your Message was received.")
            Catch ex As Exception

            End Try
            con.Close()
        End Using
    End Sub

    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        TRANSPORTATIONMODE.Show()
        Me.Hide()
    End Sub
End Class