Public Class Wait

    'Private WithEvents m_skype As SKYPEAPILib.Access
    Public user As SKYPEAPILib.User
    Public users As SKYPEAPILib.UserCollection
    Public userLogged As SKYPEAPILib.User

    Private Sub Wait_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load





    End Sub

    Private Sub Wait_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint


        
        Timer1.Start()





    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick




        Timer1.Stop()



        ' PROVIAMO A NON FARE COLLEGARE PER AGGIORNARE UTENTE SKYPE
        ' (TROPPO LENTO E BLOCCA TUTTO)
        '**********************************************************
        Me.Close()

        


    End Sub
End Class