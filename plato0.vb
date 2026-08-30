Option Strict Off
Option Explicit On
Imports VB = Microsoft.VisualBasic
Imports MSCommLib
Imports Microsoft.VisualBasic.PowerPacks
Friend Class Form1
	Inherits System.Windows.Forms.Form
	Dim sAJIA, sPOS, sMETR As Single
	Dim elem(50) As Object
	
	Dim PIN(50) As Object
	
	'======= –¡—¡Ã≈‘—œ… ¡–œƒ≈…Œ≈ŸÕ ========
	Dim zyg_Ajia, zyg_Poso As Single
	Dim Seir_Diatakt As Object
	
	Dim No_Diatakt As String ' ·Ò.‰È·Ù·ÍÙÈÍÁÚ
	'UPGRADE_WARNING: Lower bound of array PLHROMES was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim PLHROMES(3) As Object '1=ÏÂÙÒ 2=ÈÛÙ 3=ÂÈÙ
	Dim Syn_Bonus As Single ' ÛıÌÔÎÈÍ¸ Ï¸ÌÔıÚ ·¸‰ÂÈÓÁÚ
	Dim Ar_Kartas As String '·ÒÈËÏÔÚ Ï¸ÌÔıÚ Í·ÒÙ
	Dim Bon_Sabbato As Object
	
	'------- –…Õ¡ ≈” ¡–œƒ≈…Œ«”
	Dim AA_SEIRAS As Short
	'UPGRADE_WARNING: Lower bound of array KODIKOI was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim KODIKOI(200) As String
	'UPGRADE_WARNING: Lower bound of array Forol was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim Forol(200) As Object
	'UPGRADE_WARNING: Lower bound of array POSOTHTES was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim POSOTHTES(200) As Single
	'UPGRADE_WARNING: Lower bound of array TIMES was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim TIMES(200) As Object
	'UPGRADE_WARNING: Lower bound of array FPA was changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="0F1C9BE1-AF9D-476E-83B1-17D43BECFF20"'
	Dim FPA(200) As Object ' Í·ÙÁ„ÔÒﬂ· ÷–¡
	Dim m_Atim As Integer ' ·ÒÈËÏÔÚ ·¸‰ÂÈÓÁÚ
	
	'============  F L A G S ===============
	' Dim Orist_Telos_Aposdeijhs
	Dim Allagh As Boolean ' AN EINAI ALLAGH π œ◊… Ã≈ ¡ ’—Ÿ”« ¡ÀÀ¡∆≈… ‘œ FLAG
	Dim Manual_Code As Boolean '¡Õ –—≈–≈… Õ¡ ƒ…¡¬¡”≈… ‘œ  œ’‘¡ … KODE(4).TEXT
	Dim EndTransaction As Short 'Õ¡ Ã«Õ ƒ≈◊≈‘¡… Ã≈‘—«‘¡ ¡Õ ƒ≈Õ –¡‘«”≈…”  À≈…”…Ãœ ¡–œƒ≈…Œ«”
	'0=en meso apodeijhs  1=patiuike kleisimo  2=patiuikan metrita
	Dim Blocked As Boolean ' ÛÁÏ·ÈÌÂÈ ‰ÂÌ ‰È·‚·ÛÂ ÂÌ· Âﬂ‰ÔÚ Í·È ÓÂÏÎÔÍ·ÒÂÈ ·Ô ÙÔ "¡ ’—Ÿ”«"
	Dim Xoris_Barcode As Boolean ' ÛÁÏ·ÈÌÂÈ ˜Ùı‹˘ ÙÏÁÏ·
	'Dim FPA_Xoris_barcode As Integer
	
	Dim LastKey As Short ' plhktro X ﬁ ∆
	Dim InLoop As Object
	Dim SXOLIKA, Bon_SXOLIKA As Object
	
	Dim diatakt As New ADODB.Recordset
	Dim gdb2 As New ADODB.Connection
	
	
	Function CloseReceipt(ByRef suma As Single) As Object
		'METRHTA
		Dim b, a, d As Object
		
		'a = ESC + MFB + "T" + ESC + mFB1 + "a" + Format(suma, "###0.00") + ESC + mFE
		'MSComm1.Output = a
		
		'MILSEC 1000
		'b = MSComm1.Input  ' CHR(6) MEANS OK
		'd = Asc(Mid$(b, 1, 1))
		
		'MSComm1.Output = DISPLAY_TEXT(Format(suma, "###0.00"), 1)
		
		'MSComm1.Output = DISPLAY_TEXT("”’ÕœÀœ", 0)
		
	End Function
	Function FETES_DELIM(ByRef LINE As Object, ByRef elem As Object) As Object
		Dim kl, KE As Object
		'
		
		
		On Error GoTo 0
		
		'  DIABAZO SE PINAKA OLA TA STOIXEIA THS GRAMHS
		
		
		'     ReDim elem(50)
		
		
		For KE = 1 To 50
			'UPGRADE_WARNING: Couldn't resolve default property of object elem(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			elem(KE) = ""
		Next 
		
		
		'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		kl = 0 ' metraei xaraktires
		'UPGRADE_WARNING: Couldn't resolve default property of object KE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		KE = 0 ' metritis toy pinaka  ELEMENT
		Do 
			'UPGRADE_WARNING: Couldn't resolve default property of object KE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			KE = KE + 1 ' metritis toy pinaka  ELEMENT
			'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			kl = kl + 1 ' metraei xaraktires
			
			'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object LINE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Do While Mid(LINE, kl, 1) <> "/" ' tab
				'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object LINE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object elem(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				elem(KE) = elem(KE) + Mid(LINE, kl, 1)
				'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				kl = kl + 1 ' metraei xaraktires
				'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If kl > Len(LINE) Then Exit Do
				'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object LINE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If Mid(LINE, kl, 1) = Chr(3) Then Exit Do
			Loop 
			
			
			'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If kl > Len(LINE) Then Exit Do
			
			'UPGRADE_WARNING: Couldn't resolve default property of object kl. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object LINE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Loop Until Mid(LINE, kl, 1) = Chr(3) 'OLO TO MHKOS THS GRAMMHS
		
		'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		FETES_DELIM = 0
		
	End Function
	
	' On Error GoTo 0   sigkapoyri
	Function DISPLAY_TEXT(ByVal S As String, ByVal l As Short) As Object
		'L=0 « –—Ÿ‘« ”≈…—¢
		'L=1 H ƒ≈’‘≈—« ”≈…—¡
		Dim k, n As Short
		Dim c As String
		For k = 1 To Len(S)
			c = Mid(S, k, 1)
			n = InStr("¡¬√ƒ≈∆«»… ÀÃÕŒœ–—”‘’÷◊ÿŸ", c)
			If n > 0 Then
				Mid(S, k, 1) = Chr(127 + n)
			End If
		Next 
		'  sendc ("7/0/0/" + S + CHDIG(S)) 'kleinei h ·¸‰ÂÈÓÁ
		
		'  sendc ("7/0/" + Format(l + 1, "0") + "/" + S + "/")
		
		
		
		'APLH PVLHSH
		'DUM = sendc("3/S/◊¡—‘… ¡/—œÀ¡/1.000/0.09/3/24.00")
		
		
		'sendc ("7/0/0/aaassss" + Chr(13) + "dddd/")
		
		' DISPLAY_TEXT = ESC + MFB + "G" + ESC + mFB1 + Trim(Str(l)) + S + ESC + mFE
		
	End Function
	Function meriko(ByRef suma As Single) As Object
		
		Dim aa, b, a, d, m_Counter As Object
		On Error Resume Next
		
		' ‰È·‚·Ê˘ Ù· totals ÙÁÚ ·¸‰ÂÈÓÁÚ
		Dim DUM As Object
		Dim PIN(100) As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object m_Counter. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		m_Counter = 0
300: 
		
		'UPGRADE_WARNING: Couldn't resolve default property of object m_Counter. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		m_Counter = m_Counter + 1
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = sendc("9/") 'kleinei h ·¸‰ÂÈÓÁ
		
		'  00/00/07/1.36/0.00/0.00/0.00/0.00/20/1.36/31
		'20 ·¸‰ÂÈÓÁ
		'1.36 ÛıÌÔÎÔ
		'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = FETES_DELIM(a, PIN)
		
		'MsgBox "A¸‰." + Str(pin(9)) + " Û˝ÌÔÎÔ " + Str(pin(10)) then
		
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object CHDIG(Left(a, Len(a) - 3)). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If CHDIG(VB.Left(a, Len(a) - 3)) = VB.Left(VB.Right(a, 3), 2) And Len(a) > 20 Then
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Me.Text = a + " ok"
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object m_Counter. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If m_Counter < 20 Then
				GoTo 300
			End If
		End If
		'If Right(elem(1), 2) <> "00" Then
		'    MILSEC 1000
		'    a = sendc("9/") 'kleinei h ·¸‰ÂÈÓÁ
		'    dum = FETES_DELIM(a, pin)
		'    If Right(elem(1), 2) <> "00" Then
		'        Exit Function
		'    End If
		'End If
		
		'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object aa. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		aa = Val(PIN(4)) + Val(PIN(5)) + Val(PIN(6)) + Val(PIN(7)) + Val(PIN(8))
		
		'UPGRADE_WARNING: Couldn't resolve default property of object aa. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If aa <> sAJIA Then
			FileOpen(2, "c:\tameia\debug", OpenMode.Append)
			PrintLine(2, PIN(10))
			PrintLine(2, Str(sAJIA))
			PrintLine(2, a)
			FileClose(2)
			
			
		End If
		
		'UPGRADE_WARNING: Couldn't resolve default property of object m_Counter. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If m_Counter > 19 Then
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			a = sAJIA ' ypologizomeno meriko synolo
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			a = Val(PIN(10)) ' to trabaei apo tin mixani
		End If
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = DISPLAY_TEXT(VB6.Format(a, "###0.00"), 1)
		
		''''a = Format(sAJIA, "###0.00")
		'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = DISPLAY_TEXT("Ã≈—… œ ", 0)
		
		
		' 24-11 ajia(5).Text = Right(Space(7) + a, 7)
		
		
		'dum = DISPLAY_TEXT(" ", 1)
		
		
		
		If Val(Ar_Kartas) > 0 Then
			' ≈ƒŸ –—œ”»≈‘≈… +1e ¬œÕUS GIA >50      +     3e  > 100
			
			If WeekDay(Now) >= 6 Or (Now >= DateSerial(2004, 4, 4) And Now <= DateSerial(2004, 4, 11)) Then
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Bon_Sabbato = 0
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA < 100 And sAJIA >= 50 Then Bon_Sabbato = 1
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA < 150 And sAJIA >= 100 Then Bon_Sabbato = 3
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA < 200 And sAJIA >= 150 Then Bon_Sabbato = 4
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 200 And sAJIA < 250 Then Bon_Sabbato = 6
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 250 And sAJIA < 300 Then Bon_Sabbato = 7
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 300 And sAJIA < 350 Then Bon_Sabbato = 9
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 350 And sAJIA < 400 Then Bon_Sabbato = 10
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 400 And sAJIA < 450 Then Bon_Sabbato = 12
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 450 And sAJIA < 500 Then Bon_Sabbato = 13
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If sAJIA >= 500 Then Bon_Sabbato = 15
			Else ' Syn_Bonus = Syn_Bonus + Bon_Sabbato
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Bon_Sabbato = 0
			End If ' If WeekDay(Now) >= 6 Then
			
			
			'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If SXOLIKA >= 10 And (Now >= DateSerial(2004, 9, 4) And Now <= DateSerial(2004, 9, 30)) Then
				'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If SXOLIKA >= 30 Then
					'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					Bon_SXOLIKA = SXOLIKA * 5 / 100
				Else
					'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					Bon_SXOLIKA = SXOLIKA * 3 / 100
				End If
			End If
			
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA > 0 Then
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = DISPLAY_TEXT("¬œNUS:" & VB6.Format(Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA, "###0.00") & "  ’–:" & VB6.Format(sAJIA - Syn_Bonus - Bon_Sabbato - Bon_SXOLIKA, "##0.00"), 1)
			End If
			
		End If
		
		
		
		
		
		
		
		
		
		
		
		
	End Function
	
	Function READ_CLOCK() As Object
		Dim a As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object mFE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object ESC. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object MFB. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MSComm1.Output = ESC + MFB + "LG" + ESC + mFE
		'r  05192002:442 Ä
		'27,114    thn ˘Ò· 05:19   20 / 02 / 04
		MILSEC(100) '100=OK
		'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = MSComm1.Input
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		READ_CLOCK = Mid(a, 5, 4)
	End Function
	Function READ_EXTEND_STATUS() As Object
		
		Dim a As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object mFE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object ESC. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object MFB. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MSComm1.Output = ESC + MFB + "GSr" + ESC + mFE
		'MSComm1.Output = ESC + MFB + ESC + "+" + Chr(10) + ESC + mFE
		
		MILSEC(500) '100=OK
		
		'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = MSComm1.Input
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		READ_EXTEND_STATUS = Mid(a, 6, 20)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = MSComm1.Input
		
		
	End Function
	
	Function READ_FPA() As Object
		Dim a As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object mFE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object ESC. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object MFB. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MSComm1.Output = ESC + MFB + "LN" + ESC + mFE
		'r  05192002:442 Ä
		'27,114    thn ˘Ò· 05:19   20 / 02 / 04
		MILSEC(100) '100=OK
		'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = MSComm1.Input
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		READ_FPA = Mid(a, 6, 20)
	End Function
	
	Function READ_vat() As Object
	End Function
	
	Function save_apodeijh() As Object
		Dim k As Short
		Dim b, a, d As Object
		
		
		'----- kleisimo apodeijhs
		'UPGRADE_WARNING: Couldn't resolve default property of object mFE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object ESC. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object MFB. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = ESC + MFB + "E" + ESC + mFE
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MSComm1.Output = a
		MILSEC(1500)
		Do While True
			System.Windows.Forms.Application.DoEvents()
			'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If b = MSComm1.Input Then ' CHR(6) MEANS OK'
				Exit Do
			End If
		Loop 
		'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If b = "" Then b = " "
		'd = Asc(Mid$(b, 1, 1))
		
		'MILSEC 200
		
		
		
		
		'If Left(b, 1) = Chr(6) Then
		OPEN_RECEIPT()
		'Else
		'  Exit Function
		'End If
		
		
		
		
		'For k = 1 To AA_SEIRAS
		'   EGGTIM.Recordset.AddNew
		'   EGGTIM.Recordset("barcode") = KODIKOI(k)
		'   EGGTIM.Recordset("forol") = Forol(k)
		'   EGGTIM.Recordset("hme") = Now
		'   EGGTIM.Recordset("atim") = Format(m_Atim, "00000")
		
		'   EGGTIM.Recordset("poso") = POSOTHTES(k)
		'   EGGTIM.Recordset("timm") = TIMES(k)
		'   EGGTIM.Recordset("ajia") = TIMES(k) * POSOTHTES(k)
		'   EGGTIM.Recordset("seiriakh") = 1
		
		'   EGGTIM.Recordset.Update
		'   DoEvents
		'Next
		
		
		' ≈¡Õ ≈◊≈… MPONOYS NA ƒ«Ã…œ’—√≈… ≈√√—¡÷« ”‘œ ¡—◊≈…œ DIATAKT
		'If m_Ekpt(1) > 0 And Left(m_Pel(port), 2) = "91" Then
		'
		'               diatakt.AddNew
		'                      diatakt("ARIUMOS") = Val(AR_DIATAKT)
		
		'                      diatakt("AJIA") = m_Ekpt(0)
		'                     diatakt("seira") = Left(Seir_Diatakt, 2) + Mid$(Tameiakes, (port - 1) * 2 + 1, 2)
		'                    diatakt("pelaths") = m_Pel(port)
		'                   diatakt("HME") = Now
		'                  diatakt("ATIM") = ""
		'                 diatakt.Update
		'End If
		
		
		'  PERASMA_DOROKARTAS(port) = 0
		' AA_SEIRAS(port) = 0
		'      m_Ekpt(port) = 0
		'     frommodem$ = ""
		'    m_Pel(port) = "..."
		
		'   If List1(aa - Proth + 1).ListCount > 24 Then List1(aa - Proth + 1).RemoveItem 0
		
		
		
		' End If
		
		
		
		
		
		
		
		' ÔÎÈÍÁ ‰ÈÔÒË˘ÛÁ
		'      If InStr(frommodem$, "V1228") > 0 Then      ' ÔÎÈÍÁ ‰ÈÔÒË˘ÛÁ
		'           PERASMA_DOROKARTAS(port) = 0
		'           AA_SEIRAS(port) = 0
		'           m_Ekpt(port) = 0
		'           frommodem$ = ""
		'           List1(aa - Proth + 1).AddItem "OÀ… « ƒ…œ—»Ÿ”« "
		'           If List1(aa - Proth + 1).ListCount > 24 Then List1(aa - Proth + 1).RemoveItem 0
		'      End If
		
		'MILSEC 500
		
		midenizo_apodeijh()
		
	End Function
	
	Function SEND_LINE(ByRef PER As String, ByRef POSTIMH As String, ByRef SUMLINE As Single, ByVal m_FPA As String) As Object
		
		Dim b, a, d As Object
		
		
		
	End Function
	
	Function WriteMeriko(ByVal mer As Single, ByRef METRHT As Single) As Object
		
		'   Close #1
		FileOpen(2, "c:\tameia\meriko", OpenMode.Output)
		PrintLine(2, Str(mer))
		PrintLine(2, Str(METRHT))
		PrintLine(2, Str(m_Atim))
		FileClose(2)
		
	End Function
	
	Function readMeriko() As Object
		Dim k As String
		FileOpen(1, "c:\tameia\meriko", OpenMode.Input)
		Input(1, k)
		FileClose(1)
		readMeriko = Val(k)
	End Function
	Private Sub Command1_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command1.Click
		Dim ddd, k As Object
		
		kode(4).Text = "999999"
		Manual_Code = True
		Xoris_Barcode = True
		poso(4).Focus()
		
	End Sub
	
	'
	'
	'
	Function CHDIG(ByRef DUM As Object) As Object
		
		Dim k, F, S, SR As Object
		'91V1300008416493306
		' KATHARO STRING
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = Trim(DUM)
		'UPGRADE_WARNING: Couldn't resolve default property of object SR. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		SR = ""
		For k = 1 To Len(DUM)
			'UPGRADE_WARNING: Couldn't resolve default property of object k. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object F. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			F = Mid(DUM, k, 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object F. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If Asc(F) > 30 Then
				'UPGRADE_WARNING: Couldn't resolve default property of object F. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object SR. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				SR = SR + F
				
			End If
		Next 
		
		For k = 1 To Len(SR)
			'UPGRADE_WARNING: Couldn't resolve default property of object k. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object SR. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object F. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			F = Mid(SR, k, 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object F. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object S. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			S = S + Asc(F)
			'UPGRADE_WARNING: Couldn't resolve default property of object S. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If S > 255 Then S = S - 256
		Next 
		
		
		'UPGRADE_WARNING: Couldn't resolve default property of object S. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Mod has a new behavior. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
		CHDIG = VB.Right(Str(1000 + (S Mod 100)), 2)
		
		
	End Function
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	
	Private Sub Command5_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command5.Click
		Dim a, mok As Object
		Dim kk, kl As String
		Dim posoxr As Object
		Dim tropos As Object
		Dim DUM As Object
		Dim b As Object
		Dim k As Object
		'Dim PIN(100)
		
		
		'f10=> metrhta
		'If KeyCode = 121 Then  '  ((KeyCode = 79 Or KeyCode = 78) And Shift = 1) Or (KeyCode = 86 And Shift = 0) Then '+  metrhta
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = Val(poso(4).Text) '
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object posoxr. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		posoxr = a
		
		'UPGRADE_WARNING: Couldn't resolve default property of object tropos. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		tropos = "1"
		
		
		poso(4).Text = ""
		kk = "Ã≈‘—«‘¡"
		'UPGRADE_WARNING: Couldn't resolve default property of object posoxr. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object tropos. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		kl = "5/" + tropos + "/" + VB6.Format(posoxr, "000.00") + "//1/" + kk + "/"
		' kl$ = "5/" + "10" + "/" + Format(posoxr, "000.00") + "//1/" + kk$ + "/"
		
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object mok. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		mok = sendc(kl)
		
		
		ajia(5).Text = CStr(0)
		
		MILSEC(2000)
		
		' ‚ÒÈÛÍÂÈ ÙÔ ÛıÌÔÎÔ Z Í·È ·ÒÈËÏ¸Ú ·Ô‰ÂﬂÓÂ˘Ì
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = sendc("0/") '     '  00/00/07/1.36/0.00/0.00/0.00/0.00/20/1.36/31
		'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = FETES_DELIM(a, PIN)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Z.Text = " ¡." & VB6.Format(PIN(10), "##0") & "  Z ÁÏ›Ò·Ú:" & VB6.Format(PIN(9), "###0.00")
		
		
		midenizo_apodeijh()
		
		
		
		
		
		
		'dum = sendc("j/" + KK$ + Format(a, "##0.00") + "///")
		MILSEC(100)
		'b = MSComm1.Input  ' CHR(6) MEANS OK
		'sMETR = sMETR + a
		
		'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = DISPLAY_TEXT("”’ÕœÀœ. " & VB6.Format(sAJIA, "###0.00"), 0)
		
		' b = WriteMeriko(sAJIA, sMETR)
		
		
		If sAJIA > sMETR Then
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT(VB.Left(kk, 4) & ":" & VB6.Format(sMETR, "###0.00") & "  ’–:" & VB6.Format(sAJIA - sMETR, "##0.00"), 1)
			' anoikse to syrtari
			'   dum = sendc("q/")
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT(VB.Left(kk, 2) & ":" & VB6.Format(sMETR, "###0.00") & " —≈”:" & LTrim(VB6.Format(sMETR - sAJIA, "##0.00")), 1)
			' anoikse to syrtari
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = sendc("q/")
			
			
			'
		End If
		
		'If KeyCode = 86 Then PLHROMES(1) = PLHROMES(1) + a
		'If KeyCode = 78 Then PLHROMES(2) = PLHROMES(2) + a
		'If KeyCode = 79 Then PLHROMES(3) = PLHROMES(3) + a
		
		If sMETR + 0.01 > sAJIA Then
			
			Ar_Kartas = CStr(0)
			Allagh = False
			
			
			'diatakt.AddNew
			
			
			
			
			'DIATAKT.RecordSource ="
			diatakt.AddNew()
			
			diatakt.Fields("ARIUMOS").Value = Val(No_Diatakt)
			If CDbl(Ar_Kartas) = 0 Then
				diatakt.Fields("AJIA").Value = 0
			Else
				diatakt.Fields("AJIA").Value = Syn_Bonus
			End If
			
			'UPGRADE_WARNING: Couldn't resolve default property of object Seir_Diatakt. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			diatakt.Fields("seira").Value = VB.Left(Seir_Diatakt, 4)
			diatakt.Fields("pelaths").Value = VB6.Format(Ar_Kartas, "0000000000000")
			diatakt.Fields("HME").Value = Now
			diatakt.Fields("PONTOI").Value = Int(sAJIA)
			diatakt.Fields("ATIM").Value = VB6.Format(m_Atim, "00000")
			diatakt.Update()
			
			'UPGRADE_WARNING: Couldn't resolve default property of object CloseReceipt(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			a = CloseReceipt(sAJIA)
			'UPGRADE_WARNING: Couldn't resolve default property of object WriteMeriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			b = WriteMeriko(sAJIA, 0.001) ' √…¡ Õ¡  ¡‘¡À¡¬≈… œ‘… ≈ À≈…”≈ « ¡–œƒ≈…Œ«
			poso(4).Text = ""
			poso(4).Text = ""
			save_apodeijh()
			For k = 0 To 3
				poso(k).Text = ""
				kode(k).Text = ""
				onoma(k).Text = ""
				timm(k).Text = ""
				ajia(k).Text = ""
			Next 
			
			
			sAJIA = 0
			sMETR = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object WriteMeriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			b = WriteMeriko(sAJIA, sMETR)
			
			
			
			
			m_Atim = m_Atim + 1
			Ar_Kartas = CStr(0)
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Bon_Sabbato = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Bon_SXOLIKA = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			SXOLIKA = 0
			Syn_Bonus = 0
		End If
		
		
		
	End Sub
	
	Private Sub Command6_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Command6.Click
		Dim aa() As String
		
		Dim DUM As String
		
		'APLH PVLHSH
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = sendc("3/S/◊¡—‘… ¡/—œÀ¡/1.000/0.09/3/24.00")
		
		aa = Split(DUM, "/")
		If Len(DUM) > 0 Then
			If InStr(aa(0), "9D") > 0 Then
				MsgBox("–—≈–≈… Õ¡ ¬√≈… ∆")
			End If
		End If
		
		
		sendc("w/1/2/") 'printer feed
		
		
		sendc("x/1/1/3") 'X report
		
		
		
		
		sendc("0/") 'daily totals
		
		'  This command is used to read the daily totals accumulated in one day.
		'
		'request packet:
		'===============
		'request code:           '0'
		'Total field count:      2 (Counting request code & checksum fields)
		'Data field count:       0 (Without request code & checksum fields)
		'Example request:        "0/" (checksum)
		'
		'==== Field 1:       Request code
		'Type:           STRING
		'Length:     Fixed, 1 character
		'Notes:          Must be '0' for this command
		'
		'reply packet:
		'=============
		'Total field count:      15 (Counting reply code, status & checksum)
		'Data field count:       11 (Without reply code, status & checksum)
		'Example reply:          (reply code)(status)
		'"/10.00/20.00/30.00/40.00/50.00/150.00/121/11/0.00/0.00/0.00/" (checksum)
		'
		'==== Field 1,2,3,4,5:   Daily VAT
		'Type:           AMOUNT
		'Length:     Default
		'Notes:          Daily sums belonging to each VAT category
		'
		'==== Field 6:   Daily total
		'Type:           AMOUNT
		'Length:     Default
		'Notes:          Daily total sum (the sum of fields 1 to 5)
		'
		'==== Field 7:   Receipt number
		'Type:           INTEGER
		'Length:     1-6 digits
		'Notes:          The open receipt's number
		'When a receipt is not open, it indicates the last receipt's number
		'
		'==== Field 8:   Illegal receipt number
		'Type:           INTEGER
		'Length:     1-6 digits
		'Notes:          The open illegal receipt's number
		'When an illegal receipt is not open, it indicates the last receipt's number
		'
		'==== Field 9:   Voids total
		'Type:           AMOUNT
		'Length:     Default
		'Notes:          The sum of all voids during the day
		'
		'==== Field 10:  Refunds total
		'Type:           AMOUNT
		'Length:     Default
		'Notes:          The sum of all refunds during the day
		'
		'==== Field 11:  Cancels total
		'Type:           AMOUNT
		'Length:     Default
		'Notes:          The sum of all cancels during the day
		
		
		
		
		
		
		
		'read vat rates
		'sendc ("e/")
		
	End Sub
	
	Private Sub Form1_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
		' Exit Sub
		Dim a, db, R, DUM As Object
		Dim k As String
		
		'UPGRADE_WARNING: Couldn't resolve default property of object InLoop. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		InLoop = False
		'r = WriteMeriko(0.06)
		
		
		
		'---- FLAGS
		Manual_Code = False
		Allagh = False
		Blocked = False
		EndTransaction = False
		
		'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		SXOLIKA = 0
		'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Bon_SXOLIKA = 0
		
		gdb2.Open("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\TAMEIA\DIATAKT.MDB;Persist Security Info=False")
		
		diatakt.Open("SELECT * FROM diataktikes", gdb2, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
		
		
		
		
		
		'UPGRADE_WARNING: Couldn't resolve default property of object MFB. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MFB = Chr(176)
		'UPGRADE_WARNING: Couldn't resolve default property of object mFE. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		mFE = Chr(179)
		'UPGRADE_WARNING: Couldn't resolve default property of object mFB1. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		mFB1 = Chr(177)
		'UPGRADE_WARNING: Couldn't resolve default property of object mFB2. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		mFB2 = Chr(178)
		'UPGRADE_WARNING: Couldn't resolve default property of object ESC. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		ESC = Chr(27)
		sAJIA = 0
		sPOS = 0
		m_Atim = 1
		'Exit Sub
		
		FileOpen(1, "c:\tameia\serial.txt", OpenMode.Input)
		
		Input(1, k)
		
        MSComm1.CommPort = Val(k)
        MSComm1.Settings = "115200,N,8,1"
        MSComm1.InputLen = 0
        MSComm1.PortOpen = True

        MSComm1.InputMode() = InputModeConstants.comInputModeText
        'Clear the receive buffer.
        MSComm1.InBufferCount() = 0






        Input(1, k)
        scanner.CommPort = Val(k)
        'scanner.PortOpen = True



        ' Open the serial port.


        ' Tell the control to make the Input property return text data.
       



        'Dim d, b, c As String
        ' Dim comm As String = "w/1/2/"
        ' d = Chr(5) + ""
        'MSComm1.Output = d ' Chr(5)"
        'MILSEC(100)
        'a = MSComm1.Input
        ' b = CHDIG(comm)
        ' c = comm + b
        ' d = Chr(2) + c + Chr(3)
        ' MSComm1.Output = d ' Chr(5)



















        'MSComm1.Output = Chr(5)


		FileClose(1)
		
		
		
		'UPGRADE_WARNING: Dir has a new behavior. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
		If Len(Dir(My.Application.Info.DirectoryPath & "\MERCPATH.TXT")) > 0 Then
			
			FileOpen(1, My.Application.Info.DirectoryPath & "\MERCPATH.TXT", OpenMode.Input)
			
			Input(1, k)
			Input(1, k)
			gConnect = k
			FileClose(1)
			
			
			
			
		Else
			
			FileOpen(1, "c:\mercpath.txt", OpenMode.Input)
			
			Input(1, k)
			Input(1, k)
			gConnect = k
			FileClose(1)
			
		End If
		
		
		
		Gdb.Open(gConnect)
		
		
		EGGTIM.ConnectionString = gConnect
		EGGTIM.RecordSource = "select top 0 * from EGGTIM"
		EGGTIM.Refresh()
		
		
		
		
		
		
		
		
		midenizo_apodeijh()
		'OPEN_RECEIPT
		
		db = DAODBEngine_definst.OpenDatabase("C:\TAMEIA\EIDH.MDB")
		'UPGRADE_WARNING: Couldn't resolve default property of object db.OpenRecordset. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		R = db.OpenRecordset("PARAM")
		
		
		zyg_Ajia = 27 ' r("c1")
		zyg_Poso = 29 ' r("c2")
		'UPGRADE_WARNING: Couldn't resolve default property of object R(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object Seir_Diatakt. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
        Seir_Diatakt = Trim(R("c3").ToString)
		'UPGRADE_WARNING: Couldn't resolve default property of object R.Close. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		R.Close()
		'UPGRADE_WARNING: Couldn't resolve default property of object db.Close. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		db.Close()
		
		On Error Resume Next
		sAJIA = 0
		sMETR = 0
		
		' ‚ÒÈÛÍÂÈ ÙÔ ÏÂÒÈÍÔ ÛıÌÔÎÔ ÙÁÚ ·ÌÔÈ˜ÙÁÚ ·Ô‰ÂÈÓÁÚ
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = sendc("9/") '
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		sxolia.Text = a
		'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = FETES_DELIM(a, PIN)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If Val(PIN(2)) = 0 Then
			''00/00/06/0.00/0.00/0.12/0.00/0.00/7/0.12/73     2Á ÂÒﬂÙ˘ÛÁ
			'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			sAJIA = Val(PIN(10))
		Else
			'/02/0.00/0.00/0.00/0.00/0.00/6/0.00/62   adeia apodeixi     1Á ÂÒﬂÙ˘ÛÁ
			'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			sAJIA = Val(PIN(9))
			
			
		End If
		
		sMETR = 0
		'/02/0.00/0.00/0.00/0.00/0.00/6/0.00/62   adeia apodeixi     1Á ÂÒﬂÙ˘ÛÁ
		'00/00/06/0.00/0.00/0.12/0.00/0.00/7/0.12/73     2Á ÂÒﬂÙ˘ÛÁ
		
		
		
		
		
		ajia(5).Text = CStr(sAJIA)
		
		
		' PIN(9) = "11": PIN(10) = "22"
		
		' ‚ÒÈÛÍÂÈ ÙÔ ÛıÌÔÎÔ Z Í·È ·ÒÈËÏ¸Ú ·Ô‰ÂﬂÓÂ˘Ì
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = sendc("0/") 'kleinei h ·¸‰ÂÈÓÁ     '  00/00/07/1.36/0.00/0.00/0.00/0.00/20/1.36/31
		'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		DUM = FETES_DELIM(a, PIN)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object PIN(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Z.Text = " ¡." & VB6.Format(PIN(10), "##0") & "  Z ÁÏ›Ò·Ú:" & VB6.Format(PIN(9), "###0.00")
		
        ' sendc("w/1/2/") 'printer feed
		
		
		
		
		
		
40: 
		'sAJIA = readMeriko()


        sendc("w/1/2/") 'printer feed

		If sMETR > 0 Then EndTransaction = True
		
		
		
	End Sub
	
	Function TO437(ByRef S As String) As Object
		
		Dim k, n As Short
		Dim c As String
		
		For k = 1 To Len(S)
			c = Mid(S, k, 1)
			n = InStr("¡¬√ƒ≈∆«»… ÀÃÕŒœ–—”‘’÷◊ÿŸ", c)
			If n > 0 Then
				Mid(S, k, 1) = Chr(127 + n)
			End If
		Next 
		
		'UPGRADE_WARNING: Couldn't resolve default property of object TO437. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		TO437 = S
	End Function
	
	Function OPEN_RECEIPT() As Object
		Dim a As Object
		'  MSComm1.Output = Chr(2) + "9/" + CHDIG("9/") + Chr(3) ' Chr(5) ' ESC + MFB + "C" + ESC + mFE
		' EndTransaction = False
		' a = MSComm1.Input
		
		
	End Function
	
	Private Sub Form1_Paint(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
		' DATA1.Recordset.Index = "barcode"
		poso(4).Focus()
		
	End Sub
	
	
	Private Sub kode_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles kode.KeyDown
		Dim KeyCode As Short = eventArgs.KeyCode
		Dim Shift As Short = eventArgs.KeyData \ &H10000
		Dim Index As Short = kode.GetIndex(eventSender)
		Dim DUM As Object
		
		If KeyCode = 80 Then ' f4 Manual_Code
			
			poso(4).Focus()
			Manual_Code = True
			Me.Text = "-." & kode(4).Text
			
		End If
		
		If KeyCode = 69 Then
			poso(4).Text = ""
			kode(4).Text = ""
			
		End If
		
		
		If (KeyCode >= 48 And KeyCode <= 57 And Shift = 0) Or (KeyCode = 190 And Shift = 0) Then
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT(kode(4).Text & Chr(KeyCode), 1)
		End If
		
		If KeyCode = 69 And Shift = 1 Then ' AKYROSI
			kode(4).Text = ""
			
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("     ", 1)
			Blocked = False
		End If
		
		
		
		
		
	End Sub
	
	
	Private Sub kode_KeyUp(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles kode.KeyUp
		Dim KeyCode As Short = eventArgs.KeyCode
		Dim Shift As Short = eventArgs.KeyData \ &H10000
		Dim Index As Short = kode.GetIndex(eventSender)
		If KeyCode = 69 Then
			poso(4).Text = ""
			kode(4).Text = ""
			
		End If
		
	End Sub
	
	Private Sub kode_Leave(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles kode.Leave
		Dim Index As Short = kode.GetIndex(eventSender)
		If Index = 4 Then
			If Len(kode(4).Text) > 0 Then
				kode(4).Text = VB.Left(kode(4).Text, Len(kode(4).Text) - 1)
			End If
			Me.Text = Me.Text & "=" & kode(4).Text
			
		End If
		
	End Sub
	
	Private Sub poso_KeyDown(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles poso.KeyDown
		Dim KeyCode As Short = eventArgs.KeyCode
		Dim Shift As Short = eventArgs.KeyData \ &H10000
		Dim Index As Short = poso.GetIndex(eventSender)
		
		Dim tropos, mok, b, a, DUM, k, posoxr As Object
		Dim kk, kl As String
		
		'If KeyCode = 56 Then Me.Caption = 56 'tropos pliromhs
		
		'If KeyCode = 187 Then Me.Caption = 187 ' kleisimo apodeijhs
		
		On Error Resume Next
		
		If KeyCode <> 1 Then
			Me.Text = Str(KeyCode) & "-" & Str(Shift) & "/"
			'   Exit Sub
		End If
		If KeyCode = 84 And Shift = 1 Then ' eispraxi
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("”’—‘¡—…", 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = sendc("q/")
		End If
		
		If KeyCode = 75 And Shift = 1 Then ' eispraxi
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("≈…”–—¡Œ«", 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = sendc("6/0/")
		End If
		
		If KeyCode = 76 And Shift = 1 Then ' pliromi
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("–À«—ŸÃ«", 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = sendc("6/1/")
		End If
		
		
		If (KeyCode >= 48 And KeyCode <= 57 And Shift = 0) Or (KeyCode = 190 And Shift = 0) Then
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT(poso(4).Text & Chr(KeyCode), 1)
		End If
		
		
		
		
		
		If (KeyCode = 32 And Shift = 0) Or (KeyCode = 65 And Shift = 1) Then ' X
			LastKey = 88
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("X-Z", 1)
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("–¡‘«”‘≈ ¡Õ¡÷œ—≈”", 0)
			
		End If
		
		
		If KeyCode = 75 And Shift = 0 Then ' anafores X    pliktro H 15
			If LastKey = 88 Then
				'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object mok. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				mok = sendc("x/1/")
				LastKey = 0
			End If
		End If
		If KeyCode = 80 And Shift = 0 Then ' anafores Z    pliktro H 15
			If LastKey = 88 Then
				'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object mok. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				mok = sendc("x/7/")
				m_Atim = 1
				LastKey = 0
			End If
		End If
		
		
		
		
		
		If KeyCode = 69 And Shift = 0 Then '------ AKYROSI KeyCode = 83 Then ' s ˘ÎÁÛÂÈÚ 8%
			kode(4).Text = "0000000999981"
			Manual_Code = True
			Xoris_Barcode = True
			' MILSEC 3000
			'Command1.Caption = "66"
			Exit Sub
		End If
		
		If KeyCode = 68 And Shift = 0 Then ' s ˘ÎÁÛÂÈÚ 18%
			kode(4).Text = "0000000999982"
			Manual_Code = True
			Xoris_Barcode = True
		End If
		
		
		If KeyCode = 67 And Shift = 0 Then ' o ˘ÎÁÛÂÈÚ 4%
			kode(4).Text = "0000000999984"
			Manual_Code = True
			Xoris_Barcode = True
		End If
		
		If KeyCode = 66 And Shift = 0 Then ' o ˘ÎÁÛÂÈÚ 0% ylika syskeyasias
			kode(4).Text = "0000000999980"
			Manual_Code = True
			Xoris_Barcode = True
		End If
		
		If KeyCode = 65 And Shift = 0 Then ' o ˘ÎÁÛÂÈÚ 0% kartes
			kode(4).Text = "0000000999983"
			Manual_Code = True
			Xoris_Barcode = True
		End If
		
		If KeyCode = 69 And Shift = 1 Then ' AKYROSI
			poso(4).Text = ""
			kode(4).Text = ""
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("0", 0)
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("-", 1)
			Blocked = False
		End If
		
		
		
		If KeyCode = 66 And Shift = 1 Then '  ÔÎÈÍÁ ‰È¸ÒË˘ÛÁ
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object mok. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			mok = sendc("+/")
			'4902580406851
			
			'UPGRADE_WARNING: Couldn't resolve default property of object FETES_DELIM(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = FETES_DELIM(mok, elem)
			
			'UPGRADE_WARNING: Couldn't resolve default property of object elem(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If VB.Right(elem(1), 2) <> "00" Then
				'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = DISPLAY_TEXT("–¡‘«”‘≈ ¡ ’—Ÿ”«", 1)
				Blocked = True
				Exit Sub
			End If
			Ar_Kartas = CStr(0)
			Allagh = False
			'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			SXOLIKA = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Bon_SXOLIKA = 0
			
			
			'    If a = 6 Then
			midenizo_apodeijh()
			MILSEC(500)
			OPEN_RECEIPT()
			'   End If
		End If
		
		
		'If KeyCode = 187 Then ' kleisimo apodeijhs
		'  a = CloseReceipt(sAJIA)
		'
		'  b = WriteMeriko(sAJIA, 0.001) ' √…¡ Õ¡  ¡‘¡À¡¬≈… œ‘… ≈ À≈…”≈ « ¡–œƒ≈…Œ«'
		
		'  poso(4).Text = ""
		' EndTransaction = True ' ÂÈÙÒÂÂÈ Ù˘Ò· Ù· ÏÂÙÒÁÙ·
		'End If
		
		
		
		If KeyCode = 80 Then ' f4 ÂÈÛ·„˘„Á barcode
			' poso(4).Text = ""
			kode(4).Enabled = True
			kode(4).Focus()
		End If
		
		
		
		
		
		
		'If KeyCode = 187 Then  ' APO PLATO POS EINAI PROSOXI
		'
		''  a = CloseReceipt(sAJIA)
		'
		' ' If a <> Chr(6) Then
		'  '  MSComm1.Output = DISPLAY_TEXT("–¡‘«”‘≈ –¡À…", 0)
		'   ' MSComm1.Output = DISPLAY_TEXT(" À≈…”…Ãœ ¡–œƒ≈…Œ«”", 1)
		'
		'  '  Exit Sub
		' ' End If
		'
		'
		'  b = WriteMeriko(sAJIA, 0.001) ' √…¡ Õ¡  ¡‘¡À¡¬≈… œ‘… ≈ À≈…”≈ « ¡–œƒ≈…Œ«
		'  For k = 1 To 3: PLHROMES(k) = 0: Next
		'  poso(4).Text = ""
		'
		'
		'
		'
		'
		'  EndTransaction = 1 ' ÂÈÙÒÂÂÈ Ù˘Ò· Ù· ÏÂÙÒÁÙ·
		'
		'  If Val(Ar_Kartas) > 0 Then
		'    ' ≈ƒŸ –—œ”»≈‘≈… +1e ¬œÕUS GIA >50      +     3e  > 100
		'    If Weekday(Now) >= 6 Or (Now >= DateSerial(2004, 4, 4) And Now <= DateSerial(2004, 4, 11)) Then
		'           If sAJIA < 100 And sAJIA >= 50 Then Bon_Sabbato = Bon_Sabbato + 1
		'           If sAJIA < 150 And sAJIA >= 100 Then Bon_Sabbato = Bon_Sabbato + 3
		'           If sAJIA < 200 And sAJIA >= 150 Then Bon_Sabbato = Bon_Sabbato + 4
		'           If sAJIA >= 200 And sAJIA < 250 Then Bon_Sabbato = Bon_Sabbato + 6
		'           If sAJIA >= 250 And sAJIA < 300 Then Bon_Sabbato = Bon_Sabbato + 7
		'           If sAJIA >= 300 And sAJIA < 350 Then Bon_Sabbato = Bon_Sabbato + 9
		'           If sAJIA >= 350 And sAJIA < 400 Then Bon_Sabbato = Bon_Sabbato + 10
		'           If sAJIA >= 400 And sAJIA < 450 Then Bon_Sabbato = Bon_Sabbato + 12
		'           If sAJIA >= 450 And sAJIA < 500 Then Bon_Sabbato = Bon_Sabbato + 13
		'           If sAJIA >= 500 Then Bon_Sabbato = Bon_Sabbato + 15
		'           Syn_Bonus = Syn_Bonus + Bon_Sabbato
		'    End If  ' If WeekDay(Now) >= 6 Then
		'
		'    If Syn_Bonus > 0 Then
		'
		'      sMETR = sMETR + Syn_Bonus
		'      dum = DISPLAY_TEXT("”’ÕœÀœ  " + Format(sAJIA, "###0.00"), 0)
		'      dum = DISPLAY_TEXT("METP:" + Format(sMETR, "###0.00") + "  ’–:" + Format(sAJIA - sMETR, "##0.00"), 1)
		'      'dum = ESC + MFB + "R" + "BONUS " + ESC + mFB1 + "a" + Format(Syn_Bonus, "##0.00") + ESC + mFE
		'      b = WriteMeriko(sAJIA, sMETR)
		'     ' No_Diatakt = Get_No_Diatakt(1)
		'     ' MSComm1.Output = ESC + MFB + "S" + TO437("A—.ƒ…¡‘¡ .") + No_Diatakt + TO437(" ƒŸ—/—‘¡.") + Ar_Kartas + ESC + mFE '
		'
		'    Else
		'      dum = ESC + MFB + "S" + TO437(" ƒŸ—OKA—‘¡.") + Ar_Kartas + ESC + mFE '
		'    End If
		'
		'  End If '  If Val(Ar_Kartas) > 0 Then
		'End If ' kleisimo apodeijhs
		
		
		
		
		
		' METRHTA ME PLATO POS
		
		' 79 PISTOTIKH           78 EINAI EPITAGES   86=metrita
		
		
		
		'f10=> metrhta
		If KeyCode = 121 Then '  ((KeyCode = 79 Or KeyCode = 78) And Shift = 1) Or (KeyCode = 86 And Shift = 0) Then '+  metrhta
			Command5_Click(Command5, New System.EventArgs())
		End If
		
		
		
		'f10=> metrhta
		If False And KeyCode = 121 Then '  ((KeyCode = 79 Or KeyCode = 78) And Shift = 1) Or (KeyCode = 86 And Shift = 0) Then '+  metrhta
			Exit Sub
			
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			a = Val(poso(4).Text) '
			
			
			
			
			
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object posoxr. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			posoxr = a
			
			'   If Val(Ar_Kartas) > 0 Then
			'     If Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA > 0 And Bon_Sabbato >= 0 Then
			'        No_Diatakt = Get_No_Diatakt()
			'        mOk = sendc("j/ƒ…¡‘¡ ‘… « ÕÔ " + No_Diatakt + "/ƒŸ—œ ¡—‘¡ " + Ar_Kartas + "//")
			'     Else
			'        mOk = sendc("j/ƒŸ—œ ¡—‘¡ " + Ar_Kartas + "///")
			'     End If
			'   End If
			
			
			
			
			
			
			
			
			'   If Val(Ar_Kartas) > 0 And Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA > 0 And Bon_Sabbato >= 0 Then
			'      tropos = "22" ' bonus
			'      kk$ = "BONUS"
			'      kk$ = "5/" + tropos + "/" + Format(Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA, "000.00") + "//1/" + kk$ + "/"
			'      Syn_Bonus = Syn_Bonus + Bon_Sabbato + Bon_SXOLIKA
			'      Bon_Sabbato = -0.001
			'      mOk = sendc(kk$)
			'      sMETR = Syn_Bonus
			'   End If
			'
			' MILSEC 500
			
			
			'        If KeyCode = 86 Then '122
			'           kk$ = "METPHTA"
			'           tropos = "33"
			'
			'            If posoxr = 0 Then
			'                  If sAJIA = 0 Then
			'                  Else
			'                     Exit Sub
			'                  End If
			'            End If
			'
			'
			'           'b = ESC + MFB + "X" + Chr(10) + Chr(20) + ESC + mFE
			'           'MSComm1.Output = b
			'        End If
			'
			'        If KeyCode = 79 Then
			'           kk$ = TO437("–…”‘Ÿ”«")
			'           If a = 0 Then a = sAJIA - sMETR
			'           tropos = "11"
			'        End If
			'        If KeyCode = 78 Then
			'            kk$ = TO437("≈–…‘¡√«")
			'            tropos = "21"
			'            If posoxr = 0 Then Exit Sub
			'
			'        End If
			
			'UPGRADE_WARNING: Couldn't resolve default property of object tropos. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			tropos = "1"
			
			
			poso(4).Text = ""
			kk = "Ã≈‘—«‘¡"
			'UPGRADE_WARNING: Couldn't resolve default property of object posoxr. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object tropos. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			kl = "5/" + tropos + "/" + VB6.Format(posoxr, "000.00") + "//1/" + kk + "/"
			' kl$ = "5/" + "10" + "/" + Format(posoxr, "000.00") + "//1/" + kk$ + "/"
			
			'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object mok. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			mok = sendc(kl)
			
			
			'dum = sendc("j/" + KK$ + Format(a, "##0.00") + "///")
			MILSEC(100)
			'b = MSComm1.Input  ' CHR(6) MEANS OK
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			sMETR = sMETR + a
			
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("”’ÕœÀœ. " & VB6.Format(sAJIA, "###0.00"), 0)
			
			'UPGRADE_WARNING: Couldn't resolve default property of object WriteMeriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			b = WriteMeriko(sAJIA, sMETR)
			
			
			If sAJIA > sMETR Then
				'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = DISPLAY_TEXT(VB.Left(kk, 4) & ":" & VB6.Format(sMETR, "###0.00") & "  ’–:" & VB6.Format(sAJIA - sMETR, "##0.00"), 1)
				' anoikse to syrtari
				'   dum = sendc("q/")
			Else
				'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = DISPLAY_TEXT(VB.Left(kk, 2) & ":" & VB6.Format(sMETR, "###0.00") & " —≈”:" & LTrim(VB6.Format(sMETR - sAJIA, "##0.00")), 1)
				' anoikse to syrtari
				'UPGRADE_WARNING: Couldn't resolve default property of object sendc(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = sendc("q/")
				
				
				'
			End If
			
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(1). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If KeyCode = 86 Then PLHROMES(1) = PLHROMES(1) + a
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(2). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If KeyCode = 78 Then PLHROMES(2) = PLHROMES(2) + a
			'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object PLHROMES(3). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If KeyCode = 79 Then PLHROMES(3) = PLHROMES(3) + a
			
			If sMETR + 0.01 > sAJIA Then
				
				Ar_Kartas = CStr(0)
				Allagh = False
				
				
				diatakt.AddNew()
				diatakt.Fields("ARIUMOS").Value = Val(No_Diatakt)
				If CDbl(Ar_Kartas) = 0 Then
					diatakt.Fields("AJIA").Value = 0
				Else
					diatakt.Fields("AJIA").Value = Syn_Bonus
				End If
				
				'UPGRADE_WARNING: Couldn't resolve default property of object Seir_Diatakt. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				diatakt.Fields("seira").Value = VB.Left(Seir_Diatakt, 4)
				diatakt.Fields("pelaths").Value = VB6.Format(Ar_Kartas, "0000000000000")
				diatakt.Fields("HME").Value = Now
				diatakt.Fields("PONTOI").Value = Int(sAJIA)
				diatakt.Fields("ATIM").Value = VB6.Format(m_Atim, "00000")
				diatakt.Update()
				
				'UPGRADE_WARNING: Couldn't resolve default property of object CloseReceipt(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				a = CloseReceipt(sAJIA)
				'UPGRADE_WARNING: Couldn't resolve default property of object WriteMeriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				b = WriteMeriko(sAJIA, 0.001) ' √…¡ Õ¡  ¡‘¡À¡¬≈… œ‘… ≈ À≈…”≈ « ¡–œƒ≈…Œ«
				poso(4).Text = ""
				poso(4).Text = ""
				save_apodeijh()
				For k = 0 To 3
					poso(k).Text = ""
					kode(k).Text = ""
					onoma(k).Text = ""
					timm(k).Text = ""
					ajia(k).Text = ""
				Next 
				
				
				sAJIA = 0
				sMETR = 0
				'UPGRADE_WARNING: Couldn't resolve default property of object WriteMeriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				b = WriteMeriko(sAJIA, sMETR)
				
				
				
				
				m_Atim = m_Atim + 1
				Ar_Kartas = CStr(0)
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Bon_Sabbato = 0
				'UPGRADE_WARNING: Couldn't resolve default property of object Bon_SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Bon_SXOLIKA = 0
				'UPGRADE_WARNING: Couldn't resolve default property of object SXOLIKA. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				SXOLIKA = 0
				Syn_Bonus = 0
			End If
			
			
			
			
			
			
			
			
		End If
		
		
		
		
		
		
		
		'If False And KeyCode = 86 And Shift = 0 Then '  metrhta   f5
		'
		'     ' If Len(poso(4).Text) > 0 Then
		'     '   poso(4).Text = Left(poso(4).Text, Len(poso(4).Text) - 1)
		'     ' Else
		'     '   poso(4).Text = ""
		'     ' End If
		'
		'      a = Val(poso(4).Text)
		'
		'      mOk = sendc("5/33/" + Format(a, "000.00") + "//1/Ã≈‘—«‘¡/")
		'
		'         poso(4).Text = ""
		'
		'      sMETR = sMETR + a
		'
		'      dum = DISPLAY_TEXT("”’ÕœÀœ  " + Format(sAJIA, "###0.00"), 0)
		'
		'      b = WriteMeriko(sAJIA, sMETR)
		'
		'
		'      If sMETR < sAJIA Then
		'         dum = DISPLAY_TEXT("METP:" + Format(sMETR, "###0.00") + "  ’–:" + Format(sAJIA - sMETR, "##0.00"), 1)
		'      Else
		'         dum = DISPLAY_TEXT("ME:" + Format(sMETR, "###0.00") + " —≈”:" + LTrim(Format(sMETR - sAJIA, "##0.00")), 1)
		'      End If
		'
		'
		''            If sMETR > sAJIA Then
		'
		'
		'             If sMETR + 0.01 > sAJIA Then
		'                a = CloseReceipt(sAJIA)
		'                b = WriteMeriko(sAJIA, 0.001) ' √…¡ Õ¡  ¡‘¡À¡¬≈… œ‘… ≈ À≈…”≈ « ¡–œƒ≈…Œ«
		'                poso(4).Text = ""
		'                poso(4).Text = ""
		'
		'
		'
		'                save_apodeijh
		'                'sAJIA = 0
		'                'sMETR = 0
		'             End If
		'              ' sAJIA = 0
		'
		' '           End If
		'
		'      'End If
		'
		'
		'    'Else
		'    '  dum = DISPLAY_TEXT("–¡‘«”‘≈ ", 0)
		'    '  dum = DISPLAY_TEXT(" À≈…”…Ãœ ¡–œƒ≈…Œ«”", 1)
		'    'End If
		'End If
		
		
		
		'If KeyCode = 13 Then ' enter / metrhta
		'   If sMETR > sAJIA Then
		'      poso(4).Text = ""
		'      save_apodeijh
		'   End If
		'End If
		
		'If KeyCode = 46 Then ' DEL AKYROSI
		'  MSComm1.Output = DISPLAY_TEXT(" ", 0)
		'  MSComm1.Output = DISPLAY_TEXT(" ", 1)
		'  Allagh = False
		'  Blocked = False
		'End If
		
		
		
		
		If KeyCode = 67 And Shift = 1 Then ' allagh
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT("¡ÀÀ¡√«", 0)
			'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			DUM = DISPLAY_TEXT(" ", 1)
			Allagh = True
			poso(4).Text = ""
			
		End If
		
		
		
		If KeyCode = 85 Then ' f12 meriko synolo
			
			'UPGRADE_WARNING: Couldn't resolve default property of object Bon_Sabbato. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If Bon_Sabbato < 0 Then
				'UPGRADE_WARNING: Couldn't resolve default property of object DISPLAY_TEXT(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object DUM. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				DUM = DISPLAY_TEXT("ƒŸ”‘≈ Ã≈‘—«‘¡", 0)
			Else
				'UPGRADE_WARNING: Couldn't resolve default property of object meriko(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				a = meriko(sAJIA)
				poso(4).Text = ""
			End If
		End If
		
		
		
		
		
		
		
	End Sub
	
	Private Sub poso_KeyUp(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyEventArgs) Handles poso.KeyUp
		Dim KeyCode As Short = eventArgs.KeyCode
		Dim Shift As Short = eventArgs.KeyData \ &H10000
		Dim Index As Short = poso.GetIndex(eventSender)
		
		If (KeyCode = 75 Or KeyCode = 76) And Shift = 1 Then ' eispraxi
			poso(4).Text = ""
			kode(4).Text = ""
		End If
		If KeyCode = 84 And Shift = 1 Then ' eispraxi
			poso(4).Text = ""
			kode(4).Text = ""
			
		End If
		If KeyCode = 189 Then poso(4).Text = "" ' allagh
		'If KeyCode = 56 Then poso(4).Text = "" '  metrhta
		
		If KeyCode = 80 Then
			'  Í˘‰ÈÍÔÚ Âﬂ‰ÔıÚ      poso(4).Text = ""
		End If
		If KeyCode = 86 Then
			'      poso(4).Text = ""  '  Í˘‰ÈÍÔÚ Âﬂ‰ÔıÚ
		End If
		
		If KeyCode = 69 And Shift = 1 Then 'akyrosi
			poso(4).Text = ""
			kode(4).Text = ""
			
		End If
		If (KeyCode = 80 Or KeyCode = 75) And Shift = 0 Then
			poso(4).Text = ""
		End If
		
		If (KeyCode = 78 Or KeyCode = 79) And Shift = 1 Then
			poso(4).Text = ""
		End If
		'  ENTER
		If (KeyCode = 13) And Shift = 0 Then
			kode(4).Text = poso(4).Text
			poso(4).Text = ""
			Manual_Code = True
			
		End If
		
		
		
	End Sub
	
	Private Sub poso_Leave(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles poso.Leave
		Dim Index As Short = poso.GetIndex(eventSender)
		
		If Index = 4 Then
			'  Í˘‰ÈÍÔÚ Âﬂ‰ÔıÚ poso(4).Text = ""
		End If
		
	End Sub
	
	Private Sub Timer1_Tick(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Timer1.Tick
		
		
		
		Dim mBonus, mTIMM, KatFPA, IsZygAj As Object
		Dim mok, R, k, mFPA As Object
		Dim mPoso As Single
		Dim TIMH, Kodikos, Pragm_Kodikos, m_Pos As Object
        Dim DUM As String, sText As String, AjiaSeiras As Single
		Dim ddk, beg, mName, beg2, kk As Object
		Dim R0 As New ADODB.Recordset
		'If InLoop Then Exit Sub
		If Blocked Then Exit Sub
		
		If scanner.InBufferCount Or Manual_Code Then
			
			If EndTransaction = 1 Then
				DUM = DISPLAY_TEXT("ƒŸ”‘≈ Ã≈‘—«‘¡", 0)
				DUM = DISPLAY_TEXT("             ", 1)
				Exit Sub
				
			End If
			On Error Resume Next
			
			If Manual_Code = True Then
				' ‰È·‚·ÊÂÈ ÙÔÌ Í˘‰ÈÍ¸ ‹ÏÂÛ· ·¸ ÙÔ kode(4).text
				Manual_Code = False
			Else
				kode(4).Text = scanner.Input
				If InStr(kode(4).Text, Chr(13)) = 0 Then
					Label7.Text = kode(4).Text
					For kk = 1 To 5000 : System.Windows.Forms.Application.DoEvents() : Next 
					
					kode(4).Text = kode(4).Text + scanner.Input
					Label7.Text = Label7.Text & "*" & kode(4).Text
				End If
				' ÍÔ‚˘ ÙÔ ÂÌÙÂÒ ·¸ ÙÔ Ù›ÎÔÚ
				If Len(kode(4).Text) < 2 Then Exit Sub
				kode(4).Text = VB.Left(kode(4).Text, Len(kode(4).Text) - 1)
			End If
			
			'If Blocked Then Exit Sub
			
			
			If InStr(Str(zyg_Ajia) & "*" & Str(zyg_Poso), VB.Left(kode(4).Text, 2)) Then 'zygizomeno timhs
				If Len(kode(4).Text) < 13 Then
					If Len(kode(4).Text) = 6 And InStr("292116-292602-292601", VB.Left(kode(4).Text, 6)) > 0 Then
						' ok
						Pragm_Kodikos = kode(4).Text
					Else
						' gia na mhn stelnei misoys kodikoys
						
						DUM = DISPLAY_TEXT("ANY–APKTO EIƒO”", 0)
						kode(4).Text = ""
						Exit Sub
					End If
				Else
					Pragm_Kodikos = VB.Left(kode(4).Text, 7)
				End If
			Else
				Pragm_Kodikos = kode(4).Text
			End If
			If Val(Pragm_Kodikos) = 41191 Then
                kode(4).Text = ""
                DUM = DISPLAY_TEXT("ANY–APKTO EIƒO”", 0)
                Exit Sub
            End If
			

			R0.Open("SELECT EID.ONO,EID.KOD,BARCODES.ERG,EID.LTI5,EID.FPA FROM EID INNER JOIN BARCODES ON EID.KOD=BARCODES.KOD WHERE BARCODES.ERG='" + Pragm_Kodikos + "'", Gdb, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

			If R0.EOF Then
				
				
				For k = 1 To 5 : Beep() : Next 
				Me.Text = kode(4).Text
				kode(4).Text = ""
				DUM = DISPLAY_TEXT("ANY–APKTO EIƒO”", 0)
				Exit Sub
				'End If
			End If
			If Val(poso(4).Text) > 98 Then
				kode(4).Text = ""
				poso(4).Text = ""
                MSComm1.Output = DISPLAY_TEXT("Ã≈√¡À« –œ”œ‘«‘¡", 0)
                MSComm1.Output = DISPLAY_TEXT("≈–…‘—≈–‘«  0-25   ", 1)
                Exit Sub
			End If
			If sAJIA = 0 Then
                ' OPEN_RECEIPT
            End If
			
			
            mName = R0.Fields("ONO").Value

			beg = 1
			
122: 
			beg2 = InStr(beg, mName, "/")
			If beg2 > 0 Then
                Mid(mName, beg2, 1) = "\"
                beg = beg2 + 1
                GoTo 122
            End If
			
			
			onoma(4).Text = mName ' r("NAME")
			mTIMM = R0.Fields("LTI5").Value
			timm(4).Text = VB6.Format(R0.Fields("LTI5").Value, "##0.00")
			
			KatFPA = R0.Fields("FPA").Value
			m_Pos = Val(poso(4).Text)
			mBonus = 0 ' R0("ekptosi")
			
			If Len(kode(4).Text) > 12 And InStr(CStr(zyg_Ajia), VB.Left(kode(4).Text, 2)) > 0 Then 'zygizomeno timhs   21*27
                TIMH = Val(Mid(kode(4).Text, 8, 5)) / 100 '  + Val(Mid$(kodikos, 11, 2)) / 100 ' ajia
                IsZygAj = True
				m_Pos = TIMH / R("LTI5")
				poso(4).Text = VB6.Format(m_Pos, "###0.000")
			ElseIf Len(kode(4).Text) > 12 And InStr(CStr(zyg_Poso), VB.Left(kode(4).Text, 2)) > 0 Then  'zygizomeno baroys  29
				TIMH = Int(100 * (Val(Mid(kode(4).Text, 8, 5)) * mTIMM / 1000)) / 100 ' ajia
				m_Pos = Val(Mid(kode(4).Text, 8, 5)) / 1000
				poso(4).Text = VB6.Format(m_Pos, "###0.000")
				IsZygAj = True
			End If
			
			If Xoris_Barcode Then
                If m_Pos = 0 Then Exit Sub
				If Allagh Then
										mTIMM = m_Pos

					m_Pos = -1
					TIMH = m_Pos * mTIMM
					DUM = DISPLAY_TEXT(Str(TIMH) & "  ¡ÀÀ¡√«", 1)
				Else
					mTIMM = m_Pos
					m_Pos = 1
					TIMH = m_Pos * mTIMM
				End If
				
				poso(4).Text = CStr(System.Math.Abs(m_Pos))
				timm(4).Text = mTIMM
				ajia(4).Text = VB.Right(Space(7) & VB6.Format(TIMH, "###0.00"), 7)
				Xoris_Barcode = False
				DUM = DISPLAY_TEXT(Str(TIMH), 1)
			Else ' me barcode
				If Allagh Then
					m_Pos = IIf(m_Pos = 0, -1, -m_Pos)
					If IsZygAj Then
                        TIMH = -TIMH
                    Else
                        TIMH = m_Pos * mTIMM
                    End If
					DUM = DISPLAY_TEXT(Str(mTIMM) & "  ¡ÀÀ¡√«", 1)
				Else
					m_Pos = IIf(m_Pos = 0, 1, m_Pos)
					If IsZygAj Then ' TIMH = IDIA
                    Else
                        TIMH = m_Pos * mTIMM
                    End If
					
					DUM = DISPLAY_TEXT(Str(mTIMM) & " x " & VB6.Format(m_Pos, "#0.###") & "=" & VB6.Format(TIMH, "##0.00"), 1)
				End If
				
				poso(4).Text = VB6.Format(System.Math.Abs(m_Pos), "##0.0##") 'IIf(Val(poso(4).Text) = 0, -1, -Val(poso(4).Text))
				ajia(4).Text = VB.Right(Space(7) & VB6.Format(TIMH, "###0.00"), 7)
				
			End If
			
			If mBonus > 0 Then
                onoma(4).Text = "*" + mName
                Syn_Bonus = Syn_Bonus + mBonus * m_Pos
            End If
			
			DUM = DISPLAY_TEXT(onoma(4).Text, 0)
			
			
			
			If R0.Fields("FPA").Value = 1 Then
				mFPA = "/2/" & "13"
			ElseIf R0.Fields("FPA").Value = 2 Then 
				mFPA = "/3/" & "24"
			ElseIf R0.Fields("FPA").Value = 4 Then 
				mFPA = "/1/" & "6"
			ElseIf R0.Fields("FPA").Value = 5 Then 
				mFPA = "/5/" & "0"
				
			ElseIf R0.Fields("FPA").Value = 6 Then 
				mFPA = "/3/" & "24"
				
			Else
				mFPA = "/3/" & "3"
			End If
	        DUM = "3/" + IIf(Allagh, "V", "S") + "/" + Mid(onoma(4).Text, 1, 20) + "//" + poso(4).Text + "/" + (timm(4).Text) + mFPA + "/"
			
			mok = "1111111"
			
			mok = sendc(DUM)
			Me.Text = mok + "**" + DUM
			DUM = FETES_DELIM(mok, elem)
			
			ajia(5).Text = VB.Right(Space(7) & VB6.Format(sAJIA, "###0.00"), 7)
			k = WriteMeriko(sAJIA, sMETR)
			
			
			AA_SEIRAS = AA_SEIRAS + 1
			KODIKOI(AA_SEIRAS) = kode(4).Text

            POSOTHTES(AA_SEIRAS) = m_Pos
            TIMES(AA_SEIRAS) = R0("LTI5") ' R("timh")


            Forol(AA_SEIRAS) = R0("KOD")  'R("forol")
            EGGTIM.Recordset.AddNew()
			
			If InStr(Str(zyg_Ajia) & "*" & Str(zyg_Poso), VB.Left(KODIKOI(AA_SEIRAS), 2)) Then 'zygizomeno timhs
                EGGTIM.Recordset.Fields("ONOMA").Value = VB.Left(KODIKOI(AA_SEIRAS), 7)
			Else
                EGGTIM.Recordset.Fields("ONOMA").Value = R0("ONO") ' KODIKOI(AA_SEIRAS)
            End If
            EGGTIM.Recordset.Fields("ERGO").Value = KODIKOI(AA_SEIRAS)
			EGGTIM.Recordset.Fields("KODE").Value = Forol(AA_SEIRAS)
			EGGTIM.Recordset.Fields("hme").Value = Now
			EGGTIM.Recordset.Fields("atim").Value = VB6.Format(m_Atim, "00000")
			
			EGGTIM.Recordset.Fields("poso").Value = POSOTHTES(AA_SEIRAS)
			EGGTIM.Recordset.Fields("timm").Value = TIMES(AA_SEIRAS)
			EGGTIM.Recordset.Fields("MIK_ajia").Value = TIMES(AA_SEIRAS) * POSOTHTES(AA_SEIRAS)
			EGGTIM.Recordset.Fields("APOT").Value = 1
			EGGTIM.Recordset.Update()
			If (VB.Left(Forol(AA_SEIRAS), 6) >= "400100" And VB.Left(Forol(AA_SEIRAS), 6) <= "406699") Or (VB.Left(Forol(AA_SEIRAS), 6) >= "406800" And VB.Left(Forol(AA_SEIRAS), 6) <= "406899") Then
                SXOLIKA = SXOLIKA + TIMES(AA_SEIRAS) * POSOTHTES(AA_SEIRAS)
            End If
			
			For k = 0 To 3
				onoma(k).Text = onoma(k + 1).Text
				timm(k).Text = timm(k + 1).Text
				poso(k).Text = poso(k + 1).Text
				kode(k).Text = kode(k + 1).Text
				ajia(k).Text = ajia(k + 1).Text
			Next 
			
			onoma(4).Text = ""
			timm(4).Text = ""
			poso(4).Text = ""
			kode(4).Text = ""
			ajia(4).Text = ""
			
			Allagh = False
			
		End If
		
		
		
		
		
	End Sub
	
	
	
	Public Function midenizo_apodeijh() As Object
		Dim k As Short
		
		AA_SEIRAS = 0
		For k = 1 To 200
			KODIKOI(k) = ""
			'UPGRADE_WARNING: Couldn't resolve default property of object Forol(k). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Forol(k) = ""
			POSOTHTES(k) = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object TIMES(k). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TIMES(k) = 0
			'UPGRADE_WARNING: Couldn't resolve default property of object FPA(k). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			FPA(k) = 0
		Next 
		
		For k = 0 To 3
			onoma(k).Text = ""
			timm(k).Text = ""
			poso(k).Text = ""
			kode(k).Text = ""
			ajia(k).Text = ""
		Next 
		
		sAJIA = 0
		sMETR = 0
		
		
	End Function
	Public Function sendc(ByRef comm As Object) As Object
		Dim dummy, fromm2, n, b, c, fromm, d, a As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object InLoop. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		InLoop = True
        'Dim MSComm5 As MSComm
        'MSComm5 = New MSComm
        'MSComm5.CommPort = 1
        'MSComm5.Settings = "115200,n,8,1"
        'MSComm5.PortOpen = True
        'MSComm5.Output = Chr(5)
        'On Error GoTo 0
		
		
        MSComm1.Output = "" + Chr(5)
		MILSEC(100)
		'UPGRADE_WARNING: Couldn't resolve default property of object MSComm1.Input. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = MSComm1.Input
		
		
		
		
		
		
		'UPGRADE_WARNING: Couldn't resolve default property of object CHDIG(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		b = CHDIG(comm)
		'UPGRADE_WARNING: Couldn't resolve default property of object b. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object comm. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object c. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		c = comm + b
		
		'UPGRADE_WARNING: Couldn't resolve default property of object c. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object d. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		d = Chr(2) + c + Chr(3)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object d. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		MSComm1.Output = d ' Chr(5)
		MILSEC(100)
		'UPGRADE_WARNING: Couldn't resolve default property of object n. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		n = 0
		Do 
			'UPGRADE_ISSUE: DoEvents does not return a value. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="8D115264-E27F-4472-A684-865A00B5E826"'
			'UPGRADE_WARNING: Couldn't resolve default property of object dummy. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
            System.Windows.Forms.Application.DoEvents()
			If MSComm1.InBufferCount Then
				'UPGRADE_WARNING: Couldn't resolve default property of object n. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				n = n + 1
				'UPGRADE_WARNING: Couldn't resolve default property of object fromm2. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				fromm2 = fromm2 + MSComm1.Input
				'UPGRADE_WARNING: Couldn't resolve default property of object fromm2. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If InStr(fromm2, Chr(6)) > 0 Then
					'apanthse ks, ks, fromm
					Exit Do
				End If
			End If
			'UPGRADE_WARNING: Couldn't resolve default property of object n. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			n = n + 1
			'UPGRADE_WARNING: Couldn't resolve default property of object n. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			If n > 10000 Then Exit Do
		Loop 
		'UPGRADE_WARNING: Couldn't resolve default property of object n. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		n = 0
		'Do
		'   dummy = DoEvents()
		'              If MSComm1.InBufferCount Then
		'                 n = n + 1
		'                 fromm = fromm + MSComm1.Input
		'                 If InStr(fromm, Chr(3)) > 0 Then
		'                    'apanthse ks, ks, fromm
		'                    Exit Do
		'                 End If
		'              End If
		'                            n = n + 1
		'              If n > 10000 Then Exit Do
		'
		'Loop
		
		
		
		
		
        MSComm1.Output = "" + Chr(6)
		'UPGRADE_WARNING: Couldn't resolve default property of object fromm2. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object sendc. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		sendc = fromm2
		'UPGRADE_WARNING: Couldn't resolve default property of object InLoop. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		InLoop = False
	End Function
	
	Public Function Get_No_Diatakt() As Object
		
		'UPGRADE_ISSUE: DataObject object was not upgraded. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6B85A2A7-FE9F-4FBE-AA0C-CF11AC86A305"'
		'UPGRADE_NOTE: my was upgraded to my_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		Dim my_Renamed As DataObject
		Dim k, p, MYDB As Object
		Dim n As String
		
		MYDB = DAODBEngine_definst.OpenDatabase("c:\tameia\eidh.mdb")
		'UPGRADE_WARNING: Couldn't resolve default property of object MYDB.OpenRecordset. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		p = MYDB.OpenRecordset("param")
		
		'Set p = Data1.Recordset
		On Error Resume Next
		'UPGRADE_WARNING: Couldn't resolve default property of object p.Edit. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		p.Edit()
		n = "n1" ' + LTrim(Str(port))
		
		'UPGRADE_WARNING: Use of Null/IsNull() detected. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="2EED02CB-5C0E-4DC1-AE94-4FAA3A30F51A"'
		'UPGRADE_WARNING: Couldn't resolve default property of object p(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If IsDbNull(p(n)) Then p(n) = 0
		'UPGRADE_WARNING: Couldn't resolve default property of object p(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		p(n) = p(n) + 1
		'UPGRADE_WARNING: Couldn't resolve default property of object p.Update. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		p.Update()
		'UPGRADE_WARNING: Couldn't resolve default property of object p(). Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Get_No_Diatakt = VB6.Format(p(n), "######")
		Exit Function
		
		'perimene3:
		'If Err = 3260 Then
		'   For k = 1 To 1000: DoEvents: Next
		'   p.Edit
		'End If
		'Resume Next
		
	End Function

    Private Sub _poso_4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _poso_4.TextChanged

    End Sub

    Private Sub _poso_5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles _poso_5.TextChanged

    End Sub
End Class