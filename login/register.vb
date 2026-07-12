
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Public Class register
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim usernamee As String = user.Text.Trim()
        Dim Fname As String = fname_txt.Text.Trim()
        Dim Mname As String = mname_txt.Text.Trim()
        Dim Lname As String = lname_txt.Text.Trim()
        Dim email As String = email_txt.Text.Trim()

        Dim password As String = pass_txt.Text.Trim()
        Dim regex As Regex = New Regex("[^@\s]+@[^@\s]+\.[^@\s]+$")
        Dim isvalid As Boolean = regex.IsMatch(email_txt.Text.Trim)

        If String.IsNullOrEmpty(Fname) Or String.IsNullOrEmpty(Mname) Or String.IsNullOrEmpty(Lname) Or String.IsNullOrEmpty(email) Or String.IsNullOrEmpty(password) Then
            Label9.Text = "Please Fill all Fields."
            Return
        End If
        If Not isvalid Then
            Label9.Text = "Please Enter Valid Email."
            Return
        End If

        Try
        con.Open()
            Dim cmd As New SqlCommand("INSERT INTO regi  values(@Fname,@Mname,@Lname,@username,@email,@password)", con)

            cmd.Parameters.AddWithValue("@Fname", Fname)
        cmd.Parameters.AddWithValue("@Mname", Mname)
            cmd.Parameters.AddWithValue("@Lname", Lname)
            cmd.Parameters.AddWithValue("@username", usernamee)
            cmd.Parameters.AddWithValue("@email", email)

        cmd.Parameters.AddWithValue("@password", password)

            cmd.ExecuteNonQuery()
            Label10.Text = "Sign up Successfull"
            homepage.Show()
            Me.Hide()
        Catch ex As Exception
            Label10.Text = "Sign up UnSuccessfull" & ex.Message
        End Try

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        fname_txt.Text = ""
        mname_txt.Text = ""
        lname_txt.Text = ""
        email_txt.Text = ""
        pass_txt.Text = ""

    End Sub

    Private Sub Label7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label7.Click
        login.Show()
        Me.Hide()
    End Sub

   
    Private Sub register_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub user_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles user.TextChanged

    End Sub

    Private Sub fname_txt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles fname_txt.TextChanged

    End Sub
End Class