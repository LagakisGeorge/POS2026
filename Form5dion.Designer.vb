<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FORM5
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FORM5))
        Me.ono = New System.Windows.Forms.Label
        Me.timm = New System.Windows.Forms.Label
        Me.SYN = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'ono
        '
        Me.ono.BackColor = System.Drawing.Color.Transparent
        Me.ono.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me.ono.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ono.Location = New System.Drawing.Point(12, -1)
        Me.ono.Name = "ono"
        Me.ono.Size = New System.Drawing.Size(506, 43)
        Me.ono.TabIndex = 0
        '
        'timm
        '
        Me.timm.BackColor = System.Drawing.Color.Transparent
        Me.timm.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me.timm.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.timm.Location = New System.Drawing.Point(12, 45)
        Me.timm.Name = "timm"
        Me.timm.Size = New System.Drawing.Size(205, 44)
        Me.timm.TabIndex = 1
        '
        'SYN
        '
        Me.SYN.BackColor = System.Drawing.Color.Transparent
        Me.SYN.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me.SYN.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.SYN.Location = New System.Drawing.Point(364, 42)
        Me.SYN.Name = "SYN"
        Me.SYN.Size = New System.Drawing.Size(325, 44)
        Me.SYN.TabIndex = 2
        '
        'FORM5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Blue
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(928, 338)
        Me.ControlBox = False
        Me.Controls.Add(Me.SYN)
        Me.Controls.Add(Me.timm)
        Me.Controls.Add(Me.ono)
        Me.DoubleBuffered = True
        Me.Name = "FORM5"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Toys-shop"
        Me.TransparencyKey = System.Drawing.Color.Maroon
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ono As System.Windows.Forms.Label
    Friend WithEvents timm As System.Windows.Forms.Label
    Friend WithEvents SYN As System.Windows.Forms.Label
End Class
