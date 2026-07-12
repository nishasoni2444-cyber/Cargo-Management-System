Imports System.Data
Imports System.Data.SqlClient
Public Class shipment
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub submit_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submit_btn.Click
        Dim product As String = cust.Text
        Dim shipment_type As String = cb_shipmenttype.Text.Trim()
        Dim Pickuplocation As String = pickup_txt.Text.Trim()
        Dim deriverylocation As String = derivery_txt.Text.Trim()
        Dim DateTimePicker As String = DateTimePicker1.Text.Trim()
      

        If String.IsNullOrEmpty(shipment_type) Or String.IsNullOrEmpty(Pickuplocation) Or String.IsNullOrEmpty(deriverylocation) Or String.IsNullOrEmpty(DateTimePicker) Then
            Return
        End If
        Using con As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO shipmentt (ProductId,ShipmentType,PickupLocation,Deliverylocation,Date) values(@ProductId,@ShipmentType,@PickupLocation,@Deliverylocation,@Date)"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@ProductId", product)
            cmd.Parameters.AddWithValue("@ShipmentType", shipment_type)
            cmd.Parameters.AddWithValue("@PickupLocation", Pickuplocation)
            cmd.Parameters.AddWithValue("@Deliverylocation", deriverylocation)
            cmd.Parameters.AddWithValue("@Date", DateTimePicker)
          
            con.Open()
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show(" Your Message was received.")

            Catch ex As Exception
                successlb2.Text = "Error:" & ex.Message
            End Try
            con.Close()
        End Using
    End Sub


    Private Sub Homepage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        homepage.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        CARGO.Show()
        Me.Hide()
    End Sub
    '   Private Function GenerateShipmentId() As String
    'Dim Id As String = String.Empty
    '   Try
    '          con.Open()
    ' Dim maxIdQuery As String = "Select Max(roductId) From shipment"
    'Dim maxId As String = Nothing
    '           Using cmd As New SqlCommand(maxIdQuery, con)
    '  Dim result = cmd.ExecuteScalar()
    '             If result IsNot DBNull.Value Then
    '                Id = result.ToString()
    '           End If
    '      End Using
    '     If String.IsNullOrEmpty(maxId) Then
    '        Id = "P01"
    '   Else
    '   Dim numberPart As Integer = Integer.Parse(maxId.Substring(1)) + 1
    '              Id = "P" & numberPart.ToString("D2")
    '         End If
    '    Catch ex As Exception
    '       MessageBox.Show("Error:" & ex.Message)
    '  End Try
    '  Return Id
    'End Function
End Class