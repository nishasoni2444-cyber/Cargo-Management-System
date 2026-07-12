Imports System.Data
Imports System.Data.SqlClient
Public Class report
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        Adminpanel.Show()
        Me.Hide()
    End Sub
    Private Sub report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Dim cmds As New SqlCommand("SELECT  customers.*, shipmentt.*, CARGO.*, TRANSPORT.* FROM customers INNER JOIN  shipmentt ON customers.CustomerId = shipmentt.CustomerId INNER JOIN CARGO ON customers.CustomerId = CARGO.CustomerId INNER JOIN   TRANSPORT ON customers.CustomerId = TRANSPORT.CustomerId", con)
        Dim da = New SqlDataAdapter(cmds)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim DELETEQUERY As String = "DELETE from customers where CustomerId=@CustomerId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Dim cmd As New SqlCommand(DELETEQUERY, con)
            Try
                cmd.Parameters.AddWithValue("@CustomerId", cust.Text)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "SELECT  customers.*, shipmentt.*, CARGO.*, TRANSPORT.* FROM customers INNER JOIN  shipmentt ON customers.CustomerId = shipmentt.CustomerId INNER JOIN CARGO ON customers.CustomerId = CARGO.CustomerId INNER JOIN   TRANSPORT ON customers.CustomerId = TRANSPORT.CustomerId where CustomerId =@CustomerId"
                Dim da As New SqlDataAdapter(selectQuery, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Delete Successfull")
            Catch ex As Exception

                MessageBox.Show(ex.Message)
            End Try

            con.Close()

        End Using
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class