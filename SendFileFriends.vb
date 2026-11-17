Public Class SendFileFriends
    Private WithEvents m_skype As New SKYPE4COMLib.Skype


    Declare Sub keybd_event Lib "user32" (ByVal bVk As Byte, ByVal bScan As Byte, _
ByVal dwFlags As Integer, ByVal dwExtraInfo As Integer)



    Private Sub SendFileFriends_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


 
        ' cursore di default
        Me.Cursor = System.Windows.Forms.Cursors.Default




    End Sub




    Private Sub AxSkypeContactList1_LoadingFinished(ByVal sender As Object, ByVal e As System.EventArgs) Handles AxSkypeContactList1.LoadingFinished



        Try


            ' QUI IL CODICE CHE AGGIUNGE AL CHKLIST GLI HANDLE DEI CONTATTI
            '**************************************************************
            Dim n As Integer

            For n = 1 To AxSkypeContactList1.Friends.Count

                If AxSkypeContactList1.Friends.Item(n).IsSkypeOutContact Then

                    ' se è un contatto skypeout, non lo aggiunge

                Else

                    ' se è un contatto skype , lo aggiunge
                    chklbInviteFriends.Items.Add(AxSkypeContactList1.Friends.Item(n).Handle, False)

                End If


            Next


            ' nasconde loading e visualizza check list box
            PictureBox1.Visible = False
            chklbInviteFriends.Visible = True

 


        Catch ex As Exception


            'MsgBox(ex.ToString)


        End Try




    End Sub





    Private Sub cmdSelectALL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectALL.Click


        Try


            ' ITERA TRA I CONTATTI E METTE CHECK A TRUE !
            '***********************************************

            Dim n As Integer

            For n = 0 To chklbInviteFriends.Items.Count - 1

                chklbInviteFriends.SetItemChecked(n, True)

            Next


            cmdSendFile.Enabled = True


        Catch ex As Exception

            MsgBox(ex.ToString)


        End Try



    End Sub

    Private Sub cmdDesectALL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDesectALL.Click


        Try


            ' ITERA TRA I CONTATTI E METTE CHECK A FALSE !
            '***********************************************

            Dim n As Integer

            For n = 0 To chklbInviteFriends.Items.Count - 1

                chklbInviteFriends.SetItemChecked(n, False)

            Next


            cmdSendFile.Enabled = False


        Catch ex As Exception

            MsgBox(ex.ToString)


        End Try


    End Sub


    Private Sub chklbInviteFriends_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklbInviteFriends.Click


        cmdSendFile.Enabled = True


        chklbInviteFriends.Enabled = False




    End Sub

    Private Sub InviteFriends_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing


        m_skype = Nothing

        AxSkypeContactList1.Dispose()


        ' RIABILITO I MENU DEL PRINT SCREEN
        frmMain.PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
        frmMain.PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

        ' RIABILITO I MENU DEL CRYPTA FILE
        frmMain.CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
        frmMain.CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True



    End Sub

    Private Sub cmdSendFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSendFile.Click


        Try


            'QUI IL CODICE CHE INVIA IL FILE CON
            ' INFRASTRUTTURA DI SKYPE
            '************************************





            Dim n As Integer
            Dim ContattoCliccato As String


            ' cicla nel chklist e invia file a chi è stato selezionato
            '**************************************************************
            For n = 0 To chklbInviteFriends.CheckedItems.Count


                ContattoCliccato = chklbInviteFriends.CheckedItems.Item(n).ToString
                Exit For


            Next


            m_skype.Client.Focus()


            'm_skype.Client.OpenFileTransferDialog( _
            'ContattoCliccato, _
            ' PathApplication & "\tmp")


            m_skype.Client.OpenFileTransferDialog( _
           ContattoCliccato, _
            NomeDirUtente)




            chklbInviteFriends.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default


            ' RIABILITO I MENU DEL PRINT SCREEN
            frmMain.PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
            frmMain.PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

            ' RIABILITO I MENU DEL CRYPTA FILE
            frmMain.CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            frmMain.CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True


            Me.Close()



        Catch ex As Exception


            ' RIABILITO I MENU DEL PRINT SCREEN
            frmMain.PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
            frmMain.PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True


            ' RIABILITO I MENU DEL CRYPTA FILE
            frmMain.CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            frmMain.CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default

            ' MsgBox(ex.ToString)

        End Try

        



    End Sub

   
    
End Class