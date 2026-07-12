Imports System.Data
Imports System.Data.SqlClient
Public Class SHIPMENTMANAGEMENT
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")


    Private Sub add_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles add_bt.Click
        Dim product As String = cust.Text
        cust.Text = product
        Dim shipment_type As String = cb_shipmenttype.Text.Trim()
        Dim Pickuplocation As String = pickup_txt.Text.Trim()
        Dim deriverylocation As String = derivery_txt.Text.Trim()
        Dim DateTimePicker As String = DateTimePicker1.Text.Trim()
        Using con As New SqlConnection(connectionString)
            Try
                con.Open()
                Dim query As String = "INSERT INTO shipmentt (ShipmentType,PickupLocation,Deliverylocation,Date) values(@ShipmentType,@PickupLocation,@Deliverylocation,@Date)"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@ShipmentType", shipment_type)
                cmd.Parameters.AddWithValue("@PickupLocation", Pickuplocation)
                cmd.Parameters.AddWithValue("@Deliverylocation", deriverylocation)
                cmd.Parameters.AddWithValue("@Date", DateTimePicker)

                cmd.ExecuteNonQuery()

                Dim selectQuery As String = "select * from shipmentt"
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

    Private Sub SHIPMENTMANAGEMENT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Dim cmds As New SqlCommand("select * from shipmentt", con)
        Dim da = New SqlDataAdapter(cmds)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt

    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim selectrow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            cust.Text = selectrow.Cells(0).Value.ToString
            cb_shipmenttype.Text = selectrow.Cells(1).Value.ToString
            pickup_txt.Text = selectrow.Cells(2).Value.ToString
            derivery_txt.Text = selectrow.Cells(3).Value.ToString
            Try
                DateTimePicker1.Value = Convert.ToDateTime(selectrow.Cells(4).Value)

            Catch ex As Exception
                MessageBox.Show("Invalid Date format:" & ex.Message)
            End Try
        End If
    End Sub

    Private Sub update_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles update_bt.Click

        Dim updateQuery As String = "update shipmentt set ShipmentType=@ShipmentType,PickupLocation=@PickupLocation,Deliverylocation=@Deliverylocation,Date=@Date WHERE ProductId=@ProductId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Using cmd As New SqlCommand(updateQuery, con)
                Try
                    cmd.Parameters.AddWithValue("@ProductId", cust.Text)
                    cmd.Parameters.AddWithValue("@ShipmentType", cb_shipmenttype.Text)
                    cmd.Parameters.AddWithValue("@PickupLocation", pickup_txt.Text)
                    cmd.Parameters.AddWithValue("@Deliverylocation", derivery_txt.Text)
                    cmd.Parameters.AddWithValue("@Date", DateTimePicker1.Text)

                    cmd.ExecuteNonQuery()
                    Dim selectQuery As String = "select * from shipmentt"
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

    Private Sub delete_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete_bt.Click
        Dim DELETEQUERY As String = "DELETE from shipmentt where ProductId=@ProductId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Dim cmd As New SqlCommand(DELETEQUERY, con)
            Try
                cmd.Parameters.AddWithValue("@ProductId", cust.Text)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "select * from shipmentt"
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



    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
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
   

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        TRACK.Show()
        Me.Hide()
    End Sub
End Class