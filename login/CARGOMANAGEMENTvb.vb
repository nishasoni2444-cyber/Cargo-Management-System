Imports System.Data
Imports System.Data.SqlClient
Public Class CARGOMANAGEMENTvb

    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Private Sub add_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles add_bt.Click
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

        Using con As New SqlConnection(connectionString)
            Try

                Dim query As String = "INSERT INTO CARGO (CargoDescription,CargoType,Quantity,Weight,PackagingType) values(@CargoDescription,@CargoType,@Quantity,@Weight,@PackagingType)"

                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@CargoDescription", Descr)
                cmd.Parameters.AddWithValue("@CargoType", type_of_cargo)
                cmd.Parameters.AddWithValue("@Quantity", qua)
                cmd.Parameters.AddWithValue("@Weight", weight)
                cmd.Parameters.AddWithValue("@PackagingType", packaging_txt)
                con.Open()

                cmd.ExecuteNonQuery()

                Dim selectQuery As String = "select * from shipment"
                Dim da As New SqlDataAdapter(selectQuery, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Added Successfull")
            Catch ex As Exception

                MessageBox.Show(ex.Message)
            End Try

            con.Close()
        End Using
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim selectrow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Dec.Text = selectrow.Cells(0).Value.ToString
            type.Text = selectrow.Cells(1).Value.ToString
            quan.Text = selectrow.Cells(2).Value.ToString
            weight_txt.Text = selectrow.Cells(3).Value.ToString


            rb_containers.Checked = False
            rb_card.Checked = False
            rb_wooden.Checked = False
            cb_steel.Checked = False
            rb_plastic.Checked = False
            rb_bagged.Checked = False
            rb_baled.Checked = False
            rb_palletizing.Checked = False

            Select Case selectrow.Cells(4).Value.ToString()
                Case "Containers"
                    rb_containers.Checked = True
                Case "CardBorad Boxes"
                    rb_card.Checked = True
                Case "Wooden Crates and Cases"
                    rb_wooden.Checked = True
                Case "Steel Drums"
                    cb_steel.Checked = True
                Case "Plastic Containers"
                    rb_plastic.Checked = True
                Case "Bagged Cargo"
                    rb_bagged.Checked = True

                Case "Baled Cargo"
                    rb_baled.Checked = True
                Case "Palletizing Cargo"
                    rb_palletizing.Checked = True
            End Select
        End If
    End Sub

    Private Sub update_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles update_bt.Click
        Dim packaging_txt As String = If(rb_containers.Checked, "Containers",
                                   If(rb_card.Checked, "CardBoradBoxes",
                                      If(rb_wooden.Checked, "Wooden Crates And Cases",
                                         If(cb_steel.Checked, "SteelsDrums",
                                            If(rb_plastic.Checked, "Plastic Containers",
                                               If(rb_bagged.Checked, "Bagged Cargo",
                                                  If(rb_baled.Checked, "Baled Cargo",
                                                     If(rb_palletizing.Checked, " Palletizing Cargo", ""))))))))
        Dim updateQuery As String = "update CARGO set  CargoType=@CargoType,Quantity=@Quantity,Weight=@Weight,PackagingType=@PackagingType WHERE CargoDescription=@CargoDescription"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Using cmd As New SqlCommand(updateQuery, con)
                Try
                    cmd.Parameters.AddWithValue("@CargoDescription", Dec.Text)
                    cmd.Parameters.AddWithValue("@CargoType", type.Text)
                    cmd.Parameters.AddWithValue("@Quantity", quan.Text)
                    cmd.Parameters.AddWithValue("@Weight", weight_txt.Text)
                    cmd.Parameters.AddWithValue("@PackagingType", packaging_txt)
                    cmd.ExecuteNonQuery()
                    Dim selectQuery As String = "select * from CARGO"
                    Dim da As New SqlDataAdapter(selectQuery, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                    MessageBox.Show("Update Successfull")
                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub CARGOMANAGEMENTvb_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Dim cmds As New SqlCommand("select * from CARGO", con)
        Dim da = New SqlDataAdapter(cmds)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ADMINLOGINN.Show()
        Me.Hide()
    End Sub

    Private Sub delete_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete_bt.Click
        Dim DELETEQUERY As String = "DELETE from CARGO where CargoDescription=@CargoDescription"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Dim cmd As New SqlCommand(DELETEQUERY, con)
            Try
                cmd.Parameters.AddWithValue("@CargoDescription", Dec.Text)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "select * from CARGO"
                Dim da As New SqlDataAdapter(selectQuery, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Delected Successfull")
            Catch ex As Exception

                MessageBox.Show(ex.Message)
            End Try

            con.Close()

        End Using
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Adminpanel.Show()
        Me.Hide()
    End Sub


    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Adminpanel.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        USER.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        report.Show()
        Me.Hide()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        ADMINLOGINN.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        TRACK.Show()
        Me.Hide()
    End Sub
End Class