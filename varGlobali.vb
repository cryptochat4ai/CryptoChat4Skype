Imports System.Net.Mail
Imports System.Reflection
Imports System.Collections.Specialized
Imports System.IO


Module varGlobali


    ' VAR GLOBALE PER AUTOUPGRADE
    '(SERVE PUBBLICA PERCHE' PARAMETRIZZA IL CONTROLLO DEL FILE DI VERSIONE)
    Public locationman_PATH As String


    Public nosplash, minimized As Boolean

    'Public m_skype As SKYPEAPILib.Access
    'Public userLogged As SKYPEAPILib.User

    'Public m_skype As SKYPE4COMLib.Skype
    'Public userLogged As SKYPE4COMLib.User

    'Public WithEvents m_skype As New SKYPE4COMLib.Skype


    Public SelectedPublicKey, SelectedPrivateKey, _
        SelectedPublicPrivateKeyCRYPTED, SystemMessageCRYPTED, _
        SkypeUserLogged, _
        SkypeUserLoggedHandle, SkypeUserSelected, _
        SkypeUserNazione, SkypeUserStatoGeografico, _
        SkypeUserCitta, SkypeUserTelefonoUfficio, SkypeUserTelefonoCasa, _
        SkypeUserTelefonoCellulare As String


    ' chiavi selezionate sul ocx che servono per cryptare il file
    '(se l'utente cambia il contatto sel mentre si sta cryptando il 
    ' file non c'è problema!)
    Public SelectedPublicKeyCryptaFile, SelectedPrivateKeyCryptaFile As String


    ' chiavi pubblica e privata del programma
    '(serve per criptare le chiavi quando le invio)

    ' CHIAVI DEL PROGRAMMA PER MESSAGGI DI SISTEMA
    Public SkypeCryptoChatPublicKey As String = "<REMOVED: historic built-in RSA key>"
    Public SkypeCryptoChatPrivateKey As String = "<REMOVED: historic built-in RSA key>"

    ' CHIAVI DEL PROGRAMMA PER CRYPTARE CHIAVI AGGIUNTE NEL MESSAGGIO CRYPTATO
    Public SkypeCryptoChatPublicKey1 As String = "<REMOVED: historic built-in RSA key>"
    Public SkypeCryptoChatPrivateKey1 As String = "<REMOVED: historic built-in RSA key>"


    ' CHIAVE1 DEL PROGRAMMA PER CRYPTARE FILE (PUB + PRIV)
    Public KeysCryptoChat4Skype4Files1 As String = "<REMOVED: historic built-in RSA key>"

    ' CHIAVE 2 DEL PROGRAMMA PER RICRYPTARE FILE (PUB + PRIV)
    Public KeysCryptoChat4Skype4Files2 As String = "<REMOVED: historic built-in RSA key>"

    Public strDelimitatoreFiles As String = "<REMOVED: historic code>"


    Public SkypeUserSkypeOut, SkypeUserOffLine As Boolean

    Public Destinatario, ServerSMTP As String

    Public TakeUserData_cmdAnnulla As Boolean

    Public PrimaLetteraPremuta As String


    Public IDSoftware As Integer
    Public AutoupgradeScaduto As String
    Public PathApplication As String
    Public ApplicationName As String
    Public NewsDaMenu As Boolean


    ' var per criptazione
    Public objPublicKeyGenerator As PublicKeyGenerator = New PublicKeyGenerator()
    Public objMyKeyPair As KeyPair = objPublicKeyGenerator.MakeKeyPair
    Public objCryptographyFunctions As CryptographyFunctions = New CryptographyFunctions()


    Public strMessage, strMessageTMP As String
    Public strEncMessage As String
    Public strMessage_MY1 As String


    ' NOMI DEI FILES DI PROTEZIONE (DA CAMBIARE OGNI VOLTA)
    '*****************************************************

    ' files licenza server
    '( EX "LFCryptoChat4Skype.name") CREATO A RUNTIME
    Public FileServerLICENZA As String = "LFCryptoChat4Skype.001.dll" '


    'ApplicationName & ".002.dll" (LFCryptoChat4Skype.002.dll) = 
    ' E' IL FILE CHE SCRIVE AL SUO INTERNO LA KEY PRESA DA WS


    ' LFCryptoChat4Skype.004.dll =PROXY


    'files licenza client
    Public FileClientTIPOLICENZA As String = "\mslukeval_8.dll"
    Public FileClientLICENZA As String = "\msvaluke_8.dll"

    Public NomeEXE As String = "LFCryptoChat4Skype.exe"
    Public NomeEXEparametrizzato As String

    Public FilePathClient As String = "\LFPath_8.ini"

    Public FileEtichette As String = "\LFDYMO_8.ini"

    ' CODICE SERIALE DELL'ABBONAMENTO SMS (CREATO RUNTIME)
    Public FileCodiceSerialeClient As String = "LFCryptoChat4Skype.003.dll" '"\Msmapi128_8.dll"


    ' file che scrive il nome del pc  
    Public FileControlloNOMEPC As String = "LFCryptoChat4Skype.005.dll"



    'BLOCCO DATI WEB SERVICE
    '***************************
    Public NuovaAttivazione As Boolean
    Public DataWS As Date
    Public NomeSoftware, NomePC, Stato, NomeUtenteSO, TipoSO, DomainSO, DirWin As String
    Public LicenzeAcquistate As Integer
    Public DataInstall As Date
    Public HoComunicatoDati As Boolean = False
    Public Chiave, ChiaveRemota As String
    Public RagioneSociale As String


    ' var date per tipo licenza su server
    Public FDatoTIPOLICENZASERVER(6) As String

    Public FDatoTIPOLICENZA(2) As String
    Public FDatoSERVER(6) As String

    Public CodiceSerialeSMS, CodiciSerialiSMSSecondari As String

    Public ERRORE, IMPORTAZIONEOK As Boolean

    Public NuovaVersione As Boolean

    Public LoginEffettuato As Boolean

    Public strUsersOnLine, strUserLogged As String

    ' var globale per form Option: se trova nel registro
    ' nella chiave delle connessioni che è configurato un proxy server
    ' mette var a true e apre Option per inserire password proxy
    Public OptionPrimoAvvio As Boolean

    ' dati del proxy
    Public ProxyAbilitato, ProxyAbilitatoOriginale As Boolean
    Public ProxyUser, ProxyUserOriginale As String
    Public ProxyPassword, ProxyPasswordOriginale As String
    Public ProxyDominio, ProxyDominioOriginale As String
    Public ProxyHost, ProxyHostOriginale As String
    Public ProxyPorta, ProxyPortaOriginale As String

    'var glob per non fare lanciare function
    ' dei dati del proxy in uscita
    Public StoChiudendomi As Boolean

    ' var globale che serve per fare cose diverse su evento selection change
    ' del AxConctactList (se utente clicca o se devo selezionare quando
    ' arriva un messaggio cryptato)
    Public SelezionaContattoDaMessaggioRicevuto As Boolean


    ' variabile globale che sarà formattata a 2 cifre
    ' per ogni parte della versione (Principale,Secondario,Build,Revisione)
    ' per poter uniformare il messaggio sul tracciato cryptato
    Public Versione As String

    ' variabile per il markatore del file della chiave
    ' se non c'è connessione ....
    Public MarkFile As Boolean

    ' ver globale per il flash della icona quando
    ' esiste un aggiornamento sul sito web
    Public FlashIcon As Boolean

    Public NomeDirUtente As String, NomePrintScreen, DataNomePrintScreen As String

    ' var globale per lanciare la decryptazione dei file se clicco
    ' su un file .crypto
    Public DECRYPTA As Boolean

    ' var globale per abilitare la visualizzaione
    ' dei banner preso da ws remoto
    Public BannerAbilitati As String = "FALSE"


    ' var che serve per aggiungere la dicitura 
    ' MOBILE sul testo (mittente usa CryptoChat4Skype4Mobile)
    Public MITTENTESUMOBILE As Boolean

    ' var globale che serve per scrivere la versione della
    ' skype4COM.dll nella form About_Splash
    Public VersioneRegistrataDiSkype4COM As String

    ' var globali che servono in finestra NEWS (parametrizzazione)
    Public TitoloPopup As String = ""
    Public LinkPopup As String = ""

    ' var globale che contraddistingue il primo avvio
    ' di crypto (serve nel BWCOMANDIREMOTI per non far 
    ' partire certi comandi al primo avvio
    '*************************************
    Public PrimoAvvio As Boolean = True







    Public Sub SendSkype()


        ' QUI INVIA AL CONTATTO SELEZIONATO LA COPPIA DI CHIAVI
        '*********************************************************


        ERRORE = True

        MsgBox("Under Costruction !", MsgBoxStyle.Information)


        ERRORE = False







        'Dim user As SKYPEAPILib.User


        'm_skype.OpenApplication("SKYPEAPILib.App2App")

        ''userLogged()


        'user.Handle = AxSkypeContactList1.Selection.Item(1).Handle


    End Sub

    Public Sub SendEmail()


        ' qui deve criptare le chiavi per inviarle per posta
        ' tramite le chiavi pubblica e privata del programma (vedi var globali)
        SelectedPublicPrivateKeyCRYPTED = CryptaKEYS(SelectedPublicKey & SelectedPrivateKey)

        

        ERRORE = True

        ' QUI INVIA LE CHIAVI CRIPTATE TRAMITE EMAIL.....
        ' (QUESTO NON FUNZIONA PERCHE' IL TESTO (CHIAVE CRIPTATA) NEL
        ' CORPO DEL MESSAGGIO E' TROPPO LUNGA !!!!
        '****************************************
        'System.Diagnostics.Process.Start("mailto:?subject=KEYS FROM " & SkypeUserLogged & " TO " & SkypeUserSelected & " Skype Crypto Chat Users: please COPY and PASTE in the program (Import Random KEYS) !&body=" & SelectedPublicKey & "%0A%0A" & SelectedPrivateKey & "%0A%0A")
        'System.Diagnostics.Process.Start("mailto:?subject=KEYS FROM " & SkypeUserLogged & " TO " & SkypeUserSelected & " Skype Crypto Chat Users: please COPY and PASTE in the program (Import Random KEYS) !&body=" & SelectedPublicPrivateKeyCRYPTED)


        ' QUI INVIA LE CHIAVI CRIPTATE TRAMITE EMAIL.....
        ' TRAMITE WEBSERVICES (MOLTO COMPLESSO ...MA CE L'ABBIAMO FATTA!!!)
        '***********************************************************
        Try

            ' finestra per prendere dati
            TakeUserData.ShowDialog()


            ERRORE = True


            If TakeUserData_cmdAnnulla = True Then

                TakeUserData_cmdAnnulla = False
                Exit Sub

            Else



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



                ' dimensiona il nome del file temporaneo
                '**************************************
                Dim tmpKEYfile As String = _
                "CryptoChat_4_Skype_KEYS_FROM_" & _
                SkypeUserLoggedHandle & "_TO_" & _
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



                'QUI LANCIAMO EMAIL DESTINATARIO E FILE DI TESTO CON
                ' LA CHIAVE TRAMITE UN METODO WEBSERVICE PER NON DOVERE
                ' FAR INSERIRE AD UTENTE SMTP:
                '****************************************************

                Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti
                Dim risposta As String


                ' funzione che controlla se il valore di IE nel registro
                ' è cambiato: serve se ad ex un utente prima è sotto rete
                ' con proxy e poi va a casa con portatile dove non ce l'ha:
                ' il programma così riprende a funzionare in automatico
                '********************************************
                ProxyAbilitato = ControllaProxyAbilitato()



                risposta = wsLFSendMail.InviaKeysPerEmail( _
                SkypeUserLoggedHandle, _
                "<email removed>", _
                Replace(Destinatario, "'", ""), _
                "KEYS FROM " & SkypeUserLoggedHandle & " TO " & SkypeUserSelected & " CryptoChat 4 Skype Users", _
                "KEYS FROM " & SkypeUserLoggedHandle & " TO " & SkypeUserSelected & " CryptoChat 4 Skype Users: please OPEN the text attachment and COPY and PASTE in the program ('Import Random KEYS' function) ! Thanks ! The CryptoChat 4 Staff", _
                PathApplication & "\Tmp\" & tmpKEYfile, _
                ProxyAbilitato, _
                ProxyUser, _
                ProxyPassword, _
                ProxyDominio, _
                ProxyHost, _
                ProxyPorta, _
                My.Application.Info.Version.ToString)



                ' cancelliamo il file temporaneo
                '********************************
                Try
                    Kill(PathApplication & "\Tmp\" & tmpKEYfile)

                Catch ex As Exception

                End Try




                If risposta = "TRUE" Then

                    MsgBox("The Keys of " & SkypeUserSelected & " has been sent correctly !", MsgBoxStyle.Information)


                ElseIf risposta = "LICENZA_SCADUTA" Then


                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "your subscription to Crypto Tools (Email and WebStream Key exchange) expired: please, renew it from: " & _
                    "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    Exit Sub


                ElseIf risposta = "LICENZA_DISABILITATA" Then




                    ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                    '***************************************
                    ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                    ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                    '********************************************
                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Email and WebStream Key exchange): please, " & _
                    "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                    Catch ex As Exception

                    End Try


                    Exit Sub


                ElseIf risposta = "VERSIONE_DISMESSA" Then



                    MsgBox("Dear CryptoChat 4 Skype User, " & _
                        "this feature is not currently enabled (Email and WebStream Key exchange) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                        "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                    Try

                        ' avvia il brownser sul rispettivo link
                        System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                    Catch ex As Exception

                    End Try


                    Exit Sub


                Else

                    'MsgBox(risposta, MsgBoxStyle.Critical)

                    MsgBox("The Server is unreachable: please test your internet connection or try later (for send keys save it with the plane icon in toolbar and send it with default e-mail program (ex.Outlook). Thanks !", MsgBoxStyle.Critical)


                End If



            End If



        Catch ex As Exception



            MsgBox(ex.ToString)


        End Try




    End Sub

    Public Sub SendWebServer()


        

        

        ' QUI INVIA LE CHIAVI CRIPTATE TRAMITE WEBSTREAM.....
        ' TRAMITE WEBSERVICES (MOLTO COMPLESSO ...MA CE L'ABBIAMO FATTA!!!)
        '***********************************************************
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
            Dim tmpKEYfile As String = _
            "CryptoChat_4_Skype_KEYS_FROM_" & _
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



            'QUI LANCIAMO EMAIL DESTINATARIO E FILE DI TESTO CON
            ' LA CHIAVE TRAMITE UN METODO WEBSERVICE PER NON DOVERE
            ' FAR INSERIRE AD UTENTE SMTP:
            '****************************************************

            Dim wsLFSendMail As New LFWebServices.LFSoftwareMonitor.ScriviDatiSoftwareRemoti
            Dim risposta As String

            ' funzione che controlla se il valore di IE nel registro
            ' è cambiato: serve se ad ex un utente prima è sotto rete
            ' con proxy e poi va a casa con portatile dove non ce l'ha:
            ' il programma così riprende a funzionare in automatico
            '********************************************
            ProxyAbilitato = ControllaProxyAbilitato()


            risposta = wsLFSendMail.InviaKeysPerWebStream( _
            SkypeUserSelected, _
            PathApplication & "\Tmp\" & tmpKEYfile, _
            SkypeUserLoggedHandle, _
            ProxyAbilitato, _
            ProxyUser, _
            ProxyPassword, _
            ProxyDominio, _
            ProxyHost, _
            ProxyPorta, _
            My.Application.Info.Version.ToString)




            ' cancelliamo il file temporaneo
            '********************************
            Try
                Kill(PathApplication & "\Tmp\" & tmpKEYfile)

            Catch ex As Exception

            End Try




            If risposta = "TRUE" Then


                ' QUI MANDA AL DESTINATARIO IL MESSAGGIO DI SISTEMA CRIPTATO:
                ' LA PRIMA PARTE è UNA CHIAVE (CODICE) DI QUESTO MESSAGGIO
                ' SEGUITA DAL NICK SKYPE DEL DESTINATARIO: CRYPTO DEL DESTINATARIO
                ' RICEVE IL MESSAGGIO DI SISTEMA, SI COLLEGA CON WS E SCARICA
                ' E SALVA LA CHIAVE (GENIALE !!!!)
                '***********************************************************



                ' qui deve criptare il messaggio di SISTEMA:
                '(CODICE DI SISTEMA + UTENTE SKYPE DESTINATARIO)
                ' tramite le chiavi pubblica e privata del programma (vedi var globali)
                SystemMessageCRYPTED = _
                CryptaKEYS("<REMOVED: historic code>" & SkypeUserSelected)


                ' messaggio che avvisa utente che messaggio criptato e che per visualizzarlo
                ' deve scaricare il programma e installarlo:
                Dim strSPOT As String



                ' '' VERSIONE CON LF DAVANTI A SKYPE CRYPTO CHAT
                ' ''*********************************************
                'strSPOT = "Message Crypted with LF Skype Crypto Chat: " & Chr(13) & _
                '          "download it to http://www.softandarts.net/lfskypecryptochat/" & Chr(13) & Chr(13)


                ' '' VERSIONE SENZA LF DAVANTI A SKYPE CRYPTO CHAT
                ' ''*********************************************
                'strSPOT = "Message Crypted with Skype Crypto Chat: " & Chr(13) & _
                '                          "download it to http://www.softandarts.net/lfskypecryptochat/" & Chr(13) & Chr(13)

                ' '' VERSIONE CON DOMINIO WWW.SKYPECRYPTOCHAT.COM
                ' ''*********************************************
                'strSPOT = "Message Crypted with Skype Crypto Chat: " & Chr(13) & _
                '          "download it from http://www.skypecryptochat.com" & Chr(13) & Chr(13)


                '' DOMINIO WWW.CRYPTOCHAT4.COM
                ''**********************************
                strSPOT = "Message Crypted with CryptoChat 4 Skype (" & _
                Versione & "): " & Chr(13) & _
                "download it from http://www.cryptochat4.com" & Chr(13) & Chr(13)




                Dim msgInviato As Boolean

                ''QUI LANCIA IL MESSAGGIO DI SISTEMA NON PIU COMPATIBILE
                ''CON LE VERSIONI < 1.0.0.3:
                ''
                ''
                ''DA FARE IN UN SECONDO TEMPO !!!!!
                ''
                '' SE NO L'UTENTE DELLA VECCHIA VERSIONE NON RICEVE LA
                '' CHIAVE E CREDE CHE IL PROGRAMMA NON FUNZIONI !!!!
                ''
                ''
                '' NOTA BENE: VIENE AGGIUNTO IL TAG 000 PER
                '' COMPATIBILITA CON VERSIONE CHE INVIA CHIAVI CON MESSAGGIO E
                '' IL TAG CHE PUO IN FUTURO NON RENDERMI PIU COMPATIBILE
                '' IL MESSAGGIO CON VERSIONI SUCCESSIVE (SERVE PER OBBLIGARE
                '' UTENTE A FARE UPGRADE)
                'msgInviato = frmMain.InviaMessaggioSistema( _
                'strSPOT & _
                'SystemMessageCRYPTED & _
                '";000;00A")


                ' QUI LANCIA IL MESSAGGIO DI SISTEMA COMPATIBILE
                ' CON TUTTE LE VERSIONI (ANCHE PRIMA DELLA 1.0.0.3:
                '**************************************************
                msgInviato = frmMain.InviaMessaggioSistema( _
                strSPOT & _
                SystemMessageCRYPTED)


                If msgInviato = False Then
                    MsgBox("Error Send System Message!")
                End If



                MsgBox("The Keys of " & SkypeUserSelected & " has been sent correctly !", MsgBoxStyle.Information)




            ElseIf risposta = "LICENZA_SCADUTA" Then



                ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                '***************************************
                ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                '********************************************
                MsgBox("Dear CryptoChat 4 Skype User, " & _
                "your subscription to Crypto Tools (Email and WebStream Key exchange) expired: please, renew it from: " & _
                "http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                Try

                    ' avvia il brownser sul rispettivo link
                    System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                Catch ex As Exception

                End Try


                Exit Sub

            ElseIf risposta = "LICENZA_DISABILITATA" Then


                ' IN FUTURO PER SERVIZI A PAGAMENTO ....
                '***************************************
                ' SE LA LICENZA E' SCADUTA MESSAGGIO A UTENTE
                ' E REDIRECT SU PAGINA BUY.ASPX PER RINNOVO
                '********************************************
                MsgBox("Dear CryptoChat 4 Skype User, " & _
                "this feature is not currently enabled (Email and WebStream Key exchange): please, " & _
                "buy it from: http://www.cryptochat4.com/skype/Buy/Buy.aspx, Thank you!", MsgBoxStyle.Information)

                Try

                    ' avvia il brownser sul rispettivo link
                    System.Diagnostics.Process.Start("http://www.cryptochat4.com/skype/Buy/Buy.aspx")


                Catch ex As Exception

                End Try


                Exit Sub


            ElseIf risposta = "VERSIONE_DISMESSA" Then



                MsgBox("Dear CryptoChat 4 Skype User, " & _
                    "this feature is not currently enabled (Email and WebStream Key exchange) because your version of CryptoChat 4 Skype (" & My.Application.Info.Version.ToString & ") are discontinued: please, " & _
                    "upgrade it from: http://www.cryptochat4.com, Thank you!", MsgBoxStyle.Information)

                Try

                    ' avvia il brownser sul rispettivo link
                    System.Diagnostics.Process.Start("http://www.cryptochat4.com")


                Catch ex As Exception

                End Try


                Exit Sub



            Else

                MsgBox("The Server is unreachable: please test your internet connection or try later (for send keys save it with the plane icon in toolbar and send it with default e-mail program (ex.Outlook). Thanks !", MsgBoxStyle.Critical)


            End If



        Catch ex As Exception



            MsgBox(ex.ToString)


        End Try




    End Sub


    Public Function CryptaKEYS(ByVal strMessage As String) As String



        'SETTA CHIAVE PUBBLICA DEL PROGRAMMA
        objMyKeyPair.PublicKey.Key = SkypeCryptoChatPublicKey


        'SETTA CHIAVE PRIVATA DEL PROGRAMMA
        objMyKeyPair.PrivateKey.Key = SkypeCryptoChatPrivateKey

        



        ' ENCRIPTA LA STRINGA
        '**************************************
        strEncMessage = objCryptographyFunctions.SignAndEncrypt(objMyKeyPair, strMessage)


        Dim bytesEncMessage As Byte()
        Dim strEncMessageBytes As String
        Dim n As Integer


        ' converte la stringa in bytes per poterli trasmettere
        ' via chat (ci sono dei caratteri Unicode che danno fastidio)
        '***************************************************
        bytesEncMessage = System.Text.UnicodeEncoding.Default.GetBytes(strEncMessage)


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



        ' ritorna le chiavi criptate
        '*******************************************************
        Return strEncMessageBytes




    End Function

    Public Function CryptaKEYS1(ByVal strMessage As String) As String



        'SETTA CHIAVE PUBBLICA NR 1 (per cryptare chiavi) DEL PROGRAMMA
        objMyKeyPair.PublicKey.Key = SkypeCryptoChatPublicKey1


        'SETTA CHIAVE PRIVATA NR 1 (per cryptare chiavi) DEL PROGRAMMA
        objMyKeyPair.PrivateKey.Key = SkypeCryptoChatPrivateKey1





        ' ENCRIPTA LA STRINGA
        '**************************************
        strEncMessage = objCryptographyFunctions.SignAndEncrypt(objMyKeyPair, strMessage)


        Dim bytesEncMessage As Byte()
        Dim strEncMessageBytes As String
        Dim n As Integer


        ' converte la stringa in bytes per poterli trasmettere
        ' via chat (ci sono dei caratteri Unicode che danno fastidio)
        '***************************************************
        bytesEncMessage = System.Text.UnicodeEncoding.Default.GetBytes(strEncMessage)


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



        ' ritorna le chiavi criptate
        '*******************************************************
        Return strEncMessageBytes




    End Function

    Public Function CryptaKEYSSimmetrica( _
    ByVal SelectedPublicPrivateKeys As String) As String


        Dim objLFCrypto As New LFCrypto.SymmetricCryptography.Rijndael
        Dim msg As String

        Dim tmpFILE As String = Guid.NewGuid.ToString & ".key"



        Try


            ' CRYPTA A CHIAVE SIMMETRICA (RJNDAEL)
            ' cripta il file e lo salva su disco

            '***************************************************
            ' ATTENZIONE USA COME PASSWORD LA MIA COPPIA DI CHIAVI
            ' SPECIALI PER ALGORITMO ASOMMETRICO !!!
            '***************************************************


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



            '***************************************************
            ' ATTENZIONE USA COME PASSWORD LA MIA COPPIA DI CHIAVI
            ' SPECIALI PER ALGORITMO ASIMMETRICO !!!
            '***************************************************
            msg = objLFCrypto.EncryptFile( _
            SelectedPublicPrivateKeys, _
            PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & tmpFILE, _
            SkypeCryptoChatPublicKey1 & SkypeCryptoChatPrivateKey1)

            
           
            If msg <> "OK" Then

            End If


             
            Dim bytesEncMessage As Byte()
            Dim strEncMessageBytes As String
            Dim n As Integer



            Try


                ' NOTA BENE: IL FILE SALVATO DEVE NON ESSERE LETTO COME TESTO
                ' MA COME BYTES, PER POTERLO POI SALVARE COSì NEL TRACCIATO
                ' SE NO POI NON SI RIESCE A DECODIFICARE ....

                '' LEGGE IL FILE CRYPTATO
                ''***********************
                bytesEncMessage = File.ReadAllBytes( _
                PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & _
                tmpFILE)



            Catch ex As Exception

                'MsgBox(ex.ToString)

            End Try
            


            Try

                ' LO CANCELLA
                Kill(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & tmpFILE)

            Catch ex As Exception

            End Try
            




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




            ' ritorna le chiavi criptate SIMMETRICAMENTE
            '*******************************************************
            Return strEncMessageBytes



        Catch ex As Exception


            Return Nothing



        End Try





    End Function

    Public Function DecryptaKEYS(ByVal strMessage As String) As String


        Dim strSkypeChatMessageBody, strEncMessageTMP, _
        strbyteEncMessage, strKEYS As String
        Dim m, n, h As Integer

        Try


            'SETTA CHIAVE PUBBLICA DEL PROGRAMMA
            objMyKeyPair.PublicKey.Key = SkypeCryptoChatPublicKey


            'SETTA CHIAVE PRIVATA DEL PROGRAMMA
            objMyKeyPair.PrivateKey.Key = SkypeCryptoChatPrivateKey




            ' recupera le chiavi da dentro i tag [Keys]
            strKEYS = FROMSxTODx_ReturnSx(strMessage, "[/Keys]")


            ' toglie i tag Keys
            strKEYS = Replace(strKEYS, "[Keys]", "")
            strKEYS = Replace(strKEYS, "[/Keys]", "")

            ' toglie caratteri di a capo
            strKEYS = Replace(strKEYS, Chr(13), "")
            strKEYS = Replace(strKEYS, Chr(10), "")
            strKEYS = Trim(strKEYS)



            ' associa la variabile da decriptare (tra i tag [Keys]
            ' alla variabile della funzione
            strSkypeChatMessageBody = strKEYS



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

            ' riassocia la variabile da decriptare alla variabile funzione
            ' poichè è stata modificata dal PRIMO GIRO
            strSkypeChatMessageBody = strKEYS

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



            'RICODIFICA IN STRINGA I BYTES.... 
            '*****************************************
            strEncMessageTMP = System.Text.UnicodeEncoding.Default.GetString(bytesEncMessage)


            ' DECRIPTA IL MESSAGGIO
            strMessage = objCryptographyFunctions.DecryptAndAuthenticate(objMyKeyPair, strEncMessageTMP)



            ' ritorna le chiavi criptate
            '*******************************************************
            Return strMessage

        Catch ex As Exception

            'MsgBox("ERRORE!")

            Return "ERRORE!"


        End Try

        




    End Function

    

    Public Function FROMSxTODx_ReturnSx(ByVal str As String, ByVal Text As String) As String


        Dim a As Integer
        Dim LenText As Integer
        Dim strTEMP1 As String


        LenText = Len(Text)

        ' cominciamo .....
        For a = 1 To Len(str)

            strTEMP1 = Microsoft.VisualBasic.Left(str, a)

            If Microsoft.VisualBasic.Right(strTEMP1, LenText) = Text Then

                ' tagliamo la parte di dx
                strTEMP1 = Trim(Microsoft.VisualBasic.Left(strTEMP1, a - LenText))

                ' e restituiamo la parte di sx
                Return strTEMP1

            End If

        Next




    End Function

    Public Function FROMSxTODx_ReturnDx(ByVal str As String, ByVal Text As String) As String

        Dim a As Integer
        Dim LenText As Integer
        Dim strTEMP1 As String


        LenText = Len(Text)

        ' cominciamo .....
        For a = 1 To Len(str)

            strTEMP1 = Microsoft.VisualBasic.Left(str, a)

            If Microsoft.VisualBasic.Right(strTEMP1, LenText) = Text Then

                ' tagliamo la parte di sin
                strTEMP1 = Trim(Microsoft.VisualBasic.Right(str, Len(str) - (a - LenText)))

                ' e restituiamo la parte di dx
                Return strTEMP1

            End If

        Next


    End Function

    Public Function FROMDxTOSx_ReturnDx(ByVal str As String, ByVal Text As String) As String


        Dim a As Integer
        Dim LenText As Integer
        Dim strTEMP1 As String


        LenText = Len(Text)

        ' cominciamo .....
        For a = 1 To Len(str)

            strTEMP1 = Microsoft.VisualBasic.Right(str, a)

            If Microsoft.VisualBasic.Left(strTEMP1, LenText) = Text Then

                ' tagliamo la parte di sx
                strTEMP1 = Trim(Microsoft.VisualBasic.Right(strTEMP1, Len(strTEMP1) - LenText))

                ' e restituiamo la parte di dx
                Return strTEMP1

            End If

        Next




    End Function

    Public Function ControllaProxyAbilitato() As Boolean


        Try

            ' recupera prorieta ProxyEnable di IE dal registro 
            Dim proxyEnable = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Internet Settings", "ProxyEnable", Nothing)
            Dim PathApplication As String

            PathApplication = My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
                              "\My Crypto Chat 4 Skype"

        

            If proxyEnable = 1 Then


                ' se il file esiste ...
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


                    If ProxyAbilitato = False Then

                        MsgBox("A connection through proxy has been found: please insert Proxy server's password! (If you don't insert proxy password, you will be not able to exchange keys with e-mail and web-stream methods !)", MsgBoxStyle.Information)

                        OptionPrimoAvvio = True

                        Options.ShowDialog()

                        OptionPrimoAvvio = False

                    End If


                    'If ProxyPassword = "aaa" Then

                    '    ProxyPassword = ""
                    '    ProxyUser = ""
                    '    ProxyPassword = ""
                    '    ProxyDominio = ""
                    '    ProxyHost = ""
                    '    ProxyPorta = ""


                    'End If


                    'MsgBox(ProxyAbilitato)
                    'MsgBox(ProxyPassword)

                    Return ProxyAbilitato



                Else



                    MsgBox("A connection through proxy has been found: please insert Proxy server's password! (If you don't insert proxy password, you will be not able to exchange keys with e-mail and web-stream methods !)", MsgBoxStyle.Information)

                    OptionPrimoAvvio = True

                    Options.ShowDialog()



                End If


            Else

                Return False


            End If


        Catch ex As Exception

            'MsgBox(ex.ToString)
            Return False


        End Try



    End Function




   


End Module
