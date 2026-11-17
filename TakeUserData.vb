Public Class TakeUserData

    Private Sub cmdSend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSend.Click


        If txtEmail.Text = "" Then

            MsgBox("Email not is null !", MsgBoxStyle.Information)
            Exit Sub

        End If


        Destinatario = Trim(txtEmail.Text)

        ' se abbiamo inserito la chiocciola l'indirizzo è giusto
        If Destinatario.Contains("@") Then

            ' andiamo avanti
            Me.Close()

        Else


            MsgBox("e-mail is not valid !", MsgBoxStyle.Information)
            Exit Sub


        End If





    End Sub

    Private Sub cmdAnnulla_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAnnulla.Click


        TakeUserData_cmdAnnulla = True

        Me.Close()


    End Sub

    Private Sub TakeUserData_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        lblEmail.Text = "Email destination contact: ( " & SkypeUserSelected & " )"

    End Sub

    Private Sub txtEmail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmail.KeyDown


        ' lancia evento sotto click tasto 
        Dim tasto As Keys

        If e.KeyCode = Keys.Return Then


            cmdSend_Click(Me, e)


        End If


    End Sub
End Class