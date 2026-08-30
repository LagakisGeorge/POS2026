<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class Form1
#Region "Windows Form Designer generated code "
	<System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
		MyBase.New()
		'This call is required by the Windows Form Designer.
		InitializeComponent()
	End Sub
	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
		If Disposing Then
			If Not components Is Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(Disposing)
	End Sub
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public ToolTip1 As System.Windows.Forms.ToolTip
	Public WithEvents DATA1 As VB6.ADODC
	Public WithEvents Command6 As System.Windows.Forms.Button
	Public WithEvents Command5 As System.Windows.Forms.Button
	Public WithEvents EGGTIM As VB6.ADODC
	Public WithEvents Command4 As System.Windows.Forms.Button
	Public WithEvents Command3 As System.Windows.Forms.Button
	Public WithEvents Command2 As System.Windows.Forms.Button
	Public WithEvents Command1 As System.Windows.Forms.Button
	Public WithEvents DIATAKTOLD As System.Windows.Forms.Label
	Public WithEvents Timer1 As System.Windows.Forms.Timer
	Public WithEvents _ajia_5 As System.Windows.Forms.TextBox
	Public WithEvents _poso_5 As System.Windows.Forms.TextBox
	Public WithEvents _ajia_4 As System.Windows.Forms.TextBox
	Public WithEvents _timm_4 As System.Windows.Forms.TextBox
	Public WithEvents _onoma_4 As System.Windows.Forms.TextBox
	Public WithEvents _kode_4 As System.Windows.Forms.TextBox
	Public WithEvents _poso_4 As System.Windows.Forms.TextBox
	Public WithEvents _ajia_3 As System.Windows.Forms.TextBox
	Public WithEvents _timm_3 As System.Windows.Forms.TextBox
	Public WithEvents _onoma_3 As System.Windows.Forms.TextBox
	Public WithEvents _kode_3 As System.Windows.Forms.TextBox
	Public WithEvents _poso_3 As System.Windows.Forms.TextBox
	Public WithEvents _ajia_2 As System.Windows.Forms.TextBox
	Public WithEvents _timm_2 As System.Windows.Forms.TextBox
	Public WithEvents _onoma_2 As System.Windows.Forms.TextBox
	Public WithEvents _kode_2 As System.Windows.Forms.TextBox
	Public WithEvents _poso_2 As System.Windows.Forms.TextBox
	Public WithEvents _ajia_1 As System.Windows.Forms.TextBox
	Public WithEvents _timm_1 As System.Windows.Forms.TextBox
	Public WithEvents _onoma_1 As System.Windows.Forms.TextBox
	Public WithEvents _kode_1 As System.Windows.Forms.TextBox
	Public WithEvents _poso_1 As System.Windows.Forms.TextBox
	Public WithEvents _ajia_0 As System.Windows.Forms.TextBox
	Public WithEvents _timm_0 As System.Windows.Forms.TextBox
	Public WithEvents _onoma_0 As System.Windows.Forms.TextBox
	Public WithEvents _kode_0 As System.Windows.Forms.TextBox
	Public WithEvents _poso_0 As System.Windows.Forms.TextBox
	Public WithEvents Data1OLD As System.Windows.Forms.Label
	Public WithEvents scanner As AxMSCommLib.AxMSComm
	Public WithEvents MSComm1 As AxMSCommLib.AxMSComm
	Public WithEvents sxolia As System.Windows.Forms.Label
	Public WithEvents Z As System.Windows.Forms.Label
	Public WithEvents Label7 As System.Windows.Forms.Label
	Public WithEvents Label6 As System.Windows.Forms.Label
	Public WithEvents Line1 As Microsoft.VisualBasic.PowerPacks.LineShape
	Public WithEvents Label5 As System.Windows.Forms.Label
	Public WithEvents Label4 As System.Windows.Forms.Label
	Public WithEvents Label3 As System.Windows.Forms.Label
	Public WithEvents Label2 As System.Windows.Forms.Label
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents ajia As Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray
	Public WithEvents kode As Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray
	Public WithEvents onoma As Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray
	Public WithEvents poso As Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray
	Public WithEvents timm As Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray
	Public WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer
        Me.Line1 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.DATA1 = New Microsoft.VisualBasic.Compatibility.VB6.ADODC
        Me.Command6 = New System.Windows.Forms.Button
        Me.Command5 = New System.Windows.Forms.Button
        Me.EGGTIM = New Microsoft.VisualBasic.Compatibility.VB6.ADODC
        Me.Command4 = New System.Windows.Forms.Button
        Me.Command3 = New System.Windows.Forms.Button
        Me.Command2 = New System.Windows.Forms.Button
        Me.Command1 = New System.Windows.Forms.Button
        Me.DIATAKTOLD = New System.Windows.Forms.Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me._ajia_5 = New System.Windows.Forms.TextBox
        Me._poso_5 = New System.Windows.Forms.TextBox
        Me._ajia_4 = New System.Windows.Forms.TextBox
        Me._timm_4 = New System.Windows.Forms.TextBox
        Me._onoma_4 = New System.Windows.Forms.TextBox
        Me._kode_4 = New System.Windows.Forms.TextBox
        Me._poso_4 = New System.Windows.Forms.TextBox
        Me._ajia_3 = New System.Windows.Forms.TextBox
        Me._timm_3 = New System.Windows.Forms.TextBox
        Me._onoma_3 = New System.Windows.Forms.TextBox
        Me._kode_3 = New System.Windows.Forms.TextBox
        Me._poso_3 = New System.Windows.Forms.TextBox
        Me._ajia_2 = New System.Windows.Forms.TextBox
        Me._timm_2 = New System.Windows.Forms.TextBox
        Me._onoma_2 = New System.Windows.Forms.TextBox
        Me._kode_2 = New System.Windows.Forms.TextBox
        Me._poso_2 = New System.Windows.Forms.TextBox
        Me._ajia_1 = New System.Windows.Forms.TextBox
        Me._timm_1 = New System.Windows.Forms.TextBox
        Me._onoma_1 = New System.Windows.Forms.TextBox
        Me._kode_1 = New System.Windows.Forms.TextBox
        Me._poso_1 = New System.Windows.Forms.TextBox
        Me._ajia_0 = New System.Windows.Forms.TextBox
        Me._timm_0 = New System.Windows.Forms.TextBox
        Me._onoma_0 = New System.Windows.Forms.TextBox
        Me._kode_0 = New System.Windows.Forms.TextBox
        Me._poso_0 = New System.Windows.Forms.TextBox
        Me.Data1OLD = New System.Windows.Forms.Label
        Me.scanner = New AxMSCommLib.AxMSComm
        Me.MSComm1 = New AxMSCommLib.AxMSComm
        Me.sxolia = New System.Windows.Forms.Label
        Me.Z = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.ajia = New Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(Me.components)
        Me.kode = New Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(Me.components)
        Me.onoma = New Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(Me.components)
        Me.poso = New Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(Me.components)
        Me.timm = New Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(Me.components)
        CType(Me.scanner, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MSComm1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ajia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.kode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.onoma, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.poso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.timm, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.Line1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(1149, 724)
        Me.ShapeContainer1.TabIndex = 47
        Me.ShapeContainer1.TabStop = False
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.SystemColors.WindowText
        Me.Line1.BorderWidth = 3
        Me.Line1.Name = "Line1"
        Me.Line1.X1 = 0
        Me.Line1.X2 = 840
        Me.Line1.Y1 = 360
        Me.Line1.Y2 = 360
        '
        'DATA1
        '
        Me.DATA1.BackColor = System.Drawing.SystemColors.Window
        Me.DATA1.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst
        Me.DATA1.CommandTimeout = 0
        Me.DATA1.CommandType = ADODB.CommandTypeEnum.adCmdUnknown
        Me.DATA1.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\TAMEIA\EIDH.MDB;Persist Security " & _
            "Info=False"
        Me.DATA1.CursorLocation = ADODB.CursorLocationEnum.adUseClient
        Me.DATA1.CursorType = ADODB.CursorTypeEnum.adOpenStatic
        Me.DATA1.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast
        Me.DATA1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.DATA1.Location = New System.Drawing.Point(876, 608)
        Me.DATA1.LockType = ADODB.LockTypeEnum.adLockOptimistic
        Me.DATA1.Mode = ADODB.ConnectModeEnum.adModeUnknown
        Me.DATA1.Name = "DATA1"
        Me.DATA1.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal
        Me.DATA1.Size = New System.Drawing.Size(149, 26)
        Me.DATA1.TabIndex = 0
        Me.DATA1.Text = "DATA1"
        '
        'Command6
        '
        Me.Command6.BackColor = System.Drawing.SystemColors.Control
        Me.Command6.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command6.Location = New System.Drawing.Point(888, 316)
        Me.Command6.Name = "Command6"
        Me.Command6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command6.Size = New System.Drawing.Size(83, 32)
        Me.Command6.TabIndex = 41
        Me.Command6.Text = "Command6"
        Me.Command6.UseVisualStyleBackColor = False
        '
        'Command5
        '
        Me.Command5.BackColor = System.Drawing.SystemColors.Control
        Me.Command5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command5.Location = New System.Drawing.Point(390, 370)
        Me.Command5.Name = "Command5"
        Me.Command5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command5.Size = New System.Drawing.Size(202, 52)
        Me.Command5.TabIndex = 38
        Me.Command5.Text = "Μετρητά"
        Me.Command5.UseVisualStyleBackColor = False
        '
        'EGGTIM
        '
        Me.EGGTIM.BackColor = System.Drawing.SystemColors.Window
        Me.EGGTIM.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst
        Me.EGGTIM.CommandTimeout = 0
        Me.EGGTIM.CommandType = ADODB.CommandTypeEnum.adCmdUnknown
        Me.EGGTIM.ConnectionString = Nothing
        Me.EGGTIM.CursorLocation = ADODB.CursorLocationEnum.adUseClient
        Me.EGGTIM.CursorType = ADODB.CursorTypeEnum.adOpenStatic
        Me.EGGTIM.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast
        Me.EGGTIM.ForeColor = System.Drawing.SystemColors.WindowText
        Me.EGGTIM.Location = New System.Drawing.Point(300, 620)
        Me.EGGTIM.LockType = ADODB.LockTypeEnum.adLockOptimistic
        Me.EGGTIM.Mode = ADODB.ConnectModeEnum.adModeUnknown
        Me.EGGTIM.Name = "EGGTIM"
        Me.EGGTIM.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal
        Me.EGGTIM.Size = New System.Drawing.Size(132, 32)
        Me.EGGTIM.TabIndex = 42
        Me.EGGTIM.Text = "Adodc1"
        Me.EGGTIM.Visible = False
        '
        'Command4
        '
        Me.Command4.BackColor = System.Drawing.SystemColors.Control
        Me.Command4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command4.Enabled = False
        Me.Command4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command4.Location = New System.Drawing.Point(850, 230)
        Me.Command4.Name = "Command4"
        Me.Command4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command4.Size = New System.Drawing.Size(122, 52)
        Me.Command4.TabIndex = 37
        Me.Command4.Text = "0%"
        Me.Command4.UseVisualStyleBackColor = False
        '
        'Command3
        '
        Me.Command3.BackColor = System.Drawing.SystemColors.Control
        Me.Command3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command3.Location = New System.Drawing.Point(850, 170)
        Me.Command3.Name = "Command3"
        Me.Command3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command3.Size = New System.Drawing.Size(122, 52)
        Me.Command3.TabIndex = 36
        Me.Command3.Text = "5%"
        Me.Command3.UseVisualStyleBackColor = False
        '
        'Command2
        '
        Me.Command2.BackColor = System.Drawing.SystemColors.Control
        Me.Command2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command2.Enabled = False
        Me.Command2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command2.Location = New System.Drawing.Point(850, 110)
        Me.Command2.Name = "Command2"
        Me.Command2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command2.Size = New System.Drawing.Size(122, 52)
        Me.Command2.TabIndex = 35
        Me.Command2.Text = "10%"
        Me.Command2.UseVisualStyleBackColor = False
        '
        'Command1
        '
        Me.Command1.BackColor = System.Drawing.SystemColors.Control
        Me.Command1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command1.Location = New System.Drawing.Point(850, 50)
        Me.Command1.Name = "Command1"
        Me.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command1.Size = New System.Drawing.Size(122, 52)
        Me.Command1.TabIndex = 34
        Me.Command1.Text = "21%"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'DIATAKTOLD
        '
        Me.DIATAKTOLD.BackColor = System.Drawing.Color.Red
        Me.DIATAKTOLD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DIATAKTOLD.ForeColor = System.Drawing.Color.Black
        Me.DIATAKTOLD.Location = New System.Drawing.Point(110, 600)
        Me.DIATAKTOLD.Name = "DIATAKTOLD"
        Me.DIATAKTOLD.Size = New System.Drawing.Size(95, 45)
        Me.DIATAKTOLD.TabIndex = 43
        Me.DIATAKTOLD.Text = "DIATAKTOLD"
        Me.DIATAKTOLD.Visible = False
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 30
        '
        '_ajia_5
        '
        Me._ajia_5.AcceptsReturn = True
        Me._ajia_5.BackColor = System.Drawing.SystemColors.Window
        Me._ajia_5.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_5.Enabled = False
        Me._ajia_5.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_5.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_5, CType(5, Short))
        Me._ajia_5.Location = New System.Drawing.Point(670, 370)
        Me._ajia_5.MaxLength = 0
        Me._ajia_5.Name = "_ajia_5"
        Me._ajia_5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_5.Size = New System.Drawing.Size(172, 41)
        Me._ajia_5.TabIndex = 31
        Me._ajia_5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_poso_5
        '
        Me._poso_5.AcceptsReturn = True
        Me._poso_5.BackColor = System.Drawing.SystemColors.Window
        Me._poso_5.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_5.Enabled = False
        Me._poso_5.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_5, CType(5, Short))
        Me._poso_5.Location = New System.Drawing.Point(10, 370)
        Me._poso_5.MaxLength = 0
        Me._poso_5.Name = "_poso_5"
        Me._poso_5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_5.Size = New System.Drawing.Size(159, 22)
        Me._poso_5.TabIndex = 30
        '
        '_ajia_4
        '
        Me._ajia_4.AcceptsReturn = True
        Me._ajia_4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me._ajia_4.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_4.Enabled = False
        Me._ajia_4.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_4, CType(4, Short))
        Me._ajia_4.Location = New System.Drawing.Point(670, 290)
        Me._ajia_4.MaxLength = 0
        Me._ajia_4.Name = "_ajia_4"
        Me._ajia_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_4.Size = New System.Drawing.Size(172, 41)
        Me._ajia_4.TabIndex = 29
        Me._ajia_4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_timm_4
        '
        Me._timm_4.AcceptsReturn = True
        Me._timm_4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me._timm_4.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._timm_4.Enabled = False
        Me._timm_4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.timm.SetIndex(Me._timm_4, CType(4, Short))
        Me._timm_4.Location = New System.Drawing.Point(590, 290)
        Me._timm_4.MaxLength = 0
        Me._timm_4.Name = "_timm_4"
        Me._timm_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._timm_4.Size = New System.Drawing.Size(75, 22)
        Me._timm_4.TabIndex = 28
        '
        '_onoma_4
        '
        Me._onoma_4.AcceptsReturn = True
        Me._onoma_4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me._onoma_4.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._onoma_4.Enabled = False
        Me._onoma_4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.onoma.SetIndex(Me._onoma_4, CType(4, Short))
        Me._onoma_4.Location = New System.Drawing.Point(350, 290)
        Me._onoma_4.MaxLength = 0
        Me._onoma_4.Name = "_onoma_4"
        Me._onoma_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._onoma_4.Size = New System.Drawing.Size(234, 22)
        Me._onoma_4.TabIndex = 27
        '
        '_kode_4
        '
        Me._kode_4.AcceptsReturn = True
        Me._kode_4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me._kode_4.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._kode_4.Enabled = False
        Me._kode_4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.kode.SetIndex(Me._kode_4, CType(4, Short))
        Me._kode_4.Location = New System.Drawing.Point(170, 290)
        Me._kode_4.MaxLength = 0
        Me._kode_4.Name = "_kode_4"
        Me._kode_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._kode_4.Size = New System.Drawing.Size(172, 22)
        Me._kode_4.TabIndex = 26
        '
        '_poso_4
        '
        Me._poso_4.AcceptsReturn = True
        Me._poso_4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me._poso_4.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_4, CType(4, Short))
        Me._poso_4.Location = New System.Drawing.Point(5, 290)
        Me._poso_4.MaxLength = 0
        Me._poso_4.Name = "_poso_4"
        Me._poso_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_4.Size = New System.Drawing.Size(159, 22)
        Me._poso_4.TabIndex = 25
        '
        '_ajia_3
        '
        Me._ajia_3.AcceptsReturn = True
        Me._ajia_3.BackColor = System.Drawing.SystemColors.Window
        Me._ajia_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_3.Enabled = False
        Me._ajia_3.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_3, CType(3, Short))
        Me._ajia_3.Location = New System.Drawing.Point(670, 230)
        Me._ajia_3.MaxLength = 0
        Me._ajia_3.Name = "_ajia_3"
        Me._ajia_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_3.Size = New System.Drawing.Size(172, 41)
        Me._ajia_3.TabIndex = 24
        Me._ajia_3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_timm_3
        '
        Me._timm_3.AcceptsReturn = True
        Me._timm_3.BackColor = System.Drawing.SystemColors.Window
        Me._timm_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._timm_3.Enabled = False
        Me._timm_3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.timm.SetIndex(Me._timm_3, CType(3, Short))
        Me._timm_3.Location = New System.Drawing.Point(590, 230)
        Me._timm_3.MaxLength = 0
        Me._timm_3.Name = "_timm_3"
        Me._timm_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._timm_3.Size = New System.Drawing.Size(75, 22)
        Me._timm_3.TabIndex = 23
        '
        '_onoma_3
        '
        Me._onoma_3.AcceptsReturn = True
        Me._onoma_3.BackColor = System.Drawing.SystemColors.Window
        Me._onoma_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._onoma_3.Enabled = False
        Me._onoma_3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.onoma.SetIndex(Me._onoma_3, CType(3, Short))
        Me._onoma_3.Location = New System.Drawing.Point(350, 230)
        Me._onoma_3.MaxLength = 0
        Me._onoma_3.Name = "_onoma_3"
        Me._onoma_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._onoma_3.Size = New System.Drawing.Size(234, 22)
        Me._onoma_3.TabIndex = 22
        '
        '_kode_3
        '
        Me._kode_3.AcceptsReturn = True
        Me._kode_3.BackColor = System.Drawing.SystemColors.Window
        Me._kode_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._kode_3.Enabled = False
        Me._kode_3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.kode.SetIndex(Me._kode_3, CType(3, Short))
        Me._kode_3.Location = New System.Drawing.Point(170, 230)
        Me._kode_3.MaxLength = 0
        Me._kode_3.Name = "_kode_3"
        Me._kode_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._kode_3.Size = New System.Drawing.Size(172, 22)
        Me._kode_3.TabIndex = 21
        '
        '_poso_3
        '
        Me._poso_3.AcceptsReturn = True
        Me._poso_3.BackColor = System.Drawing.SystemColors.Window
        Me._poso_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_3.Enabled = False
        Me._poso_3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_3, CType(3, Short))
        Me._poso_3.Location = New System.Drawing.Point(5, 230)
        Me._poso_3.MaxLength = 0
        Me._poso_3.Name = "_poso_3"
        Me._poso_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_3.Size = New System.Drawing.Size(159, 22)
        Me._poso_3.TabIndex = 20
        '
        '_ajia_2
        '
        Me._ajia_2.AcceptsReturn = True
        Me._ajia_2.BackColor = System.Drawing.SystemColors.Window
        Me._ajia_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_2.Enabled = False
        Me._ajia_2.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_2, CType(2, Short))
        Me._ajia_2.Location = New System.Drawing.Point(670, 170)
        Me._ajia_2.MaxLength = 0
        Me._ajia_2.Name = "_ajia_2"
        Me._ajia_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_2.Size = New System.Drawing.Size(172, 41)
        Me._ajia_2.TabIndex = 19
        Me._ajia_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_timm_2
        '
        Me._timm_2.AcceptsReturn = True
        Me._timm_2.BackColor = System.Drawing.SystemColors.Window
        Me._timm_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._timm_2.Enabled = False
        Me._timm_2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.timm.SetIndex(Me._timm_2, CType(2, Short))
        Me._timm_2.Location = New System.Drawing.Point(590, 170)
        Me._timm_2.MaxLength = 0
        Me._timm_2.Name = "_timm_2"
        Me._timm_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._timm_2.Size = New System.Drawing.Size(75, 22)
        Me._timm_2.TabIndex = 18
        '
        '_onoma_2
        '
        Me._onoma_2.AcceptsReturn = True
        Me._onoma_2.BackColor = System.Drawing.SystemColors.Window
        Me._onoma_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._onoma_2.Enabled = False
        Me._onoma_2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.onoma.SetIndex(Me._onoma_2, CType(2, Short))
        Me._onoma_2.Location = New System.Drawing.Point(350, 170)
        Me._onoma_2.MaxLength = 0
        Me._onoma_2.Name = "_onoma_2"
        Me._onoma_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._onoma_2.Size = New System.Drawing.Size(234, 22)
        Me._onoma_2.TabIndex = 17
        '
        '_kode_2
        '
        Me._kode_2.AcceptsReturn = True
        Me._kode_2.BackColor = System.Drawing.SystemColors.Window
        Me._kode_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._kode_2.Enabled = False
        Me._kode_2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.kode.SetIndex(Me._kode_2, CType(2, Short))
        Me._kode_2.Location = New System.Drawing.Point(170, 170)
        Me._kode_2.MaxLength = 0
        Me._kode_2.Name = "_kode_2"
        Me._kode_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._kode_2.Size = New System.Drawing.Size(172, 22)
        Me._kode_2.TabIndex = 16
        '
        '_poso_2
        '
        Me._poso_2.AcceptsReturn = True
        Me._poso_2.BackColor = System.Drawing.SystemColors.Window
        Me._poso_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_2.Enabled = False
        Me._poso_2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_2, CType(2, Short))
        Me._poso_2.Location = New System.Drawing.Point(5, 170)
        Me._poso_2.MaxLength = 0
        Me._poso_2.Name = "_poso_2"
        Me._poso_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_2.Size = New System.Drawing.Size(159, 22)
        Me._poso_2.TabIndex = 15
        '
        '_ajia_1
        '
        Me._ajia_1.AcceptsReturn = True
        Me._ajia_1.BackColor = System.Drawing.SystemColors.Window
        Me._ajia_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_1.Enabled = False
        Me._ajia_1.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_1, CType(1, Short))
        Me._ajia_1.Location = New System.Drawing.Point(670, 110)
        Me._ajia_1.MaxLength = 0
        Me._ajia_1.Name = "_ajia_1"
        Me._ajia_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_1.Size = New System.Drawing.Size(172, 41)
        Me._ajia_1.TabIndex = 14
        Me._ajia_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_timm_1
        '
        Me._timm_1.AcceptsReturn = True
        Me._timm_1.BackColor = System.Drawing.SystemColors.Window
        Me._timm_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._timm_1.Enabled = False
        Me._timm_1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.timm.SetIndex(Me._timm_1, CType(1, Short))
        Me._timm_1.Location = New System.Drawing.Point(590, 110)
        Me._timm_1.MaxLength = 0
        Me._timm_1.Name = "_timm_1"
        Me._timm_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._timm_1.Size = New System.Drawing.Size(75, 22)
        Me._timm_1.TabIndex = 13
        '
        '_onoma_1
        '
        Me._onoma_1.AcceptsReturn = True
        Me._onoma_1.BackColor = System.Drawing.SystemColors.Window
        Me._onoma_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._onoma_1.Enabled = False
        Me._onoma_1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.onoma.SetIndex(Me._onoma_1, CType(1, Short))
        Me._onoma_1.Location = New System.Drawing.Point(350, 110)
        Me._onoma_1.MaxLength = 0
        Me._onoma_1.Name = "_onoma_1"
        Me._onoma_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._onoma_1.Size = New System.Drawing.Size(234, 22)
        Me._onoma_1.TabIndex = 12
        '
        '_kode_1
        '
        Me._kode_1.AcceptsReturn = True
        Me._kode_1.BackColor = System.Drawing.SystemColors.Window
        Me._kode_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._kode_1.Enabled = False
        Me._kode_1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.kode.SetIndex(Me._kode_1, CType(1, Short))
        Me._kode_1.Location = New System.Drawing.Point(170, 110)
        Me._kode_1.MaxLength = 0
        Me._kode_1.Name = "_kode_1"
        Me._kode_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._kode_1.Size = New System.Drawing.Size(172, 22)
        Me._kode_1.TabIndex = 11
        '
        '_poso_1
        '
        Me._poso_1.AcceptsReturn = True
        Me._poso_1.BackColor = System.Drawing.SystemColors.Window
        Me._poso_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_1.Enabled = False
        Me._poso_1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_1, CType(1, Short))
        Me._poso_1.Location = New System.Drawing.Point(5, 110)
        Me._poso_1.MaxLength = 0
        Me._poso_1.Name = "_poso_1"
        Me._poso_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_1.Size = New System.Drawing.Size(159, 22)
        Me._poso_1.TabIndex = 10
        '
        '_ajia_0
        '
        Me._ajia_0.AcceptsReturn = True
        Me._ajia_0.BackColor = System.Drawing.SystemColors.Window
        Me._ajia_0.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._ajia_0.Enabled = False
        Me._ajia_0.Font = New System.Drawing.Font("Courier New", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(161, Byte))
        Me._ajia_0.ForeColor = System.Drawing.SystemColors.WindowText
        Me.ajia.SetIndex(Me._ajia_0, CType(0, Short))
        Me._ajia_0.Location = New System.Drawing.Point(670, 50)
        Me._ajia_0.MaxLength = 0
        Me._ajia_0.Name = "_ajia_0"
        Me._ajia_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._ajia_0.Size = New System.Drawing.Size(172, 41)
        Me._ajia_0.TabIndex = 8
        Me._ajia_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        '_timm_0
        '
        Me._timm_0.AcceptsReturn = True
        Me._timm_0.BackColor = System.Drawing.SystemColors.Window
        Me._timm_0.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._timm_0.Enabled = False
        Me._timm_0.ForeColor = System.Drawing.SystemColors.WindowText
        Me.timm.SetIndex(Me._timm_0, CType(0, Short))
        Me._timm_0.Location = New System.Drawing.Point(590, 50)
        Me._timm_0.MaxLength = 0
        Me._timm_0.Name = "_timm_0"
        Me._timm_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._timm_0.Size = New System.Drawing.Size(75, 22)
        Me._timm_0.TabIndex = 3
        '
        '_onoma_0
        '
        Me._onoma_0.AcceptsReturn = True
        Me._onoma_0.BackColor = System.Drawing.SystemColors.Window
        Me._onoma_0.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._onoma_0.Enabled = False
        Me._onoma_0.ForeColor = System.Drawing.SystemColors.WindowText
        Me.onoma.SetIndex(Me._onoma_0, CType(0, Short))
        Me._onoma_0.Location = New System.Drawing.Point(350, 50)
        Me._onoma_0.MaxLength = 0
        Me._onoma_0.Name = "_onoma_0"
        Me._onoma_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._onoma_0.Size = New System.Drawing.Size(234, 22)
        Me._onoma_0.TabIndex = 2
        '
        '_kode_0
        '
        Me._kode_0.AcceptsReturn = True
        Me._kode_0.BackColor = System.Drawing.SystemColors.Window
        Me._kode_0.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._kode_0.Enabled = False
        Me._kode_0.ForeColor = System.Drawing.SystemColors.WindowText
        Me.kode.SetIndex(Me._kode_0, CType(0, Short))
        Me._kode_0.Location = New System.Drawing.Point(170, 50)
        Me._kode_0.MaxLength = 0
        Me._kode_0.Name = "_kode_0"
        Me._kode_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._kode_0.Size = New System.Drawing.Size(172, 22)
        Me._kode_0.TabIndex = 1
        '
        '_poso_0
        '
        Me._poso_0.AcceptsReturn = True
        Me._poso_0.BackColor = System.Drawing.SystemColors.Window
        Me._poso_0.Cursor = System.Windows.Forms.Cursors.IBeam
        Me._poso_0.Enabled = False
        Me._poso_0.ForeColor = System.Drawing.SystemColors.WindowText
        Me.poso.SetIndex(Me._poso_0, CType(0, Short))
        Me._poso_0.Location = New System.Drawing.Point(5, 50)
        Me._poso_0.MaxLength = 0
        Me._poso_0.Name = "_poso_0"
        Me._poso_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._poso_0.Size = New System.Drawing.Size(159, 22)
        Me._poso_0.TabIndex = 0
        '
        'Data1OLD
        '
        Me.Data1OLD.BackColor = System.Drawing.Color.Red
        Me.Data1OLD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Data1OLD.ForeColor = System.Drawing.Color.Black
        Me.Data1OLD.Location = New System.Drawing.Point(480, 610)
        Me.Data1OLD.Name = "Data1OLD"
        Me.Data1OLD.Size = New System.Drawing.Size(132, 45)
        Me.Data1OLD.TabIndex = 44
        Me.Data1OLD.Text = "Data1OLD"
        Me.Data1OLD.Visible = False
        '
        'scanner
        '
        Me.scanner.Enabled = True
        Me.scanner.Location = New System.Drawing.Point(540, 620)
        Me.scanner.Name = "scanner"
        Me.scanner.OcxState = CType(resources.GetObject("scanner.OcxState"), System.Windows.Forms.AxHost.State)
        Me.scanner.Size = New System.Drawing.Size(47, 47)
        Me.scanner.TabIndex = 45
        '
        'MSComm1
        '
        Me.MSComm1.Enabled = True
        Me.MSComm1.Location = New System.Drawing.Point(710, 630)
        Me.MSComm1.Name = "MSComm1"
        Me.MSComm1.OcxState = CType(resources.GetObject("MSComm1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.MSComm1.Size = New System.Drawing.Size(40, 40)
        Me.MSComm1.TabIndex = 46
        '
        'sxolia
        '
        Me.sxolia.BackColor = System.Drawing.SystemColors.Control
        Me.sxolia.Cursor = System.Windows.Forms.Cursors.Default
        Me.sxolia.ForeColor = System.Drawing.SystemColors.ControlText
        Me.sxolia.Location = New System.Drawing.Point(30, 550)
        Me.sxolia.Name = "sxolia"
        Me.sxolia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.sxolia.Size = New System.Drawing.Size(702, 32)
        Me.sxolia.TabIndex = 40
        '
        'Z
        '
        Me.Z.BackColor = System.Drawing.SystemColors.Control
        Me.Z.Cursor = System.Windows.Forms.Cursors.Default
        Me.Z.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Z.Location = New System.Drawing.Point(390, 430)
        Me.Z.Name = "Z"
        Me.Z.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Z.Size = New System.Drawing.Size(242, 32)
        Me.Z.TabIndex = 39
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.SystemColors.Control
        Me.Label7.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label7.Location = New System.Drawing.Point(140, 510)
        Me.Label7.Name = "Label7"
        Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label7.Size = New System.Drawing.Size(332, 22)
        Me.Label7.TabIndex = 33
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(210, 390)
        Me.Label6.Name = "Label6"
        Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label6.Size = New System.Drawing.Size(102, 32)
        Me.Label6.TabIndex = 32
        Me.Label6.Text = "ver.10.4"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.Control
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(700, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label5.Size = New System.Drawing.Size(132, 42)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Αξία"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(560, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label4.Size = New System.Drawing.Size(122, 42)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Τιμ.Μον."
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(350, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(172, 42)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Περιγραφή"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(180, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(122, 42)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Κωδικός"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(10, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(132, 42)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Ποσότ"
        '
        'kode
        '
        '
        'poso
        '
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1149, 724)
        Me.Controls.Add(Me.DATA1)
        Me.Controls.Add(Me.Command6)
        Me.Controls.Add(Me.Command5)
        Me.Controls.Add(Me.EGGTIM)
        Me.Controls.Add(Me.Command4)
        Me.Controls.Add(Me.Command3)
        Me.Controls.Add(Me.Command2)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.DIATAKTOLD)
        Me.Controls.Add(Me._ajia_5)
        Me.Controls.Add(Me._poso_5)
        Me.Controls.Add(Me._ajia_4)
        Me.Controls.Add(Me._timm_4)
        Me.Controls.Add(Me._onoma_4)
        Me.Controls.Add(Me._kode_4)
        Me.Controls.Add(Me._poso_4)
        Me.Controls.Add(Me._ajia_3)
        Me.Controls.Add(Me._timm_3)
        Me.Controls.Add(Me._onoma_3)
        Me.Controls.Add(Me._kode_3)
        Me.Controls.Add(Me._poso_3)
        Me.Controls.Add(Me._ajia_2)
        Me.Controls.Add(Me._timm_2)
        Me.Controls.Add(Me._onoma_2)
        Me.Controls.Add(Me._kode_2)
        Me.Controls.Add(Me._poso_2)
        Me.Controls.Add(Me._ajia_1)
        Me.Controls.Add(Me._timm_1)
        Me.Controls.Add(Me._onoma_1)
        Me.Controls.Add(Me._kode_1)
        Me.Controls.Add(Me._poso_1)
        Me.Controls.Add(Me._ajia_0)
        Me.Controls.Add(Me._timm_0)
        Me.Controls.Add(Me._onoma_0)
        Me.Controls.Add(Me._kode_0)
        Me.Controls.Add(Me._poso_0)
        Me.Controls.Add(Me.Data1OLD)
        Me.Controls.Add(Me.scanner)
        Me.Controls.Add(Me.MSComm1)
        Me.Controls.Add(Me.sxolia)
        Me.Controls.Add(Me.Z)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.Location = New System.Drawing.Point(5, 29)
        Me.Name = "Form1"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Form1"
        CType(Me.scanner, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MSComm1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ajia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.kode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.onoma, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.poso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.timm, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
#End Region 
End Class