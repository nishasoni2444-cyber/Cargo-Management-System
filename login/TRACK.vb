Imports System.Data
Imports System.Data.SqlClient
Public Class TRACK

    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
    Dim connectionString As String = ("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")

    Private Sub TRACK_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim con As New SqlConnection
        con.ConnectionString = "Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True"
        con.Open()
        Dim cmds As New SqlCommand("select * from TRACKCARGO", con)
        Dim da = New SqlDataAdapter(cmds)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub
    'Private Function GenerateShipmentId() As String
    '      Dim Id As String = String.Empty
    '     Try
    '        con.Open()
    '       Dim maxIdQuery As String = "Select Max(TrackingId) From TRACKCARGO"
    '   Dim maxId As String = Nothing
    '      Using cmd As New SqlCommand(maxIdQuery, con)
    '         Dim result = cmd.ExecuteScalar()
    '        If result IsNot DBNull.Value Then
    '           Id = result.ToString()
    '      End If
    ' End Using
    'If String.IsNullOrEmpty(maxId) Then
    '   Id = "P01"
    '  Else
    '     Dim numberPart As Integer = Integer.Parse(maxId.Substring(1)) + 1
    '    Id = "P" & numberPart.ToString("D2")
    '       End If
    '  Catch ex As Exception
    '     MessageBox.Show("Error:" & ex.Message)
    'End Try
    'Return Id
    'End Function

    Private Sub add_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles add_bt.Click
        Dim product As String = cust.Text
        Dim datetime As String = DateTimePicker1.Text.Trim()
        Dim status As String = status_txt.Text.Trim()
        If String.IsNullOrEmpty(product) Or String.IsNullOrEmpty(datetime) Or String.IsNullOrEmpty(status) Then
            Return
        End If
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "INSERT INTO  TRACKCARGO (TrackingId,Date,Status) values(@TrackingId,@Date,@Status)"
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@TrackingId", product)
            cmd.Parameters.AddWithValue("@date", datetime)
            cmd.Parameters.AddWithValue("@Status", status)
            Try
                cmd.ExecuteNonQuery()

                Dim cmds As New SqlCommand("select * from TRACKCARGO", con)
                Dim da = New SqlDataAdapter(cmds)
                Dim dt As New DataTable
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Added Successfully")
            Catch ex As Exception
                MessageBox.Show("Error :" & ex.Message)
            End Try
            con.Close()
        End Using
    End Sub

    Private Sub update_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles update_bt.Click
   Dim UpdateQuery As String = "Update TRACKCARGO set Date=@Date ,Status=@Status WHERE TrackingId=@TrackingId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")



            Using cmd As New SqlCommand(UpdateQuery, con)

                con.Open()
                cmd.Parameters.AddWithValue("@TrackingId", cust.Text)
                cmd.Parameters.AddWithValue("@date", DateTimePicker1.Text)
                cmd.Parameters.AddWithValue("@Status", status_txt.Text)

                Try
                    cmd.ExecuteNonQuery()
                    Dim cmds As New SqlCommand("select * from TRACKCARGO", con)
                    Dim da = New SqlDataAdapter(cmds)
                    Dim dt As New DataTable
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                    MessageBox.Show("update Successfully")
                Catch ex As Exception
                    MessageBox.Show("Error :" & ex.Message)
                End Try
                con.Close()
            End Using
        End Using
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim selectrow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            cust.Text = selectrow.Cells(0).Value.ToString()
            Dim dateValue As DateTime
            If DateTime.TryParse(selectrow.Cells(1).Value.ToString(), dateValue) Then
                DateTimePicker1.Value = dateValue
            Else
          
                MessageBox.Show("Invalid Date format in the selected row")
            End If

            status_txt.Text = selectrow.Cells(2).Value.ToString()
        End If
    End Sub

  
    Private Sub delete_bt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete_bt.Click
        Dim DELETEQUERY As String = "DELETE from TRACKCARGO where TrackingId=@TrackingId"
        Using con As SqlConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\tybca54\Documents\Visual Studio 2010\Projects\login\login\cargo.mdf;Integrated Security=True;User Instance=True")
            con.Open()
            Dim cmd As New SqlCommand(DELETEQUERY, con)
            Try
                cmd.Parameters.AddWithValue("@TrackingId", cust.Text)
                cmd.ExecuteNonQuery()
                Dim selectQuery As String = "select * from TRACKCARGO"
                Dim da As New SqlDataAdapter(selectQuery, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
                MessageBox.Show("Delected Successfull")
            Catch ex As Exception

                MessageBox.Show(ex.Message)
            End Try

            con.Close()

        End Using
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Adminpanel.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        USERMANAGEMENT.Show()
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
End Class