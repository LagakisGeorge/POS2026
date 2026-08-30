<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Button1 = New System.Windows.Forms.Button
        Me.Button2 = New System.Windows.Forms.Button
        Me.Button3 = New System.Windows.Forms.Button
        Me.Button4 = New System.Windows.Forms.Button
        Me.Button5 = New System.Windows.Forms.Button
        Me.Button6 = New System.Windows.Forms.Button
        Me.new_btn = New System.Windows.Forms.Button
        Me.delete_btn = New System.Windows.Forms.Button
        Me.save_btn = New System.Windows.Forms.Button
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 32)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(958, 332)
        Me.DataGridView1.TabIndex = 0
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(152, 480)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(147, 41)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "show"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(149, 519)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(150, 28)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "ΦΙΛΤΡΟ"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(12, 370)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(159, 19)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "ΤΑΞΙΝΟΜΗΣΗ"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(305, 520)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(111, 27)
        Me.Button4.TabIndex = 4
        Me.Button4.Text = "aDD CHECK"
        Me.Button4.UseVisualStyleBackColor = True
        Me.Button4.Visible = False
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(615, 499)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(150, 23)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "EXPORT TO EXCEL"
        Me.Button5.UseVisualStyleBackColor = True
        Me.Button5.Visible = False
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(615, 519)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(159, 21)
        Me.Button6.TabIndex = 6
        Me.Button6.Text = "Import from Excel"
        Me.Button6.UseVisualStyleBackColor = True
        Me.Button6.Visible = False
        '
        'new_btn
        '
        Me.new_btn.Location = New System.Drawing.Point(459, 502)
        Me.new_btn.Name = "new_btn"
        Me.new_btn.Size = New System.Drawing.Size(139, 20)
        Me.new_btn.TabIndex = 7
        Me.new_btn.Text = "new"
        Me.new_btn.UseVisualStyleBackColor = True
        Me.new_btn.Visible = False
        '
        'delete_btn
        '
        Me.delete_btn.Location = New System.Drawing.Point(308, 502)
        Me.delete_btn.Name = "delete_btn"
        Me.delete_btn.Size = New System.Drawing.Size(105, 19)
        Me.delete_btn.TabIndex = 8
        Me.delete_btn.Text = "delete_btn"
        Me.delete_btn.UseVisualStyleBackColor = True
        Me.delete_btn.Visible = False
        '
        'save_btn
        '
        Me.save_btn.Location = New System.Drawing.Point(177, 370)
        Me.save_btn.Name = "save_btn"
        Me.save_btn.Size = New System.Drawing.Size(166, 19)
        Me.save_btn.TabIndex = 9
        Me.save_btn.Text = "Αποθήκευση"
        Me.save_btn.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(993, 400)
        Me.Controls.Add(Me.save_btn)
        Me.Controls.Add(Me.delete_btn)
        Me.Controls.Add(Me.new_btn)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents new_btn As System.Windows.Forms.Button
    Friend WithEvents delete_btn As System.Windows.Forms.Button
    Friend WithEvents save_btn As System.Windows.Forms.Button
End Class
