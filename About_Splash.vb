Public Class About_Splash

    Private Sub About_Splash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        '' cursore clessidra
        'Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        'ERRORE = True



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

        Me.LabelVersion.Text = _
        String.Format("Version {0}", _
        My.Application.Info.Version.ToString) & " (x86 - x64)"


        Me.LabelSkype4COMVersion.Text = _
        " (Skype4Com v." & VersioneRegistrataDiSkype4COM & ")"

        Me.LabelCopyright.Text = My.Application.Info.Copyright
        'Me.LabelCompanyName.Text = My.Application.Info.CompanyName
        Me.TextBoxDescription.Text = My.Application.Info.Description




    End Sub


    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

        Me.Close()

    End Sub


    Private Sub LabelVersion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelVersion.Click

        Me.Close()


    End Sub

    Private Sub LabelCopyright_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelSkype4COMVersion.Click

        Me.Close()

    End Sub

    Private Sub LabelCompanyName_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub TextBoxDescription_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBoxDescription.Click

        Me.Close()

    End Sub

    Private Sub About_Splash_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseClick

        Me.Close()

    End Sub

    Private Sub Label1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

        Me.Close()


    End Sub

    Private Sub llSOCIETA_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles llSOCIETA.LinkClicked

        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.softandarts.net")


        Catch ex As Exception

        End Try

    End Sub

    Private Sub llNOME_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles llNOME.LinkClicked

        Try

            ' avvia il brownser sul rispettivo link
            System.Diagnostics.Process.Start("http://www.softandarts.com")


        Catch ex As Exception

        End Try

    End Sub
End Class