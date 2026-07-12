<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class USERMANAGEMENT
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.comp_txt = New System.Windows.Forms.TextBox()
        Me.district_txt = New System.Windows.Forms.TextBox()
        Me.state_txt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Femalerb = New System.Windows.Forms.RadioButton()
        Me.Malerb = New System.Windows.Forms.RadioButton()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.pn_txt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.update_bt = New System.Windows.Forms.Button()
        Me.fullname_txt = New System.Windows.Forms.TextBox()
        Me.cust_id = New System.Windows.Forms.TextBox()
        Me.add_bt = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.delete_bt = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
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
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(145, 112)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 19)
        Me.Label3.TabIndex = 151
        Me.Label3.Text = "Customer Id:"
        '
        'comp_txt
        '
        Me.comp_txt.AutoCompleteCustomSource.AddRange(New String() {"blue dart", "DELHIVERY", "FEDEX", "DHL", "GATI"})
        Me.comp_txt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.comp_txt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.comp_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.comp_txt.Location = New System.Drawing.Point(266, 144)
        Me.comp_txt.Name = "comp_txt"
        Me.comp_txt.Size = New System.Drawing.Size(188, 27)
        Me.comp_txt.TabIndex = 150
        '
        'district_txt
        '
        Me.district_txt.AutoCompleteCustomSource.AddRange(New String() {"Ahmedabad", "Amreli", "Anand", "Bharuch", "Bhavnager", "Botad", "Chhota Udaipur", "Dahod", "Dwarka", "Gandhinagar", "Fir Somnath", "Jamnagar", "Junagadh", "Kheda", "Nasik", "Kutch", "Mahisagar", "Morbi", "Narmada Rajpipla", "Navsari", "Rajkot", "Surat", "Surendranagar", "Tapi", "Vadodara", "Valsad", "Hyderabad"})
        Me.district_txt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.district_txt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.district_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.district_txt.Location = New System.Drawing.Point(662, 143)
        Me.district_txt.Name = "district_txt"
        Me.district_txt.Size = New System.Drawing.Size(188, 27)
        Me.district_txt.TabIndex = 149
        '
        'state_txt
        '
        Me.state_txt.AutoCompleteCustomSource.AddRange(New String() {"Goa", "Gujarat", "Madhya Pradesh", "Maharashtra", "Punjab", "Rajasthan", "Sikkim", "Uttar Pradesh", "Uttarakhand", "West Bengal", "Daman and Diu", "Delhi", "Telangana"})
        Me.state_txt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append
        Me.state_txt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.state_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.state_txt.Location = New System.Drawing.Point(662, 109)
        Me.state_txt.Name = "state_txt"
        Me.state_txt.Size = New System.Drawing.Size(188, 27)
        Me.state_txt.TabIndex = 148
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.Location = New System.Drawing.Point(545, 203)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 19)
        Me.Label7.TabIndex = 147
        Me.Label7.Text = "Phone No:"
        '
        'Femalerb
        '
        Me.Femalerb.AutoSize = True
        Me.Femalerb.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Femalerb.Location = New System.Drawing.Point(715, 172)
        Me.Femalerb.Name = "Femalerb"
        Me.Femalerb.Size = New System.Drawing.Size(72, 23)
        Me.Femalerb.TabIndex = 146
        Me.Femalerb.TabStop = True
        Me.Femalerb.Text = "Female"
        Me.Femalerb.UseVisualStyleBackColor = True
        '
        'Malerb
        '
        Me.Malerb.AutoSize = True
        Me.Malerb.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Malerb.Location = New System.Drawing.Point(647, 170)
        Me.Malerb.Name = "Malerb"
        Me.Malerb.Size = New System.Drawing.Size(57, 23)
        Me.Malerb.TabIndex = 145
        Me.Malerb.TabStop = True
        Me.Malerb.Text = "Male"
        Me.Malerb.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(145, 144)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(107, 38)
        Me.Label11.TabIndex = 144
        Me.Label11.Text = "Company Name" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(if corporate):" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'pn_txt
        '
        Me.pn_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.pn_txt.Location = New System.Drawing.Point(664, 199)
        Me.pn_txt.Name = "pn_txt"
        Me.pn_txt.Size = New System.Drawing.Size(188, 27)
        Me.pn_txt.TabIndex = 143
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(543, 173)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 19)
        Me.Label2.TabIndex = 142
        Me.Label2.Text = "Gender:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(541, 145)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 19)
        Me.Label4.TabIndex = 141
        Me.Label4.Text = "Dictrict"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.Location = New System.Drawing.Point(541, 110)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 19)
        Me.Label5.TabIndex = 140
        Me.Label5.Text = "State:"
        '
        'update_bt
        '
        Me.update_bt.BackColor = System.Drawing.Color.White
        Me.update_bt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.update_bt.Location = New System.Drawing.Point(566, 241)
        Me.update_bt.Name = "update_bt"
        Me.update_bt.Size = New System.Drawing.Size(83, 29)
        Me.update_bt.TabIndex = 139
        Me.update_bt.Text = "UPDATE"
        Me.update_bt.UseVisualStyleBackColor = False
        '
        'fullname_txt
        '
        Me.fullname_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.fullname_txt.Location = New System.Drawing.Point(266, 186)
        Me.fullname_txt.Name = "fullname_txt"
        Me.fullname_txt.Size = New System.Drawing.Size(188, 27)
        Me.fullname_txt.TabIndex = 138
        '
        'cust_id
        '
        Me.cust_id.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.cust_id.Location = New System.Drawing.Point(266, 110)
        Me.cust_id.Name = "cust_id"
        Me.cust_id.Size = New System.Drawing.Size(188, 27)
        Me.cust_id.TabIndex = 137
        '
        'add_bt
        '
        Me.add_bt.BackColor = System.Drawing.Color.White
        Me.add_bt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.add_bt.Location = New System.Drawing.Point(465, 241)
        Me.add_bt.Name = "add_bt"
        Me.add_bt.Size = New System.Drawing.Size(90, 29)
        Me.add_bt.TabIndex = 135
        Me.add_bt.Text = "ADD"
        Me.add_bt.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.Location = New System.Drawing.Point(145, 190)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(75, 19)
        Me.Label6.TabIndex = 134
        Me.Label6.Text = "Full Name:"
        '
        'delete_bt
        '
        Me.delete_bt.BackColor = System.Drawing.Color.White
        Me.delete_bt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold)
        Me.delete_bt.Location = New System.Drawing.Point(660, 241)
        Me.delete_bt.Name = "delete_bt"
        Me.delete_bt.Size = New System.Drawing.Size(83, 29)
        Me.delete_bt.TabIndex = 152
        Me.delete_bt.Text = "DELETE"
        Me.delete_bt.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 276)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1112, 307)
        Me.DataGridView1.TabIndex = 153
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Black
        Me.Button6.Font = New System.Drawing.Font("Calisto MT", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.White
        Me.Button6.Location = New System.Drawing.Point(1016, 24)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(111, 33)
        Me.Button6.TabIndex = 256
        Me.Button6.Text = "Log out"
        Me.Button6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Black
        Me.Button4.Location = New System.Drawing.Point(370, 27)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(177, 34)
        Me.Button4.TabIndex = 255
        Me.Button4.Text = "USER MANAGEMENT"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(553, 27)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(170, 37)
        Me.Button3.TabIndex = 254
        Me.Button3.Text = "CUSTOMERS REPORTS"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.White
        Me.Button2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(229, 29)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(135, 32)
        Me.Button2.TabIndex = 253
        Me.Button2.Text = "DASHBOARD"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Salmon
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(17, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(192, 25)
        Me.Label1.TabIndex = 252
        Me.Label1.Text = "CARGO MANAGEMENT SYSTEM"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Salmon
        Me.Button1.Location = New System.Drawing.Point(-1, -2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(1137, 83)
        Me.Button1.TabIndex = 251
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.White
        Me.Button5.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.Black
        Me.Button5.Location = New System.Drawing.Point(729, 26)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(170, 37)
        Me.Button5.TabIndex = 259
        Me.Button5.Text = "TRACK CARGO"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'USERMANAGEMENT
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
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.delete_bt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.comp_txt)
        Me.Controls.Add(Me.district_txt)
        Me.Controls.Add(Me.state_txt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Femalerb)
        Me.Controls.Add(Me.Malerb)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.pn_txt)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.update_bt)
        Me.Controls.Add(Me.fullname_txt)
        Me.Controls.Add(Me.cust_id)
        Me.Controls.Add(Me.add_bt)
        Me.Controls.Add(Me.Label6)
        Me.Name = "USERMANAGEMENT"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "USERMANAGEMENT"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents comp_txt As System.Windows.Forms.TextBox
    Friend WithEvents district_txt As System.Windows.Forms.TextBox
    Friend WithEvents state_txt As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Femalerb As System.Windows.Forms.RadioButton
    Friend WithEvents Malerb As System.Windows.Forms.RadioButton
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents pn_txt As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents update_bt As System.Windows.Forms.Button
    Friend WithEvents fullname_txt As System.Windows.Forms.TextBox
    Friend WithEvents cust_id As System.Windows.Forms.TextBox
    Friend WithEvents add_bt As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents delete_bt As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
End Class
