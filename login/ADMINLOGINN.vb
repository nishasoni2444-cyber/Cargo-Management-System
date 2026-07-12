Imports System.Data
Imports System.Data.SqlClient
Public Class ADMINLOGINN

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim uname As String = user_txt.Text
        Dim pw As String = pass_txt.Text

        Dim validUsername As String = "nisha"
        Dim validPassword As String = "nisha24"

        If uname = validUsername AndAlso pw = validPassword Then
            MessageBox.Show("Login Successfull")
            Adminpanel.Show()
            Me.Hide()
        Else
            MessageBox.Show("Login UnSuccessfull")

        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        user_txt.Text = ""
        pass_txt.Text = ""
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        register.Show()
        Me.Hide()
    End Sub

   
End Class