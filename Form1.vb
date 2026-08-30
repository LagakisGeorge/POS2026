
Imports System.Data.SqlClient
Imports EXCEL = Microsoft.Office.Interop.Excel

' Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

Public Class Form1
    '"Provider=SQLOLEDB.1;Persist Security Info=True;
    'Data Source=logisthrio\sqlexpress,1374;Initial Catalog=EMP;User Id=sa;Password=12345678"
    Dim connectionString As String = gConnectSqlClient '"Data Source=logisthrio\sqlexpress,1374;Initial Catalog=EMP;User Id=sa;Password=12345678"

    'gConnect '"Data Source=HPPC\SQL14;Initial Catalog=EMP;Integrated Security=True"
    Dim sql As String = "SELECT * FROM PARAMETROI where FORMA='POS' "



    Dim connection As New SqlConnection(connectionString)
    'Dim sCommand As SqlCommand = New SqlCommand(sql, connection)
    Dim dataadapter As New SqlDataAdapter(sql, connection)
    Dim cb As SqlCommandBuilder = New SqlCommandBuilder(dataadapter)


    Dim ds As New DataSet()
    Dim sTable As New DataTable


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        BROW()
    End Sub
    Sub BROW()
        'connection.Open()
        'dataadapter.Fill(ds, String.Format("{0}", "PARAMETROI"))
        'sTable = ds.Tables("PARAMETROI")
        'connection.Close()
        'DataGridView1.DataSource = ds
        'DataGridView1.DataMember = "PARAMETROI"

        'Dim table As New DataTable
        'Dim connection As New SqlConnection(My.Settings.ConnectionString)
        Try
            connection.Open()
            dataadapter.Fill(ds, String.Format("{0}", "PARAMETROI"))
            DataGridView1.DataSource = ds
            DataGridView1.DataMember = "PARAMETROI"
            ' ds.Clear()
            'Dim command As SqlCommand = connection.CreateCommand
            'command.CommandText = "SELECT * FROM Students"
            'sTable.Load(sCommand.ExecuteReader)
            'sCommand.Dispose()
            'DataGridView1.DataSource = sTable
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            connection.Close()
        End Try
        'Previous Lesson | Next Lesson - See more at: http://www.visual-basic-tutorials.com/Tutorials/Controls/DataGridView.html#sthash.QlSOAFNE.dpuf



        'You can make entire dataGridView as ReadOnly.

        '        DataGridView1.ReadOnly = True

        'You can make entire row as ReadOnly

        'dataGridView1.Rows(index).ReadOnly = true

        'You can make entire Column as ReadOnly




        DataGridView1.Columns(3).Width = 2000



        DataGridView1.Columns(0).ReadOnly = True
        DataGridView1.Columns(1).ReadOnly = True


        DataGridView1.Columns(3).ReadOnly = True
        DataGridView1.Columns(4).ReadOnly = True
        DataGridView1.Columns(5).ReadOnly = True


        ' DataGridView1.Rows(Index).Visible = False

        ' DataGridView1.Columns(Index).Visible = False




        '        You can make entire dataGridView as ReadOnly.

        '        DataGridView1.ReadOnly = True

        'You can make entire row as ReadOnly

        'dataGridView1.Rows(index).ReadOnly = true

        'You can make entire Column as ReadOnly

        'dataGridView1.Columns(index).ReadOnly = true







        'ADD COMBO BOX

        'Dim cmb As New DataGridViewComboBoxColumn()
        'cmb.HeaderText = "Select Data"
        'cmb.Name = "cmb"
        'cmb.MaxDropDownItems = 4
        'cmb.Items.Add("True")
        'cmb.Items.Add("False")
        'DataGridView1.Columns.Add(cmb)



        'ADD IMAGE COLUMN
        'Dim img As New DataGridViewImageColumn()
        'Dim inImg As Image = Image.FromFile("Image Path")
        'img.Image = inImg
        'DataGridView1.Columns.Add(img)
        'img.HeaderText = "Image"
        'img.Name = "img"




        ' Dim row As DataGridViewRow = Me.DataGridView1.RowTemplate
        ' row.DefaultCellStyle.BackColor = Color.Bisque
        ' row.Height = 35
        ' row.MinimumHeight = 20






        DataGridView1.GridColor = Color.Red
        DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None
        DataGridView1.BackgroundColor = Color.LightGray

        DataGridView1.DefaultCellStyle.SelectionBackColor = Color.Cyan
        DataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black

        DataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.[True]

        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.AllowUserToResizeColumns = False

        DataGridView1.RowsDefaultCellStyle.BackColor = Color.Bisque
        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige






    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim dv As DataView
        'ΒΑΖΩ ΦΙΛΤΡΟ FORMA = 'PAR1'
        dv = New DataView(ds.Tables(0), "FORMA = 'PAR1' ", "FORMA Desc", DataViewRowState.CurrentRows)
        DataGridView1.DataSource = dv
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        'ΣΟΡΤΑΡΩ ΤΗΝ 1Η ΚΟΛΟΝΑ
        DataGridView1.Sort(DataGridView1.Columns(4), System.ComponentModel.ListSortDirection.Ascending)
    End Sub


    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim chk As New DataGridViewCheckBoxColumn()
        DataGridView1.Columns.Add(chk)
        chk.HeaderText = "Check Data"
        chk.Name = "chk"
        DataGridView1.Rows(2).Cells(3).Value = True
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim xlApp As EXCEL.Application
        Dim xlWorkBook As EXCEL.Workbook
        Dim xlWorkSheet As EXCEL.Worksheet
        Dim misValue As Object = System.Reflection.Missing.Value

        Dim i As Int16, j As Int16

        xlApp = New EXCEL.ApplicationClass
        xlWorkBook = xlApp.Workbooks.Add(misValue)
        xlWorkSheet = xlWorkBook.Sheets(1) '(sheet1")


        For i = 0 To DataGridView1.RowCount - 2
            For j = 0 To DataGridView1.ColumnCount - 1
                xlWorkSheet.Cells(i + 1, j + 1) = DataGridView1(j, i).Value.ToString()
            Next
        Next
        xlApp.Visible = True
        MessageBox.Show("ΚΛΕΙΣΙΜΟ EXCEL")
        xlWorkBook.SaveAs("c:\MERCVB\informations.xlsX", EXCEL.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, _
         EXCEL.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue)
        xlWorkBook.Close(True, misValue, misValue)
        xlApp.Quit()

        'releaseObject(xlWorkSheet)
        'releaseObject(xlWorkBook)
        'releaseObject(xlApp)


    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim MyConnection As System.Data.OleDb.OleDbConnection
        Dim DtSet As System.Data.DataSet
        Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
        MyConnection = New System.Data.OleDb.OleDbConnection("provider=Microsoft.Jet.OLEDB.4.0;Data Source='c:\vb.net-informations.xls';Extended Properties=Excel 8.0;")
        MyCommand = New System.Data.OleDb.OleDbDataAdapter("select * from [Sheet1$]", MyConnection)
        MyCommand.TableMappings.Add("Table", "Net-informations.com")
        DtSet = New System.Data.DataSet
        MyCommand.Fill(DtSet)
        DataGridView1.DataSource = DtSet.Tables(0)
        MyConnection.Close()

    End Sub

    Private Sub new_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles new_btn.Click
        DataGridView1.[ReadOnly] = False
        save_btn.Enabled = True
        new_btn.Enabled = False
        delete_btn.Enabled = False
    End Sub

    Private Sub delete_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles delete_btn.Click
        If MessageBox.Show("Do you want to delete this row ?", "Delete", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            DataGridView1.Rows.RemoveAt(DataGridView1.SelectedRows(0).Index)
            dataadapter.Update(ds, "PARAMETROI") ' sTable)
        End If
    End Sub

    Private Sub save_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles save_btn.Click
        dataadapter.Update(ds, "PARAMETROI") '  sTable)  '
        DataGridView1.[ReadOnly] = True
        save_btn.Enabled = False
        new_btn.Enabled = True
        delete_btn.Enabled = True
    End Sub























    Dim f_autoNumber As Integer

    Dim F_SER As Integer



    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BROW()

    End Sub
End Class