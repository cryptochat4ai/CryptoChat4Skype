Imports System.IO
Imports Shell32

Public NotInheritable Class About



    Private Sub About_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing


        Timer1.Stop()



    End Sub

    Private Sub About_HandleCreated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.HandleCreated



        ' COMPATIBILITA' DA VERSIONE 2.0.0.0 RC1 E 2.0.0.1
        '****************************************************************************************************
        ' PER FUNZIONARE LA VERSIONE 2.0.0.0 RC1 DEVE SCARICARE CON AUTOUPGRADE I SEGUENTI FILES AGGIORNATI:
        '
        ' 1) LFCRYPTOCHAT4SKYPEPM.EXE
        ' 2) LFCRYPTOCHAT4SKYPEPM_MAN.EXE;
        ' 3) LFCRYPTOCHAT4SKYPEPM_USER.EXE;
        ' 4) INTEROP.SHELL32.DLL;
        '
        ' IN PIU' DEVE CONTROLLARE SE ESISTE LA VECCHIA DIR IN MYDOCUMENTS , "My Crypto Chat 4 Skype Desktop"
        ' DOVE CI SONO GLI SHORTCUT AMMINISTRATIVO E USER: QUINDI DOVRA':
        '
        ' A) SE NON ESISTE UNO DEGLI SHORTCUT NELLA DIR SHORCUT, CREARE LA DIR SHORCUT CON DENTRO LE CARTELLE ADMINISTRATOR E USER;
        ' B) COPIARE GLI SHORTCUT DALLA DIR DESKTOP ALLE RISPETTIVE DIR ADMINISTRATOR E USER IN DIR SHORTCUT
        ' C) LASCIARE LA DIR DESKTOP IN MODO CHE VENGA ELIMINATA SE DISINTALLIAMO CRYPTO DAL UNINSTALLER
        '
        '****************************************************************************************************
       


       

        Dim DirDocumenti As String
        Dim DirProgrammi As String

        DirDocumenti = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        DirProgrammi = Application.StartupPath

        ' UNO DEGLI SHORTCUT DENTRO ALLA DIR SHORTCUT ...
        Dim fileShortcut As New FileInfo(DirDocumenti & "\My Crypto Chat 4 Skype Shortcut\User\Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM).lnk")


        ' SE IL FILE ESISTE VUOL DIRE CHE SIAMO NELLA VERSIONE 2.0.0.1 o SUCCESSIVE, PER CUI ANDIAMO AVANTI
        '***********************************************************************************************
        If fileShortcut.Exists Then


            ' SE IL FILE ESISTE SIAMO IN V. 2.0.0.1 O SUCC. PER CUI NON FA NULLA E VA AVANTI ...



            ' SE IL FILE NON ESISTE, SIAMO IN V. 2.0.0.0 RC1 PER CUI CREIAMO DIR E SHORTCUT
            '******************************************************************************
        Else


            ' CREA LA NUOVA CARTELLA MY CRYPTO CHAT 4 SKYPE SHORTCUT
            '********************************************************
            Try

                MkDir(DirDocumenti & "\My Crypto Chat 4 Skype Shortcut")


            Catch ex As Exception

            End Try


            ' CREA LA CARTELLA ADMINISTRATOR IN  MY CRYPTO CHAT 4 SKYPE SHORTCUT
            '**********************************************************************
            Try

                MkDir(DirDocumenti & "\My Crypto Chat 4 Skype Shortcut\Administrator")

            Catch ex As Exception

            End Try


            ' CREA LA CARTELLA USER IN  MY CRYPTO CHAT 4 SKYPE SHORTCUT
            '**********************************************************************
            Try

                MkDir(DirDocumenti & "\My Crypto Chat 4 Skype Shortcut\User")

            Catch ex As Exception

            End Try


            ' COPIA IL COLLEGAMENTO AMMINISTRATIVO NELLA DIR ADMINISTRATOR
            '**************************************************************
            Try


                FileCopy( _
                DirProgrammi & "\Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM).lnk", _
                DirDocumenti & "\My Crypto Chat 4 Skype Shortcut\Administrator\Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM).lnk")

            Catch ex As Exception

                MsgBox(ex.ToString)

            End Try


            ' COPIA IL COLLEGAMENTO USER NELLA DIR USER
            '**************************************************************
            Try


                FileCopy( _
                DirDocumenti & "\My Crypto Chat 4 Skype Desktop\Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM).lnk", _
                DirDocumenti & "\My Crypto Chat 4 Skype Shortcut\User\Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM).lnk")

            Catch ex As Exception

                MsgBox(ex.ToString)

            End Try


            ' MODIFICA SHORTCUT CON PRIVILEGI AMMINISTRATIVI (PERCHE' DIVERSI PER OGNI S.O)
            '****************************************************
            ' (SERVE PER L'AUTOUPGRADE)
            '****************************************************
            '
            ' LO SHORTCUT (CONTENUTO NELLA DIR MY CRYPTO CHAT 4 SKYPE SHORTCUT\ADMINISTRATOR) VIENE LANCIATO DAL PROGRAMMA ESTERNO
            ' "LFCRYPTOCHAT4SKYPE_PM.EXE" QUANDO SI DECIDE DI FARE L'AUTOUPGRADE:
            ' VIENE USATA LA VECCHIA DLL SHELL32.DLL (SOLO DA VISTA IN POI)
            '
            ' QUI APRE E MODIFICA IL PATH E LA WORKING DIRECTORY DELLO SHORTCUT CONTENUTO
            ' NELLA DIR PROGRAMMA CHE HA PRIVILEGI AMMINISTRATIVI PERCHE' SONO DIVERSI A
            ' SECONDA DEL S.0. (PROGRAMMI PUO' ESSERE PROGRAM FILES, PROGRAM FILES (X86) , ECC ...)

            ModificaProprietaShortcutAmministrativo()



            'NB: NON CANCELLA LA DIR DESKTOP E NEMMENO LO SHORTCUT
            '********************************************************
            ' (SERVE PER FARE SI CHE SE DISINSTALLO A CANCELLARE CI PENSI IL PROGRAMMA DI DISINSTALLAZIONE)
            ' (ANCHE PERCHE' CI POTREBBERO ESSERE PROBLEMI DI DIRITTI AMMINISTRATIVI PER CANCELLARE)
            '*********************************************************************************************
            





        End If





        ' QUI REGISTRA I COM SE OCCORRE
        '********************************************
        Try


            'costruttore ....se da errore la DLL NON E' REGISTRATA
            ' per cui DA' ERRORE e la registra sotto a Catch:
            '*********************************************
            Dim Skype4COM As New SKYPE4COMLib.Skype



            ' AGGIORNAMENTO SKYPE4COM.DLL
            '*****************************************************
            ' se non da errore , va avanti e confronta la versione
            ' della DLL registrata con quella nella dir COM nella
            ' directory di installazione:
            ' se è più recente , la registra nuovamente aggiornando
            ' il vecchio COM con il nuovo
            Try

                Dim skype4ComFileVersInfo As  _
                System.Diagnostics.FileVersionInfo

                skype4ComFileVersInfo = _
                System.Diagnostics.FileVersionInfo.GetVersionInfo( _
                My.Computer.FileSystem.CurrentDirectory & "\COM\skype4com.dll")

                Dim VersioneSuDiscoDiSkype4COM As String

                VersioneRegistrataDiSkype4COM = _
                Skype4COM.ApiWrapperVersion

                VersioneSuDiscoDiSkype4COM = _
                Replace(Replace(skype4ComFileVersInfo.FileVersion, ",", "."), " ", "")

                'MsgBox("versione registrata: " & VersioneRegistrataDiSkype4COM)
                'MsgBox("versione in dir COM: " & VersioneSuDiscoDiSkype4COM)


                ' se la versione su disco è più recente ...
                '******************************************
                If VersioneSuDiscoDiSkype4COM > _
                 VersioneRegistrataDiSkype4COM Then


                    ' REGISTRO NUOVAMENTE IL COM (NUOVA VERSIONE)
                    '********************************************
                    Microsoft.VisualBasic.Shell(My.Computer.FileSystem.CurrentDirectory & _
                    "\COM\" & "regsvr32.exe /s skype4com.dll", AppWinStyle.Hide, True)


                    ' RIAGGIORNO LA VAR GLOBALE DELLA VERSIONE DEL COM
                    '***********************************************
                    VersioneRegistrataDiSkype4COM = _
                    VersioneSuDiscoDiSkype4COM



                    ' se la versione su disco invece è MINORE
                    '*****************************************
                ElseIf VersioneSuDiscoDiSkype4COM < _
                VersioneRegistrataDiSkype4COM Then


                    ' REGISTRO NUOVAMENTE IL COM (VECCHIA VERSIONE)
                    '
                    ' D O W N G R A D E
                    '
                    '(UTILE PER EVENTUALI VERSIONI BUGGATE DEL COM)
                    '
                    '********************************************
                    Microsoft.VisualBasic.Shell(My.Computer.FileSystem.CurrentDirectory & _
                    "\COM\" & "regsvr32.exe /s skype4com.dll", AppWinStyle.Hide, True)


                    ' RIAGGIORNO LA VAR GLOBALE DELLA VERSIONE DEL COM
                    '***********************************************
                    VersioneRegistrataDiSkype4COM = _
                    VersioneSuDiscoDiSkype4COM



                    ' se la versione è UGUALE
                    '****************************
                Else

                    'MsgBox("versione uguale")

                    ' VADO AVANTI E NON REGISTRO NUOVAMENTE....
                    '******************************************


                End If

            Catch ex1 As Exception


                '...va avanti


            End Try


        Catch ex As Exception


            ' registra la dll 
            Microsoft.VisualBasic.Shell(My.Computer.FileSystem.CurrentDirectory & _
            "\COM\" & "regsvr32.exe /s skype4com.dll", _
            AppWinStyle.Hide, True)

        End Try






        Try

            'costruttore ....se da errore....
            Dim AxSKYPE As New SKYPECONTACTSLib.SkypeContactList

        Catch ex1 As Exception

            'registra  ocx
            Microsoft.VisualBasic.Shell(My.Computer.FileSystem.CurrentDirectory & _
            "\COM\" & "regsvr32.exe /s skypecontacts.ocx", _
            AppWinStyle.Hide, True)


        End Try





        ' cursore clessidra
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor



        ' QUI IL CODICE CHE LEGGE I PARAMETRI DALL'ESEGUIBILE
        '(va messo per primo perche' se no fa accesso e lancia
        ' skype anche se l'utente non ha messo skype nella esecuzione
        ' automatica)
        '*******************************************************
        Dim Parametri As String()

        Try

            Parametri = Environment.GetCommandLineArgs()

            If Parametri(1) = "/nosplash" Then

                ' var globlale nosplash
                '(serve per non visualizzare finestra ABOUT)
                nosplash = True


                If Parametri(2) = "/minimized" Then

                    ' var globlale minimized
                    '(serve per aprire frmMain minimizzata su sistemtray)
                    minimized = True


                End If

            End If


            If Parametri(1) = "/minimized" Then

                ' var globlale minimized
                '(serve per aprire frmMain minimizzata su sistemtray)
                minimized = True


            End If


            ' qui esce dal programma perchè trova il
            ' parametro /nostart
            If Parametri(1) = "/nostart" Then

                'esce subito
                End


            End If


            If Parametri(1) = "/decrypt" Then


                DECRYPTA = True


            End If


        Catch ex As Exception



            'Catch ex1 As System.ApplicationException


            '    MsgBox(ex1.ToString)

        End Try




        ' MODIFICA SHORTCUT CON PRIVILEGI AMMINISTRATIVI (PERCHE' DIVERSI PER OGNI S.O)
        '****************************************************
        ' (SERVE PER L'AUTOUPGRADE)
        '****************************************************
        '
        ' LO SHORTCUT (CONTENUTO NELLA DIR MY CRYPTO CHAT 4 SKYPE SHORTCUT\ADMINISTRATOR) VIENE LANCIATO DAL PROGRAMMA ESTERNO
        ' "LFCRYPTOCHAT4SKYPE_PM.EXE" QUANDO SI DECIDE DI FARE L'AUTOUPGRADE:
        ' VIENE USATA LA VECCHIA DLL SHELL32.DLL (SOLO DA VISTA IN POI)
        '
        ' QUI APRE E MODIFICA IL PATH E LA WORKING DIRECTORY DELLO SHORTCUT CONTENUTO
        ' NELLA DIR PROGRAMMA CHE HA PRIVILEGI AMMINISTRATIVI PERCHE' SONO DIVERSI A
        ' SECONDA DEL S.0. (PROGRAMMI PUO' ESSERE PROGRAM FILES, PROGRAM FILES (X86) , ECC ...)

        'ModificaProprietaShortcutAmministrativo()





        ' VERSIONE VECCHIA (REMMATA PERCHE' NON FUNZIONAVA SE INSTALLAVO , RIAVVIAVO E AGGIORNAVO)
        ' (NON RIUSCIVA A FARE COMMIT DELL'EXE SCARICATO DA INTERNET PER CUI NON CANCELLAVA IL
        ' FILE AUTOUPGRADE.TXT E QUINDI SCARICAVA IL FILE ALL'INFINITO!!!)
        '******************************************************************************************
        '******************************************************************************************
        ' QUI CONTROLLA SE ESISTE IL FILE DELL'AUTOUPGRADE DALLA DIR "MY DOCUMENTS":
        ' SE ESISTE , LO CANCELLA E CHIUDE CRYPTO AVVIANDO IL PROGRAMMA DI APPOGGIO
        ' "LFCRYPTOCHAT4SKYPEPM_USER.EXE" CHE LANCERA' IN AUTOMATICO LO SHORTCUT
        ' DI CRYPTO CON PRIVILEGI DA UTENTE (NON ADMIN): QUESTO SERVER PERCHE'
        ' SE FACCIAMO AUTOUGRADE (LANCIANDO CRYPTO TRAMITE LO SHORTCUT AMMINISTRATIVO),
        ' SKYPE LO BLOCCA.
        '*****************************************************************************


        '' QUI CANCELLA IL FILE DELL'AUTOUPGRADE DALLA DIR PROGRAMMA : SE ESISTE (VUOL DIRE CHE HA FATTO AUTOUPGRADE)
        '' E NON DEVE PIU' FARLO ( RISOLVE IL PROBLEMA DEL NON AVVIO DA REGISTRO DI CONFIGURAZIONE)
        ''
        '' (VEDI CODICE NEL MODULO INITIALIZEAUTOUPGRADE.VB)
        ''*****************************************************************************************
        'Dim DirMyDocuments As String

        'DirMyDocuments = My.Computer.FileSystem.SpecialDirectories.MyDocuments


        'Dim fileAUTOUPGRADE As New FileInfo(DirMyDocuments & "\autoupgrade.txt")


        '' se il file esiste ...LO CANCELLA E AVVIA LFCRYPTOCHAT4SKYPEPM_USER.EXE
        ''************************************************************************
        'If fileAUTOUPGRADE.Exists Then


        '    ' CANCELLA IL FILE ...
        '    '**********************
        '    Try

        '        Kill(DirMyDocuments & "\autoupgrade.txt")


        '    Catch ex As Exception

        '    End Try



        '    ' AVVIA IL LFCRYPTOCHAT4SKYPEPM_USER.EXE E CHIUDE CRYPTO
        '    '*******************************************************
        '    Try


        '        Try
        '            Microsoft.VisualBasic.Shell(Application.StartupPath & _
        '            "\LFCryptoChat4SkypePM_USER.exe", AppWinStyle.NormalFocus, False)

        '        Catch ex As Exception

        '        End Try

        '        ' forza il garbage collettor
        '        System.GC.Collect()



        '        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
        '        '*********************************************
        '        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
        '        '*********************************************
        '        Try
        '            Dim processes() As System.Diagnostics.Process = _
        '            System.Diagnostics.Process.GetProcessesByName( _
        '            "LFCryptoChat4Skype")

        '            ' ammazzo il processo
        '            processes(0).Kill()

        '        Catch ex As Exception
        '            MsgBox(ex.ToString)
        '        End Try



        '    Catch ex As Exception


        '        Try
        '            Microsoft.VisualBasic.Shell(Application.StartupPath & _
        '                "\LFCryptoChat4SkypePM_USER.exe", AppWinStyle.NormalFocus, False)

        '        Catch ex1 As Exception

        '        End Try

        '        ' forza il garbage collettor
        '        System.GC.Collect()

        '        'End


        '        ' AMMAZZA IL PROCESSO ALLA BRUTTA ....
        '        '*********************************************
        '        ' UNICO MODO PER DISCONNETTERE IL COM SUBITO !
        '        '*********************************************
        '        Try
        '            Dim processes() As System.Diagnostics.Process = _
        '            System.Diagnostics.Process.GetProcessesByName( _
        '            "LFCryptoChat4Skype")

        '            ' ammazzo il processo
        '            processes(0).Kill()

        '        Catch ex1 As Exception
        '            MsgBox(ex1.ToString)
        '        End Try



        '    End Try



        'End If





        ' qui crea la dir di appoggio del programma
        Try


            ' ricava il path della directory Documenti dell'utente con dir programma
            PathApplication = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                              "\My Crypto Chat 4 Skype"



            ' crea la dir del programma dove andranno scritti i files di configurazione
            '**************************************************************************
            Try
                MkDir(PathApplication)
            Catch ex As Exception
            End Try


            ' setto fisso il nome di questa applicazione
            ' così elimino il file LFApp.name
            ApplicationName = "LFCryptoChat4Skype"


        Catch ex As Exception


        End Try




        ' qui controlliamo se c'è il proxy server
        Try

            Dim proxyEnable = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Internet Settings", "ProxyEnable", Nothing)


            ' se esiste il proxy server settato su IE guarda se esiste il file
            'della password nella solita cartella
            If proxyEnable = 1 Then


                If File.Exists(PathApplication & "\LFCryptoChat4Skype.004.dll") Then


                    Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
                    Dim s As String
                    Dim FDatoSERVER(5) As String

                    '**************************************************************
                    ' BLOCCO CHE DECRIPTA STRINGA DA FILE
                    '**************************************************************
                    ' decripta il file e lo mette in stringa
                    s$ = myCryptoDLL.DecryptFile( _
                    PathApplication & "\LFCryptoChat4Skype.004.dll", _
                    "<REMOVED: historic code>")

                    ' toglie il chr(10) 
                    s$ = Replace(s$, Chr(10), "")

                    ' spalma il contenuto della stringa in matrice stringhe
                    FDatoSERVER = s$.Split(Chr(13))

                    'assegno valori
                    ProxyAbilitato = CBool(FDatoSERVER(0))
                    ProxyUser = FDatoSERVER(1)
                    ProxyPassword = FDatoSERVER(2)
                    ProxyDominio = FDatoSERVER(3)
                    ProxyHost = FDatoSERVER(4)
                    ProxyPorta = FDatoSERVER(5)




                    'non esiste per cui visualizza form per crearlo
                Else


                    ' var globale per webservices dll
                    ProxyAbilitato = True


                    MsgBox("A connection through proxy has been found: please insert Proxy server's password! (If you don't insert proxy password, you will be not able to exchange keys with e-mail and web-stream methods !)", MsgBoxStyle.Information)

                    OptionPrimoAvvio = True

                    Options.ShowDialog()



                End If






                ' proxyEnable = 0 percui mette var globale a False
                ' e carica normalmente
            Else


                ' var globale per webservices dll
                ProxyAbilitato = False


                ' non esiste il proxy su IE: comunque crea il file con dati
                ' da IE (anche eventualmente vuoti)
                '(se no errore su Options)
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




                ' lo crea con la password vuota
                Dim myCryptoDLL As New LFCrypto.SymmetricCryptography.Rijndael
                Dim resp As String

                Dim FDatoSERVER(5) As String

                ' mette i dati nell'array stringa
                FDatoSERVER(0) = ProxyAbilitato.ToString
                FDatoSERVER(1) = user
                FDatoSERVER(2) = ""
                FDatoSERVER(3) = domain
                FDatoSERVER(4) = prx
                FDatoSERVER(5) = port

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

                ProxyAbilitato = ProxyAbilitato
                ProxyUser = FDatoSERVER(1)
                ProxyPassword = FDatoSERVER(2)
                ProxyDominio = FDatoSERVER(3)
                ProxyHost = FDatoSERVER(4)
                ProxyPorta = FDatoSERVER(5)


            End If




            '' va avanti ....
            'MsgBox( _
            'ProxyAbilitato & ";" & _
            'ProxyUser & ";" & _
            'ProxyPassword & ";" & _
            'ProxyDominio & ";" & _
            'ProxyHost & ";" & _
            'ProxyPorta)



        Catch ex As Exception


            'MsgBox(ex.ToString)
            'End


        End Try




    End Sub

    Public Sub ModificaProprietaShortcutAmministrativo()



        Try
             

            'References:
            'Microsoft Shell Controls And Automation '(C:\Windows\System32\Shell32.dll)

            'ShowCommand Constants
            '1 Activates and restores it to its original size and position.
            '2 Activates the window and displays it as a minimized window.
            '3 Activates the window and displays it as a maximized window.
            Const ssfSYSTEM = 37             'System32 directory
            Const ssfPROGRAMS = 2            'Program Files
            Const ssfDESKTOP = 0
            Const ssfDESKTOPDIRECTORY = 16
            Const ssfDRIVES = 17
            Const ssfPERSONAL = 5            'My Documents folder
            Const ssfCOMMONDESKTOPDIR = 25
            Const ssfWINDOWS = 36            'Windows or Winnt directory



            Dim oShell As Shell32.Shell
            oShell = New Shell32.Shell

            Dim oFolder As Shell32.Folder



            ' punta al desktop
            'oFolder = oShell.NameSpace(ssfDESKTOPDIRECTORY)


            Dim DirMyDocumentsShortcut As String
            Dim DirProgramma As String

            ' LA DIR DOVE C'E' LO SHORTCUT CON PRIVILEGI AMMINISTRATIVI
            '***************************************************************
            DirMyDocumentsShortcut = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                                    "\My Crypto Chat 4 Skype Shortcut\Administrator"

            ' LA DIR DEL PROGRAMMA
            '**************************************
            DirProgramma = Application.StartupPath


            oFolder = oShell.NameSpace(DirMyDocumentsShortcut & "\")

            If (Not oFolder Is Nothing) Then
                Dim oFolderItem As Shell32.FolderItem
                Dim i As Integer
                Dim bFound As Boolean
                For i = 0 To oFolder.Items.Count - 1
                    If oFolder.Items.Item(i).Name = "Crypto Chat 4 Skype - A simple Crypto Chat for Skype (TM)" Then
                        oFolderItem = oFolder.Items.Item(i)
                        bFound = True
                        Exit For
                    End If
                Next
                If bFound = False Then Exit Sub
                If (Not oFolderItem Is Nothing) Then
                    Dim oShellLink As ShellLinkObject
                    oShellLink = oFolderItem.GetLink
                    If (Not oShellLink Is Nothing) Then
                         
                        oShellLink.Path = DirProgramma & "\LFCryptoChat4Skype.exe"
                        oShellLink.WorkingDirectory = DirProgramma
                         
                        oShellLink.Save()

                    End If
                    oShellLink = Nothing
                End If
                oFolderItem = Nothing
            End If
            oFolder = Nothing
            oShell = Nothing




        Catch ex As Exception


            ' da remmare
            MsgBox(ex.ToString)



        End Try








    End Sub


    Private Sub About_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        ' QUI CREA LA STRINGA DELLA VERSIONE CHE USEREMO NEL TRACCIATO
        ' CRYPTATO : SEMPRE A 2 CIFRE (EX: 00.00.01.23)
        ' IMPORTANTE !!!! SE NO NON FUNZIONA + UN CAZZO
        '*************************************************************
        Versione = Format(My.Application.Info.Version.Major, "0#") & "." & _
                  Format(My.Application.Info.Version.Minor, "0#") & "." & _
                  Format(My.Application.Info.Version.Build, "0#") & "." & _
                  Format(My.Application.Info.Version.Revision, "0#")




        ' qui sul caricamento visualizza la finestra
        ' normale se la varglobale è FALSA (non c'è
        ' parametro /nosplash su exe)
        ' NB:
        ' la finestra di default = FormWindowState.Minimized
        If nosplash = False Then

            Me.WindowState = FormWindowState.Normal

        End If


        Timer1.Start()





        ' Imposta il titolo del form.
        Dim ApplicationTitle As String
        If My.Application.Info.Title <> "" Then
            ApplicationTitle = My.Application.Info.Title
        Else
            ApplicationTitle = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        End If
        Me.Text = String.Format("About", ApplicationTitle)
        ' Inizializza tutto il testo visualizzato nella finestra di dialogo Informazioni su.
        ' TODO: Personalizzare le informazioni sull'assembly dell'applicazione nel riquadro "Applicazione" 
        '    della finestra delle proprietà del progetto (accessibile dal menu "Progetto").

        'Me.LabelProductName.Text = My.Application.Info.ProductName

        Me.LabelVersion.Text = String.Format("Version {0}", My.Application.Info.Version.ToString) & " (x86-x64)"
        Me.LabelCopyright.Text = My.Application.Info.Copyright
        Me.LabelCompanyName.Text = My.Application.Info.CompanyName
        Me.TextBoxDescription.Text = My.Application.Info.Description






    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick


        Timer1.Enabled = False
        Timer1.Stop()

        ' qui se la finsestra è visibile (non ho parametro /nosplah)
        ' seu exe, faccio partire il refresh della stessa
        If nosplash = False Then

            Me.Refresh()

        End If







        ' DA REMMARE (PER FARE LE PROVE ED ACCELERARE I TEMPI DI CARICAMENTO)
        '**********************************************************************
        'System.Windows.Forms.Application.Run(New frmMain)
        'Exit Sub







        ' se abbiamo il parametro /minimized su EXE
        If minimized = True Then

            ' mi nasconde
            Me.Hide()
            frmMain.Opacity = 0.0


        Else

            ' mi nasconde
            Me.Hide()

        End If






        ' apertura finestra principale
        frmMain.Show()
        frmMain.Focus()


    End Sub

End Class
