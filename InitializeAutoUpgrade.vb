Imports devX
Imports System.IO
Module InitializeAutoUpgrade



    Sub Main()



        ' CODICE PER FARE SI CHE SI AVVII 1 E 1 SOLA ISTANZA DI CRYPTO ALLA VOLTA
        '*************************************************************************
        '
        ' ITERA NEI PROCESSI ATTIVI E SE TROVA 2 ISTANZE DI CRYPTO , ESCE DA QUESTA
        '****************************************************************************
        Try


            Dim temp As Process()
            temp = Process.GetProcesses()
            Dim x, y As Integer

            ' cicla tra i processi attivi ...
            For x = 0 To temp.Length - 1

                ' se esiste LFCC4S vuol dire che C'è UNA ISTANZA ATTIVA ....
                ' PROSEGUE CON IL CICLO PER VEDERE SE ESISTE UNA SECONDA ISTANZA ....
                If temp(x).ProcessName = "LFCryptoChat4Skype" Then

                    'MsgBox("1 ISTANZA")

                    ' CICLA TRA I PROCESSI ATTIVI A PARTIRE DAL VALORE DI X + 1
                    '(INDICE PRIMA ISTANZA + 1 DI LFCRYPTOCHAT4SKYPE TROVATA)
                    '*****************************************************
                    For y = x + 1 To temp.Length - 1


                        If temp(y).ProcessName = "LFCryptoChat4Skype" Then


                            'MsgBox("2 ISTANZA")

                            '  SE ARRIVA QUI , HA TROVATO UNA SECONDA ISTANZA DI CRYPTO PER CUI 
                            '  CHIUDE QUESTA ISTANZA
                            '   
                            ' BYE BYE ...
                            '****************
                            End


                        End If
                         

                    Next

 
                End If

            Next


        Catch ex As Exception

        End Try




        Dim autoupg As AutoUpgrade


        ' URL AUTOUPGRADE
        '*********************************************************
        ' DA ABILITARE PRIMA DELLA COMPILAZIONE A SECONDA DEL CASO
        '*********************************************************



        ''********************************************
        '' URL AUTOUPGRADE DI PRODUZIONE
        ''********************************
        locationman_PATH = _
        "WebServices/LFSoftwareMonitor/AutoUpgrade/LF_CryptoChat4Skype/LF_CryptoChat4Skype/"


        '*********************************************
        ' URL AUTOUPGRADE DI TESTING
        '*********************************************
        'locationman_PATH = _
        '"WebServices/LFSoftwareMonitor/AutoUpgrade/LF_CryptoChat4Skype/LF_CryptoChat4Skype/_Testing/"





        ' UNISCE URL HTTP , IL PATH SCELTO SOPRA E IL FILE MANIFESTO
        '*****************************************************
        Dim locationman As String = "http://www.softandarts.net/" & locationman_PATH & "miomanifesto.xml"



        ' ricava il path dell'exe
        PathApplication = Application.StartupPath


        ' se non c'è connessione....o il ws è giù.....prosegue.....
        Try



            ' CERCA IL FILE CHE PERMETTE DI FARE AUTOUPGRADE:
            '***************************************************
            ' (CREATO QUANDO UTENTE ACCETTA DI FARLO:
            ' RISOLVE IL PROBLEMA SULLO START DEL PROGRAMMA DA REGISTRO DI CONFIGURAZIONE)
            '***************************************************
            Dim DirMyDocuments As String


            DirMyDocuments = My.Computer.FileSystem.SpecialDirectories.MyDocuments

            Dim fileAUTOUPGRADE As New FileInfo(DirMyDocuments & "\autoupgrade.txt")


            ' se il file esiste controlla 
            If fileAUTOUPGRADE.Exists Then


                ' CANCELLA IL FILE autoupgrade.txt...
                '
                ' NOTA BENE: LO CANCELLA QUI PERCHE' SE
                ' INSTALLO CRYPTO E RIAVVIO IL PC , SE CRYPTO
                ' VIENE AVVIATO DAL REGISTRO DI CONFIGURAZIONE SE
                ' TROVA AGGIORNAMENTO NON RIESCE PIU' A FARE IL COMMIT 
                ' DEL NUOVO EXE AGGIORNATO E A CANCELLARLO SOTTO LA FORM ABOUT !!!
                '******************************************************************
                Try

                    Kill(DirMyDocuments & "\autoupgrade.txt")


                Catch ex As Exception

                End Try


                autoupg = AutoUpgrade.Create(locationman)


                ' se non deve fare autoupgrade...
                If Not autoupg.IsUpgradeAvailable(True) Then


                    ' lancia form ABOUT
                    System.Windows.Forms.Application.Run(New About)



                    'se fa l'autoupgrade ...
                Else

                    ' va avanti ...



                End If


                ' SE NON TROVA IL FILE , NON FA AUTOUGRADE E VA AVANTI
            Else

                ' lancia form ABOUT
                System.Windows.Forms.Application.Run(New About)


            End If






        Catch ex As Exception

            ' proseguiamo....
            System.Windows.Forms.Application.Run(New About)

        End Try


    End Sub





End Module

