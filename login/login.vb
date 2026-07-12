Imports System.Data
Imports System.Data.SqlClient
Public Class login
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Private Sub Label5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label5.Click
        register.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            con.Open()
            Dim uname As String = user_txt.Text.Trim()
            Dim pw As String = pass_txt.Text.Trim()
            If String.IsNullOrEmpty(uname) Or String.IsNullOrEmpty(pw) Then
                Label6.Text = "Please Fill all Fields."
                Return
            End If
            Dim cmd As New SqlCommand("SELECT * FROM regi where username=@name And pass=@pass", con)
            cmd.Parameters.AddWithValue("@name", uname)
            cmd.Parameters.AddWithValue("@pass", pw)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            If dt.Rows.Count >= 1 Then
                homepage.Show()
                Dim logcmd As New SqlCommand("INSERT INTO login (name,pass) values(@name,@pass)", con)
                logcmd.Parameters.AddWithValue("@name", uname)
                logcmd.Parameters.AddWithValue("@pass", pw)
                logcmd.ExecuteNonQuery()
            Else
                Label7.Text = "Error:Invalid username or Password"
            End If
        Catch ex As Exception
            MessageBox.Show("error:" & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub



    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        user_txt.Text = ""
        pass_txt.Text = ""

    End Sub




    Private Sub Adminlogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Adminlogin.Click
        ADMINLOGINN.Show()
        Me.Hide()
    End Sub

    Private Sub login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class