<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SHIPMENTMANAGEMENT
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.cust = New System.Windows.Forms.TextBox()
        Me.cb_shipmenttype = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.derivery_txt = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.pickup_txt = New System.Windows.Forms.TextBox()
        Me.delete_bt = New System.Windows.Forms.Button()
        Me.update_bt = New System.Windows.Forms.Button()
        Me.add_bt = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowDrop = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(414, 113)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(710, 373)
        Me.DataGridView1.TabIndex = 161
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(12, 104)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(113, 19)
        Me.Label13.TabIndex = 171
        Me.Label13.Text = "Shipment ID      :"
        '
        'cust
        '
        Me.cust.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cust.Location = New System.Drawing.Point(139, 101)
        Me.cust.Multiline = True
        Me.cust.Name = "cust"
        Me.cust.Size = New System.Drawing.Size(62, 36)
        Me.cust.TabIndex = 170
        '
        'cb_shipmenttype
        '
        Me.cb_shipmenttype.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_shipmenttype.FormattingEnabled = True
        Me.cb_shipmenttype.Items.AddRange(New Object() {"Branch-Branch", "Branch-Address", "Address-Address"})
        Me.cb_shipmenttype.Location = New System.Drawing.Point(136, 144)
        Me.cb_shipmenttype.Name = "cb_shipmenttype"
        Me.cb_shipmenttype.Size = New System.Drawing.Size(151, 27)
        Me.cb_shipmenttype.TabIndex = 169
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(3, 144)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(132, 19)
        Me.Label3.TabIndex = 168
        Me.Label3.Text = "Shipment Type       :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(24, 314)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 19)
        Me.Label2.TabIndex = 167
        Me.Label2.Text = "Date                   :"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Location = New System.Drawing.Point(151, 312)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(148, 27)
        Me.DateTimePicker1.TabIndex = 166
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(235, 196)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(163, 19)
        Me.Label4.TabIndex = 165
        Me.Label4.Text = "Derivery Location          :"
        '
        'derivery_txt
        '
        Me.derivery_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.derivery_txt.Location = New System.Drawing.Point(238, 215)
        Me.derivery_txt.Multiline = True
        Me.derivery_txt.Name = "derivery_txt"
        Me.derivery_txt.Size = New System.Drawing.Size(159, 75)
        Me.derivery_txt.TabIndex = 164
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(12, 196)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(164, 19)
        Me.Label11.TabIndex = 163
        Me.Label11.Text = "Pickup Location             :"
        '
        'pickup_txt
        '
        Me.pickup_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pickup_txt.Location = New System.Drawing.Point(21, 215)
        Me.pickup_txt.Multiline = True
        Me.pickup_txt.Name = "pickup_txt"
        Me.pickup_txt.Size = New System.Drawing.Size(170, 77)
        Me.pickup_txt.TabIndex = 162
        '
        'delete_bt
        '
        Me.delete_bt.BackColor = System.Drawing.Color.White
        Me.delete_bt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.delete_bt.Location = New System.Drawing.Point(211, 363)
        Me.delete_bt.Name = "delete_bt"
        Me.delete_bt.Size = New System.Drawing.Size(88, 29)
        Me.delete_bt.TabIndex = 201
        Me.delete_bt.Text = "DELETE"
        Me.delete_bt.UseVisualStyleBackColor = False
        '
        'update_bt
        '
        Me.update_bt.BackColor = System.Drawing.Color.White
        Me.update_bt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.update_bt.Location = New System.Drawing.Point(117, 363)
        Me.update_bt.Name = "update_bt"
        Me.update_bt.Size = New System.Drawing.Size(88, 29)
        Me.update_bt.TabIndex = 200
        Me.update_bt.Text = "UPDATE"
        Me.update_bt.UseVisualStyleBackColor = False
        '
        'add_bt
        '
        Me.add_bt.BackColor = System.Drawing.Color.White
        Me.add_bt.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.add_bt.Location = New System.Drawing.Point(16, 363)
        Me.add_bt.Name = "add_bt"
        Me.add_bt.Size = New System.Drawing.Size(95, 29)
        Me.add_bt.TabIndex = 199
        Me.add_bt.Text = "ADD"
        Me.add_bt.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Black
        Me.Button6.Font = New System.Drawing.Font("Calisto MT", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.White
        Me.Button6.Location = New System.Drawing.Point(997, 23)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(111, 33)
        Me.Button6.TabIndex = 250
        Me.Button6.Text = "Log out"
        Me.Button6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Black
        Me.Button4.Location = New System.Drawing.Point(368, 26)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(177, 34)
        Me.Button4.TabIndex = 249
        Me.Button4.Text = "USER MANAGEMENT"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(551, 26)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(170, 37)
        Me.Button3.TabIndex = 248
        Me.Button3.Text = "CUSTOMERS REPORTS"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.White
        Me.Button2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(227, 28)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(135, 32)
        Me.Button2.TabIndex = 247
        Me.Button2.Text = "DASHBOARD"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Salmon
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(192, 25)
        Me.Label1.TabIndex = 246
        Me.Label1.Text = "CARGO MANAGEMENT SYSTEM"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Salmon
        Me.Button1.Location = New System.Drawing.Point(-3, -3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(1138, 83)
        Me.Button1.TabIndex = 245
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.White
        Me.Button5.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.Black
        Me.Button5.Location = New System.Drawing.Point(727, 28)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(170, 37)
        Me.Button5.TabIndex = 258
        Me.Button5.Text = "TRACK CARGO"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'SHIPMENTMANAGEMENT
        '
        Me.AllowDrop = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(1136, 589)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.delete_bt)
        Me.Controls.Add(Me.update_bt)
        Me.Controls.Add(Me.add_bt)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.cust)
        Me.Controls.Add(Me.cb_shipmenttype)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.derivery_txt)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.pickup_txt)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "SHIPMENTMANAGEMENT"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SHIPMENTMANAGEMENT"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents cust As System.Windows.Forms.TextBox
    Friend WithEvents cb_shipmenttype As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents derivery_txt As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents pickup_txt As System.Windows.Forms.TextBox
    Friend WithEvents delete_bt As System.Windows.Forms.Button
    Friend WithEvents update_bt As System.Windows.Forms.Button
    Friend WithEvents add_bt As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
End Class
