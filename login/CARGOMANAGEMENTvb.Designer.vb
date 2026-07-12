<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CARGOMANAGEMENTvb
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
        Me.rb_bagged = New System.Windows.Forms.RadioButton()
        Me.rb_palletizing = New System.Windows.Forms.RadioButton()
        Me.cb_steel = New System.Windows.Forms.RadioButton()
        Me.rb_wooden = New System.Windows.Forms.RadioButton()
        Me.rb_plastic = New System.Windows.Forms.RadioButton()
        Me.rb_baled = New System.Windows.Forms.RadioButton()
        Me.rb_card = New System.Windows.Forms.RadioButton()
        Me.rb_containers = New System.Windows.Forms.RadioButton()
        Me.packaging = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.weight_txt = New System.Windows.Forms.TextBox()
        Me.type = New System.Windows.Forms.ComboBox()
        Me.Dec = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.quan = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.delete_bt = New System.Windows.Forms.Button()
        Me.update_bt = New System.Windows.Forms.Button()
        Me.add_bt = New System.Windows.Forms.Button()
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
        'rb_bagged
        '
        Me.rb_bagged.AutoSize = True
        Me.rb_bagged.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_bagged.Location = New System.Drawing.Point(998, 221)
        Me.rb_bagged.Name = "rb_bagged"
        Me.rb_bagged.Size = New System.Drawing.Size(108, 22)
        Me.rb_bagged.TabIndex = 217
        Me.rb_bagged.TabStop = True
        Me.rb_bagged.Text = "Bagged Cargo"
        Me.rb_bagged.UseVisualStyleBackColor = True
        '
        'rb_palletizing
        '
        Me.rb_palletizing.AutoSize = True
        Me.rb_palletizing.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_palletizing.Location = New System.Drawing.Point(998, 249)
        Me.rb_palletizing.Name = "rb_palletizing"
        Me.rb_palletizing.Size = New System.Drawing.Size(125, 22)
        Me.rb_palletizing.TabIndex = 216
        Me.rb_palletizing.TabStop = True
        Me.rb_palletizing.Text = "Palletizing Cargo"
        Me.rb_palletizing.UseVisualStyleBackColor = True
        '
        'cb_steel
        '
        Me.cb_steel.AutoSize = True
        Me.cb_steel.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_steel.Location = New System.Drawing.Point(998, 193)
        Me.cb_steel.Name = "cb_steel"
        Me.cb_steel.Size = New System.Drawing.Size(106, 22)
        Me.cb_steel.TabIndex = 215
        Me.cb_steel.TabStop = True
        Me.cb_steel.Text = "Steels Drums"
        Me.cb_steel.UseVisualStyleBackColor = True
        '
        'rb_wooden
        '
        Me.rb_wooden.AutoSize = True
        Me.rb_wooden.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_wooden.Location = New System.Drawing.Point(778, 199)
        Me.rb_wooden.Name = "rb_wooden"
        Me.rb_wooden.Size = New System.Drawing.Size(183, 22)
        Me.rb_wooden.TabIndex = 214
        Me.rb_wooden.TabStop = True
        Me.rb_wooden.Text = "Wooden Creates and Class"
        Me.rb_wooden.UseVisualStyleBackColor = True
        '
        'rb_plastic
        '
        Me.rb_plastic.AutoSize = True
        Me.rb_plastic.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_plastic.Location = New System.Drawing.Point(778, 227)
        Me.rb_plastic.Name = "rb_plastic"
        Me.rb_plastic.Size = New System.Drawing.Size(133, 22)
        Me.rb_plastic.TabIndex = 213
        Me.rb_plastic.TabStop = True
        Me.rb_plastic.Text = "Plastic Containers"
        Me.rb_plastic.UseVisualStyleBackColor = True
        '
        'rb_baled
        '
        Me.rb_baled.AutoSize = True
        Me.rb_baled.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_baled.Location = New System.Drawing.Point(778, 249)
        Me.rb_baled.Name = "rb_baled"
        Me.rb_baled.Size = New System.Drawing.Size(98, 22)
        Me.rb_baled.TabIndex = 212
        Me.rb_baled.TabStop = True
        Me.rb_baled.Text = "Baled Cargo"
        Me.rb_baled.UseVisualStyleBackColor = True
        '
        'rb_card
        '
        Me.rb_card.AutoSize = True
        Me.rb_card.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_card.Location = New System.Drawing.Point(998, 167)
        Me.rb_card.Name = "rb_card"
        Me.rb_card.Size = New System.Drawing.Size(129, 22)
        Me.rb_card.TabIndex = 211
        Me.rb_card.TabStop = True
        Me.rb_card.Text = "CardBorad Boxes"
        Me.rb_card.UseVisualStyleBackColor = True
        '
        'rb_containers
        '
        Me.rb_containers.AutoSize = True
        Me.rb_containers.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_containers.Location = New System.Drawing.Point(778, 171)
        Me.rb_containers.Name = "rb_containers"
        Me.rb_containers.Size = New System.Drawing.Size(89, 22)
        Me.rb_containers.TabIndex = 210
        Me.rb_containers.TabStop = True
        Me.rb_containers.Text = "Containers"
        Me.rb_containers.UseVisualStyleBackColor = True
        '
        'packaging
        '
        Me.packaging.AutoSize = True
        Me.packaging.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.packaging.Location = New System.Drawing.Point(858, 122)
        Me.packaging.Name = "packaging"
        Me.packaging.Size = New System.Drawing.Size(172, 18)
        Me.packaging.TabIndex = 209
        Me.packaging.Text = "Type of Packaging    :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(473, 233)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(167, 18)
        Me.Label7.TabIndex = 208
        Me.Label7.Text = " (Total weight of The Cargo)"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(123, 223)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(199, 18)
        Me.Label5.TabIndex = 207
        Me.Label5.Text = " (Number of Items or Packages.)"
        '
        'weight_txt
        '
        Me.weight_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.weight_txt.Location = New System.Drawing.Point(532, 193)
        Me.weight_txt.Multiline = True
        Me.weight_txt.Name = "weight_txt"
        Me.weight_txt.Size = New System.Drawing.Size(77, 33)
        Me.weight_txt.TabIndex = 206
        '
        'type
        '
        Me.type.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.type.FormattingEnabled = True
        Me.type.Items.AddRange(New Object() {"General Cargo", "Dangerous Cargo", "Sensitive Cargo", "Oversize Cargo", "Break bulk Cargo", "Live Animals", "others"})
        Me.type.Location = New System.Drawing.Point(181, 139)
        Me.type.Name = "type"
        Me.type.Size = New System.Drawing.Size(188, 22)
        Me.type.TabIndex = 205
        '
        'Dec
        '
        Me.Dec.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Dec.FormattingEnabled = True
        Me.Dec.Items.AddRange(New Object() {"Piplines(oil and Gas)Transport", "Shipping of Food Stuff", "Transportation of Livestock and Animals", "Furniture and Furniture parts", "Metals", "Shipping of Machinery,Equipment and Factory parts", "Shippin cars and others Vahicles"})
        Me.Dec.Location = New System.Drawing.Point(180, 101)
        Me.Dec.Name = "Dec"
        Me.Dec.Size = New System.Drawing.Size(294, 22)
        Me.Dec.TabIndex = 204
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(359, 193)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(153, 18)
        Me.Label6.TabIndex = 203
        Me.Label6.Text = "Weight                          :"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(21, 101)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(151, 18)
        Me.Label8.TabIndex = 202
        Me.Label8.Text = "Description of Cargo     :"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(22, 192)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(153, 18)
        Me.Label9.TabIndex = 201
        Me.Label9.Text = "Quantity                        :"
        '
        'quan
        '
        Me.quan.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quan.Location = New System.Drawing.Point(181, 185)
        Me.quan.Multiline = True
        Me.quan.Name = "quan"
        Me.quan.Size = New System.Drawing.Size(77, 33)
        Me.quan.TabIndex = 200
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(22, 139)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(150, 18)
        Me.Label10.TabIndex = 199
        Me.Label10.Text = "Type of Cargo               :"
        '
        'delete_bt
        '
        Me.delete_bt.BackColor = System.Drawing.Color.White
        Me.delete_bt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.delete_bt.Location = New System.Drawing.Point(580, 273)
        Me.delete_bt.Name = "delete_bt"
        Me.delete_bt.Size = New System.Drawing.Size(88, 29)
        Me.delete_bt.TabIndex = 221
        Me.delete_bt.Text = "DELETE"
        Me.delete_bt.UseVisualStyleBackColor = False
        '
        'update_bt
        '
        Me.update_bt.BackColor = System.Drawing.Color.White
        Me.update_bt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.update_bt.Location = New System.Drawing.Point(486, 273)
        Me.update_bt.Name = "update_bt"
        Me.update_bt.Size = New System.Drawing.Size(88, 29)
        Me.update_bt.TabIndex = 220
        Me.update_bt.Text = "UPDATE"
        Me.update_bt.UseVisualStyleBackColor = False
        '
        'add_bt
        '
        Me.add_bt.BackColor = System.Drawing.Color.White
        Me.add_bt.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.add_bt.Location = New System.Drawing.Point(385, 273)
        Me.add_bt.Name = "add_bt"
        Me.add_bt.Size = New System.Drawing.Size(95, 29)
        Me.add_bt.TabIndex = 219
        Me.add_bt.Text = "ADD"
        Me.add_bt.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowDrop = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(16, 324)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1108, 252)
        Me.DataGridView1.TabIndex = 222
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Black
        Me.Button6.Font = New System.Drawing.Font("Calisto MT", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.White
        Me.Button6.Location = New System.Drawing.Point(1015, 23)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(111, 33)
        Me.Button6.TabIndex = 244
        Me.Button6.Text = "Log out"
        Me.Button6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.White
        Me.Button4.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Black
        Me.Button4.Location = New System.Drawing.Point(369, 26)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(177, 34)
        Me.Button4.TabIndex = 243
        Me.Button4.Text = "USER MANAGEMENT"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.White
        Me.Button3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(552, 26)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(170, 37)
        Me.Button3.TabIndex = 242
        Me.Button3.Text = "CUSTOMERS REPORTS"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.White
        Me.Button2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Black
        Me.Button2.Location = New System.Drawing.Point(228, 28)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(135, 32)
        Me.Button2.TabIndex = 241
        Me.Button2.Text = "DASHBOARD"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Salmon
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift Condensed", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(192, 25)
        Me.Label1.TabIndex = 240
        Me.Label1.Text = "CARGO MANAGEMENT SYSTEM"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Salmon
        Me.Button1.Location = New System.Drawing.Point(-2, -3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(1140, 83)
        Me.Button1.TabIndex = 239
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.White
        Me.Button5.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.Black
        Me.Button5.Location = New System.Drawing.Point(728, 25)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(170, 37)
        Me.Button5.TabIndex = 259
        Me.Button5.Text = "TRACK CARGO"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'CARGOMANAGEMENTvb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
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
        Me.Controls.Add(Me.update_bt)
        Me.Controls.Add(Me.add_bt)
        Me.Controls.Add(Me.rb_bagged)
        Me.Controls.Add(Me.rb_palletizing)
        Me.Controls.Add(Me.cb_steel)
        Me.Controls.Add(Me.rb_wooden)
        Me.Controls.Add(Me.rb_plastic)
        Me.Controls.Add(Me.rb_baled)
        Me.Controls.Add(Me.rb_card)
        Me.Controls.Add(Me.rb_containers)
        Me.Controls.Add(Me.packaging)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.weight_txt)
        Me.Controls.Add(Me.type)
        Me.Controls.Add(Me.Dec)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.quan)
        Me.Controls.Add(Me.Label10)
        Me.Name = "CARGOMANAGEMENTvb"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CARGOMANAGEMENTvb"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents rb_bagged As System.Windows.Forms.RadioButton
    Friend WithEvents rb_palletizing As System.Windows.Forms.RadioButton
    Friend WithEvents cb_steel As System.Windows.Forms.RadioButton
    Friend WithEvents rb_wooden As System.Windows.Forms.RadioButton
    Friend WithEvents rb_plastic As System.Windows.Forms.RadioButton
    Friend WithEvents rb_baled As System.Windows.Forms.RadioButton
    Friend WithEvents rb_card As System.Windows.Forms.RadioButton
    Friend WithEvents rb_containers As System.Windows.Forms.RadioButton
    Friend WithEvents packaging As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents weight_txt As System.Windows.Forms.TextBox
    Friend WithEvents type As System.Windows.Forms.ComboBox
    Friend WithEvents Dec As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents quan As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents delete_bt As System.Windows.Forms.Button
    Friend WithEvents update_bt As System.Windows.Forms.Button
    Friend WithEvents add_bt As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
End Class
