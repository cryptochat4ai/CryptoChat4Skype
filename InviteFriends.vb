Public Class InviteFriends

    Private WithEvents m_skype As New SKYPE4COMLib.Skype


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
                    chklbInviteFriends.Items.Add(AxSkypeContactList1.Friends.Item(n).Handle, True)

                End If


            Next


            ' nasconde loading e visualizza check list box
            PictureBox1.Visible = False
            chklbInviteFriends.Visible = True


        Catch ex As Exception


            MsgBox(ex.ToString)


        End Try




    End Sub
    Private Sub cmdInviteFriends_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdInviteFriends.Click



        Try


            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' QUI IL CODICE CHE INVIA IL MESSAGGIO 
            '***************************************

            Dim strSPOT, strSPOT2, strEncMessageBytes As String


            ' SPOT 1
            '*******
            strSPOT = "(hi) Message Crypted with CryptoChat 4 Skype " & _
                      ":" & Chr(13) & _
                      "download it from http://www.softandarts.com" & Chr(13) & Chr(13)


            ' MESSAGGIO CRYPTATO (FINTO)
            '****************************
            strEncMessageBytes = "63;187;184;161;144;237;166;79;70;18;54;93;34;206;3;176;135;2;99;137;25;130;35;154;13;93;9;85;87;179;60;73;238;182;99;180;90;170;105;90;24;244;157;70;72;61;166;162;177;176;180;14;123;140;130;15;68;118;176;230;36;184;131;208;177;36;214;16;63;66;246;88;40;99;184;71;243;147;253;12;12;115;244;133;65;14;166" & Chr(13) & Chr(13)


            ' SPOT 2
            '********
            strSPOT2 = "Spread the word about CryptoChat 4 Skype to your friends " & _
            "and start having secure chat conversations over the Skype " & _
            "network today ... IS TOTALLY FREE !!!" & Chr(13) & Chr(13) & _
            "Download it from http://www.softandarts.com"
            


            Dim n As Integer


            ' cicla nel chklist e invia messaggio a chi è stato selezionato
            '**************************************************************
            For n = 0 To chklbInviteFriends.CheckedItems.Count - 1


                Dim oChat As New SKYPE4COMLib.Chat


                ' crea una chat con destinatario (checckato)
                oChat = m_skype.CreateChatWith(chklbInviteFriends.CheckedItems.Item(n).ToString())


                ' spara gli spot + la stringa (che contiene i bytes in formato stringa
                ' separati da ;) alla chat di skype...
                '*******************************************************
                oChat.SendMessage(strSPOT & strEncMessageBytes & strSPOT2)


            Next


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default


            MsgBox("The invitation messages were sent to your friends...Good Crypto Chat !!!", MsgBoxStyle.Information)


            Me.Close()


           
        Catch ex As Exception


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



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


            cmdInviteFriends.Enabled = True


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


            cmdInviteFriends.Enabled = False


        Catch ex As Exception

            MsgBox(ex.ToString)


        End Try


    End Sub

    
    Private Sub chklbInviteFriends_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklbInviteFriends.Click


        cmdInviteFriends.Enabled = True


    End Sub

    Private Sub InviteFriends_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing


        m_skype = Nothing

        AxSkypeContactList1.Dispose()



    End Sub

 
End Class