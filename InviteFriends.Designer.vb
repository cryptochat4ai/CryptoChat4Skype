<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InviteFriends
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla nell'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InviteFriends))
        Me.chklbInviteFriends = New System.Windows.Forms.CheckedListBox
        Me.cmdSelectALL = New System.Windows.Forms.Button
        Me.cmdDesectALL = New System.Windows.Forms.Button
        Me.cmdInviteFriends = New System.Windows.Forms.Button
        Me.AxSkypeContactList1 = New AxSKYPECONTACTSLib.AxSkypeContactList
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        CType(Me.AxSkypeContactList1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chklbInviteFriends
        '
        Me.chklbInviteFriends.CheckOnClick = True
        Me.chklbInviteFriends.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chklbInviteFriends.FormattingEnabled = True
        Me.chklbInviteFriends.Location = New System.Drawing.Point(-1, 0)
        Me.chklbInviteFriends.Name = "chklbInviteFriends"
        Me.chklbInviteFriends.Size = New System.Drawing.Size(315, 212)
        Me.chklbInviteFriends.Sorted = True
        Me.chklbInviteFriends.TabIndex = 0
        Me.chklbInviteFriends.Visible = False
        '
        'cmdSelectALL
        '
        Me.cmdSelectALL.Location = New System.Drawing.Point(12, 220)
        Me.cmdSelectALL.Name = "cmdSelectALL"
        Me.cmdSelectALL.Size = New System.Drawing.Size(108, 23)
        Me.cmdSelectALL.TabIndex = 1
        Me.cmdSelectALL.Text = "Select ALL"
        Me.cmdSelectALL.UseVisualStyleBackColor = True
        '
        'cmdDesectALL
        '
        Me.cmdDesectALL.Location = New System.Drawing.Point(194, 220)
        Me.cmdDesectALL.Name = "cmdDesectALL"
        Me.cmdDesectALL.Size = New System.Drawing.Size(108, 23)
        Me.cmdDesectALL.TabIndex = 2
        Me.cmdDesectALL.Text = "Deselect ALL"
        Me.cmdDesectALL.UseVisualStyleBackColor = True
        '
        'cmdInviteFriends
        '
        Me.cmdInviteFriends.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdInviteFriends.Location = New System.Drawing.Point(12, 249)
        Me.cmdInviteFriends.Name = "cmdInviteFriends"
        Me.cmdInviteFriends.Size = New System.Drawing.Size(290, 23)
        Me.cmdInviteFriends.TabIndex = 3
        Me.cmdInviteFriends.Text = ">> INVITE  FRIENDS <<"
        Me.cmdInviteFriends.UseVisualStyleBackColor = True
        '
        'AxSkypeContactList1
        '
        Me.AxSkypeContactList1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.AxSkypeContactList1.Enabled = True
        Me.AxSkypeContactList1.Location = New System.Drawing.Point(70, 222)
        Me.AxSkypeContactList1.Name = "AxSkypeContactList1"
        Me.AxSkypeContactList1.OcxState = CType(resources.GetObject("AxSkypeContactList1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxSkypeContactList1.Size = New System.Drawing.Size(182, 47)
        Me.AxSkypeContactList1.TabIndex = 27
        Me.AxSkypeContactList1.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PictureBox1.Image = Global.LFCryptoChat4Skype.My.Resources.Resources.loading
        Me.PictureBox1.InitialImage = Global.LFCryptoChat4Skype.My.Resources.Resources.loading
        Me.PictureBox1.Location = New System.Drawing.Point(82, 80)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(145, 65)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 30
        Me.PictureBox1.TabStop = False
        '
        'InviteFriends
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(314, 276)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.cmdInviteFriends)
        Me.Controls.Add(Me.cmdDesectALL)
        Me.Controls.Add(Me.cmdSelectALL)
        Me.Controls.Add(Me.chklbInviteFriends)
        Me.Controls.Add(Me.AxSkypeContactList1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InviteFriends"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Invite Friends to use CryptoChat 4 Skype"
        CType(Me.AxSkypeContactList1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents chklbInviteFriends As System.Windows.Forms.CheckedListBox
    Friend WithEvents cmdSelectALL As System.Windows.Forms.Button
    Friend WithEvents cmdDesectALL As System.Windows.Forms.Button
    Friend WithEvents cmdInviteFriends As System.Windows.Forms.Button
    Friend WithEvents AxSkypeContactList1 As AxSKYPECONTACTSLib.AxSkypeContactList
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
