Imports System.IO


Public Class ImportaKEYS

    Private Sub cmdAnnulla_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAnnulla.Click

        Me.Close()

    End Sub

    Private Sub cmdImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImport.Click

        If txtBODY.Text = "" Then

            MsgBox("Nothing to Import !", MsgBoxStyle.Critical)
            Exit Sub


        End If


        ' QUI IL CODICE CHE DECRIPTA LE CHIAVI E LE METTE NEL
        ' CAMPO NASCOSTO txtBODYDecrypted
        '**************************************************
        txtBODYDecrypted.Text = DecryptaKEYS(txtBODY.Text)


        'chiave fallata
        If txtBODYDecrypted.Text = "" Then

            MsgBox("The Keys in not valid !", MsgBoxStyle.Critical)

            txtBODY.Text = ""
            txtBODY.Focus()

            IMPORTAZIONEOK = False
            Exit Sub

        End If


        If txtBODYDecrypted.Text = "ERRORE!" Then

            MsgBox("The Keys in not valid !", MsgBoxStyle.Critical)

            txtBODY.Text = ""
            txtBODY.Focus()

            IMPORTAZIONEOK = False
            Exit Sub

        End If


        Dim strBODY, strPublicKey, strPrivateKey As String
        Dim LenstrPublicKEY As Integer

        strBODY = Trim(txtBODYDecrypted.Text)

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



            ' SALVA LE CHIAVI SU DISCO
            File.AppendAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & SkypeUserSelected & "_public.key", strPublicKey)
            File.AppendAllText(PathApplication & "\Keys\" & SkypeUserLoggedHandle & "\" & SkypeUserSelected & "_private.key", strPrivateKey)


            MsgBox("The KEYS have been imported successfully !", MsgBoxStyle.Information)

            Me.Close()

            IMPORTAZIONEOK = True


        Catch ex As Exception

            MsgBox(ex.ToString, MsgBoxStyle.Critical)

            IMPORTAZIONEOK = False

        End Try
       


    End Sub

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

    Private Sub ImportaKEYS_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        txtBODY.Text = ""


    End Sub
End Class