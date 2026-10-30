'ook me almost 2 hours but finally figured it out.

Imports System.Text '
'Then, change my 'WriteAllText' line to change the default encoding to Ascii.

'My.Computer.FileSystem.WriteAllText(fullPath, sb.ToString, False, Encoding.ASCII)

Public Class mainForm2
    Dim f_RightClick As Integer
    Dim f_autoNumber As Integer
    Dim F_SER As Integer
    Dim F_posothta As Integer
    Dim f_aritmisi As Integer
    Dim F_EPISTROFH As Integer
    Dim F_FPA As String
    Dim F_AFPA(5) As String

    Dim fsyn_fpa(9) As Single ' συνολα φπα ανα κατηγορία ΦΠΑ
    Dim F_maxSyn As Single

    Dim f_EkptApod As Single

    Dim F_mFile As String = "c:\CAPTURE\TESTFL.1"
    Dim F_FILE_EFEDR As String = "C:\FISLINK\EFEDR.TXT"

    Dim SKALA_PONTOY As Integer

    Dim f_bonus As String
    Dim f_bonus_pontoi As Long

    Dim f_is_waiting As Integer = 0

    Dim fobj As New FORM5
    Dim abut(30, 3) As String
    Const cfpa = 1
    Const cper = 2
    Const ctim = 3
    Dim fTypTam As Integer = 2


    Private Sub B_7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_7.Click
        TYPOSE("7")
    End Sub
    Sub TYPOSE(ByVal D As String)

        Dim F As String
        F = ""
        'If TextBox4.BackColor = Color.Yellow Then
        F = display.Text
        'End If
        'If TextBox3.BackColor = Color.Yellow Then
        '    F = TextBox3.Text
        'End If

        If D = "<" Then
            If Len(F) > 1 Then
                F = Mid(F, 1, Len(F) - 1)
            Else
                F = ""
            End If

        Else
            'ΓΙΑ ΝΑ ΜΗΝ ΠΑΙΡΝΕΙ ΔΥΟ ΤΕΛΕΙΕΣ
            If D = "." Then
                If InStr(F, ".") > 0 Then
                    D = ""
                Else
                    ' ΑΝ ΠΑΤΑΕΙ ΣΚΕΤΗ ΤΕΛΕΙΑ ΝΑ ΒΑΖΕΙ ΚΑΙ ΤΟ 0
                    If Len(F) = 0 Then
                        D = "0."
                    End If
                End If

            End If

            F = F + D


        End If


        ' If TextBox4.BackColor = Color.Yellow Then
        display.Text = F
        ' End If
        'If TextBox3.BackColor = Color.Yellow Then
        '    TextBox3.Text = F
        'End If







    End Sub

    Private Sub B_8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_8.Click
        TYPOSE("8")
    End Sub

    Private Sub B_9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_9.Click
        TYPOSE("9")
    End Sub

    Private Sub B_4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_4.Click
        TYPOSE("4")
    End Sub

    Private Sub B_5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_5.Click
        TYPOSE("5")
    End Sub

    Private Sub B_6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_6.Click
        TYPOSE("6")
    End Sub

    Private Sub B_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_1.Click
        TYPOSE("1")
    End Sub

    Private Sub B_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_2.Click
        TYPOSE("2")
    End Sub

    Private Sub B_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_3.Click
        TYPOSE("3")
    End Sub

    Private Sub B_0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_0.Click
        TYPOSE("0")
    End Sub

    Private Sub B_Koma_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_Koma.Click
        TYPOSE(".")
    End Sub

    Private Sub B_Del_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles B_Del.Click
        TYPOSE("<")
    End Sub

    Private Sub ClickButton(ByVal sender As System.Object, _
  ByVal e As System.EventArgs) Handles mB_1.Click, _
  mB_2.Click, mB_3.Click, mB_4.Click, mB_5.Click, mB_6.Click, _
          mb_7.Click, mb_8.Click, mb_9.Click, mb_10.Click, mb_11.Click, mb_12.Click, _
          mb_13.Click, mb_14.Click, mb_15.Click, mb_16.Click, mb_17.Click, mb_18.Click, _
          mb_19.Click, mb_20.Click, mb_21.Click






        Dim btn As Button
        btn = CType(sender, Button)








        Dim i As Integer = Val(Mid(btn.Name, InStr(btn.Name, "_") + 1, 2))
        Dim pos As Single = 1

        'αν ειναι πατημενο τοπ Χ παρε εκέινη την ποσότητα
        'If b_X.BackColor = Color.Purple Then
        '    If Val(display.Text) > 0 Then
        '        pos = Val(display.Text)
        '        display.Text = ""
        '        b_X.BackColor = Color.LightSkyBlue
        '    End If
        'End If


        'αν ειναι πατημενο τοπ Χ παρε εκέινη την ποσότητα
        If F_posothta > 0 And F_posothta < 100 Then
            'If b_X.BackColor = Color.Purple Then
            b_X.BackColor = Color.LightSkyBlue
            pos = F_posothta
            F_posothta = 1
            'display.Text = ""
            b_X.Text = "X"
        End If

        Dim cTIMH As String = abut(i, ctim)
        If GVAL(cTIMH) = 0 Then
            cTIMH = GVAL(display.Text)
            If GVAL(cTIMH) = 0 Then
                message.Text = "ΜΗΔΕΝΙΚΗ ΤΙΜΗ"
                Barcode.Focus()
                Exit Sub

            End If




        End If



        display.Text = ""
        Dim mTmhma As String = "1" '??????????????
        add_row(btn.Text, pos, cTIMH, abut(i, cfpa), "WORK", mTmhma)

        Barcode.Focus()

        ' MsgBox(btn.Text)
    End Sub

    Sub add_row(ByVal prod As String, ByVal pos As Single, ByVal tim As String, ByVal FPA As Integer, ByVal mkod As String, ByVal Tmhma As String)

        tim = Replace(tim, ",", ".")

        Dim Position As Integer = DGr1.Rows.Count - 1
        'Dim LastRow = (From Items In dgvData.Rows.cast(Of DataGridViewRow)() Select Items).ElementAt(Position)





        Dim PK As Long '= DGr1.Rows(DGr1.RowCount - 1).Cells(0).Value + 1 '.Value.ToString(); ' LastRow.Cells(0).Value + 1
        If DGr1.RowCount = 0 Then
            PK = 0
        Else
            PK = DGr1.Rows(DGr1.RowCount - 1).Cells(0).Value + 1
        End If


        Dim AJ As Single

        If F_EPISTROFH = 1 Then
            AJ = -pos * Val(tim)

            'ΑΡΝΗΤΙΚΗ ΑΞΙΑ
            If Math.Round(AJ + CDbl(Total.Text), 2) < 0 Then
                message.Text = "ΑΔΥΝΑΤΗ ΚΑΤΑΧΩΡΗΣΗ -ΑΡΝΗΤΙΚΗ ΑΞΙΑ"
                ' ΕΠΙΣΤΡΟΦΗ DISABLE
                F_EPISTROFH = 0
                EPISTROFI.BackColor = Color.LightSkyBlue
                Barcode.Focus()
                Exit Sub
            End If

            If Math.Round(fsyn_fpa(FPA) + AJ) < 0 Then
                message.Text = "ΑΔΥΝΑΤΗ ΚΑΤΑΧΩΡΗΣΗ -ΑΡΝΗΤΙΚO ΦΠΑ"
                ' ΕΠΙΣΤΡΟΦΗ DISABLE
                F_EPISTROFH = 0
                EPISTROFI.BackColor = Color.LightSkyBlue
                Barcode.Focus()
                Exit Sub

            End If





        Else
            AJ = Math.Round(pos * Val(tim), 2)
        End If


        ' ΕΠΙΣΤΡΟΦΗ DISABLE
        F_EPISTROFH = 0
        EPISTROFI.BackColor = Color.LightSkyBlue
        message.Text = ""




        Dim row As String() = New String() {PK, mkod, prod, pos, Val(tim), AJ, FPA, 0, Tmhma}



        DGr1.Rows.Add(row)
        ' Focus
        ' Form3.TextBox1.Text = pos


        DGr1.CurrentCell = DGr1.Rows(DGr1.RowCount - 1).Cells(3)


        'Scroll to the last row.
        DGr1.FirstDisplayedScrollingRowIndex = DGr1.RowCount - 1

        'Select the last row.
        DGr1.Rows(DGr1.RowCount - 1).Selected = True
        'If Position = 0 And Val(Total.Text) = 0 Then
        ' DGr1.Rows.Remove(DGr1.CurrentRow)
        'End If


        DGr1.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DGr1.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        DGr1.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DGr1.Focus()
        ' /
        CalSumTotal()

        fobj.ono.Text = prod
        fobj.timm.Text = Replace(tim, ".", ",")




    End Sub

    Private Sub CalSumTotal()
        Dim k As Integer
        Total.Text = "0.00"
        If DGr1.RowCount = 0 Then Exit Sub
        For k = 1 To 9
            fsyn_fpa(k) = 0
        Next

        For i As Byte = 0 To DGr1.RowCount - 1
            ' CDbl = Convert to Double
            Total.Text = CDbl(Total.Text) + CDbl(DGr1.Rows(i).Cells("ajia").Value)

            Total.Text = CDbl(Total.Text) - CDbl(DGr1.Rows(i).Cells("ekpt").Value)


            fsyn_fpa(Val(DGr1.Rows(i).Cells(6).Value)) = fsyn_fpa(Val(DGr1.Rows(i).Cells(6).Value)) + CDbl(DGr1.Rows(i).Cells(5).Value)

        Next

        Total.Text = CDbl(Total.Text) - f_EkptApod

        Total.Text = Format(CDbl(Total.Text), "#,##0.00")
        fobj.SYN.Text = "Σύνολο " + Total.Text


    End Sub





    Private Sub Form2_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.DoubleClick
        ' Form1.Show()

    End Sub
    'Dim mBut() As Button
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '  mBut = ControlArrayUtils.getControlArray(mButton_1.GetType, Me, "mButton", "_")
        Dim line, LINE2 As String
        'FileOpen(1, "config.ini", OpenMode.Input)
        '' line = LineInput(1)
        'Input(1, line)
        'LINE2 = LineInput(1)
        'line = LineInput(1)
        'line = LineInput(1)



        'FileClose(1)
        checkServer()

        'Using sr As StreamReader = New StreamReader("config.ini", System.Text.Encoding.Default)
        '    line = sr.ReadLine()
        '    f_mess_pel = sr.ReadLine()
        '    f_mess_eid = sr.ReadLine()
        'End Using

        'ConString = "Server=HPPC\SQL12;Database=MERCURY;UID=sa;pwd=12345678;"
        ' gConnect = "Server=" + Split(line, ";")(0) + ";Database=" + Split(line, ";")(1) + ";uid=" + Split(line, ";")(2) + ";pwd=" + Split(line, ";")(3) + ";"


        IsConnected("UPDATE TMHMATA SET FPA=1 WHERE FPA>5", True)
        IsConnected("UPDATE TMHMATA SET N2=1 WHERE N2 IS NULL", True)
        IsConnected("UPDATE TMHMATA SET FPA=1 WHERE FPA IS NULL", True)
        IsConnected("UPDATE TMHMATA SET N2=1 WHERE N2 >8 OR N2=0", True)
        IsConnected("SELECT * FROM TMHMATA'", False)
        'myDR.Read()
        'gID_NUM = myDR("ID_NUM")


        Dim N As Integer = 0
        While (myDR.Read())
            'N = N + 1
            N = myDR("n1")
            abut(N, cfpa) = myDR("FPA")
            abut(N, cper) = myDR("PER")
            abut(N, ctim) = myDR("LTI5")
            Dim b As New Button : b = Me.PanelTMHMATA.Controls("Mb_" & N)
            b.Text = abut(N, cper)
            If IsDBNull(myDR("fpa")) Or myDR("fpa") > 5 Or myDR("fpa") < 1 Or myDR("N2") = 0 Then
                b.Enabled = False
            End If


        End While


        fobj.Location = Screen.AllScreens(UBound(Screen.AllScreens)).Bounds.Location
        ' Dim obj As New Form5
        If My.Computer.FileSystem.FileExists("C:\MERCVB\POSDION.TXT") Then

            fobj.Text = "---"
        End If

        ' fobj.BackgroundImage = Nothing  ' "yuppie 4.png"  '



        'ΕΞΩ ΟΘΟΝΗ
        'fobj.Show()







        '' ta diabazv apo arxeio
        'abut(1, cfpa) = 3
        'abut(2, cfpa) = 3


        'abut(1, ctim) = 1.99
        'abut(2, ctim) = 3.7

        'abut(1, cper) = "Ειδη 23%"
        'abut(2, cper) = "Κούκλες"


        f_autoNumber = Val(FINDPARAMETROI(1, "POS", "F_TIMOKAT", "DELETE", "Αρίθμηση αυτόματη 00-00-000  =1 Οχι=0"))
        F_SER = Val(FINDPARAMETROI(1, "POS", "F_SER", "3", "ΣΕΙΡΙΑΚΗ ΠΟΡΤΑ"))


        SKALA_PONTOY = Val(FINDPARAMETROI(1, "POS", "SKALA_PONTOY", "3", "ΣΤΑ ΠΟΣΑ ΕΥΡΩ ΔΙΝΕΙ ΠΟΝΤΟ"))

        F_maxSyn = Val(FINDPARAMETROI(1, "POS", "F_maxSyn", "5000", "ΜΕΓΙΣΤΟ ΣΥΝΟΛΟ ΑΠΟΔΕΙΞΗΣ"))


        F_FPA = (FINDPARAMETROI(1, "POS", "F_FPA", ";13;24;0;6;0", "ΣΕΙΡΙΑΚΗ ΠΟΡΤΑ"))

        Dim N0 As Integer
        For N0 = 1 To 5
            F_AFPA(N0) = Split(F_FPA, ";")(N0)
        Next

        'f_autoNumber  , F_SER


        F_EPISTROFH = 0
        f_aritmisi = get_aritmisi()





        ADD_FIELD("DIATAKT", "PELATHS", "CHAR(15)")
        ADD_FIELD("DIATAKT", "PONTOI", "INT")
        ' ADD_FIELD "DIATAKT", "KOD", "CHAR(15)"
        ADD_FIELD("DIATAKT", "HME", "DATETIME")
        ADD_FIELD("DIATAKT", "ARIUMOS", "BIGINT")
        ADD_FIELD("DIATAKT", "AJIA", "REAL")
        ADD_FIELD("DIATAKT", "ATIM", "CHAR(8)")
        ADD_FIELD("DIATAKT", "SEIRA", "CHAR(5)")





        Barcode.Focus()



    End Sub

    ' Now let us see how to create a button in run time,

    Sub test_addnew_Button()
        'Create the button
        Dim btn As New Button()
        'Specify the location and the size
        btn.Location = New System.Drawing.Point(200, 30)
        btn.Size = New System.Drawing.Size(100, 20)
        btn.Text = "New Button"
        'Add it to the forms control collection
        Me.Controls.Add(btn)
        'Link the event to the event handler
        AddHandler btn.Click, AddressOf Me.ClickButton


        'getControlFromName(frm, controlName, i, separator)
    End Sub




    Private Sub b_X_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles b_X.Click
        If b_X.BackColor = Color.LightSkyBlue Then
            b_X.BackColor = Color.Red
        Else
            b_X.BackColor = Color.LightSkyBlue

        End If
        b_X.Text = "X " + LTrim(display.Text)
        F_posothta = Val(display.Text)
        display.Text = ""
        Barcode.Focus()

    End Sub

    Private Sub Line_Up_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Line_Up.Click

        ''scroll ok
        'If DGr1.FirstDisplayedScrollingRowIndex > 0 Then
        '    DGr1.FirstDisplayedScrollingRowIndex = DGr1.FirstDisplayedScrollingRowIndex - 1
        'End If


        If DGr1.RowCount > 0 Then

            Dim MyDesiredIndex As Integer = 0

            If DGr1.CurrentRow.Index <= DGr1.RowCount - 1 And DGr1.CurrentRow.Index > 0 Then
                MyDesiredIndex = DGr1.CurrentRow.Index - 1


                DGr1.ClearSelection()
                DGr1.CurrentCell = DGr1.Rows(MyDesiredIndex).Cells(0)
                DGr1.Rows(MyDesiredIndex).Selected = True
            End If
        End If





    End Sub

    Private Sub Line_down_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Line_down.Click
        ' scroll
        ' DGr1.FirstDisplayedScrollingRowIndex = DGr1.FirstDisplayedScrollingRowIndex + 1

        If DGr1.RowCount > 0 Then

            Dim MyDesiredIndex As Integer = 0

            If DGr1.CurrentRow.Index < DGr1.RowCount - 1 Then
                MyDesiredIndex = DGr1.CurrentRow.Index + 1


                DGr1.ClearSelection()
                DGr1.CurrentCell = DGr1.Rows(MyDesiredIndex).Cells(0)
                DGr1.Rows(MyDesiredIndex).Selected = True
            End If


        End If


    End Sub

    Private Sub Line_delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Line_delete.Click
        If DGr1.Rows.Count > 0 Then
            If DGr1.CurrentRow.Index >= 0 Then
                DGr1.Rows.Remove(DGr1.CurrentRow)
            End If
        End If
        CalSumTotal()
    End Sub

    Private Sub mB_1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) _
    Handles mB_1.MouseDown, _
  mB_2.MouseDown, mB_3.MouseDown, mB_4.MouseDown, mB_5.MouseDown, mB_6.MouseDown, _
  mb_7.MouseDown, mb_8.MouseDown, mb_9.MouseDown, mb_10.MouseDown, mb_11.MouseDown, mb_12.MouseDown, _
  mb_13.MouseDown, mb_14.MouseDown, mb_15.MouseDown, mb_16.MouseDown, mb_17.MouseDown, mb_18.MouseDown, _
  mb_19.MouseDown, mb_20.MouseDown, mb_21.MouseDown


        Dim btn As Button
        btn = CType(sender, Button)
        Dim i As Integer = Val(Mid(btn.Name, InStr(btn.Name, "_") + 1, 2))

        'Works with both buttons
        If e.Button = Windows.Forms.MouseButtons.Right Then
            f_RightClick = 1
            'MsgBox("Right Mouse Button.")
            If Allagh.Checked = False Then
                Barcode.Focus()
                Exit Sub
            End If

            Dim mper, MT, FPA As String
            Dim enabled As String = "1"

            mper = InputBox("Νέα περιγραφή", "..", abut(i, cper))
            MT = InputBox("Νέα τιμή", "..", abut(i, ctim))
            FPA = InputBox("Νέα κατηγ. ΦΠΑ(1-5)", "..", abut(i, cfpa))
            enabled = InputBox("Ενεργό/Ανενεργό τμήμα 1/0 ", enabled)

            If enabled = "0" Then
            Else
                enabled = "1"
            End If
            btn.Text = mper
            MT = Replace(MT, ",", ".")

            If Val(abut(i, cfpa)) > 5 Or Val(abut(i, cfpa)) = 0 Then
                abut(i, cfpa) = 2
                MsgBox("λαθος κατηγορία ΦΠΑ δόθηκε κατηγορία ΦΠΑ 2")
            End If

            IsConnected("update TMHMATA set PER='" + mper + "',LTI5=" + MT + ",FPA=" + FPA + ",N2=" + enabled + " WHERE n1=" + Str(i), True)

            abut(i, ctim) = Val(MT)
            abut(i, cfpa) = Val(FPA)





        Else
            f_RightClick = 0
            ' MsgBox("left Mouse Button.") 'aristero klik
        End If









    End Sub

    Function GVAL(ByVal AA As String) As Single
        GVAL = Math.Round(Val(Replace(AA, ",", ".")), 2)


    End Function

    Private Sub METRHTA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles METRHTA.Click

        Dim S As String
        Dim K As Integer
        '        Dim mfile As String = "c:\FISLINK\TESTFL.1" ' "\\logisthrio\Fislink\TESTFL.1"  '  "c:\FISLINK\TESTFL.1"  '\\POS1

        If f_is_waiting = 1 Then
            'περιμενει για να κλεισει η προηγούμενη απόδειξη
            'οποτε δεν πρεπει να χαλασω τα προηγουμενα μετρητα που εδωσε
        Else
            ' cash.Text = VB6.Format(GVAL(display.Text), "##0.00")
        End If



        eispr.Text = VB6.Format(GVAL(cash.Text) + GVAL(creditcard.Text) + GVAL(coupon.Text), "###0.00")

        If GVAL(eispr.Text) = 0 Then ' ΤΑ ΕΔΩΣΕ ΙΣΟΠΟΣΑ
            eispr.Text = Total.Text
        End If
        If GVAL(eispr.Text) < GVAL(Total.Text) Then

            message.Text = "Υπόλοιπο : " + Str(GVAL(Total.Text) - GVAL(eispr.Text))
            display.Text = ""
            Barcode.Focus()
            Exit Sub

        End If
        resta.Text = VB6.Format(Math.Round(GVAL(eispr.Text) - GVAL(Total.Text), 2), "##0.00")


        message.Text = "Ρέστα :  " + resta.Text
        close_receipt("1", "ΜΕΤΡΗΤΑ")






    End Sub
    Private Sub close_receipt(ByVal TRP As String, ByVal TextTrp As String)

        Dim S As String
        Dim K As Integer


        ' fTypTam = 1 ' fislink 
        'fTypTam = 2 ' rbs







        'FileOpen(1, "c:\fislink\a.txt", OpenMode.Output)

        If My.Computer.FileSystem.FileExists(F_mFile) Then
            Dim ANS As Integer = MsgBox("ΔΕΝ ΟΛΟΚΛΗΡΩΘΗΚΕ ΑΚΟΜΗ Η ΠΡΟΗΓΟΥΜΕΝΗ ΑΠΟΔΕΙΞΗ" + Chr(13) + " ΞΑΝΑΠΑΤΗΣΤΕ ΜΕΤΡΗΤΑ ΜΟΛΙΣ ΤΥΠΩΘΕΙ/" + Chr(13) + " ΟΧΙ=ΑΚΥΡΩΝΩ ΠΡΟΗΓΟΥΜΕΝΗ", MsgBoxStyle.YesNo)
            If ANS = vbYes Then
                f_is_waiting = 1
                Barcode.Focus()
                Exit Sub
            Else
                Kill(F_mFile)

            End If

        Else
            ' MsgBox("File not found.")
        End If

        f_is_waiting = 0


        Dim mkod, mono, mposo, mtimm, maji As String
        Dim arx As String = ""
        Dim mFPA As String
        Dim maj As Single
        Dim mekpt As Single













        Dim SUMAJ As Single = 0
        For K = 0 To DGr1.Rows.Count - 1
            mkod = Mid(DGr1.Rows(K).Cells("kod").Value.ToString + Space(12), 1, 12)
            mono = Mid(DGr1.Rows(K).Cells("ono").Value.ToString + Space(24), 1, 24)


            maj = Val(Replace(DGr1.Rows(K).Cells("ajia").Value.ToString, ",", "."))

            mekpt = Val(Replace(DGr1.Rows(K).Cells("ekpt").Value.ToString, ",", "."))

            mposo = VB6.Format(Val(Replace(DGr1.Rows(K).Cells("poso").Value.ToString, ",", ".")), "##0.000")  '3  mhdenika
            mposo = Replace(mposo, ",", ".")

            If maj < 0 Then
                mposo = "-" + mposo
            End If
            mposo = Space(7) + mposo
            mposo = Mid(mposo, mposo.Length - 6, 7)



            mtimm = VB6.Format(Val(Replace(DGr1.Rows(K).Cells("timm").Value.ToString, ",", ".")), "##0.00")  '2  mhdenika
            mtimm = Replace(mtimm, ",", ".")

            mtimm = Space(6) + mtimm
            mtimm = Mid(mtimm, mtimm.Length - 5, 6)


            mFPA = F_AFPA(Val(DGr1.Rows(K).Cells("fpa").Value.ToString))

            Dim mTmhma As String = DGr1.Rows(K).Cells("tmhma").Value.ToString
            'Type Visual Basic 6 code here...


            SUMAJ = SUMAJ + Val(mposo) * Val(mtimm) - mekpt

            'If maj < 0 Then
            'arx = arx + """mod"" -" & vbCrLf
            'End If

            If fTypTam = 1 Then
                arx = arx + """plu"" " + mkod + " " + mono + "    " + mposo + "    " + mtimm + Space(7) + mFPA + " 3" & vbCrLf

                If mekpt > 0 Then
                    arx = arx + """mod"" -" + Replace(Str(mekpt), ",", ".") & vbCrLf
                End If
            ElseIf fTypTam = 2 Then 'RBS
                arx = arx + "SL/" + Trim(mono) + "/" + Trim(mkod) + "/" + Trim(mposo) + "/" + Trim(mtimm) + "/" + mTmhma + "/" + mFPA + "" & vbCrLf
                If mekpt > 0 Then
                    arx = arx + "DE/" + Replace(Str(mekpt), ",", ".") & vbCrLf
                End If
            End If





        Next

        If f_EkptApod > 0 Then
            If fTypTam = 1 Then
                arx = arx + """dis"" " + VB6.Format(f_EkptApod, "0000.00") & vbCrLf 'sumaj
            ElseIf fTypTam = 2 Then 'RBS
                arx = arx + "TE/" + VB6.Format(f_EkptApod, "0000.00") & vbCrLf 'sumaj
            End If
            SUMAJ = SUMAJ - f_EkptApod
        End If



        'If Val(f_bonus) > 100 Then

        ' arx = arx + """foo"" " + "  ΔΩΡΟΚΑΡΤΑ " + f_bonus + "   " + Space(7) + "       "
        ' End If



        Dim mpontoi As String = ""
        Dim sxol As String = ""

        If fTypTam = 1 Then
            If Val(f_bonus) > 100 Then
                mpontoi = Replace(Str(Int(SUMAJ / SKALA_PONTOY)), ",", ".")
                sxol = sxol + vbCrLf + """foo"" " + "  ΔΩΡΟΚΑΡΤΑ " + f_bonus + "   " + Space(7) + "       "
                If Val(mpontoi) > 0 Then
                    sxol = sxol + "ΠΟΝΤΟΙ " + mpontoi + "      ΣΥΝ:" + Str(Val(mpontoi) + f_bonus_pontoi)
                End If
            Else
                sxol = sxol + vbCrLf + """foo"" " + Space(68)
            End If
            arx = arx + sxol & vbCrLf ' Mid(sxol + Space(110), 1, 108)
            If GVAL(coupon.Text) Then
                arx = arx + """to3"" " + " 3   " + VB6.Format(GVAL(coupon.Text), "0000.00") & vbCrLf 'sumaj
            End If
            If GVAL(creditcard.Text) Then
                arx = arx + """to2"" " + " 2   " + VB6.Format(GVAL(creditcard.Text), "0000.00") & vbCrLf 'sumaj
            End If
            If GVAL(cash.Text) Then
                arx = arx + """to1"" " + " 1   " + VB6.Format(GVAL(cash.Text), "0000.00") & vbCrLf 'sumaj
            End If

        ElseIf fTypTam = 2 Then  'rbs

            arx = arx + "CR/" + TRP + "/0/" + TextTrp   '+ VB6.Format(GVAL(cash.Text), "0000.00") & vbCrLf 'sumaj
        End If










        Dim HIST As String = "C:\MERCVB\" + VB6.Format(f_aritmisi, "000000") + ".TXT"

        ' Δημιουργία κωδικοποίησης UTF-8 ρητά ΧΩΡΙΣ BOM
        Dim utf8NoBOM As New System.Text.UTF8Encoding(False)

        ' Χρήση της νέας κωδικοποίησης στην εντολή σας
        My.Computer.FileSystem.WriteAllText(HIST, arx, False, utf8NoBOM)













        ' '        foundFile = foundFile & vbCrLf
        ' My.Computer.FileSystem.WriteAllText _
        '(HIST, arx, False, Encoding.UTF8)



        'ΕΦΕΔΡΙΚΗ ΑΠΟΘΗΚΕΥΣΗ ΣΕ ΠΕΡΙΠΤΩΣΗ ΠΟΥ ΔΕΝ ΤΥΠΩΘΕΙ Η ΑΠΟΔΕΙΞΗ ΓΙΑ ΚΑΠΟΙΟ ΛΟΓΟ
        My.Computer.FileSystem.WriteAllText _
       (F_FILE_EFEDR, arx, False, utf8NoBOM)

        FileCopy(F_FILE_EFEDR, F_mFile)

        'Dim F_FILE_EFEDR As String = "C:\FISLINK\EFEDR.TXT"

        For K = 0 To DGr1.Rows.Count - 1
            S = "INSERT INTO EGGTIM (EIDOS,PELKOD,ATIM,HME,KODE,POSO,TIMM,EKPT) VALUES ('e','1111',"
            S = S + "'L" + VB6.Format(f_aritmisi, "000000") + "',"
            S = S + "GETDATE(),"       '  "'" + VB6.Format(Now, "MM/DD/YYYY") + "',"
            S = S + "'" + DGr1.Rows(K).Cells(1).Value.ToString + "',"
            S = S + Replace(DGr1.Rows(K).Cells(3).Value.ToString, ",", ".") + ","
            S = S + Replace(DGr1.Rows(K).Cells(4).Value.ToString, ",", ".") + ","
            S = S + "0)"
            ExecuteSQLQuery(S)
        Next


        If f_EkptApod > 0 Then
            'δημιουργω μια σειρά για την εκπτωση γραμμής
            S = "INSERT INTO EGGTIM (EIDOS,PELKOD,ATIM,HME,KODE,POSO,TIMM,EKPT) VALUES ('e','1111',"
            S = S + "'L" + VB6.Format(f_aritmisi, "000000") + "',"
            S = S + "GETDATE(),"       '  "'" + VB6.Format(Now, "MM/DD/YYYY") + "',"
            S = S + "'999999999',-1," + Replace(VB6.Format(f_EkptApod, "###0.00"), ",", ".")

            S = S + ",0)"
            ExecuteSQLQuery(S)


            'arx = arx + """dis"" " + VB6.Format(f_EkptApod, "0000.00") & vbCrLf 'sumaj
        End If










        Dim sql2 As String

        If Val(f_bonus) > 100 Then

            S = "INSERT INTO EGGTIM (EIDOS,PELKOD,ATIM,HME,KODE,POSO,TIMM,EKPT) VALUES ('e','1111',"
            S = S + "'L" + VB6.Format(f_aritmisi, "000000") + "',"
            S = S + "GETDATE(),"       '  "'" + VB6.Format(Now, "MM/DD/YYYY") + "',"
            S = S + "'" + f_bonus + "',0,0,0)"

            ExecuteSQLQuery(S)



            sql2 = "INSERT INTO DIATAKT ( ARIUMOS,AJIA,SEIRA,PELATHS,HME,ATIM,PONTOI) values ("
            sql2 = sql2 + VB6.Format(f_aritmisi, "000000") + ","
            sql2 = sql2 + Str(SUMAJ) + ","
            sql2 = sql2 + "'" + "a" + "',"
            sql2 = sql2 + f_bonus + ",GETDATE(),"
            sql2 = sql2 + "'L" + VB6.Format(f_aritmisi, "000000") + "',"

            sql2 = sql2 + mpontoi + ")"
            ExecuteSQLQuery(sql2)


            f_bonus = "0"
            BonusCard.Text = "BonusCard"
        End If




        ' FileClose(1)

        IsConnected("update ARITMISI SET ARITMISI=ARITMISI+1 WHERE ID=1", True)

        f_aritmisi = get_aritmisi()
        DGr1.Rows.Clear()

        Total.Text = ""
        resta.Text = ""
        eispr.Text = ""
        cash.Text = ""
        creditcard.Text = ""
        coupon.Text = ""

        ekptApod.Text = "Εκπτ.Αποδ" '+ " " + VB6.Format(f_EkptApod, "##0.00")
        ekptApod.BackColor = Color.Aqua
        f_EkptApod = 0


        display.Text = ""
        f_bonus = 0

        f_bonus_pontoi = 0
        Barcode.Focus()



        'Dim testString As String = "The*quick+brown*fox."

        'Dim left, right, mid As String

        ''Get the LEFT 9 characters.>>

        'left = testString.Substring(0, 9)

        'MessageBox.Show(left)

        ''Get the right 5 characters.>>

        'right = testString.Substring(testString.Length - 5, 5)

        'MessageBox.Show(right)

        ''Starting at the letter "q" get 11 characters.>>

        'mid = testString.Substring(4, 11)

        'MessageBox.Show(mid)




        '        Dim mfile As String = "c:\FISLINK\TESTFL.1" ' "\\logisthrio\Fislink\TESTFL.1"  '  "c:\FISLINK\TESTFL.1"  '\\POS1



        'eispr.Text = VB6.Format(GVAL(display.Text), "##0.00")
        'If GVAL(display.Text) < GVAL(Total.Text) Then
        '    message.Text = "Υπόλοιπο : " + Str(GVAL(Total.Text) - GVAL(display.Text))
        '    display.Text = ""
        '    Barcode.Focus()
        '    Exit Sub

        'End If
        'resta.Text = VB6.Format(GVAL(display.Text) - GVAL(Total.Text), "##0.00")
        'message.Text = "Ρέστα :  " + resta.Text

        '        -------------------------------------------------------------------------------------------------------------
        ' ΕΠΕΞΗΓΗΣΗ ΠΕΔΙΩΝ ΔΕΙΓΜΑΤΟΣ  1=kod  2=onoma 3=poso  4=timh
        '-------------------------------------------------------------------------------------------------------------

        '  "plu"           πεδίο σταθερό  (θέση 1 μήκος 5)                                                   απαραίτητο. 

        '  00-0004         κωδικός είδους (θέση 7 μήκος 12)                                              οχι απαραίτητο

        '  ΕΜΠΟΡΕΥΜΑ 4     Περιγραφή είδους (θέση 20 μήκος 24)  
        '                  (Οι πρώτοι 19 χαρακτηρες τυπώνονται στην 1η γραμμη και οι Υπόλοιποι στην 2η)
        '                  Προσοχή Εαν η Γραμματοσειρα ειναι 437 (Dos) θα πρέπει ο πρώτος χαρακτήρας της 
        '                  περιγραφης να ειναι το γράμμα d (π.χ θεση 20,μηκος 1,"d" ή "D"  

        '  1,000           Ποσότητα με τρία δεκαδικά                                                        απαραίτητο
        '                  (π.χ θέση 48 μήκος 7)  δεξιά στοίχηση (δηλ να τελειώνει στην στήλη 54)   

        '  1,00             αξία είδους    
        '                  (π.χ θέση 59 μήκος 6)  δεξιά στοίχηση (δηλ να τελειώνει στην στήλη 64)            απαραίτητο

        '  13 ή 13,00      Ποσοστό ΦΠΑ   
        '                  Δεξιά στοίχηση (δηλ να τελειώνει στην στήλη 73)                                   απαραίτητο
        '                  μπορεί να παίρνει και τιμές 6,50, 13,00,  23,00 ....(να τελειώνει στην στήλη 73)

        '  1               Κατηγορία ΦΠΑ  1= 6,50%  2= 13%  3=23%  4=36%  5=0%   
        '                  Είναι το ΤΜΗΜΑ που θά γίνεται η εκτύπωση στην ταμειακή (να τελειώνει στην στήλη 75)

        '-------
        '  "mod"           χρησιμοποιείται για έκπτωση είδους                                            οχι απαραίτητο
        '-------
        '  "dis"           χρησιμοποιείται για έκπτωση συνόλου                                           οχι απαραίτητο 
        '-------
        '  "to1"  1      1,00
        '                  "to1"  σταθερό πεδίο απαραίτητο για σύνολο με ΜΕΤΡΗΤΑ                             απαραίτητο
        '                   1 = πρώτος τρόπος εξόφλησης 
        '                       (παίρνει τιμές 1-9 Σε αυτήν την περίπτωση θα πρέπει να προγραμματίσουμε 
        '                        στην Ταμειακή τις περιγραφές των αντίστοιχων Πληρωμών)
        '                   1,00   αξία τρόπου εξόφλησης θέση 12 μήκος 7 (Να τελειώνει στην στήλη 18)        απαραίτητο
        '                   Εάν σάν αξία δοθεί το 0,00 ή 0 κλείνει αυτόματα η απόδειξη
        '                   ΕΞΤΡΑ ΠΕΡΙΓΡΑΦΗ 20.Χ=Βοηθητική Περιγραφή για τα ΜΕΤΡΗΤΑ                      οχι απαραίτητο  
        '                        θεση 20 μηκος έως 20 χαρακτήρες  

        '  "to2"  2      2,00
        '                   2 = δεύτερος τρόπος εξόφλησης π.χ ΚΑΡΤΑ                                          απαραίτητο 
        '                       (παίρνει τιμές 1-9 Σε αυτήν την περίπτωση θα πρέπει να προγραμματίσουμε 
        '                        στην Ταμειακή τις περιγραφές των αντίστοιχων Πληρωμών)
        '                   2,00   αξία τρόπου εξόφλησης θέση 12 μήκος 7 δεξιά στοίχηση                      απαραίτητο
        '                   Εάν σάν αξία δοθεί το 0,00 ή 0 κλείνει αυτόματα η απόδειξη
        '                   ΕΞΤΡΑ ΠΕΡΙΓΡΑΦΗ 20.Χ=Βοηθητική Περιγραφή για ΤΗΝ καρτα                       οχι απαραίτητο  
        '                        θεση 20 μηκος έως 20 χαρακτήρες  

        '  "to3"  3      2,00
        '                   3 = Τρίτος τρόπος εξόφλησης π.χ ΕΠΙΤΑΓΕΣ
        '                       (παίρνει τιμές 1-9 Σε αυτήν την περίπτωση θα πρέπει να προγραμματίσουμε 
        '                        στην Ταμειακή τις περιγραφές των αντίστοιχων Πληρωμών)
        '                   2,00   αξία τρόπου εξόφλησης θέση 12 μήκος 7 δεξιά στοίχηση                      απαραίτητο
        '                   Εάν σάν αξία δοθεί το 0,00 ή 0 κλείνει αυτόματα η απόδειξη
        '                   ΕΞΤΡΑ ΠΕΡΙΓΡΑΦΗ 20.Χ=Βοηθητική Περιγραφή για την ΕΠΙΤΑΓΗ                     οχι απαραίτητο  
        '                        θεση 20 μηκος έως 20 χαρακτήρες  


        '--------------------------------------------------------------------------------------------------------------
        'ΔΕΙΓΜΑ ΑΡΧΕΙΟΥ με Εκπτωση αξιακή        εντολή "mod"
        '--------------------------------------------------------------------------------------------------------------
        '"plu" 00-0004      ΕΜΠΟΡΕΥΜΑ 4                   1,000      5,00       23 3
        '"mod" -1,00         


    End Sub

    Function get_aritmisi() As Integer
        IsConnected("SELECT * FROM ARITMISI WHERE ID=1", False)
        get_aritmisi = 0
        While (myDR.Read())
            get_aritmisi = myDR("aritmisi")
        End While

    End Function

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim f As New fnewkod
        'f.barcode.Text = message.Text.Split(";")(0)
        'f.barcode.Enabled = False
        f.barcode.Focus()
        f.mode.Text = f.mode.Items(1).ToString
        f.ShowDialog()
        f.Close()


    End Sub

    Private Sub Barcode_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Barcode.GotFocus
        Barcode.BackColor = Color.Yellow
    End Sub

    Private Sub Barcode_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Barcode.KeyUp

        If e.KeyCode = 13 Then
            EYRESH()
        End If

    End Sub

    Sub EYRESH()

        Dim SQLDT3 As New DataTable
        Dim i As Integer = 1 'Val(Mid(btn.Name, InStr(btn.Name, "_") + 1, 1))
        Dim pos As Single = 1


        If BonusCard.BackColor = Color.Red Then
            BonusCard.BackColor = Color.Cyan
            If Mid(Barcode.Text, 1, 2) <> "91" Then
                message.Text = "ΛΑΘΟΣ . ΔΕΝ ΕΙΝΑΙ ΚΑΡΤΑ"
                Barcode.Focus()
                Exit Sub
            End If
            ExecuteSQLQuery("SELECT * FROM EID WHERE KOD ='" + LTrim(Barcode.Text) + "'", SQLDT3)
            If SQLDT3.Rows.Count = 0 Then
                message.Text = "ΔΕΝ ΒΡΕΘΗΚΕ"
                EPISTROFI.BackColor = Color.Cyan
                f_bonus = ""
                BonusCard.Text = "BonusCard"
            Else
                message.Text = SQLDT3.Rows(0)("ONO").ToString()
                f_bonus = Barcode.Text

                If IsDBNull(SQLDT3.Rows(0)("pontoi")) Then
                    f_bonus_pontoi = 0
                Else
                    f_bonus_pontoi = Val(SQLDT3.Rows(0)("pontoi").ToString)
                End If


                BonusCard.Text = "BonusCard" + vbCrLf + f_bonus
            End If
            display.Text = ""
            Barcode.Text = ""
            Barcode.Focus()
            Exit Sub
            ' End If

        End If

        

        Dim fpa As Integer
        Dim lti5 As String

        Dim mkod, Tmhma As String

        If Barcode.Text.Substring(0, 2) = "21" Then
            ' Dim SQLDT4 As New DataTable
            ExecuteSQLQuery("SELECT TOP 1 * FROM EID WHERE KOD ='" + LTrim(Barcode.Text.Substring(0, 7)) + "'", SQLDT3)   'IN (SELECT KOD FROM BARCODES WHERE ERG like '%" + LTrim(Barcode.Text) + "%')", SQLDT3)
            If SQLDT3.Rows.Count = 0 Then
                message.Text = Barcode.Text + "; ΔΕΝ ΒΡΕΘΗΚΕ"
                display.Text = ""
                Barcode.Text = ""
                EPISTROFI.BackColor = Color.Cyan
                Barcode.Focus()
                Exit Sub
            End If
            If IsDBNull(SQLDT3.Rows(0)("FPA")) Then
                fpa = 2
            Else
                If SQLDT3.Rows(0)("FPA") > 5 Then
                    fpa = 2
                Else
                    fpa = SQLDT3.Rows(0)("FPA")
                End If
            End If
            pos = Val(Barcode.Text.Substring(7, 5)) / 1000

            mkod = SQLDT3.Rows(0)("KOD").ToString()
            lti5 = SQLDT3.Rows(0)("LTI5").ToString()
            Tmhma = SQLDT3.Rows(0)("NUM1").ToString()
            add_row(SQLDT3.Rows(0)("ONO").ToString(), pos, lti5, fpa, mkod, Tmhma)
            display.Text = ""
            Barcode.Text = ""
            Barcode.Focus()

            Exit Sub

        End If




        ' Dim SQLDT4 As New DataTable
        ExecuteSQLQuery("SELECT TOP 1 * FROM EID WHERE KOD ='" + LTrim(Barcode.Text) + "'", SQLDT3)   'IN (SELECT KOD FROM BARCODES WHERE ERG like '%" + LTrim(Barcode.Text) + "%')", SQLDT3)

        If SQLDT3.Rows.Count = 0 Then
            message.Text = Barcode.Text + "; ΔΕΝ ΒΡΕΘΗΚΕ"
            display.Text = ""
            Barcode.Text = ""
            EPISTROFI.BackColor = Color.Cyan
            Barcode.Focus()
            Exit Sub
        End If






        If ERVTHSH.BackColor = Color.Red Then
            message.Text = "Τιμή : " + SQLDT3.Rows(0)("LTI5").ToString()
            ERVTHSH.BackColor = Color.Cyan
            Barcode.Text = ""
            Barcode.Focus()
            Exit Sub
        End If





        'αν ειναι πατημενο τοπ Χ παρε εκέινη την ποσότητα
        If F_posothta > 0 And F_posothta < 100 Then
            'If b_X.BackColor = Color.Purple Then
            b_X.BackColor = Color.LightSkyBlue
            pos = F_posothta
            F_posothta = 1
            'display.Text = ""
            b_X.Text = "X"
        End If





        If IsDBNull(SQLDT3.Rows(0)("FPA")) Then
            fpa = 2
        Else
            If SQLDT3.Rows(0)("FPA") > 5 Then
                fpa = 2
            Else
                fpa = SQLDT3.Rows(0)("FPA")
            End If


        End If


        mkod = SQLDT3.Rows(0)("KOD").ToString()
        lti5 = SQLDT3.Rows(0)("LTI5").ToString()
        Tmhma = SQLDT3.Rows(0)("NUM1").ToString()
        add_row(SQLDT3.Rows(0)("ONO").ToString(), pos, lti5, fpa, mkod, Tmhma)
        display.Text = ""
        Barcode.Text = ""
        Barcode.Focus()



    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ERVTHSH.Click
        ERVTHSH.BackColor = Color.Red
        Barcode.Focus()

        'Dim SQLDT3 As New DataTable
        'ExecuteSQLQuery("SELECT * FROM EID WHERE KOD='" + LTrim(display.Text) + "'", SQLDT3)
        'If SQLDT3.Rows.Count > 0 Then
        '    SHOWTIMH.Text = SQLDT3.Rows(0)("LTI5").ToString()
        'End If

        'display.Text = ""



    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Barcode.Text = display.Text
        display.Text = ""
        EYRESH()



        'Dim SQLDT3 As New DataTable
        'ExecuteSQLQuery("SELECT * FROM EID WHERE KOD='" + LTrim(display.Text) + "'", SQLDT3)
        'Dim i As Integer = 1 'Val(Mid(btn.Name, InStr(btn.Name, "_") + 1, 1))
        'Dim pos As Single = 1


        'If SQLDT3.Rows.Count = 0 Then
        '    ' Dim SQLDT4 As New DataTable
        '    ExecuteSQLQuery("SELECT * FROM EID WHERE KOD IN (SELECT KOD FROM BARCODES WHERE ERG='" + LTrim(display.Text) + "')", SQLDT3)
        '    If SQLDT3.Rows.Count = 0 Then
        '        message.Text = "ΔΕΝ ΒΡΕΘΗΚΕ"
        '        display.Text = ""
        '        Exit Sub
        '    End If
        'Else
        '    'αν ειναι πατημενο τοπ Χ παρε εκέινη την ποσότητα
        '    If F_posothta > 0 And F_posothta < 100 Then
        '        'If b_X.BackColor = Color.Purple Then
        '        b_X.BackColor = Color.LightSkyBlue
        '        pos = F_posothta
        '        'display.Text = ""
        '        b_X.Text = "X"
        '    End If
        'End If
        'Dim fpa As Integer
        'Dim lti5 As String

        'fpa = SQLDT3.Rows(0)("FPA")
        'lti5 = SQLDT3.Rows(0)("LTI5").ToString()

        'add_row(SQLDT3.Rows(0)("ONO").ToString(), pos, lti5, fpa)
        'display.Text = ""
        'Barcode.Focus()




    End Sub

    Private Sub Panel3_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel3.Paint



        ' Form3.Show()

        Barcode.Focus()

    End Sub


    Private Sub EPISTROFI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EPISTROFI.Click
        If EPISTROFI.BackColor = Color.LightSkyBlue Then



            ' ΕΠΙΣΤΡΟΦΗ  ENABLE
            EPISTROFI.BackColor = Color.Red
            F_EPISTROFH = 1

        Else
            EPISTROFI.BackColor = Color.LightSkyBlue
            F_EPISTROFH = 0

        End If
        'EPISTROFI.Text = "X " + LTrim(display.Text)

        display.Text = ""
        Barcode.Focus()

    End Sub

    Private Sub Button41_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button41.Click

        Dim ek As Single = Math.Round(Val(Replace(display.Text, ",", ".")), 2)

        If ek > 0 Then
            If ek <= 0.00001 + Math.Round(Val(Replace(DGr1.Rows(DGr1.RowCount - 1).Cells("ajia").Value, ",", ".")), 2) Then
                'ek = Math.Round(ek * DGr1.Rows(DGr1.RowCount - 1).Cells("ajia").Value / 100, 2)
                DGr1.Rows(DGr1.RowCount - 1).Selected = True
                DGr1.Rows(DGr1.RowCount - 1).Cells("ekpt").Value = ek
                CalSumTotal()
                display.Text = ""
            Else ' ΠΟΛΥ ΜΕΓΑΛΗ ΕΚΠΤΩΣΗ
                message.Text = " ΛΑΘΟΣ ΕΚΠΤΩΣΗ ΥΠΕΡΒΑΙΝΕΙ ΤΗΝ ΑΞΙΑ "
                display.Text = ""
            End If
        End If




        Barcode.Focus()







    End Sub

    Private Sub Button40_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button40.Click
        Dim ek As Single = Val(display.Text)
        If ek > 0 And ek <= 100 Then
            ek = Math.Round(ek * DGr1.Rows(DGr1.RowCount - 1).Cells("ajia").Value / 100, 2)
            DGr1.Rows(DGr1.RowCount - 1).Selected = True
            DGr1.Rows(DGr1.RowCount - 1).Cells("ekpt").Value = ek
            CalSumTotal()
            display.Text = ""
        Else

            message.Text = "ΛΑΘΟΣ ΕΚΠΤΩΣΗ"
            display.Text = ""
        End If



        Barcode.Focus()

    End Sub

    Private Sub Barcode_Layout(ByVal sender As Object, ByVal e As System.Windows.Forms.LayoutEventArgs) Handles Barcode.Layout

    End Sub

    Private Sub Barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Barcode.LostFocus
        Barcode.BackColor = Color.White
    End Sub

    Private Sub Barcode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Barcode.TextChanged

    End Sub


    Private Sub OLIKI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OLIKI.Click
        Dim ANS As Integer
        ANS = MsgBox("ΝΑ ΑΚΥΡΩΘΕΙ ΟΛΗ Η ΑΠΟΔΕΙΞΗ ;", MsgBoxStyle.YesNo)
        If ANS = vbYes Then
            DGr1.Rows.Clear()
            cash.Text = ""
            creditcard.Text = ""
            coupon.Text = ""
            Total.Text = ""
            resta.Text = ""
            eispr.Text = ""
            display.Text = ""

        End If


        Barcode.Focus()





    End Sub

    Private Sub BonusCard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BonusCard.Click
        If BonusCard.BackColor = Color.Red Then
            BonusCard.BackColor = Color.Cyan

        Else
            BonusCard.BackColor = Color.Red
        End If
        Barcode.Focus()


    End Sub

    Private Sub creditcard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Bcreditcard.Click
        Dim S As String
        Dim K As Integer
        '        Dim mfile As String = "c:\FISLINK\TESTFL.1" ' "\\logisthrio\Fislink\TESTFL.1"  '  "c:\FISLINK\TESTFL.1"  '\\POS1


        'ολικη πληρωμή με καρτα
        If GVAL(display.Text) = 0 Then
            creditcard.Text = VB6.Format(GVAL(Total.Text), "##0.00")
        Else
            creditcard.Text = VB6.Format(GVAL(display.Text), "##0.00")
        End If



        eispr.Text = VB6.Format(GVAL(cash.Text) + GVAL(creditcard.Text) + GVAL(coupon.Text), "###0.00")


        If GVAL(eispr.Text) < GVAL(Total.Text) Then

            message.Text = "Υπόλοιπο : " + Str(GVAL(Total.Text) - GVAL(eispr.Text))
            display.Text = ""
            Barcode.Focus()
            Exit Sub

        End If

        resta.Text = VB6.Format(Math.Round(GVAL(eispr.Text) - GVAL(Total.Text), 2), "##0.00")
        'resta.Text = VB6.Format(GVAL(eispr.Text) - GVAL(Total.Text), "##0.00")
        message.Text = "Ρέστα :  " + resta.Text
        close_receipt("2", "ΚΑΡΤΑ")

    End Sub

    Private Sub coupon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bcoupon.Click
        Dim S As String
        Dim K As Integer
        '        Dim mfile As String = "c:\FISLINK\TESTFL.1" ' "\\logisthrio\Fislink\TESTFL.1"  '  "c:\FISLINK\TESTFL.1"  '\\POS1
        coupon.Text = VB6.Format(GVAL(display.Text), "##0.00")


        eispr.Text = VB6.Format(GVAL(cash.Text) + GVAL(creditcard.Text) + GVAL(coupon.Text), "###0.00")


        If GVAL(eispr.Text) < GVAL(Total.Text) Then

            message.Text = "Υπόλοιπο : " + Str(GVAL(Total.Text) - GVAL(eispr.Text))
            display.Text = ""
            Barcode.Focus()
            Exit Sub

        End If

        resta.Text = VB6.Format(Math.Round(GVAL(eispr.Text) - GVAL(Total.Text), 2), "##0.00")

        'resta.Text = VB6.Format(GVAL(eispr.Text) - GVAL(Total.Text), "##0.00")
        message.Text = "Ρέστα :  " + resta.Text
        close_receipt("3", "ΚΟΥΠΟΝΙ")



    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ekptApod.Click
        ' add_row(btn.Text, pos, abut(i, ctim), abut(i, cfpa))

        Dim ek As Single = Math.Round(Val(Replace(display.Text, ",", ".")), 2)

        If ekptApod.BackColor = Color.Red Then
            f_EkptApod = 0
            ekptApod.Text = "Εκπτ.Αποδ"
            ekptApod.BackColor = Color.Aqua
            CalSumTotal()
        Else

            If ek > 0 Then
                If ek <= 0.00001 + Math.Round(Val(Replace(Total.Text, ",", ".")), 2) Then
                    'ek = Math.Round(ek * DGr1.Rows(DGr1.RowCount - 1).Cells("ajia").Value / 100, 2)
                    f_EkptApod = ek
                    ekptApod.Text = "Εκπτ.Αποδ" + " " + VB6.Format(f_EkptApod, "##0.00")
                    ekptApod.BackColor = Color.Red
                    CalSumTotal()
                    display.Text = ""
                Else ' ΠΟΛΥ ΜΕΓΑΛΗ ΕΚΠΤΩΣΗ
                    message.Text = " ΛΑΘΟΣ ΕΚΠΤΩΣΗ ΥΠΕΡΒΑΙΝΕΙ ΤΗΝ ΑΞΙΑ "
                    display.Text = ""
                End If
            End If


        End If


        Barcode.Focus()





    End Sub

    Private Sub Allagh_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Allagh.CheckedChanged
        If Allagh.Checked = True Then
            Dim c As String = InputBox("δωσε κωδικό")
            If c = "12345" Then
                Allagh.Checked = True
            End If
        End If

    End Sub

    Private Sub Button2_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ANS As Integer
        ANS = MsgBox("ΝΑ ΤΥΠΩΘΕΙ Η ΤΕΛΕΥΤΑΙΑ ΑΠΟΔΕΙΞΗ ;", MsgBoxStyle.YesNo)
        If ANS = vbYes Then
            FileCopy(F_FILE_EFEDR, F_mFile)
        End If
        Barcode.Focus()

    End Sub

    Private Sub newkod_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles newkod.Click
        Dim f As New fnewkod
        f.barcode.Text = message.Text.Split(";")(0)
        f.barcode.Enabled = False
        f.ShowDialog()
        f.Close()

    End Sub
End Class