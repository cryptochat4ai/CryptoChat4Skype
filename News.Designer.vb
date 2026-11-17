<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class News
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla nell'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(News))
        Me.wbBanner = New System.Windows.Forms.WebBrowser
        Me.Timer1 = New System.Timers.Timer
        CType(Me.Timer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'wbBanner
        '
        Me.wbBanner.AllowWebBrowserDrop = False
        Me.wbBanner.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbBanner.IsWebBrowserContextMenuEnabled = False
        Me.wbBanner.Location = New System.Drawing.Point(0, 0)
        Me.wbBanner.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbBanner.Name = "wbBanner"
        Me.wbBanner.ScriptErrorsSuppressed = True
        Me.wbBanner.Size = New System.Drawing.Size(692, 346)
        Me.wbBanner.TabIndex = 21
        Me.wbBanner.Url = New System.Uri("http://www.cryptochat4.com/skype/News/News.aspx", System.UriKind.Absolute)
        '
        'Timer1
        '
        Me.Timer1.Interval = 30000
        Me.Timer1.SynchronizingObject = Me
        '
        'News
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(692, 346)
        Me.Controls.Add(Me.wbBanner)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "News"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CryptoChat 4 Skype Administrator Message"
        CType(Me.Timer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents wbBanner As System.Windows.Forms.WebBrowser
    Friend WithEvents Timer1 As System.Timers.Timer
End Class
