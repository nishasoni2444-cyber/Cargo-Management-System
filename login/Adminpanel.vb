Imports System.Data
Imports System.Data.SqlClient
Public Class Adminpanel
  
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles total_users.Click
        Dim con As New SqlConnection
        Dim user_cmd, customers_cmd As New SqlCommand
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Try
            Dim user_query As String = "select count(*) From customers"
            customers_cmd = New SqlCommand(user_query, con)
            Dim customers_count As String
            customers_count = customers_cmd.ExecuteScalar
            total_users.text = customers_count
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        con.Close()

    End Sub

  

  Private Sub Button4_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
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

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

    End Sub

    Private Sub Button5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        TRACK.Show()
        Me.Hide()
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles total.Click
        Dim con As New SqlConnection
        Dim user_cmd, customers_cmd As New SqlCommand
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Try
            Dim user_query As String = "select count(*) From CARGO"
            customers_cmd = New SqlCommand(user_query, con)
            Dim customers_count As String
            customers_count = customers_cmd.ExecuteScalar
            total.Text = customers_count
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        con.Close()

    End Sub
End Class