<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Me.timm = New System.Windows.Forms.Label
        Me.ono = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'timm
        '
        Me.timm.BackColor = System.Drawing.Color.Transparent
        Me.timm.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me.timm.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.timm.Location = New System.Drawing.Point(2, 46)
        Me.timm.Name = "timm"
        Me.timm.Size = New System.Drawing.Size(205, 44)
        Me.timm.TabIndex = 3
        '
        'ono
        '
        Me.ono.BackColor = System.Drawing.Color.Transparent
        Me.ono.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me.ono.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ono.Location = New System.Drawing.Point(2, 0)
        Me.ono.Name = "ono"
        Me.ono.Size = New System.Drawing.Size(506, 43)
        Me.ono.TabIndex = 2
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(739, 434)
        Me.Controls.Add(Me.timm)
        Me.Controls.Add(Me.ono)
        Me.Name = "Form6"
        Me.Text = "Form6"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents timm As System.Windows.Forms.Label
    Friend WithEvents ono As System.Windows.Forms.Label
End Class
