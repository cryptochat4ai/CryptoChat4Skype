Imports System.IO
Public Class Options

    Public proxyEnable As Integer


    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click



        If OptionPrimoAvvio = True Then

            MsgBox("You haven't inserted the password: you are not able to exchange keys with e-mail and web-stream methods !", MsgBoxStyle.Information)

            OptionPrimoAvvio = False


            Dim PathApplication As String
            PathApplication = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                              "\My Crypto Chat 4 Skype"


            ' salva comunque i dati nel file con proxy enable = false
            Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
            Dim resp As String

            Try
                ' lo cancella
                Kill(PathApplication & "\LFCryptoChat4Skype.004.dll")
            Catch ex As Exception

            End Try


            ProxyAbilitato = False


            Dim FDatoSERVER(5) As String

            ' mette i dati nell'array stringa
            FDatoSERVER(0) = "False"
            FDatoSERVER(1) = txtUtente.Text
            FDatoSERVER(2) = txtPsw.Text
            FDatoSERVER(3) = txtDominio.Text
            FDatoSERVER(4) = txtIPProxy.Text
            FDatoSERVER(5) = txtPorta.Text

            '**************************************************************
            ' BLOCCO CHE CRIPTA STRINGA IN FILE
            '**************************************************************
            Dim msg As String
            Dim strModificata As String
            Dim n As Integer

            For n% = 0 To FDatoSERVER.Length - 1
                strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
            Next n%


            resp = myCryptoDLL.EncryptFile(strModificata, _
           PathApplication & "\LFCryptoChat4Skype.004.dll", _
           "<REMOVED: historic code>")



        Else

            ProxyAbilitato = False


        End If


        Me.Close()


    End Sub

    Private Sub chkStartup_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkStartup.CheckedChanged

        If chkStartup.Checked = True Then

            chkViewAbout.Checked = True
            chkMinimized.Checked = True

            chkViewAbout.Enabled = True
            chkMinimized.Enabled = True

        Else

            chkViewAbout.Checked = False
            chkMinimized.Checked = False

            chkViewAbout.Enabled = False
            chkMinimized.Enabled = False

        End If

    End Sub



    Private Sub Options_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Dim PathApplication As String
        PathApplication = My.Computer.FileSystem.CurrentDirectory & "\"


        Dim regKey As Microsoft.Win32.RegistryKey
        Dim regKeyValue As String
        Dim nosplash, minimized As String


        Try


            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
            regKeyValue = regKey.GetValue("SkypeCryptoChat")


            ' se non c'è la chiave formatta di conseguenza i checkbox
            If regKeyValue = Nothing Then

                chkStartup.Checked = False

                chkViewAbout.Checked = False
                chkViewAbout.Enabled = False

                chkMinimized.Checked = False
                chkMinimized.Enabled = False


                ' se c'è la chiave la analizza e formatta a seconda dei 
                ' parametri i checkbox
            Else


                If regKeyValue.Contains("/nosplash /minimized") Then


                    chkStartup.Checked = True

                    chkViewAbout.Checked = False
                    chkViewAbout.Enabled = True

                    chkMinimized.Checked = True
                    chkMinimized.Enabled = True


                ElseIf regKeyValue.Contains("/nosplash") Then

                    chkStartup.Checked = True

                    chkViewAbout.Checked = False
                    chkViewAbout.Enabled = True

                    chkMinimized.Checked = False
                    chkMinimized.Enabled = True


                ElseIf regKeyValue.Contains("/minimized") Then

                    chkStartup.Checked = True

                    chkViewAbout.Checked = True
                    chkViewAbout.Enabled = True

                    chkMinimized.Checked = True
                    chkMinimized.Enabled = True

                ElseIf regKeyValue.Contains("/nostart") Then


                    chkStartup.Checked = False

                    chkViewAbout.Checked = False
                    chkViewAbout.Enabled = False

                    chkMinimized.Checked = False
                    chkMinimized.Enabled = False


                Else

                    chkStartup.Checked = True

                    chkViewAbout.Checked = True
                    chkViewAbout.Enabled = True

                    chkMinimized.Checked = False
                    chkMinimized.Enabled = True

                End If



            End If


            regKey.Close()



        Catch ex As Exception




        End Try



        ' QUI CARICA I DATI DEL PROXY SERVER
        '*************************************
        Try


            ' recupera proprieta ProxyEnable di IE dal registro 
            proxyEnable = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Internet Settings", "ProxyEnable", Nothing)



            ' se è abilitato proxy
            If proxyEnable = 1 Then

                chkProxy.Checked = True


            Else
                chkProxy.Checked = False

            End If


            


            ' se siamo al primo avvio perchè c'è il proxy ...
            If OptionPrimoAvvio = True Then

                ' seleziona la tab Advanced
                TabControl1.SelectedTab = TabControl1.TabPages(1)
                TabControl1.Focus()


                ' AL PRIMO AVVIO RECUPERA I DATI DA IE
                '**************************************

                'cerca dominio nel registro. Se il pc non è in dominio la chiave è vuota
                Dim domain = My.Computer.Registry.GetValue("HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Telephony", "DomainName", Nothing)


                'cerca proxy nel registro 
                'ATTENZIONE: se i.e. non è impostato la chiave non esiste!
                Dim keyreg = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Internet Settings", "ProxyServer", Nothing)
                Dim pos = keyreg.lastindexof(":") + 1
                Dim port = keyreg.substring(pos)
                Dim prx = keyreg.substring(0, pos - 1)


                'se autenticato in un dominio otterrò 
                'dominio\utente 
                'se(no)
                'macchina\utente 
                Dim user = My.User.Name()
                Dim pos2 = user.lastindexof("\") + 1
                user = user.substring(pos2)


                'assegno valori
                txtUtente.Text = user
                txtIPProxy.Text = prx
                txtPorta.Text = port
                txtDominio.Text = domain


                ' NON SIAMO AL PRIMO AVVIO ...
            Else


                Try


                    Dim PathApplication1 As String

                    PathApplication1 = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                                      "\My Crypto Chat 4 Skype"

                    Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
                    Dim s As String
                    Dim FDatoSERVER(5) As String

                    '**************************************************************
                    ' BLOCCO CHE DECRIPTA STRINGA DA FILE
                    '**************************************************************
                    ' decripta il file e lo mette in stringa
                    s$ = myCryptoDLL.DecryptFile( _
                    PathApplication1 & "\LFCryptoChat4Skype.004.dll", _
                    "<REMOVED: historic code>")

                    ' toglie il chr(10) 
                    s$ = Replace(s$, Chr(10), "")

                    ' spalma il contenuto della stringa in matrice stringhe
                    FDatoSERVER = s$.Split(Chr(13))

                    'assegno valori
                    chkProxy.Checked = CBool(FDatoSERVER(0))
                    txtUtente.Text = FDatoSERVER(1)
                    txtPsw.Text = FDatoSERVER(2)
                    txtDominio.Text = FDatoSERVER(3)
                    txtIPProxy.Text = FDatoSERVER(4)
                    txtPorta.Text = FDatoSERVER(5)



                    If chkProxy.Checked = True Then

                        txtUtente.ReadOnly = False
                        txtPsw.ReadOnly = False
                        txtDominio.ReadOnly = False
                        txtIPProxy.ReadOnly = False
                        txtPorta.ReadOnly = False

                    Else

                        txtUtente.ReadOnly = True
                        txtPsw.ReadOnly = True
                        txtDominio.ReadOnly = True
                        txtIPProxy.ReadOnly = True
                        txtPorta.ReadOnly = True


                    End If


                Catch ex As Exception

                    'MsgBox(ex.ToString())


                End Try
                


            End If


            ' var globali originali
            ProxyAbilitatoOriginale = chkProxy.Checked
            ProxyUserOriginale = txtUtente.Text
            ProxyPasswordOriginale = txtPsw.Text
            ProxyDominioOriginale = txtDominio.Text
            ProxyHostOriginale = txtIPProxy.Text
            ProxyPortaOriginale = txtPorta.Text



        Catch ex As Exception

        End Try






    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click



       
        ' SETTA LA DIR DOVE C'E L'EXE
        '********************************************************
        '(VARIABILE LOCALE PERCHE' LA VAR GLOBALE PATHAPPLICATION
        ' PUNTA ALLA DIR MYDOCUMENTS)
        Dim DirEXE As String = Application.StartupPath & "\"





        ' primo controllo che fa sul chkstartup (se
        ' checcato vuol dire che voglio far partire il programma
        ' all'avvio...
        If chkStartup.Checked = True Then

            ' prima cosa cancella la chiave se esiste per ricrearla
            '*******************************************************
            Try

                Dim regKey As Microsoft.Win32.RegistryKey
                regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                regKey.DeleteValue("SkypeCryptoChat")
                regKey.Close()

            Catch ex As Exception
            End Try



            ' NON VOGLIO form di AVVIO e VOGLIO minimized 
            '(/nosplash /minimized)
            If (chkViewAbout.Checked = False) And (chkMinimized.Checked = True) Then


                ' ricrea la chiave
                Try

                    Dim regKey As Microsoft.Win32.RegistryKey
                    regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                    "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                    regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                    DirEXE & "LFCryptoChat4Skype.exe" & Chr(34) & " /nosplash /minimized")
                    regKey.Close()

                Catch ex As Exception
                End Try


                ' NON VOGLIO form di AVVIO e NON VOGLIO minimized 
                '(/nosplash)
            ElseIf (chkViewAbout.Checked = False) And (chkMinimized.Checked = False) Then


                ' ricrea la chiave
                Try

                    Dim regKey As Microsoft.Win32.RegistryKey
                    regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                    "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                    regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                    DirEXE & "LFCryptoChat4Skype.exe" & Chr(34) & " /nosplash")
                    regKey.Close()

                Catch ex As Exception
                End Try


                ' VOGLIO form di AVVIO e VOGLIO minimized 
                '(/minimized)
            ElseIf (chkViewAbout.Checked = True) And (chkMinimized.Checked = True) Then


                ' ricrea la chiave
                Try

                    Dim regKey As Microsoft.Win32.RegistryKey
                    regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                    "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                    regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                    DirEXE & "LFCryptoChat4Skype.exe" & Chr(34) & " /minimized")
                    regKey.Close()

                Catch ex As Exception
                End Try


                ' VOGLIO form di AVVIO e NON VOGLIO minimized 
                '(nessun parametro)
            ElseIf (chkViewAbout.Checked = True) And (chkMinimized.Checked = False) Then

                ' ricrea la chiave
                Try

                    Dim regKey As Microsoft.Win32.RegistryKey
                    regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                    "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                    regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                    DirEXE & "LFCryptoChat4Skype.exe" & Chr(34))
                    regKey.Close()

                Catch ex As Exception
                End Try

            End If



            ' se invece non voglio far partire il programma all'avvio...
            '***********************************************************
        Else


            ' la cancello (se esiste) e  ricreo la chiave con il
            ' parametro /nostart (serve per non fare partire il
            ' programma e in questo modo posso scrivere la chiave
            ' la prima volta che faccio partire il programma
            '(vedi evento load della frmMAIN)
            Try

                Dim regKey As Microsoft.Win32.RegistryKey
                regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                regKey.DeleteValue("SkypeCryptoChat")
                regKey.Close()

            Catch ex As Exception
            End Try

            ' ricrea la chiave con parametro /nostart
            Try

                Dim regKey As Microsoft.Win32.RegistryKey
                regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                DirEXE & "LFCryptoChat4Skype.exe" & Chr(34) & " /nostart")
                regKey.Close()

            Catch ex As Exception
            End Try


        End If




        ' QUI SALVA I DATI DEL PROXY
        '**************************************************
        Try

            ' var globali
            ProxyAbilitato = chkProxy.Checked
            ProxyUser = txtUtente.Text
            ProxyPassword = txtPsw.Text
            ProxyDominio = txtDominio.Text
            ProxyHost = txtIPProxy.Text
            ProxyPorta = txtPorta.Text


            Dim PathApplication As String

            PathApplication = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                              "\My Crypto Chat 4 Skype"


            ' se il file esiste ...
            If File.Exists(PathApplication & "\LFCryptoChat4Skype.004.dll") Then


                Try
                    ' lo cancella
                    Kill(PathApplication & "\LFCryptoChat4Skype.004.dll")
                Catch ex As Exception

                End Try



                ' e lo ricrea con la password
                ' lo crea con la password
                Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
                Dim resp As String

                Dim FDatoSERVER(5) As String

                ' mette i dati nell'array stringa
                FDatoSERVER(0) = chkProxy.Checked.ToString
                FDatoSERVER(1) = txtUtente.Text
                FDatoSERVER(2) = txtPsw.Text
                FDatoSERVER(3) = txtDominio.Text
                FDatoSERVER(4) = txtIPProxy.Text
                FDatoSERVER(5) = txtPorta.Text

                '**************************************************************
                ' BLOCCO CHE CRIPTA STRINGA IN FILE
                '**************************************************************
                Dim msg As String
                Dim strModificata As String
                Dim n As Integer

                For n% = 0 To FDatoSERVER.Length - 1
                    strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                Next n%


                resp = myCryptoDLL.EncryptFile(strModificata, _
               PathApplication & "\LFCryptoChat4Skype.004.dll", _
               "<REMOVED: historic code>")


                'If resp <> "OK" Then
                '    MsgBox(resp)
                'End If


                ''TUTTI
                '' se ho cambiato qualcosa riavvia Applicazione
                '' per fargli prendere di nuovo le credenziali
                'If (ProxyAbilitato <> ProxyAbilitatoOriginale) Or _
                '(ProxyUser <> ProxyUserOriginale) Or _
                '(ProxyPassword <> ProxyPasswordOriginale) Or _
                '(ProxyDominio <> ProxyDominioOriginale) Or _
                '(ProxyHost <> ProxyHostOriginale) Or _
                '(ProxyPorta <> ProxyPortaOriginale) Then

                '    Application.ExitThread()
                '    Application.Restart()

                'End If


                'se ho cambiato qualcosa riavvia Applicazione
                'per fargli prendere di nuovo le credenziali
                If (ProxyUser <> ProxyUserOriginale) Or _
                (ProxyPassword <> ProxyPasswordOriginale) Or _
                (ProxyDominio <> ProxyDominioOriginale) Then

                    Application.ExitThread()
                    Application.Restart()

                End If


                ' se non ha riavviato gli faccio il refresh degli utenti
                ' con BackgroundWorker
                'frmMain.BackgroundWorkerAggiornaUsersOnLine.RunWorkerAsync()



                ' se non esiste (primo avvio con proxy attivo)
            Else

                ' se il proxy è attivo lo crea
                If proxyEnable = 1 Then

                    ' lo crea con la password
                    Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
                    Dim resp As String

                    Dim FDatoSERVER(5) As String

                    ' mette i dati nell'array stringa
                    FDatoSERVER(0) = chkProxy.Checked.ToString
                    FDatoSERVER(1) = txtUtente.Text
                    FDatoSERVER(2) = txtPsw.Text
                    FDatoSERVER(3) = txtDominio.Text
                    FDatoSERVER(4) = txtIPProxy.Text
                    FDatoSERVER(5) = txtPorta.Text

                    '**************************************************************
                    ' BLOCCO CHE CRIPTA STRINGA IN FILE
                    '**************************************************************
                    Dim msg As String
                    Dim strModificata As String
                    Dim n As Integer

                    For n% = 0 To FDatoSERVER.Length - 1
                        strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                    Next n%


                    resp = myCryptoDLL.EncryptFile(strModificata, _
                   PathApplication & "\LFCryptoChat4Skype.004.dll", _
                   "<REMOVED: historic code>")


                    If resp <> "OK" Then
                        MsgBox(resp)
                    End If


                    OptionPrimoAvvio = False

                Else

                    'se no non locrea e va avanti ...

                End If



                'MsgBox(resp)

            End If

        Catch ex As Exception


        End Try



        Me.Close()




    End Sub

    Private Sub TabControl1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TabControl1.KeyPress


        ' lancia il salvataggio
        If e.KeyChar = Chr(13) Then


            Call cmdSave_Click(Me, e)


        End If

    End Sub


    Private Sub TabControl1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabControl1.SelectedIndexChanged


        ' se siamo al primo avvio perchè c'è il proxy ...
        If OptionPrimoAvvio = True Then

            ' porta il focus sulla tab Advanced
            TabControl1.SelectedTab = TabControl1.TabPages(1)



        End If


    End Sub


    Private Sub chkProxy_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkProxy.CheckedChanged


        If chkProxy.Checked = True Then

            txtUtente.ReadOnly = False
            txtPsw.ReadOnly = False
            txtDominio.ReadOnly = False
            txtIPProxy.ReadOnly = False
            txtPorta.ReadOnly = False

        Else

            txtUtente.ReadOnly = True
            txtPsw.ReadOnly = True
            txtDominio.ReadOnly = True
            txtIPProxy.ReadOnly = True
            txtPorta.ReadOnly = True


            ProxyUser = ""
            ProxyPassword = ""
            ProxyDominio = ""
            ProxyHost = ""
            ProxyPorta = ""



        End If


    End Sub
End Class