Public Class News

    Private Sub News_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing



        Timer1.Stop()



    End Sub




    Private Sub News_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load





        If TitoloPopup = "" Then

            Me.Text = "CryptoChat 4 Skype Administrator Message"

        Else

            Me.Text = TitoloPopup

        End If


        If LinkPopup = "" Then

            
            Dim address As String = _
            "http://www.cryptochat4.com/skype/News/News.aspx"

            wbBanner.Navigate(New Uri(address))


        Else

            Dim address As String = _
            LinkPopup

            wbBanner.Navigate(New Uri(address))


        End If



        Timer1.Start()




    End Sub

    Private Sub Timer1_Elapsed(ByVal sender As System.Object, ByVal e As System.Timers.ElapsedEventArgs) Handles Timer1.Elapsed

        Try


            Timer1.Stop()


            If TitoloPopup = "" Then

                Me.Text = "CryptoChat 4 Skype Administrator Message"

            Else

                Me.Text = TitoloPopup

            End If


            If LinkPopup = "" Then


                Dim address As String = _
                "http://www.cryptochat4.com/skype/News/News.aspx"

                wbBanner.Navigate(New Uri(address))


            Else

                Dim address As String = _
                LinkPopup

                wbBanner.Navigate(New Uri(address))


            End If


            wbBanner.Refresh()


            Timer1.Start()


        Catch ex As Exception

            Timer1.Start()

        End Try
       


    End Sub
End Class