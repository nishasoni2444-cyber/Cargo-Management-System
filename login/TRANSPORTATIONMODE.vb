Public Class TRANSPORTATIONMODE



    Private Sub back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles back.Click
        shipment.Show()
        Me.Hide()
    End Sub



    Private Sub TRANSPORTATIONMODE_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TRUCKTRANSPORTATION.show()
        Me.Hide()
    End Sub
End Class