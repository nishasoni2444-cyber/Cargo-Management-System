<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TRANSPORTATION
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TRANSPORTATION))
        Me.selectedType = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.num_units = New System.Windows.Forms.TextBox()
        Me.title = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.successlb2 = New System.Windows.Forms.Label()
        Me.Errorlb1 = New System.Windows.Forms.Label()
        Me.back = New System.Windows.Forms.Button()
        Me.lblTotalCost = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cod = New System.Windows.Forms.CheckBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'selectedType
        '
        Me.selectedType.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.selectedType.FormattingEnabled = True
        Me.selectedType.Items.AddRange(New Object() {"Standard Truck", "Feefer Truck", "Flatbed Truck flat", "Tanker Truck", "Freight Train", "Intermodal Train", "Specialized Train"})
        Me.selectedType.Location = New System.Drawing.Point(847, 87)
        Me.selectedType.Name = "selectedType"
        Me.selectedType.Size = New System.Drawing.Size(189, 26)
        Me.selectedType.TabIndex = 124
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(681, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(129, 18)
        Me.Label3.TabIndex = 123
        Me.Label3.Text = "Select Type             :"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.White
        Me.Label11.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(681, 137)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(134, 36)
        Me.Label11.TabIndex = 122
        Me.Label11.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Number of Units       :"
        '
        'num_units
        '
        Me.num_units.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.num_units.Location = New System.Drawing.Point(847, 137)
        Me.num_units.Multiline = True
        Me.num_units.Name = "num_units"
        Me.num_units.Size = New System.Drawing.Size(92, 36)
        Me.num_units.TabIndex = 121
        '
        'title
        '
        Me.title.AutoSize = True
        Me.title.BackColor = System.Drawing.Color.White
        Me.title.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.title.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.title.Location = New System.Drawing.Point(807, 39)
        Me.title.Name = "title"
        Me.title.Size = New System.Drawing.Size(172, 25)
        Me.title.TabIndex = 120
        Me.title.Text = "Transportation  Mode:"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(833, 261)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(123, 29)
        Me.Button1.TabIndex = 125
        Me.Button1.Text = "Calculate Cost"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'successlb2
        '
        Me.successlb2.AutoSize = True
        Me.successlb2.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.successlb2.Location = New System.Drawing.Point(813, 380)
        Me.successlb2.Name = "successlb2"
        Me.successlb2.Size = New System.Drawing.Size(0, 16)
        Me.successlb2.TabIndex = 127
        '
        'Errorlb1
        '
        Me.Errorlb1.AutoSize = True
        Me.Errorlb1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Errorlb1.Location = New System.Drawing.Point(794, 294)
        Me.Errorlb1.Name = "Errorlb1"
        Me.Errorlb1.Size = New System.Drawing.Size(0, 16)
        Me.Errorlb1.TabIndex = 126
        '
        'back
        '
        Me.back.BackColor = System.Drawing.Color.White
        Me.back.BackgroundImage = CType(resources.GetObject("back.BackgroundImage"), System.Drawing.Image)
        Me.back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.back.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.back.Location = New System.Drawing.Point(684, 27)
        Me.back.Name = "back"
        Me.back.Size = New System.Drawing.Size(75, 50)
        Me.back.TabIndex = 129
        Me.back.UseVisualStyleBackColor = False
        '
        'lblTotalCost
        '
        Me.lblTotalCost.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.Location = New System.Drawing.Point(847, 188)
        Me.lblTotalCost.Multiline = True
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.ReadOnly = True
        Me.lblTotalCost.Size = New System.Drawing.Size(92, 39)
        Me.lblTotalCost.TabIndex = 130
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(681, 200)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(136, 18)
        Me.Label1.TabIndex = 131
        Me.Label1.Text = "Total Cost                 :"
        '
        'cod
        '
        Me.cod.AutoSize = True
        Me.cod.BackColor = System.Drawing.Color.White
        Me.cod.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold)
        Me.cod.Location = New System.Drawing.Point(847, 233)
        Me.cod.Name = "cod"
        Me.cod.Size = New System.Drawing.Size(126, 22)
        Me.cod.TabIndex = 132
        Me.cod.Text = "Cash on Delivery"
        Me.cod.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.White
        Me.Button2.BackgroundImage = CType(resources.GetObject("Button2.BackgroundImage"), System.Drawing.Image)
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(1004, 27)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 50)
        Me.Button2.TabIndex = 133
        Me.Button2.UseVisualStyleBackColor = False
        '
        'TRANSPORTATION
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(1136, 589)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.cod)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblTotalCost)
        Me.Controls.Add(Me.back)
        Me.Controls.Add(Me.successlb2)
        Me.Controls.Add(Me.Errorlb1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.selectedType)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.num_units)
        Me.Controls.Add(Me.title)
        Me.Name = "TRANSPORTATION"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TRUCKTRANSPORTATION"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents selectedType As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents num_units As System.Windows.Forms.TextBox
    Friend WithEvents title As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents successlb2 As System.Windows.Forms.Label
    Friend WithEvents Errorlb1 As System.Windows.Forms.Label
    Friend WithEvents back As System.Windows.Forms.Button
    Friend WithEvents lblTotalCost As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cod As System.Windows.Forms.CheckBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
