Imports System.Data
Imports System.Data.SqlClient
Public Class TRACKING


    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        Try
            con.Open()
            Dim cmds As New SqlCommand("SELECT  customers.*, shipmentt.*, CARGO.*, TRANSPORT.* FROM customers INNER JOIN  shipmentt ON customers.CustomerId = shipmentt.CustomerId INNER JOIN CARGO ON customers.CustomerId = CARGO.CustomerId INNER JOIN   TRANSPORT ON customers.CustomerId = TRANSPORT.CustomerId where ProductId=@ProductId", con)
            cmds.Parameters.AddWithValue("@ProductId", cust.Text.Trim())
            Dim da = New SqlDataAdapter(cmds)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)

        End Try
        con.Close()
       

    End Sub

    Private Sub TRACKING_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        TRANSPORTATION.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        Try
            con.Open()
            Dim cmds As New SqlCommand("SELECT * from TRACKCARGO  where TrackingId=@TrackingId", con)
            cmds.Parameters.AddWithValue("@TrackingId", cust.Text.Trim())
            Dim da = New SqlDataAdapter(cmds)
            Dim dt As New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then
                DataGridView2.DataSource = dt
            Else
                MessageBox.Show("TrackingId not Found.Please retry after 50 minutes.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)

        End Try
        con.Close()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        login.Show()
        Me.Hide()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class