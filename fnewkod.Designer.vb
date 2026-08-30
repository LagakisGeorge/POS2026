<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fnewkod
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.ono = New System.Windows.Forms.TextBox
        Me.fpa = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lti5 = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button
        Me.barcode = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.tmhma = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.mode = New System.Windows.Forms.ComboBox
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(2, 62)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Περιγραφή"
        '
        'ono
        '
        Me.ono.Location = New System.Drawing.Point(88, 59)
        Me.ono.Margin = New System.Windows.Forms.Padding(2)
        Me.ono.Name = "ono"
        Me.ono.Size = New System.Drawing.Size(325, 20)
        Me.ono.TabIndex = 2
        '
        'fpa
        '
        Me.fpa.Location = New System.Drawing.Point(88, 91)
        Me.fpa.Margin = New System.Windows.Forms.Padding(2)
        Me.fpa.Name = "fpa"
        Me.fpa.Size = New System.Drawing.Size(181, 20)
        Me.fpa.TabIndex = 3
        Me.fpa.Text = "1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(2, 94)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Κατηγορία ΦΠΑ"
        '
        'lti5
        '
        Me.lti5.Location = New System.Drawing.Point(88, 123)
        Me.lti5.Margin = New System.Windows.Forms.Padding(2)
        Me.lti5.Name = "lti5"
        Me.lti5.Size = New System.Drawing.Size(90, 20)
        Me.lti5.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(2, 125)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(28, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Τιμή"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(180, 160)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(87, 25)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "Ενημέρωση"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'barcode
        '
        Me.barcode.Location = New System.Drawing.Point(86, 22)
        Me.barcode.Margin = New System.Windows.Forms.Padding(2)
        Me.barcode.Name = "barcode"
        Me.barcode.Size = New System.Drawing.Size(181, 20)
        Me.barcode.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(0, 25)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Barcode"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(282, 92)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "1=13%   2=24%"
        '
        'tmhma
        '
        Me.tmhma.Location = New System.Drawing.Point(323, 118)
        Me.tmhma.Margin = New System.Windows.Forms.Padding(2)
        Me.tmhma.Name = "tmhma"
        Me.tmhma.Size = New System.Drawing.Size(90, 20)
        Me.tmhma.TabIndex = 11
        Me.tmhma.Text = "1"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(237, 120)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(38, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Τμήμα"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(336, 22)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(0, 13)
        Me.Label7.TabIndex = 12
        '
        'mode
        '
        Me.mode.Enabled = False
        Me.mode.FormattingEnabled = True
        Me.mode.Items.AddRange(New Object() {"1.Νέα Εγγραφή", "2.Διόρθωση Εγγραφής"})
        Me.mode.Location = New System.Drawing.Point(285, 22)
        Me.mode.Name = "mode"
        Me.mode.Size = New System.Drawing.Size(128, 21)
        Me.mode.TabIndex = 13
        Me.mode.Text = "1"
        '
        'fnewkod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 189)
        Me.Controls.Add(Me.mode)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.tmhma)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.barcode)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lti5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.fpa)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ono)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "fnewkod"
        Me.Text = "Αλλαγή Κουμπιού"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ono As System.Windows.Forms.TextBox
    Friend WithEvents fpa As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lti5 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents barcode As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents tmhma As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents mode As System.Windows.Forms.ComboBox
End Class
