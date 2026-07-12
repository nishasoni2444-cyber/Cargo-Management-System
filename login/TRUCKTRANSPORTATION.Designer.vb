<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TRUCKTRANSPORTATION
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TRUCKTRANSPORTATION))
        Me.basecost_txt = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.num_units = New System.Windows.Forms.TextBox()
        Me.title = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.successlb2 = New System.Windows.Forms.Label()
        Me.Errorlb1 = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.back = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'basecost_txt
        '
        Me.basecost_txt.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.basecost_txt.FormattingEnabled = True
        Me.basecost_txt.Items.AddRange(New Object() {"Standard Truck", "Feefer Truck", "Flatbed Truck flat", "Tanker Truck", "Curtain-Side Truck"})
        Me.basecost_txt.Location = New System.Drawing.Point(847, 87)
        Me.basecost_txt.Name = "basecost_txt"
        Me.basecost_txt.Size = New System.Drawing.Size(189, 26)
        Me.basecost_txt.TabIndex = 124
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(681, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(136, 18)
        Me.Label3.TabIndex = 123
        Me.Label3.Text = "Select Truck             :"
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
        Me.num_units.Size = New System.Drawing.Size(92, 45)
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
        Me.title.Size = New System.Drawing.Size(168, 25)
        Me.title.TabIndex = 120
        Me.title.Text = "Truck Transportation:"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(832, 206)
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
        'lblTotalCost
        '
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.Font = New System.Drawing.Font("Bahnschrift SemiCondensed", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.Location = New System.Drawing.Point(693, 260)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(0, 16)
        Me.lblTotalCost.TabIndex = 128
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
        'TRUCKTRANSPORTATION
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(1136, 589)
        Me.Controls.Add(Me.back)
        Me.Controls.Add(Me.lblTotalCost)
        Me.Controls.Add(Me.successlb2)
        Me.Controls.Add(Me.Errorlb1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.basecost_txt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.num_units)
        Me.Controls.Add(Me.title)
        Me.Name = "TRUCKTRANSPORTATION"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TRUCKTRANSPORTATION"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents basecost_txt As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents num_units As System.Windows.Forms.TextBox
    Friend WithEvents title As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents successlb2 As System.Windows.Forms.Label
    Friend WithEvents Errorlb1 As System.Windows.Forms.Label
    Friend WithEvents lblTotalCost As System.Windows.Forms.Label
    Friend WithEvents back As System.Windows.Forms.Button
End Class
