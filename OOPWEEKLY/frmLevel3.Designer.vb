<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLevel3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlHud = New Panel()
        lblHealth = New Label()
        lblAmmo = New Label()
        lblKills = New Label()
        lblSound = New Label()
        lblStage = New Label()
        lblMessage = New Label()
        tmrGame = New Timer(components)
        pnlHud.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHud
        ' 
        pnlHud.BackColor = Color.FromArgb(CByte(40), CByte(10), CByte(10))
        pnlHud.Controls.Add(lblStage)
        pnlHud.Controls.Add(lblSound)
        pnlHud.Controls.Add(lblKills)
        pnlHud.Controls.Add(lblAmmo)
        pnlHud.Controls.Add(lblHealth)
        pnlHud.Location = New Point(0, 400)
        pnlHud.Name = "pnlHud"
        pnlHud.Size = New Size(640, 80)
        pnlHud.TabIndex = 0
        ' 
        ' lblHealth
        ' 
        lblHealth.AutoSize = True
        lblHealth.Font = New Font("Courier New", 18F, FontStyle.Bold)
        lblHealth.ForeColor = Color.Tomato
        lblHealth.Location = New Point(20, 14)
        lblHealth.Name = "lblHealth"
        lblHealth.Size = New Size(190, 28)
        lblHealth.TabIndex = 0
        lblHealth.Text = "HEALTH 100"
        ' 
        ' lblAmmo
        ' 
        lblAmmo.AutoSize = True
        lblAmmo.Font = New Font("Courier New", 18F, FontStyle.Bold)
        lblAmmo.ForeColor = Color.Gold
        lblAmmo.Location = New Point(250, 14)
        lblAmmo.Name = "lblAmmo"
        lblAmmo.Size = New Size(130, 28)
        lblAmmo.TabIndex = 1
        lblAmmo.Text = "AMMO 8/32"
        ' 
        ' lblKills
        ' 
        lblKills.AutoSize = True
        lblKills.Font = New Font("Courier New", 18F, FontStyle.Bold)
        lblKills.ForeColor = Color.LimeGreen
        lblKills.Location = New Point(410, 14)
        lblKills.Name = "lblKills"
        lblKills.Size = New Size(200, 28)
        lblKills.TabIndex = 2
        lblKills.Text = "KILLS 0/17"
        ' 
        ' lblSound
        ' 
        lblSound.AutoSize = True
        lblSound.Font = New Font("Courier New", 10F, FontStyle.Bold)
        lblSound.ForeColor = Color.Gray
        lblSound.Location = New Point(20, 52)
        lblSound.Name = "lblSound"
        lblSound.Size = New Size(80, 16)
        lblSound.TabIndex = 3
        lblSound.Text = "SOUND ON"
        ' 
        ' lblStage
        ' 
        lblStage.AutoSize = True
        lblStage.Font = New Font("Courier New", 10F, FontStyle.Bold)
        lblStage.ForeColor = Color.LightSkyBlue
        lblStage.Location = New Point(130, 52)
        lblStage.Name = "lblStage"
        lblStage.Size = New Size(200, 16)
        lblStage.TabIndex = 4
        lblStage.Text = "STAGE 1/3  BUNKER BREACH"
        ' 
        ' lblMessage
        ' 
        lblMessage.BackColor = Color.Transparent
        lblMessage.Font = New Font("Courier New", 13F, FontStyle.Bold)
        lblMessage.ForeColor = Color.White
        lblMessage.Location = New Point(40, 80)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(560, 240)
        lblMessage.TabIndex = 1
        lblMessage.Text = "BUNKER BREACH" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Clear 3 stages. Find the exit switch in each one." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "W/S: move    A/D: strafe    R: reload" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "LEFT/RIGHT: turn    UP/DOWN: look up / down" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SPACE: fire    E: open door / use exit" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "N: map    P: pause    M: sound    C: center view" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Press ENTER to start"
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tmrGame
        ' 
        tmrGame.Enabled = True
        tmrGame.Interval = 16
        ' 
        ' frmLevel3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(640, 480)
        Controls.Add(lblMessage)
        Controls.Add(pnlHud)
        FormBorderStyle = FormBorderStyle.FixedSingle
        KeyPreview = True
        MaximizeBox = False
        Name = "frmLevel3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Level 3"
        pnlHud.ResumeLayout(False)
        pnlHud.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHud As Panel
    Friend WithEvents lblHealth As Label
    Friend WithEvents lblAmmo As Label
    Friend WithEvents lblKills As Label
    Friend WithEvents lblSound As Label
    Friend WithEvents lblStage As Label
    Friend WithEvents lblMessage As Label
    Friend WithEvents tmrGame As Timer

End Class
