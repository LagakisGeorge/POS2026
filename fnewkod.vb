Public Class fnewkod

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click


        If mode.Text.Substring(0, 1) = "1" Then
            Try

                ExecuteSQL("insert into EID (KOD,ERG,FPA,LTI5,ONO,NUM1) VALUES('" + barcode.Text + "','" + barcode.Text + "'," + fpa.Text + "," + Replace(lti5.Text, ",", ".") + ",'" + ono.Text + "'," + tmhma.Text + ")")
                Me.Close()

            Catch ex As Exception
                MsgBox("ΔΕΝ ΑΠΟΘΗΚΕΥΤΗΚΕ")
            End Try
        Else  'διορθωση
            Try


                ExecuteSQL("update EID SET ONO='" + ono.Text + "' WHERE KOD='" + barcode.Text + "'")
                ExecuteSQL("update EID SET FPA=" + fpa.Text + " WHERE KOD='" + barcode.Text + "'")
                ExecuteSQL("update EID SET NUM1=" + tmhma.Text + " WHERE KOD='" + barcode.Text + "'")
                ExecuteSQL("update EID SET LTI5=" + Replace(lti5.Text, ",", ".") + " WHERE KOD='" + barcode.Text + "'")
                Me.Close()
            Catch ex As Exception
                MsgBox("ΔΕΝ ΑΠΟΘΗΚΕΥΤΗΚΕ H ΔΙΟΡΘΩΣΗ")
            End Try
        End If


    End Sub

    Private Sub barcode_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles barcode.Leave
        ExecuteSQLQuery("SELECT KOD,ONO,FPA,NUM1,LTI5 FROM EID WHERE KOD='" + barcode.Text + "'", sqlDT)
        If sqlDT.Rows.Count > 0 Then
            barcode.Enabled = False
            'ERG.ENABLED = False


            ono.Text = sqlDT.Rows(0)("ONO")
            fpa.Text = sqlDT.Rows(0)(2)
            tmhma.Text = sqlDT.Rows(0)(3)
            lti5.Text = sqlDT.Rows(0)(4)


        End If
    End Sub

    Private Sub barcode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles barcode.TextChanged

    End Sub
End Class