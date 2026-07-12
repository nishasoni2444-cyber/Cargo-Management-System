<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class shipment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(shipment))
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.pickup_txt = New System.Windows.Forms.TextBox()
        Me.title = New System.Windows.Forms.Label()
        Me.submit_btn = New System.Windows.Forms.Button()
        Me.Errorlb1 = New System.Windows.Forms.Label()
        Me.successlb2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.derivery_txt = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.back = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cb_shipmenttype = New System.Windows.Forms.ComboBox()
        Me.cust = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(374, 193)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(155, 18)
        Me.Label11.TabIndex = 98
        Me.Label11.Text = "Pickup Location             :"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.MintCream
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(593, 455)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(101, 29)
        Me.Button3.TabIndex = 92
        Me.Button3.Text = "Cancel"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'pickup_txt
        '
        Me.pickup_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pickup_txt.Location = New System.Drawing.Point(545, 190)
        Me.pickup_txt.Multiline = True
        Me.pickup_txt.Name = "pickup_txt"
        Me.pickup_txt.Size = New System.Drawing.Size(251, 77)
        Me.pickup_txt.TabIndex = 90
        '
        'title
        '
        Me.title.AutoSize = True
        Me.title.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.title.Location = New System.Drawing.Point(499, 40)
        Me.title.Name = "title"
        Me.title.Size = New System.Drawing.Size(139, 23)
        Me.title.TabIndex = 89
        Me.title.Text = "Shipment Details:"
        '
        'submit_btn
        '
        Me.submit_btn.BackColor = System.Drawing.Color.MintCream
        Me.submit_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.submit_btn.Location = New System.Drawing.Point(449, 455)
        Me.submit_btn.Name = "submit_btn"
        Me.submit_btn.Size = New System.Drawing.Size(99, 29)
        Me.submit_btn.TabIndex = 88
        Me.submit_btn.Text = "Submit"
        Me.submit_btn.UseVisualStyleBackColor = False
        '
        'Errorlb1
        '
        Me.Errorlb1.AutoSize = True
        Me.Errorlb1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Errorlb1.Location = New System.Drawing.Point(638, 556)
        Me.Errorlb1.Name = "Errorlb1"
        Me.Errorlb1.Size = New System.Drawing.Size(0, 13)
        Me.Errorlb1.TabIndex = 107
        '
        'successlb2
        '
        Me.successlb2.AutoSize = True
        Me.successlb2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.successlb2.Location = New System.Drawing.Point(153, 556)
        Me.successlb2.Name = "successlb2"
        Me.successlb2.Size = New System.Drawing.Size(0, 13)
        Me.successlb2.TabIndex = 108
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(375, 283)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(152, 18)
        Me.Label1.TabIndex = 110
        Me.Label1.Text = "Delivery Location          :"
        '
        'derivery_txt
        '
        Me.derivery_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.derivery_txt.Location = New System.Drawing.Point(545, 283)
        Me.derivery_txt.Multiline = True
        Me.derivery_txt.Name = "derivery_txt"
        Me.derivery_txt.Size = New System.Drawing.Size(251, 75)
        Me.derivery_txt.TabIndex = 109
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Location = New System.Drawing.Point(545, 367)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(200, 26)
        Me.DateTimePicker1.TabIndex = 113
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(380, 367)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(149, 18)
        Me.Label2.TabIndex = 114
        Me.Label2.Text = "Date                            :"
        '
        'back
        '
        Me.back.BackColor = System.Drawing.Color.White
        Me.back.BackgroundImage = CType(resources.GetObject("back.BackgroundImage"), System.Drawing.Image)
        Me.back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.back.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.back.Location = New System.Drawing.Point(292, 483)
        Me.back.Name = "back"
        Me.back.Size = New System.Drawing.Size(75, 50)
        Me.back.TabIndex = 116
        Me.back.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), System.Drawing.Image)
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(740, 483)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 50)
        Me.Button1.TabIndex = 117
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(379, 140)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(150, 18)
        Me.Label3.TabIndex = 118
        Me.Label3.Text = "Shipment Type              :"
        '
        'cb_shipmenttype
        '
        Me.cb_shipmenttype.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_shipmenttype.FormattingEnabled = True
        Me.cb_shipmenttype.Items.AddRange(New Object() {"Branch-Branch", "Branch-Address", "Address-Address"})
        Me.cb_shipmenttype.Location = New System.Drawing.Point(545, 140)
        Me.cb_shipmenttype.Name = "cb_shipmenttype"
        Me.cb_shipmenttype.Size = New System.Drawing.Size(151, 26)
        Me.cb_shipmenttype.TabIndex = 119
        '
        'cust
        '
        Me.cust.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cust.Location = New System.Drawing.Point(545, 91)
        Me.cust.Multiline = True
        Me.cust.Name = "cust"
        Me.cust.Size = New System.Drawing.Size(100, 32)
        Me.cust.TabIndex = 155
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(380, 94)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(148, 18)
        Me.Label13.TabIndex = 156
        Me.Label13.Text = "Shipment ID                 :"
        '
        'shipment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(1136, 589)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.cust)
        Me.Controls.Add(Me.cb_shipmenttype)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.back)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.derivery_txt)
        Me.Controls.Add(Me.successlb2)
        Me.Controls.Add(Me.Errorlb1)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.pickup_txt)
        Me.Controls.Add(Me.title)
        Me.Controls.Add(Me.submit_btn)
        Me.Name = "shipment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "customerdetails"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents pickup_txt As System.Windows.Forms.TextBox
    Friend WithEvents title As System.Windows.Forms.Label
    Friend WithEvents submit_btn As System.Windows.Forms.Button
    Friend WithEvents Errorlb1 As System.Windows.Forms.Label
    Friend WithEvents successlb2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents derivery_txt As System.Windows.Forms.TextBox
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents back As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cb_shipmenttype As System.Windows.Forms.ComboBox
    Friend WithEvents cust As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
End Class
