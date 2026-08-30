Option Strict Off
Option Explicit On

Imports System.Data.OleDb
Imports System.Data.SqlClient



Module Module1
	Public mFB2, mFE, MFB, mFB1, ESC As Object
    Public gConnect As String
    Public gConnectSqlClient As String

	Public Gdb As New ADODB.Connection
    Public sqlDT As New DataTable

    Public myConn As New OleDbConnection
    Public myCmd As New OleDbCommand
    Public myDR As OleDbDataReader



	Declare Function GetCurrentTime Lib "kernel32"  Alias "GetTickCount"() As Integer
	' Declare Function GetCurrentTime Lib "USER" Alias "GETCURRENTTIME" () As Long
	Function MILSEC(ByVal T As Integer) As Object
		Dim a As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		a = GetCurrentTime()
		'UPGRADE_WARNING: Couldn't resolve default property of object a. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Do While GetCurrentTime() - a < T
			System.Windows.Forms.Application.DoEvents()
		Loop 
		
    End Function


    Public Function ExecuteSQL(ByVal SQLQuery As String) As Integer
        'αν χρησιμοποιώ  byref  tote prepei να δηλωθεί   
        'Dim DTI As New DataTable

        Dim rows As Integer
        Try
            Dim sqlCon As New OleDbConnection(gConnect)

            'Dim sqlDA As New OleDbDataAdapter(SQLQuery, sqlCon)

            Dim sqlCB As New OleDbCommand(SQLQuery, sqlCon)  ' OleDbCommandBuilder(sqlDA)
            sqlCB.Connection.Open()
            rows = sqlCB.ExecuteNonQuery

            ExecuteSQL = rows



        Catch 'ex As Exception
            'MsgBox("Error: " & ex.ToString)
            'If Err.Number = 5 Then
            '    MsgBox("Invalid Database, Configure TCP/IP", MsgBoxStyle.Exclamation, "Sales and Inventory")
            'Else
            '    MsgBox("Error : " & ex.Message)
            'End If
            'MsgBox("Error No. " & Err.Number & " Invalid database or no database found !! Adjust settings first", MsgBoxStyle.Critical, "Sales And Inventory")
            MsgBox(Err.Description + Chr(13) + SQLQuery)
        End Try
        'Return sqlDT
    End Function

    Public Sub ExecuteSQLQuery(ByVal SQLQuery As String, ByRef SQLDT As DataTable, ByVal DATABASE As String)
        'αν χρησιμοποιώ  byref  tote prepei να δηλωθεί   
        'Dim DTI As New DataTable


        Try


            Dim CC As String = gConnect.Split(";")(3) 'Initial Catalog=EMP
            CC = CC.Split("=")(0) + "=" + DATABASE
            '                        0                               1                    2            3            4               5
            'GCONNECT2="Provider=SQLOLEDB.1 ;Persist Security Info=True;Data Source=.\SQL17;Initial Catalog=EMP;User Id=sa;Password=12345678"
            Dim LCONNCET As String = gConnect.Split(";")(0) + ";" + gConnect.Split(";")(1) + ";" + gConnect.Split(";")(2) + ";" + CC + ";" + gConnect.Split(";")(4) + ";" + gConnect.Split(";")(5)




            Dim sqlCon As New OleDbConnection(LCONNCET)

            Dim sqlDA As New OleDbDataAdapter(SQLQuery, sqlCon)

            Dim sqlCB As New OleDbCommandBuilder(sqlDA)
            SQLDT.Reset() ' refresh 
            sqlDA.Fill(SQLDT)
            ' sqlDA.Fill(sqlDaTaSet, "PEL")

        Catch 'ex As Exception
            'MsgBox("Error: " & ex.ToString)
            'If Err.Number = 5 Then
            '    MsgBox("Invalid Database, Configure TCP/IP", MsgBoxStyle.Exclamation, "Sales and Inventory")
            'Else
            '    MsgBox("Error : " & ex.Message)
            'End If
            'MsgBox("Error No. " & Err.Number & " Invalid database or no database found !! Adjust settings first", MsgBoxStyle.Critical, "Sales And Inventory")
            '  SAVE_ERROR(Err.Description & " in ExecuteSQLQueryD " & DATABASE & " " & SQLQuery & Erl())
            'MsgBox(Err.Description + Chr(13) + SQLQuery)
        End Try
        'Return sqlDT
    End Sub



    Public Function checkServer() As Boolean
        Dim c As String


        Dim fileName As String = Application.StartupPath & "\Config.ini"   ';"d:\test.txt"

        ' Dim fileNameOutput As String = "d:\testOutput.txt"


        ' Using writer As New IO.StreamWriter(fileNameOutput)
        Dim tmpStr As String

        Using reader As New IO.StreamReader(fileName)


            While Not reader.EndOfStream()

                tmpStr = reader.ReadLine()
                Exit While
                'writer.WriteLine(result & " some extra text")

            End While


        End Using
        gConnect = tmpStr
        Dim sqlCon As New OleDbConnection
        sqlCon.ConnectionString = gConnect
        sqlCon.Open()
        checkServer = True
        sqlCon.Close()



        Exit Function


        'FileOpen(1, mfile, OpenMode.Input)
        'DS = LineInput(1)
        'gConnect = LineInput(1)
        'gConnect2 = LineInput(1)
        'FileClose(1)



        ' End Using

        'c = Application.StartupPath & "\Config.ini"

        Try

            '    With FrmSERVERSETTINGS
            '        .OpenFileDialog1.FileName = c
            '        openedFileStream = .OpenFileDialog1.OpenFile()
            '    End With

            '    ReDim dataBytes(openedFileStream.Length - 1) 'Init 
            '    openedFileStream.Read(dataBytes, 0, openedFileStream.Length)
            '    openedFileStream.Close()
            '    tmpStr = System.Text.Encoding.Unicode.GetString(dataBytes)

            '    With FrmSERVERSETTINGS
            If Split(tmpStr, ":")(4) = "1" Then
                'network


                ' HTAN "Provider=SQLOLEDB.1;Persist Security Info=True;"


                gConnectSqlClient = "" & _
                           "Data Source=" & Split(tmpStr, ":")(1) & _
                           ";Initial Catalog=" & Split(tmpStr, ":")(5) & _
                           ";User Id=" & Split(tmpStr, ":")(2) & _
                           ";Password=" & Split(tmpStr, ":")(3)

                gConnect = "Provider=SQLOLEDB.1;Persist Security Info=True;" & gConnectSqlClient


                'gConSQL = "Server=" & Split(tmpStr, ":")(1) & ";Database=" & Split(tmpStr, ":")(5) & ";User Id=" & Split(tmpStr, ":")(2) & ";Password=" & Split(tmpStr, ":")(3)
                'Server=myServerName\myInstanceName;Database=myDataBase;User Id=myUsername;
                'Password=myPassword;
            Else
                'local
                'MsgBox(Split(tmpStr, ":")(1))
                gConnect = "Provider=SQLOLEDB;Server=" & Split(tmpStr, ":")(1) & _
                           ";Database=MERCURY; Trusted_Connection=yes;"

                ' gConSQL = "Data Source=" & Split(tmpStr, ":")(1) & ";Integrated Security=True;database=MERCURY"
                'cnString = "Data Source=localhost\SQLEXPRESS;Integrated Security=True;database=YGEIA"

            End If
            '    End With
            '  Dim sqlCon As New OleDbConnection
            sqlCon.ConnectionString = gConnect
            sqlCon.Open()
            checkServer = True
            sqlCon.Close()

            '    '            Dim GDB As New ADODB.Connection
            '    GDB.Open(gConnect)
        Catch ex As Exception
            checkServer = False
            MsgBox("εξοδος λογω μη σύνδεσης με βάση δεδομένων")
            End
        End Try
    End Function




    Public Function getControlFromName( _
           ByRef frm As Windows.Forms.Form, _
           ByVal controlName As String, ByVal index As Short, _
           ByVal separator As String) As System.Windows.Forms.Control


        controlName = controlName & separator & index
        For Each ctl As Control In frm.Controls
            If String.Compare(ctl.Name, controlName, True) = 0 Then
                Return ctl
            End If
        Next ctl
        Return Nothing 'Could not find this control by name
    End Function
    'IsConnected("Insert into TIM (KPE,ATIM,HME) values('" & _
    '                        LV.SelectedItems(0).SubItems(5).Text & "','" & _
    '                        gAtim & "','" & _
    '                       Format(Now, "dd/MM/yyyy") & "')", True)


    '        IsConnected("SELECT * FROM TIM WHERE ATIM='" + gAtim + "'", False)
    '        myDR.Read()
    '        gID_NUM = myDR("ID_NUM")

    Public Function IsConnected(ByVal strQry As String, ByVal ver As Boolean)
        Try

            If myConn.State = ConnectionState.Open Then myConn.Close()
            myConn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Database.mdb;"
            myConn.Open()

            myCmd.CommandText = strQry
            myCmd.Connection = myConn

            If ver = False Then
                myDR = myCmd.ExecuteReader() 'For reading query
            Else
                myCmd.ExecuteNonQuery() 'For updating query
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Function

    Function FINDPARAMETROI(ByVal KATEG As Integer, ByVal FORMA As String, _
                        ByVal parametros As String, _
                        ByVal DEFAU As String, _
                        ByVal SXOLIA As String)

        '<EhHeader>
        'On Error GoTo FINDPARAMETROI_Err

        '</EhHeader>
        ' f_autoNumber = Val(FINDPARAMETROI(1, "PELAT2", "F_autoNumber", "0", "Αρίθμηση αυτόματη 00-00-000  =1 Οχι=0"))
        'F_1ST_CHOICE = Val(FindParametroi(1,"PAR2", "F_1ST_CHOICE", "2", "Πρoεπιλεγμένο παραστατικό")) 'posa psifia tha exei h kathe seira
        Dim R As New ADODB.Recordset
        Dim sqldt22 As New DataTable

        Dim sql As String

100:    If DEFAU = "DELETE" Then
110:        ExecuteSQLQuery("DELETE FROM PARAMETROI WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
120:        FINDPARAMETROI = 0

            Exit Function

        End If

130:    If DEFAU = "UPDATE" Then
140:        ExecuteSQLQuery("UPDATE PARAMETROI SET VAR='" + parametros + "' WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
150:        FINDPARAMETROI = 0

            Exit Function

        End If

        Dim N As Long

        'SEIR_SELID1

160:    sql = "select * from PARAMETROI where FORMA='" + FORMA + "' AND VAR='" + Trim(parametros) + "'"

170:    ' R.Open(sql, Gdb, adOpenDynamic, adLockBatchOptimistic)

        ExecuteSQLQuery(sql, sqldt22)


        Dim ll As Long

        ' ll = sqldt22.Rows(0)("SXOLIA").DefinedSize

180:    If sqldt22.Rows.Count = 0 Then
190:        sql = "insert into PARAMETROI (FORMA,VAR,TIMH,SXOLIA) VALUES ('" + FORMA + "','" + parametros + "','" + DEFAU + "','" + Mid(SXOLIA, 1, ll) + "')"

            '200:        Gdb.Execute(sql, N)
            ExecuteSQLQuery(sql)
            FINDPARAMETROI = DEFAU
212:    Else

214:        If IsDBNull(sqldt22.Rows(0)("TIMH")) Then
                ExecuteSQLQuery("UPDATE PARAMETROI SET TIMH='" + DEFAU + "' WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
                FINDPARAMETROI = DEFAU
219:        Else
220:            FINDPARAMETROI = Trim(sqldt22.Rows(0)("TIMH"))
221:        End If

222:    End If

        On Error Resume Next

        'Dim n As Long

230:    If Mid(SXOLIA, 1, 20) <> Mid(sqldt22.Rows(0)("SXOLIA"), 1, 20) Then
240:        ExecuteSQLQuery("UPDATE PARAMETROI SET SXOLIA='" + Mid(SXOLIA, 1, ll) + "' WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
        End If

250:    If IsDBNull(sqldt22.Rows(0)("SXOLIA")) Then
260:        ExecuteSQLQuery("UPDATE PARAMETROI SET SXOLIA='" + SXOLIA + "' WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
        End If


        If IsDBNull(sqldt22.Rows(0)("KATEG")) Then
            ExecuteSQLQuery("UPDATE PARAMETROI SET KATEG=1 WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
        End If


        If KATEG <> sqldt22.Rows(0)("KATEG") Then
            ExecuteSQLQuery("UPDATE PARAMETROI SET KATEG=" + Str(KATEG) + " WHERE  FORMA='" + FORMA + "' AND VAR='" + parametros + "'")
        End If








270:    ' R.MoveNext()

        '280:    If Not R.EOF Then
        '290:        If parametros = Trim(sqldt22.Rows(0)("VAR")) Then

        '300:            ExecuteSQLQuery("DELETE FROM PARAMETROI  WHERE  ID=" + Str(sqldt22.Rows(0)("ID")))
        '            End If
        '        End If

        '<EhFooter>
        Exit Function

        'Dim sqlCon As New OleDbConnection
        'sqlCon.ConnectionString = gConnect
        'sqlCon.Open()

    End Function

    Public Function ExecuteSQLQuery(ByVal SQLQuery As String) As DataTable
        Try
            Dim sqlCon As New OleDbConnection(gConnect)

            Dim sqlDA As New OleDbDataAdapter(SQLQuery, sqlCon)

            Dim sqlCB As New OleDbCommandBuilder(sqlDA)
            sqlDT.Reset() ' refresh 
            sqlDA.Fill(sqlDT)
            'rowsAffected = command.ExecuteNonQuery();
            ' sqlDA.Fill(sqlDaTaSet, "PEL")

        Catch ex As Exception
            MsgBox("Error: " & ex.ToString)
            If Err.Number = 5 Then
                MsgBox("Invalid Database, Configure TCP/IP", MsgBoxStyle.Exclamation, "Sales and Inventory")
                End

            Else
                MsgBox("Error : " & ex.Message)
            End If
            MsgBox("Error No. " & Err.Number & " Invalid database or no database found !! Adjust settings first", MsgBoxStyle.Critical, "Sales And Inventory")
            MsgBox(SQLQuery)
        End Try
        Return sqlDT
    End Function
    Public Sub ExecuteSQLQuery(ByVal SQLQuery As String, ByRef SQLDT2 As DataTable)
        'αν χρησιμοποιώ  byref  tote prepei να δηλωθεί   
        'Dim DTI As New DataTable


        Try
            Dim sqlCon As New OleDbConnection(gConnect)

            Dim sqlDA As New OleDbDataAdapter(SQLQuery, sqlCon)

            Dim sqlCB As New OleDbCommandBuilder(sqlDA)
            SQLDT2.Reset() ' refresh 
            sqlDA.Fill(SQLDT2)
            ' sqlDA.Fill(sqlDaTaSet, "PEL")

        Catch ex As Exception
            MsgBox("Error: " & ex.ToString)
            If Err.Number = 5 Then
                MsgBox("Invalid Database, Configure TCP/IP", MsgBoxStyle.Exclamation, "Sales and Inventory")
            Else
                MsgBox("Error : " & ex.Message)
            End If
            MsgBox("Error No. " & Err.Number & " Invalid database or no database found !! Adjust settings first", MsgBoxStyle.Critical, "Sales And Inventory")
            MsgBox(SQLQuery)
        End Try
        'Return sqlDT
    End Sub

    Function ADD_FIELD(ByVal TABLE, ByVal FIELD, ByVal FIELDTYPE)
        '-----------------------------------------------------------------------------------
        Dim R As New ADODB.Recordset
        Dim sql
        On Error GoTo CREATE_TABLE
        sql = "SELECT TOP 1 * FROM " + TABLE + ";"
        ' MDIForm1.Caption = TABLE + FIELD

        ExecuteSQLQuery(sql)

        'R.Open(sql, gDB, adOpenForwardOnly, adLockReadOnly)
        On Error Resume Next

        Dim K As Long
        Dim OK As Integer
        OK = 0
        For Each column As DataColumn In sqlDT.Columns
            If column.ColumnName = FIELD Then
                OK = 1
            End If
        Next

        ADD_FIELD = 0
        If OK = 0 Then
            sql = "alter table " + TABLE + " ADD " + FIELD + " " + FIELDTYPE
            ADD_FIELD = 1
            'On Error GoTo 0
            ExecuteSQLQuery(sql)
        End If

        Exit Function

CREATE_TABLE:
        ExecuteSQLQuery("create table " + TABLE + "  (" + FIELD + " " + FIELDTYPE + ")")





    End Function


























End Module