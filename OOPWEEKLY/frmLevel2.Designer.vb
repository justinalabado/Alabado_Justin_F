<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLevel2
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
        lblScore = New Label()
        lblLives = New Label()
        lblWave = New Label()
        lblHigh = New Label()
        lblSound = New Label()
        lblMessage = New Label()
        tmrGame = New Timer(components)
        SuspendLayout()
        ' 
        ' lblScore
        ' 
        lblScore.AutoSize = True
        lblScore.BackColor = Color.Black
        lblScore.Font = New Font("Courier New", 12F, FontStyle.Bold)
        lblScore.ForeColor = Color.Gold
        lblScore.Location = New Point(12, 10)
        lblScore.Name = "lblScore"
        lblScore.Size = New Size(100, 19)
        lblScore.TabIndex = 0
        lblScore.Text = "SCORE 000000"
        ' 
        ' lblLives
        ' 
        lblLives.AutoSize = True
        lblLives.BackColor = Color.Black
        lblLives.Font = New Font("Courier New", 12F, FontStyle.Bold)
        lblLives.ForeColor = Color.Tomato
        lblLives.Location = New Point(150, 10)
        lblLives.Name = "lblLives"
        lblLives.Size = New Size(100, 19)
        lblLives.TabIndex = 1
        lblLives.Text = "LIVES 3"
        ' 
        ' lblWave
        ' 
        lblWave.AutoSize = True
        lblWave.BackColor = Color.Black
        lblWave.Font = New Font("Courier New", 12F, FontStyle.Bold)
        lblWave.ForeColor = Color.Cyan
        lblWave.Location = New Point(235, 10)
        lblWave.Name = "lblWave"
        lblWave.Size = New Size(100, 19)
        lblWave.TabIndex = 2
        lblWave.Text = "WAVE 1"
        ' 
        ' lblHigh
        ' 
        lblHigh.AutoSize = True
        lblHigh.BackColor = Color.Black
        lblHigh.Font = New Font("Courier New", 12F, FontStyle.Bold)
        lblHigh.ForeColor = Color.LightGreen
        lblHigh.Location = New Point(315, 10)
        lblHigh.Name = "lblHigh"
        lblHigh.Size = New Size(100, 19)
        lblHigh.TabIndex = 3
        lblHigh.Text = "HIGH 000000"
        ' 
        ' lblSound
        ' 
        lblSound.AutoSize = True
        lblSound.BackColor = Color.Black
        lblSound.Font = New Font("Courier New", 12F, FontStyle.Bold)
        lblSound.ForeColor = Color.Violet
        lblSound.Location = New Point(445, 10)
        lblSound.Name = "lblSound"
        lblSound.Size = New Size(90, 19)
        lblSound.TabIndex = 4
        lblSound.Text = "SOUND ON"
        ' 
        ' lblMessage
        ' 
        lblMessage.BackColor = Color.Transparent
        lblMessage.Font = New Font("Courier New", 14F, FontStyle.Bold)
        lblMessage.ForeColor = Color.White
        lblMessage.Location = New Point(50, 230)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(500, 200)
        lblMessage.TabIndex = 5
        lblMessage.Text = "STAR DEFENDER" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Press ENTER to start" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Arrows / WASD: move     SPACE: shoot" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "P: pause     M: sound on/off"
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tmrGame
        ' 
        tmrGame.Enabled = True
        tmrGame.Interval = 16
        ' 
        ' frmLevel2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(600, 660)
        Controls.Add(lblMessage)
        Controls.Add(lblSound)
        Controls.Add(lblHigh)
        Controls.Add(lblWave)
        Controls.Add(lblLives)
        Controls.Add(lblScore)
        FormBorderStyle = FormBorderStyle.FixedSingle
        KeyPreview = True
        MaximizeBox = False
        Name = "frmLevel2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Level 2"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblScore As Label
    Friend WithEvents lblLives As Label
    Friend WithEvents lblWave As Label
    Friend WithEvents lblHigh As Label
    Friend WithEvents lblSound As Label
    Friend WithEvents lblMessage As Label
    Friend WithEvents tmrGame As Timer

End Class
