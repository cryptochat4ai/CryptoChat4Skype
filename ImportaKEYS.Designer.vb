<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ImportaKEYS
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
        Me.cmdAnnulla = New System.Windows.Forms.Button
        Me.cmdImport = New System.Windows.Forms.Button
        Me.txtBODY = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtBODYDecrypted = New System.Windows.Forms.TextBox
        Me.SuspendLayout()
        '
        'cmdAnnulla
        '
        Me.cmdAnnulla.Location = New System.Drawing.Point(303, 137)
        Me.cmdAnnulla.Name = "cmdAnnulla"
        Me.cmdAnnulla.Size = New System.Drawing.Size(75, 23)
        Me.cmdAnnulla.TabIndex = 6
        Me.cmdAnnulla.Text = "&Cancel"
        Me.cmdAnnulla.UseVisualStyleBackColor = True
        '
        'cmdImport
        '
        Me.cmdImport.Location = New System.Drawing.Point(11, 137)
        Me.cmdImport.Name = "cmdImport"
        Me.cmdImport.Size = New System.Drawing.Size(75, 23)
        Me.cmdImport.TabIndex = 5
        Me.cmdImport.Text = "&Import KEYS"
        Me.cmdImport.UseVisualStyleBackColor = True
        '
        'txtBODY
        '
        Me.txtBODY.Location = New System.Drawing.Point(11, 24)
        Me.txtBODY.Multiline = True
        Me.txtBODY.Name = "txtBODY"
        Me.txtBODY.Size = New System.Drawing.Size(367, 107)
        Me.txtBODY.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(337, 14)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "COPY text KEYS from the e-mail attachment and PASTE here:"
        '
        'txtBODYDecrypted
        '
        Me.txtBODYDecrypted.Location = New System.Drawing.Point(122, 137)
        Me.txtBODYDecrypted.Multiline = True
        Me.txtBODYDecrypted.Name = "txtBODYDecrypted"
        Me.txtBODYDecrypted.Size = New System.Drawing.Size(132, 20)
        Me.txtBODYDecrypted.TabIndex = 9
        Me.txtBODYDecrypted.Visible = False
        '
        'ImportaKEYS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(385, 164)
        Me.ControlBox = False
        Me.Controls.Add(Me.txtBODYDecrypted)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtBODY)
        Me.Controls.Add(Me.cmdAnnulla)
        Me.Controls.Add(Me.cmdImport)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "ImportaKEYS"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Import KEYS"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdAnnulla As System.Windows.Forms.Button
    Friend WithEvents cmdImport As System.Windows.Forms.Button
    Friend WithEvents txtBODY As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtBODYDecrypted As System.Windows.Forms.TextBox
End Class
