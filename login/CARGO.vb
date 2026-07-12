Imports System.Data
Imports System.Data.SqlClient
Public Class CARGO
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        shipment.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TRANSPORTATION.Show()
        Me.Hide()
    End Sub

    Private Sub submit_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submit_btn.Click
        Dim Descr As String = Dec.Text.Trim()
        Dim type_of_cargo As String = type.Text.Trim()
        Dim qua As String = quan.Text.Trim()
        Dim weight As String = weight_txt.Text.Trim()
        Dim packaging_txt As String = If(rb_containers.Checked, "Containers",
                                         If(rb_card.Checked, "CardBoradBoxes",
                                            If(rb_wooden.Checked, "Wooden Crates And Cases",
                                               If(cb_steel.Checked, "SteelsDrums",
                                                  If(rb_plastic.Checked, "Plastic Containers",
                                                     If(rb_bagged.Checked, "Bagged Cargo",
                                                        If(rb_baled.Checked, "Baled Cargo",
                                                           If(rb_palletizing.Checked, " Palletizing Cargo", ""))))))))
        If String.IsNullOrEmpty(Descr) Or String.IsNullOrEmpty(type_of_cargo) Or String.IsNullOrEmpty(qua) Or String.IsNullOrEmpty(weight) Or String.IsNullOrEmpty(packaging_txt) Then
            Errorlb1.Text = "Please Fill all Fields."
            Return
        End If
        Using con As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO CARGO (CargoDescription,CargoType,Quantity,Weight,PackagingType) values(@CargoDescription,@CargoType,@Quantity,@Weight,@PackagingType)"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@CargoDescription", Descr)
            cmd.Parameters.AddWithValue("@CargoType", type_of_cargo)
            cmd.Parameters.AddWithValue("@Quantity", qua)
            cmd.Parameters.AddWithValue("@Weight", weight)
            cmd.Parameters.AddWithValue("@PackagingType", packaging_txt)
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
End Class