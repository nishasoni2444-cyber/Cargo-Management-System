Imports System.Data
Imports System.Data.SqlClient
Public Class USERMANAGEMENT

    Private Sub add_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles add_bt.Click
        Dim id As String = cust_id.Text.Trim()
        Dim comp_name As String = comp_txt.Text.Trim()
        Dim fullname As String = fullname_txt.Text.Trim()
        Dim state As String = state_txt.Text.Trim()
        Dim District As String = district_txt.Text.Trim()
        Dim Gender As String = If(Malerb.Checked, "Male", If(Femalerb.Checked, "Female", ""))
        Dim no As String = pn_txt.Text.Trim()
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            Try
                con.Open()
                Dim query As String
                query = "INSERT INTO customers (CustomerId,CompanyName,Fullname,State,District,Gender,Phoneno) values(@CustomerId,@CompanyName,@Fullname,@State,@District,@Gender,@Phoneno)"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@CustomerId", id)
                cmd.Parameters.AddWithValue("@CompanyName", comp_name)
                cmd.Parameters.AddWithValue("@fullname", fullname)
                cmd.Parameters.AddWithValue("@state", state)
                cmd.Parameters.AddWithValue("@District", District)
                cmd.Parameters.AddWithValue("@Gender", Gender)
                cmd.Parameters.AddWithValue("@phoneno", no)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "select * from customers"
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

   

    Private Sub USERMANAGEMENT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Dim cmds As New SqlCommand("select * from customers", con)
        Dim da = New SqlDataAdapter(cmds)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        
    End Sub

  

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim Gender As String = If(Malerb.Checked, "Male", If(Femalerb.Checked, "Female", ""))
        If e.RowIndex >= 0 Then
            Dim selectrow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            cust_id.Text = selectrow.Cells(0).Value.ToString
            comp_txt.Text = selectrow.Cells(1).Value.ToString
            fullname_txt.Text = selectrow.Cells(2).Value.ToString
            state_txt.Text = selectrow.Cells(3).Value.ToString
            district_txt.Text = selectrow.Cells(4).Value.ToString
            Gender = selectrow.Cells(4).Value.ToString
            pn_txt.Text = selectrow.Cells(6).Value.ToString
            If Gender = "Male" Then
                Malerb.Checked = True
            ElseIf Gender = "Female" Then
                Femalerb.Checked = True
            End If
        End If
    End Sub

   
    Private Sub update_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles update_bt.Click
        Dim Gender As String = If(Malerb.Checked, "Male", If(Femalerb.Checked, "Female", ""))
        Dim UpdateQuery As String = "Update customers set CompanyName=@CompanyName, Fullname=@Fullname,State=@State,District=@District,Gender=@Gender,Phoneno=@Phoneno WHERE  CustomerId=@CustomerId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Using cmd As New SqlCommand(UpdateQuery, con)
                Try
                    cmd.Parameters.AddWithValue("@CustomerId", cust_id.Text)
                    cmd.Parameters.AddWithValue("@CompanyName", comp_txt.Text)
                    cmd.Parameters.AddWithValue("@fullname", fullname_txt.Text)
                    cmd.Parameters.AddWithValue("@state", state_txt.Text)
                    cmd.Parameters.AddWithValue("@District", district_txt.Text)
                    cmd.Parameters.AddWithValue("@Gender", Gender)
                    cmd.Parameters.AddWithValue("@phoneno", pn_txt.Text)
                    cmd.ExecuteNonQuery()
                    Dim selectQuery As String = "select * from customers"
                    Dim da As New SqlDataAdapter(selectQuery, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                    MessageBox.Show("Added Successfull")
                Catch ex As Exception

                    MessageBox.Show(ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub delete_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete_bt.Click
        Dim DELETEQUERY As String = "DELETE from customers where CustomerId=@CustomerId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Dim cmd As New SqlCommand(DELETEQUERY, con)
            Try
                cmd.Parameters.AddWithValue("@CustomerId", cust_id.Text)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "select * from customers"
                Dim da As New SqlDataAdapter(selectQuery, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Update Successfull")
            Catch ex As Exception

                MessageBox.Show(ex.Message)
            End Try

            con.Close()

        End Using
    End Sub

    Private Sub Button2_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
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