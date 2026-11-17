<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScegliSend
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
        Me.rbSendEmail = New System.Windows.Forms.RadioButton
        Me.rbSendMail = New System.Windows.Forms.RadioButton
        Me.cmdSend = New System.Windows.Forms.Button
        Me.cmdAnnulla = New System.Windows.Forms.Button
        Me.rbSendWEBSERVER = New System.Windows.Forms.RadioButton
        Me.SuspendLayout()
        '
        'rbSendEmail
        '
        Me.rbSendEmail.AutoSize = True
        Me.rbSendEmail.Location = New System.Drawing.Point(12, 12)
        Me.rbSendEmail.Name = "rbSendEmail"
        Me.rbSendEmail.Size = New System.Drawing.Size(337, 17)
        Me.rbSendEmail.TabIndex = 1
        Me.rbSendEmail.Text = "Send Keys to selected contact with &Email methode (LOW security)"
        Me.rbSendEmail.UseVisualStyleBackColor = True
        '
        'rbSendMail
        '
        Me.rbSendMail.AutoSize = True
        Me.rbSendMail.Location = New System.Drawing.Point(12, 81)
        Me.rbSendMail.Name = "rbSendMail"
        Me.rbSendMail.Size = New System.Drawing.Size(355, 17)
        Me.rbSendMail.TabIndex = 2
        Me.rbSendMail.Text = "Send Keys to selected contact with &Air Mail methode (HIGHT security)"
        Me.rbSendMail.UseVisualStyleBackColor = True
        '
        'cmdSend
        '
        Me.cmdSend.Location = New System.Drawing.Point(12, 104)
        Me.cmdSend.Name = "cmdSend"
        Me.cmdSend.Size = New System.Drawing.Size(75, 23)
        Me.cmdSend.TabIndex = 3
        Me.cmdSend.Text = "&Send Keys"
        Me.cmdSend.UseVisualStyleBackColor = True
        '
        'cmdAnnulla
        '
        Me.cmdAnnulla.Location = New System.Drawing.Point(317, 104)
        Me.cmdAnnulla.Name = "cmdAnnulla"
        Me.cmdAnnulla.Size = New System.Drawing.Size(75, 23)
        Me.cmdAnnulla.TabIndex = 4
        Me.cmdAnnulla.Text = "&Cancel"
        Me.cmdAnnulla.UseVisualStyleBackColor = True
        '
        'rbSendWEBSERVER
        '
        Me.rbSendWEBSERVER.AutoSize = True
        Me.rbSendWEBSERVER.Checked = True
        Me.rbSendWEBSERVER.Location = New System.Drawing.Point(12, 46)
        Me.rbSendWEBSERVER.Name = "rbSendWEBSERVER"
        Me.rbSendWEBSERVER.Size = New System.Drawing.Size(385, 17)
        Me.rbSendWEBSERVER.TabIndex = 5
        Me.rbSendWEBSERVER.TabStop = True
        Me.rbSendWEBSERVER.Text = "Send Keys to selected contact with &WebServer methode (MEDIUM security)"
        Me.rbSendWEBSERVER.UseVisualStyleBackColor = True
        '
        'ScegliSend
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(399, 131)
        Me.ControlBox = False
        Me.Controls.Add(Me.rbSendWEBSERVER)
        Me.Controls.Add(Me.cmdAnnulla)
        Me.Controls.Add(Me.cmdSend)
        Me.Controls.Add(Me.rbSendMail)
        Me.Controls.Add(Me.rbSendEmail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "ScegliSend"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Send Keys"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents rbSendEmail As System.Windows.Forms.RadioButton
    Friend WithEvents rbSendMail As System.Windows.Forms.RadioButton
    Friend WithEvents cmdSend As System.Windows.Forms.Button
    Friend WithEvents cmdAnnulla As System.Windows.Forms.Button
    Friend WithEvents rbSendWEBSERVER As System.Windows.Forms.RadioButton
End Class
