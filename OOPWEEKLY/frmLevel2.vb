Public Class frmLevel2

    ' The play area starts below the score bar (the labels at the top)
    Private Const FieldTop As Integer = 40

    Private ReadOnly rnd As New Random()
    Private ReadOnly audio As New GameAudio()

    Private player As Sprite
    Private ReadOnly stars As New List(Of Sprite)
    Private ReadOnly bullets As New List(Of Sprite)
    Private ReadOnly enemies As New List(Of Sprite)
    Private ReadOnly enemyBullets As New List(Of Sprite)
    Private ReadOnly explosions As New List(Of Sprite)

    Private keyLeft, keyRight, keyUp, keyDown, firing As Boolean
    Private running, paused As Boolean
    Private score, highScore, lives, kills, wave As Integer
    Private fireCooldown, spawnTimer, invincible As Integer

    Private Sub frmLevel2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DoubleBuffered = True
        audio.LoadAll()

        ' background stars: bigger stars move faster
        For i = 1 To 60
            Dim size As Integer = rnd.Next(1, 4)
            stars.Add(New Sprite With {.X = rnd.Next(ClientSize.Width), .Y = rnd.Next(FieldTop, ClientSize.Height),
                                       .Width = size, .SpeedY = size * 0.8F})
        Next
    End Sub

    ' ---------------------------------------------------------------- keyboard
    Private Sub frmLevel2_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Left, Keys.A
                keyLeft = True
            Case Keys.Right, Keys.D
                keyRight = True
            Case Keys.Up, Keys.W
                keyUp = True
            Case Keys.Down, Keys.S
                keyDown = True
            Case Keys.Space
                firing = True
            Case Keys.Enter
                If Not running Then StartGame()
            Case Keys.M
                audio.Muted = Not audio.Muted
                lblSound.Text = If(audio.Muted, "SOUND OFF", "SOUND ON")
            Case Keys.P
                If running Then
                    paused = Not paused
                    audio.MusicPaused = paused
                    If paused Then ShowMessage("PAUSED" & vbCrLf & vbCrLf & "Press P to continue") Else lblMessage.Visible = False
                End If
        End Select
        e.SuppressKeyPress = True
    End Sub

    Private Sub frmLevel2_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.Left, Keys.A
                keyLeft = False
            Case Keys.Right, Keys.D
                keyRight = False
            Case Keys.Up, Keys.W
                keyUp = False
            Case Keys.Down, Keys.S
                keyDown = False
            Case Keys.Space
                firing = False
        End Select
    End Sub

    ' pause automatically when the window loses focus
    Private Sub frmLevel2_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        keyLeft = False : keyRight = False : keyUp = False : keyDown = False : firing = False
        If running AndAlso Not paused Then
            paused = True
            audio.MusicPaused = True
            ShowMessage("PAUSED" & vbCrLf & vbCrLf & "Press P to continue")
        End If
    End Sub

    Private Sub frmLevel2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        audio.CloseAll()
    End Sub

    ' ---------------------------------------------------------------- game loop
    Private Sub tmrGame_Tick(sender As Object, e As EventArgs) Handles tmrGame.Tick
        MoveStars()
        audio.UpdateMusic()

        If Not paused Then
            If running Then UpdateGame()
            For i = explosions.Count - 1 To 0 Step -1
                explosions(i).Age += 1
                If explosions(i).Age > 24 Then explosions.RemoveAt(i)
            Next
        End If

        lblScore.Text = "SCORE " & score.ToString("D6")
        lblLives.Text = "LIVES " & lives.ToString()
        lblWave.Text = "WAVE " & wave.ToString()
        lblHigh.Text = "HIGH " & highScore.ToString("D6")

        ' only repaint the play area, not the score bar
        Invalidate(New Rectangle(0, FieldTop, ClientSize.Width, ClientSize.Height - FieldTop))
    End Sub

    Private Sub StartGame()
        score = 0
        lives = 3
        kills = 0
        wave = 1
        spawnTimer = 30
        invincible = 0
        bullets.Clear()
        enemies.Clear()
        enemyBullets.Clear()
        explosions.Clear()

        player = New Sprite With {.Width = 40, .Height = 44}
        ResetPlayer()

        running = True
        paused = False
        audio.MusicPaused = False
        lblMessage.Visible = False
        audio.PlayEffect("start")
        audio.StartMusic()
    End Sub

    Private Sub ResetPlayer()
        player.X = (ClientSize.Width - player.Width) / 2
        player.Y = ClientSize.Height - 90
    End Sub

    Private Sub ShowMessage(text As String)
        lblMessage.Text = text
        lblMessage.Visible = True
    End Sub

    Private Sub MoveStars()
        For Each s In stars
            s.Y += s.SpeedY
            If s.Y > ClientSize.Height Then
                s.Y = FieldTop
                s.X = rnd.Next(ClientSize.Width)
            End If
        Next
    End Sub

    Private Sub UpdateGame()
        ' ---- player movement (kept inside the play area)
        Dim speed As Single = 6
        If keyLeft Then player.X -= speed
        If keyRight Then player.X += speed
        If keyUp Then player.Y -= speed
        If keyDown Then player.Y += speed
        player.X = Math.Max(0, Math.Min(ClientSize.Width - player.Width, player.X))
        player.Y = Math.Max(FieldTop + 10, Math.Min(ClientSize.Height - player.Height - 5, player.Y))

        ' ---- shooting
        If fireCooldown > 0 Then fireCooldown -= 1
        If firing AndAlso fireCooldown = 0 Then
            bullets.Add(New Sprite With {.X = player.X + player.Width / 2 - 2, .Y = player.Y, .Width = 4, .Height = 12, .SpeedY = -10})
            audio.PlayEffect("shoot")
            fireCooldown = 9
        End If

        ' ---- new enemies appear faster as the waves go up
        spawnTimer -= 1
        If spawnTimer <= 0 Then
            SpawnEnemy()
            spawnTimer = Math.Max(18, 55 - wave * 4)
        End If

        MoveShots(bullets)
        MoveShots(enemyBullets)
        MoveEnemies()

        ' ---- player bullets hitting enemies
        For i = bullets.Count - 1 To 0 Step -1
            For j = enemies.Count - 1 To 0 Step -1
                If bullets(i).Bounds.IntersectsWith(enemies(j).Bounds) Then
                    enemies(j).Health -= 1
                    If enemies(j).Health <= 0 Then
                        Explode(enemies(j))
                        audio.PlayEffect("explode")
                        score += If(enemies(j).Kind = 1, 30, 10)
                        kills += 1
                        If kills \ 10 + 1 > wave Then audio.PlayEffect("wave")
                        wave = kills \ 10 + 1
                        enemies.RemoveAt(j)
                    End If
                    bullets.RemoveAt(i)
                    Exit For
                End If
            Next
        Next

        ' ---- enemies and enemy bullets hitting the player
        If invincible > 0 Then
            invincible -= 1
        Else
            Dim hitA As Boolean = PlayerHitBy(enemies)
            Dim hitB As Boolean = PlayerHitBy(enemyBullets)
            If hitA OrElse hitB Then LoseLife()
        End If
    End Sub

    Private Sub SpawnEnemy()
        Dim fighter As Boolean = (wave >= 2 AndAlso rnd.Next(3) = 0)
        Dim en As New Sprite With {.Kind = If(fighter, 1, 0), .Width = If(fighter, 40, 30), .Height = If(fighter, 34, 28),
                                   .Health = If(fighter, 3, 1), .SpeedY = If(fighter, 1.5F, 2.5F) + wave * 0.2F,
                                   .SpeedX = If(rnd.Next(2) = 0, 2, -2)}
        en.X = rnd.Next(0, ClientSize.Width - en.Width)
        en.Y = FieldTop - en.Height
        enemies.Add(en)
    End Sub

    Private Sub MoveShots(shots As List(Of Sprite))
        For i = shots.Count - 1 To 0 Step -1
            shots(i).Y += shots(i).SpeedY
            If shots(i).Y < FieldTop - 20 OrElse shots(i).Y > ClientSize.Height Then shots.RemoveAt(i)
        Next
    End Sub

    Private Sub MoveEnemies()
        For i = enemies.Count - 1 To 0 Step -1
            Dim en = enemies(i)
            en.Age += 1

            If en.Kind = 0 Then
                ' scouts weave left and right as they fly down
                en.Y += en.SpeedY
                en.X += CSng(Math.Sin(en.Age / 12.0)) * 3
                en.X = Math.Max(0, Math.Min(ClientSize.Width - en.Width, en.X))
            ElseIf en.Y < FieldTop + 60 Then
                en.Y += en.SpeedY
            Else
                ' fighters stop near the top, sweep sideways and shoot
                en.X += en.SpeedX
                If en.X < 0 OrElse en.X > ClientSize.Width - en.Width Then en.SpeedX = -en.SpeedX
                If en.Age Mod 70 = 0 Then
                    enemyBullets.Add(New Sprite With {.X = en.X + en.Width / 2 - 3, .Y = en.Y + en.Height, .Width = 6, .Height = 10, .SpeedY = 5})
                End If
            End If

            If en.Y > ClientSize.Height Then enemies.RemoveAt(i)
        Next
    End Sub

    ' Removes everything in the list that touches the ship. True if the ship was hit.
    Private Function PlayerHitBy(list As List(Of Sprite)) As Boolean
        Dim box As RectangleF = RectangleF.Inflate(player.Bounds, -8, -8)
        Dim hit As Boolean = False

        For i = list.Count - 1 To 0 Step -1
            If list(i).Bounds.IntersectsWith(box) Then
                Explode(list(i))
                list.RemoveAt(i)
                hit = True
            End If
        Next

        Return hit
    End Function

    Private Sub LoseLife()
        lives -= 1
        Explode(player)
        invincible = 120

        If lives <= 0 Then
            audio.StopMusic()
            audio.PlayEffect("gameover")
            running = False
            highScore = Math.Max(highScore, score)
            ShowMessage("GAME OVER" & vbCrLf & vbCrLf & "Score: " & score.ToString() & vbCrLf & vbCrLf & "Press ENTER to play again")
        Else
            audio.PlayEffect("hit")
            ResetPlayer()
        End If
    End Sub

    Private Sub Explode(s As Sprite)
        explosions.Add(New Sprite With {.X = s.X + s.Width / 2, .Y = s.Y + s.Height / 2})
    End Sub

    ' ---------------------------------------------------------------- drawing
    Private Sub frmLevel2_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.SetClip(New Rectangle(0, FieldTop, ClientSize.Width, ClientSize.Height - FieldTop))

        For Each s In stars
            g.FillRectangle(If(s.Width = 3, Brushes.White, Brushes.Gray), s.X, s.Y, s.Width, s.Width)
        Next

        For Each en In enemies
            DrawEnemy(g, en)
        Next

        For Each b In bullets
            g.FillRectangle(Brushes.Yellow, b.X, b.Y, b.Width, b.Height)
        Next

        For Each b In enemyBullets
            g.FillEllipse(Brushes.OrangeRed, b.X, b.Y, b.Width, b.Height)
        Next

        If running AndAlso (invincible Mod 8 < 4) Then DrawPlayer(g)

        For Each x In explosions
            Dim radius As Integer = x.Age * 2 + 4
            Using ring As New SolidBrush(Color.FromArgb(Math.Max(0, 255 - x.Age * 10), 255, 160, 0))
                g.FillEllipse(ring, x.X - radius, x.Y - radius, radius * 2, radius * 2)
            End Using
        Next
    End Sub

    Private Sub DrawPlayer(g As Graphics)
        Dim cx As Single = player.X + player.Width / 2
        Dim y As Single = player.Y
        Dim h As Single = player.Height

        ' engine flame
        g.FillPolygon(Brushes.Orange, New PointF() {New PointF(cx - 7, y + h - 6), New PointF(cx + 7, y + h - 6), New PointF(cx, y + h + rnd.Next(6, 16))})

        ' ship body
        g.FillPolygon(Brushes.DeepSkyBlue, New PointF() {New PointF(cx, y), New PointF(player.X + player.Width, y + h),
                                                         New PointF(cx, y + h - 10), New PointF(player.X, y + h)})
        g.FillEllipse(Brushes.White, cx - 5, y + 14, 10, 16)
    End Sub

    Private Sub DrawEnemy(g As Graphics, en As Sprite)
        Dim cx As Single = en.X + en.Width / 2

        If en.Kind = 0 Then
            ' scout
            g.FillPolygon(Brushes.Crimson, New PointF() {New PointF(en.X, en.Y), New PointF(en.X + en.Width, en.Y),
                                                         New PointF(cx, en.Y + en.Height)})
            g.FillEllipse(Brushes.Yellow, cx - 4, en.Y + 5, 8, 8)
        Else
            ' fighter: bigger, with wings
            g.FillPolygon(Brushes.MediumPurple, New PointF() {New PointF(en.X, en.Y), New PointF(en.X + en.Width, en.Y),
                                                              New PointF(en.X + en.Width - 8, en.Y + 14), New PointF(cx, en.Y + en.Height),
                                                              New PointF(en.X + 8, en.Y + 14)})
            g.FillEllipse(Brushes.Lime, cx - 5, en.Y + 6, 10, 10)
        End If
    End Sub

End Class