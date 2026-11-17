Public Class ScegliSend

    Private Sub cmdSend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSend.Click


        If rbSendEmail.Checked = True Then


            Call SendEmail()


        ElseIf rbSendWEBSERVER.Checked = True Then

            Call SendWebServer()


        ElseIf rbSendMail.Checked = True Then


            frmMain.tsbSendPKwithMail_Click(Me, e)


        End If



        Me.Close()



    End Sub

    Private Sub cmdAnnulla_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAnnulla.Click

        Me.Close()

    End Sub

    Private Sub ScegliSend_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        'rbSendEmail.Checked = True

        'rbSendMail.Checked = False


    End Sub

End Class