Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class homepage
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub submit_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submit_btn.Click
        Dim id As String = cust_id.Text.Trim()
        Dim comp_name As String = comp_txt.Text.Trim()
        Dim fullname As String = fullname_txt.Text.Trim()
        Dim state As String = state_txt.Text.Trim()
        Dim District As String = district_txt.Text.Trim()
        Dim Gender As String = If(Malerb.Checked, "Male", If(Femalerb.Checked, "Female", ""))
        Dim no As String = pn_txt.Text.Trim()
        If Not IsValidPhoneNumber(no) Then
            Errorlb1.Text = "Please Enter a valid phone number."
            Return
        End If
        If String.IsNullOrEmpty(comp_name) Or String.IsNullOrEmpty(fullname) Or String.IsNullOrEmpty(state) Or String.IsNullOrEmpty(District) Or String.IsNullOrEmpty(Gender) Or String.IsNullOrEmpty(no) Then
            Errorlb1.Text = "Please Fill all Fields."
            Return
        End If
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim cmd As New SqlCommand("INSERT INTO customers (CompanyName,Fullname,State,District,Gender,Phoneno) values(@CompanyName,@Fullname,@State,@District,@Gender,@Phoneno)", con)
            cmd.Parameters.AddWithValue("@CustomerId", id)
            cmd.Parameters.AddWithValue("@CompanyName", comp_name)
            cmd.Parameters.AddWithValue("@fullname", fullname)
            cmd.Parameters.AddWithValue("@state", state)
            cmd.Parameters.AddWithValue("@District", District)
            cmd.Parameters.AddWithValue("@Gender", Gender)
            cmd.Parameters.AddWithValue("@phoneno", no)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("------------------------" & vbCrLf & "Cargo Management System :" & vbCrLf & title.Text & vbCrLf & "------------------------" & vbCrLf & vbCrLf & "Customer Id: " & cust_id.Text & " " & vbCrLf & "Full Name:" & fullname_txt.Text & " " & vbCrLf & "State:" & state_txt.Text & " " & vbCrLf & " District:" & district_txt.Text & " " & vbCrLf & "Gender:" & Gender & "" & vbCrLf & "Phone No:" & pn_txt.Text & " " & vbCrLf & "------------------------" & vbCrLf & " Your Message was received.")

            Catch ex As Exception
                success.Text = " Error:" & ex.Message
            End Try
            con.Close()
        End Using
    End Sub

    Private Function IsValidPhoneNumber(ByVal phoneNumber As String) As Boolean
        Dim phonePattern As String = "^\(?\d{3}\)?[-.\s]?\d{3}[-.s]?\d{4}$"
        Return Regex.IsMatch(phonenumber, phonePattern)
    End Function
    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        login.Show()
        Me.Hide()
    End Sub

   
    Private Sub cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cancel.Click
        cust_id.Text = " "
        fullname_txt.Text = ""
        state_txt.Text = ""
        district_txt.Text = ""
        pn_txt.Text = ""
    End Sub

   
    Private Sub getstart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles getstart.Click
        shipment.Show()
        Me.Hide()
    End Sub

   
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        contactus.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        services.Show()
        Me.Hide()
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click

    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        login.Show()
        Me.Hide()
    End Sub

   
  
   
   
    Private Sub homepage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub pn_txt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pn_txt.TextChanged

    End Sub
End Class