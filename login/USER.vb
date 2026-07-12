Imports System.Data
Imports System.Data.SqlClient
Public Class USER
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        USERMANAGEMENT.Show()
        Me.Hide()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        SHIPMENTMANAGEMENT.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        CARGOMANAGEMENTvb.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        report.Show()
        Me.Hide()
    End Sub

    Private Sub USER_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim con As New SqlConnection
            con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
            con.Open()
            Dim cmds As New SqlCommand("select * from contactus", con)
            Dim da = New SqlDataAdapter(cmds)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt
            Dim chkcolumn As New DataGridViewCheckBoxColumn()
            chkcolumn.HeaderText = "select"
            chkcolumn.Name = "select"
            chkcolumn.Width = 50
            chkcolumn.ReadOnly = False
            DataGridView1.Columns.Insert(4, chkcolumn)
        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

  
    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        TRACK.Show()
        Me.Hide()
    End Sub
End Class