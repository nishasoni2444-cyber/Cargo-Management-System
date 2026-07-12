Imports System.Data
Imports System.Data.SqlClient
Public Class contactus
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        homepage.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        services.Show()
        Me.Hide()
    End Sub

    Private Sub submit_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submit_btn.Click
        Dim name As String = name_txt.Text.Trim()
        Dim email As String = email_txt.Text.Trim()
        Dim subject As String = subject_txt.Text.Trim()
        Dim message As String = message_txt.Text.Trim()

        If String.IsNullOrEmpty(name) Or String.IsNullOrEmpty(email) Or String.IsNullOrEmpty(subject) Or String.IsNullOrEmpty(message) Then
            Errorlb1.Text = "Please Fill all Fields."
            Return
        End If
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim cmd As New SqlCommand("INSERT INTO contactus (name,email,subject,message) values(@name,@email,@subject,@message)", con)
            cmd.Parameters.AddWithValue("@name", name)
            cmd.Parameters.AddWithValue("@email", email)
            cmd.Parameters.AddWithValue("@subject", subject)
            cmd.Parameters.AddWithValue("@message", message)

            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Thank You,I've received your message .")

            Catch ex As Exception
                error_txt.Text = "Error:" & ex.Message
            End Try
        End Using
    End Sub


    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        login.Show()
        Me.Hide()
    End Sub
End Class