Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

' Level 3: a first-person shooter drawn with "raycasting", the trick early 90s shooters used.
' The map, the textures, the enemies and the sounds were all made for this project.
Public Class frmLevel3

    Private Const W As Integer = 320           ' the picture is 320 x 200 ...
    Private Const H As Integer = 200           ' ... and is drawn twice as big for the chunky retro look
    Private Const ViewW As Integer = 640
    Private Const ViewH As Integer = 400

    Private Const StateTitle As Integer = 0
    Private Const StatePlaying As Integer = 1
    Private Const StateDead As Integer = 2
    Private Const StateWon As Integer = 3
    Private Const StateStageClear As Integer = 4

    Private Const LastStage As Integer = 2        ' stages are numbered 0, 1, 2
    Private Const MagSize As Integer = 8          ' bullets in one magazine
    Private Const ReloadTime As Double = 1.2      ' seconds

    ' Map letters:  # brick  S stone  T tech panel  G green plate  R red rock  D door  X exit switch  P player start
    '                d drone  g guard  h health pack  a ammo box
    Private ReadOnly stageNames As String() = {"BUNKER BREACH", "TOXIC FOUNDRY", "CRIMSON CORE"}
    Private ReadOnly stageAngle As Double() = {0, 0, -90}       ' the direction you start facing, in degrees (0 = east, -90 = north)
    Private ReadOnly stageMusic As String() = {"music3.wav", "music3b.wav", "music3c.wav"}

    Private ReadOnly stageMaps As String()() = {
        New String() {
            "SSSSSSSS#########TTTTTTT",
            "S      S        #      T",
            "S      S  d   g #    h T",
            "S  P   D        # g    T",
            "S      S  T  T  D      T",
            "S      S        #    g T",
            "S      S      d #      T",
            "SSSSSSSS        #     aT",
            "########  T  T  #TTTTTTT",
            "# h  ###        ########",
            "#   d###    d   ########",
            "# d  D   a      ########",
            "#  g ###        ########",
            "#   a######  ####TTTTTTT",
            "######SSSSS  #SSSS     T",
            "#####S           S g   T",
            "#####S a   g   d S     T",
            "#####S   T   T   S   g T",
            "#####S  d        D     X",
            "#####S   T  hT   S     T",
            "#####S g       g S h g T",
            "#####S           S     T",
            "#####SSSSSSSSSSSSSTTTTTT",
            "########################"
        },
        New String() {
            "########################",
            "########GGGGGGGGGGGTTTTT",
            "########G         G    T",
            "########G g     g G  a T",
            "########G  G   G  D g  T",
            "########G  d g  a G    X",
            "########G         G    T",
            "TTTTTTTTGGGG  GGGGG    T",
            "T      TGGGG hGGGGG    T",
            "T  h   T          G  g T",
            "T  g   T d g  d   D    T",
            "T      D          G d  T",
            "T d    T  G  G  G G    T",
            "T a  g T          GTTTTT",
            "T      T    d  g  GTTTTT",
            "TTTTTTTT a        G    T",
            "SSSSSSSG  G  G  G G  h T",
            "S     SG    g     G g  T",
            "S     SG      g d D    T",
            "S  P  SG          G    T",
            "S    aD    GGGGGGGG  g T",
            "S h   SGGGGG######T d  T",
            "S     S###########T a  T",
            "SSSSSSS###########TTTTTT"
        },
        New String() {
            "#######RRRRXRRRRR#######",
            "#######R        R#######",
            "#######R g h  g R#######",
            "#######R  d  d  R#######",
            "#######R a  g a R#######",
            "#######R  g     R#######",
            "######RRRRRDRRRRRR######",
            "TTTTTTT          RTTTTTT",
            "T     T d      d R     T",
            "T hd  T  R    R  R  dh T",
            "T     T    g     R     T",
            "T g   D          D  g  T",
            "T     T   gRRg   R     T",
            "T   g T          R g   T",
            "T  d  T  R  g R  R  d  T",
            "T   a T d      d R   a T",
            "TTTTTTT          RTTTTTT",
            "######RRRRR RRRRRR######",
            "########SSSDRSSS########",
            "########S      S########",
            "########S a  a S########",
            "########S  P   S########",
            "########S   h  S########",
            "########SSSSSSSS########"
        }
    }

    Private ReadOnly world(23, 23) As Integer          ' 0 = empty, 1-5 = wall texture (4 = door, 5 = exit)
    Private textures(7)() As Integer
    Private sprites(4)() As Integer
    Private ReadOnly frame(W * H - 1) As Integer
    Private ReadOnly zbuf(W - 1) As Double
    Private ReadOnly ceilingColor(H - 1) As Integer
    Private ReadOnly floorColor(H - 1) As Integer
    Private ReadOnly screen As New Bitmap(W, H, PixelFormat.Format32bppRgb)

    Private ReadOnly rnd As New Random()
    Private ReadOnly audio As New GameAudio()
    Private ReadOnly clock As New System.Diagnostics.Stopwatch()
    Private ReadOnly things As New List(Of Thing)

    Private ReadOnly gunDark As New SolidBrush(Color.FromArgb(58, 60, 68))
    Private ReadOnly gunLight As New SolidBrush(Color.FromArgb(112, 114, 124))
    Private ReadOnly gunGrip As New SolidBrush(Color.FromArgb(92, 60, 40))
    Private ReadOnly promptFont As New Font("Courier New", 14, FontStyle.Bold)
    Private ReadOnly keyFont As New Font("Courier New", 22, FontStyle.Bold)

    Private posX, posY, dirX, dirY, planeX, planeY As Double
    Private state As Integer
    Private paused, showMap As Boolean
    Private health, mag, reserve, kills, totalEnemies, stage, totalKills As Integer   ' mag = bullets in the gun, reserve = spare bullets
    Private fireTimer, muzzle, hurtFlash, walkTime, lastTime, reloadTimer As Double
    Private pitch As Double                    ' looking up / down: how many pixels the horizon is moved (+ = looking up)
    Private Const MaxPitch As Double = 70

    Private keyFwd, keyBack, keyStrafeL, keyStrafeR, keyTurnL, keyTurnR, keyLookUp, keyLookDown, firing As Boolean

    Private Sub frmLevel3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DoubleBuffered = True

        BuildTextures()
        BuildSprites()

        audio.LoadAll(New String() {"gun", "hurt", "kill", "pickup", "door", "empty", "reload", "stage"}, stageMusic(0))

        stage = 0
        LoadLevel()
        state = StateTitle
        clock.Start()
    End Sub

    Private Sub frmLevel3_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        audio.CloseAll()
    End Sub

    Private Sub frmLevel3_Deactivate(sender As Object, e As EventArgs) Handles MyBase.Deactivate
        keyFwd = False : keyBack = False : keyStrafeL = False : keyStrafeR = False
        keyTurnL = False : keyTurnR = False : keyLookUp = False : keyLookDown = False : firing = False
        If state = StatePlaying AndAlso Not paused Then SetPaused(True)
    End Sub

    ' ---------------------------------------------------------------- keyboard
    Private Sub frmLevel3_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.W
                keyFwd = True
            Case Keys.S
                keyBack = True
            Case Keys.Up
                keyLookUp = True
            Case Keys.Down
                keyLookDown = True
            Case Keys.C
                pitch = 0
            Case Keys.A
                keyStrafeL = True
            Case Keys.D
                keyStrafeR = True
            Case Keys.Left
                keyTurnL = True
            Case Keys.Right
                keyTurnR = True
            Case Keys.Space, Keys.ControlKey
                firing = True
            Case Keys.E
                If state = StatePlaying AndAlso Not paused Then UseAhead()
            Case Keys.R
                If state = StatePlaying AndAlso Not paused Then StartReload()
            Case Keys.N
                showMap = Not showMap
            Case Keys.M
                audio.Muted = Not audio.Muted
                lblSound.Text = If(audio.Muted, "SOUND OFF", "SOUND ON")
            Case Keys.P
                If state = StatePlaying Then SetPaused(Not paused)
            Case Keys.Enter
                If state <> StatePlaying Then Advance()
        End Select
        e.SuppressKeyPress = True
    End Sub

    Private Sub frmLevel3_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.W
                keyFwd = False
            Case Keys.S
                keyBack = False
            Case Keys.Up
                keyLookUp = False
            Case Keys.Down
                keyLookDown = False
            Case Keys.A
                keyStrafeL = False
            Case Keys.D
                keyStrafeR = False
            Case Keys.Left
                keyTurnL = False
            Case Keys.Right
                keyTurnR = False
            Case Keys.Space, Keys.ControlKey
                firing = False
        End Select
    End Sub

    Private Sub SetPaused(value As Boolean)
        paused = value
        audio.MusicPaused = value
        If value Then ShowMessage("PAUSED" & vbCrLf & vbCrLf & "Press P to continue") Else lblMessage.Visible = False
    End Sub

    Private Sub ShowMessage(text As String)
        lblMessage.Text = text
        lblMessage.Visible = True
    End Sub

    ' ---------------------------------------------------------------- game loop
    Private Sub tmrGame_Tick(sender As Object, e As EventArgs) Handles tmrGame.Tick
        Dim now As Double = clock.Elapsed.TotalSeconds
        Dim dt As Double = Math.Min(0.05, now - lastTime)
        lastTime = now

        audio.UpdateMusic()

        If state = StatePlaying Then
            If Not paused Then UpdateGame(dt)
        ElseIf state = StateTitle Then
            Turn(0.25 * dt)                    ' slowly look around behind the title screen
        End If

        Render()

        lblHealth.Text = "HEALTH " & Math.Max(0, health).ToString()
        lblAmmo.Text = If(reloadTimer > 0, "RELOADING", "AMMO " & mag.ToString() & "/" & reserve.ToString())
        lblKills.Text = "KILLS " & kills.ToString() & "/" & totalEnemies.ToString()

        Invalidate(New Rectangle(0, 0, ViewW, ViewH))
    End Sub

    ' A brand new game: stage 1 with a fresh start
    Private Sub StartGame()
        stage = 0
        totalKills = 0
        LoadLevel()
        BeginStage()
    End Sub

    ' ENTER on the title screen, after dying, or after clearing a stage
    Private Sub Advance()
        Select Case state
            Case StateStageClear
                stage += 1
                LoadLevel(True)               ' your health and ammo come with you
                BeginStage()
            Case StateDead
                LoadLevel()                   ' try the same stage again
                BeginStage()
            Case Else
                StartGame()                   ' title screen, or the whole game was finished
        End Select
    End Sub

    Private Sub BeginStage()
        state = StatePlaying
        paused = False
        audio.MusicPaused = False
        lblMessage.Visible = False
        lblStage.Text = "STAGE " & (stage + 1).ToString() & "/3  " & stageNames(stage)
        audio.ChangeMusic(stageMusic(stage))
        audio.StartMusic()
    End Sub

    ' The ceiling and the floor change colour from stage to stage
    Private Sub BuildGradients()
        Dim c As Integer()
        Dim fl As Integer()

        Select Case stage
            Case 0
                c = {10, 10, 18, 34, 34, 42} : fl = {18, 14, 12, 52, 40, 30}
            Case 1
                c = {6, 14, 12, 24, 44, 36} : fl = {10, 20, 16, 30, 54, 42}
            Case Else
                c = {18, 6, 8, 60, 14, 16} : fl = {26, 8, 8, 70, 22, 18}
        End Select

        For y = 0 To H - 1
            Dim d As Double = Math.Abs(y - H / 2.0) / (H / 2.0)
            ceilingColor(y) = Rgb(CInt(c(0) + c(3) * d), CInt(c(1) + c(4) * d), CInt(c(2) + c(5) * d))
            floorColor(y) = Rgb(CInt(fl(0) + fl(3) * d), CInt(fl(1) + fl(4) * d), CInt(fl(2) + fl(5) * d))
        Next
    End Sub

    ' Builds the world of the current stage from its text map.
    ' keepStats = True keeps your health and ammo (used between stages).
    Private Sub LoadLevel(Optional keepStats As Boolean = False)
        things.Clear()
        If Not keepStats Then
            health = 100
            mag = MagSize
            reserve = 32
        End If
        reloadTimer = 0
        kills = 0
        totalEnemies = 0
        fireTimer = 0
        muzzle = 0
        hurtFlash = 0
        pitch = 0
        BuildGradients()

        Dim mapRows As String() = stageMaps(stage)

        For y = 0 To 23
            For x = 0 To 23
                Dim c As Char = mapRows(y)(x)
                world(y, x) = 0

                Select Case c
                    Case "#"c
                        world(y, x) = 1
                    Case "S"c
                        world(y, x) = 2
                    Case "T"c
                        world(y, x) = 3
                    Case "G"c
                        world(y, x) = 6
                    Case "R"c
                        world(y, x) = 7
                    Case "D"c
                        world(y, x) = 4
                    Case "X"c
                        world(y, x) = 5
                    Case "P"c
                        posX = x + 0.5
                        posY = y + 0.5
                    Case "d"c
                        things.Add(New Thing With {.X = x + 0.5, .Y = y + 0.5, .Kind = 0, .Health = 20})
                        totalEnemies += 1
                    Case "g"c
                        things.Add(New Thing With {.X = x + 0.5, .Y = y + 0.5, .Kind = 1, .Health = 40})
                        totalEnemies += 1
                    Case "h"c
                        things.Add(New Thing With {.X = x + 0.5, .Y = y + 0.5, .Kind = 2})
                    Case "a"c
                        things.Add(New Thing With {.X = x + 0.5, .Y = y + 0.5, .Kind = 3})
                End Select
            Next
        Next

        ' face the way this stage starts; the camera plane points to the player's right
        Dim a As Double = stageAngle(stage) * Math.PI / 180
        dirX = Math.Cos(a) : dirY = Math.Sin(a)
        planeX = -0.66 * dirY : planeY = 0.66 * dirX
    End Sub

    ' ---------------------------------------------------------------- updating
    Private Sub Turn(angle As Double)
        Dim c As Double = Math.Cos(angle)
        Dim s As Double = Math.Sin(angle)
        Dim ox As Double = dirX
        dirX = dirX * c - dirY * s
        dirY = ox * s + dirY * c
        Dim px As Double = planeX
        planeX = planeX * c - planeY * s
        planeY = px * s + planeY * c
    End Sub

    Private Function Blocked(x As Double, y As Double) As Boolean
        Return world(CInt(Math.Floor(y)), CInt(Math.Floor(x))) <> 0
    End Function

    ' Moves with a little "body size" so we cannot walk into walls
    Private Sub TryMove(dx As Double, dy As Double)
        If Not Blocked(posX + dx + Math.Sign(dx) * 0.25, posY) Then posX += dx
        If Not Blocked(posX, posY + dy + Math.Sign(dy) * 0.25) Then posY += dy
    End Sub

    Private Function CanSee(x0 As Double, y0 As Double, x1 As Double, y1 As Double) As Boolean
        Dim dist As Double = Math.Sqrt((x1 - x0) ^ 2 + (y1 - y0) ^ 2)
        Dim steps As Integer = CInt(dist / 0.1)

        For i = 1 To steps
            If Blocked(x0 + (x1 - x0) * i / steps, y0 + (y1 - y0) * i / steps) Then Return False
        Next
        Return True
    End Function

    Private Sub UpdateGame(dt As Double)
        ' ---- turning, looking up / down and walking
        If keyTurnL Then Turn(-2.4 * dt)
        If keyTurnR Then Turn(2.4 * dt)
        If keyLookUp Then pitch = Math.Min(MaxPitch, pitch + 110 * dt)
        If keyLookDown Then pitch = Math.Max(-MaxPitch, pitch - 110 * dt)

        Dim speed As Double = 3.4 * dt
        Dim moved As Boolean = False
        If keyFwd Then TryMove(dirX * speed, dirY * speed) : moved = True
        If keyBack Then TryMove(-dirX * speed, -dirY * speed) : moved = True
        If keyStrafeR Then TryMove(-dirY * speed, dirX * speed) : moved = True
        If keyStrafeL Then TryMove(dirY * speed, -dirX * speed) : moved = True
        If moved Then walkTime += dt

        ' ---- reloading: when the timer runs out the magazine is full again
        If reloadTimer > 0 Then
            reloadTimer -= dt
            If reloadTimer <= 0 Then
                reloadTimer = 0
                Dim take As Integer = Math.Min(MagSize - mag, reserve)
                mag += take
                reserve -= take
            End If
        End If

        ' ---- shooting
        If fireTimer > 0 Then fireTimer -= dt
        If muzzle > 0 Then muzzle -= dt
        If hurtFlash > 0 Then hurtFlash -= dt
        If firing AndAlso fireTimer <= 0 Then Shoot()

        ' ---- enemies, fireballs and pickups
        ' (a plain For loop, because guards add new fireballs to the list while we go through it)
        Dim count As Integer = things.Count
        For i = 0 To count - 1
            Dim t As Thing = things(i)
            Select Case t.Kind
                Case 0, 1
                    UpdateEnemy(t, dt)
                Case 4
                    UpdateFireball(t, dt)
                Case Else
                    PickUp(t)
            End Select
        Next
        things.RemoveAll(Function(t) Not t.Alive)
    End Sub

    Private Sub Shoot()
        If reloadTimer > 0 Then Return                 ' cannot shoot while reloading

        If mag <= 0 Then
            If reserve > 0 Then
                StartReload()
            Else
                audio.PlayEffect("empty")             ' no bullets left at all
                fireTimer = 0.4
            End If
            Return
        End If

        mag -= 1
        fireTimer = 0.38
        muzzle = 0.08
        audio.PlayEffect("gun")

        ' find the closest enemy that is in front of the gun and not hidden behind a wall
        Dim target As Thing = Nothing
        Dim best As Double = zbuf(W \ 2)

        For Each t In things
            If t.Kind > 1 OrElse Not t.Alive Then Continue For
            Dim sx As Double = t.X - posX
            Dim sy As Double = t.Y - posY
            Dim depth As Double = sx * dirX + sy * dirY
            Dim side As Double = Math.Abs(sx * -dirY + sy * dirX)
            If depth > 0.2 AndAlso depth < best AndAlso side < 0.32 Then
                target = t
                best = depth
            End If
        Next

        If target IsNot Nothing Then
            target.Awake = True
            target.Health -= rnd.Next(15, 31)
            If target.Health <= 0 Then
                target.Alive = False
                kills += 1
                audio.PlayEffect("kill")
            End If
        End If

        If mag = 0 AndAlso reserve > 0 Then StartReload()   ' the magazine ran dry: reload by itself
    End Sub

    ' R (or an empty magazine) starts a reload
    Private Sub StartReload()
        If reloadTimer > 0 OrElse mag >= MagSize OrElse reserve <= 0 Then Return

        reloadTimer = ReloadTime
        audio.PlayEffect("reload")
    End Sub

    Private Sub UpdateEnemy(t As Thing, dt As Double)
        Dim dx As Double = posX - t.X
        Dim dy As Double = posY - t.Y
        Dim dist As Double = Math.Sqrt(dx * dx + dy * dy)
        If t.Cooldown > 0 Then t.Cooldown -= dt

        ' sleeping enemies wake up when they see you
        If Not t.Awake Then
            If dist < 10 AndAlso CanSee(t.X, t.Y, posX, posY) Then t.Awake = True
            Return
        End If

        Dim stopAt As Double = If(t.Kind = 0, 0.7, 3.5)
        Dim speed As Double = If(t.Kind = 0, 2.4 + 0.3 * stage, 1.3 + 0.15 * stage) * dt

        If dist > stopAt Then
            Dim mx As Double = dx / dist * speed
            Dim my As Double = dy / dist * speed
            If Not Blocked(t.X + mx + Math.Sign(mx) * 0.3, t.Y) Then t.X += mx
            If Not Blocked(t.X, t.Y + my + Math.Sign(my) * 0.3) Then t.Y += my
        End If

        If t.Kind = 0 Then
            ' drones bite
            If dist < 0.95 AndAlso t.Cooldown <= 0 Then
                HurtPlayer(8)
                t.Cooldown = 0.8
            End If
        ElseIf dist < 11 AndAlso t.Cooldown <= 0 AndAlso CanSee(t.X, t.Y, posX, posY) Then
            ' guards shoot fireballs
            things.Add(New Thing With {.X = t.X, .Y = t.Y, .Kind = 4, .VX = dx / dist * (5 + 0.6 * stage), .VY = dy / dist * (5 + 0.6 * stage)})
            t.Cooldown = Math.Max(0.9, 1.6 - 0.25 * stage) + rnd.NextDouble()
        End If
    End Sub

    Private Sub UpdateFireball(t As Thing, dt As Double)
        t.X += t.VX * dt
        t.Y += t.VY * dt

        If Blocked(t.X, t.Y) Then
            t.Alive = False
        ElseIf (t.X - posX) ^ 2 + (t.Y - posY) ^ 2 < 0.16 Then
            HurtPlayer(10)
            t.Alive = False
        End If
    End Sub

    Private Sub PickUp(t As Thing)
        If (t.X - posX) ^ 2 + (t.Y - posY) ^ 2 > 0.36 Then Return

        If t.Kind = 2 AndAlso health < 100 Then
            health = Math.Min(100, health + 25)
        ElseIf t.Kind = 3 AndAlso reserve < 99 Then
            reserve = Math.Min(99, reserve + 12)
        Else
            Return
        End If

        t.Alive = False
        audio.PlayEffect("pickup")
    End Sub

    Private Sub HurtPlayer(damage As Integer)
        health -= damage
        hurtFlash = 0.35
        audio.PlayEffect("hurt")

        If health <= 0 Then
            state = StateDead
            audio.StopMusic()
            ShowMessage("YOU DIED" & vbCrLf & vbCrLf & "Kills: " & kills.ToString() & " of " & totalEnemies.ToString() &
                        vbCrLf & vbCrLf & "Press ENTER to retry stage " & (stage + 1).ToString())
        End If
    End Sub

    ' The map cell about 1.3 steps in front of you (what the E key would use)
    Private Function CellAhead() As Point
        Return New Point(CInt(Math.Floor(posX + dirX * 1.3)), CInt(Math.Floor(posY + dirY * 1.3)))
    End Function

    Private Function WhatIsAhead() As Integer
        Dim c As Point = CellAhead()
        If c.X < 0 OrElse c.X > 23 OrElse c.Y < 0 OrElse c.Y > 23 Then Return 0
        Return world(c.Y, c.X)
    End Function

    ' The words next to the "E" key on the screen, or "" when there is nothing to use
    Private Function InteractText() As String
        If state <> StatePlaying OrElse paused Then Return ""

        Select Case WhatIsAhead()
            Case 4
                Return "OPEN DOOR"
            Case 5
                Return If(stage < LastStage, "EXIT TO THE NEXT STAGE", "ESCAPE THE BUNKER")
            Case Else
                Return ""
        End Select
    End Function

    ' E opens the door or presses the exit switch in front of you
    Private Sub UseAhead()
        Dim what As Integer = WhatIsAhead()

        If what = 4 Then
            Dim c As Point = CellAhead()
            world(c.Y, c.X) = 0
            audio.PlayEffect("door")
        ElseIf what = 5 Then
            FinishStage()
        End If
    End Sub

    Private Sub FinishStage()
        totalKills += kills
        audio.StopMusic()
        audio.PlayEffect("stage")

        If stage < LastStage Then
            state = StateStageClear
            health = Math.Min(100, health + 25)       ' a little rest between stages
            ShowMessage("STAGE " & (stage + 1).ToString() & " CLEAR!" & vbCrLf & vbCrLf & "Kills: " & kills.ToString() & " of " & totalEnemies.ToString() &
                        vbCrLf & "Health +25" & vbCrLf & vbCrLf & "Press ENTER for stage " & (stage + 2).ToString())
        Else
            state = StateWon
            ShowMessage("YOU WIN!" & vbCrLf & vbCrLf & "All 3 stages cleared" & vbCrLf & "Total kills: " & totalKills.ToString() &
                        vbCrLf & vbCrLf & "Press ENTER to play again")
        End If
    End Sub

    ' ---------------------------------------------------------------- textures (made in code)
    Private Function Clamp(v As Integer) As Integer
        Return Math.Max(0, Math.Min(255, v))
    End Function

    Private Function Rgb(r As Integer, g As Integer, b As Integer) As Integer
        Return (255 << 24) Or (Clamp(r) << 16) Or (Clamp(g) << 8) Or Clamp(b)
    End Function

    Private Function BitmapToArray(bmp As Bitmap) As Integer()
        Dim data As BitmapData = bmp.LockBits(New Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb)
        Dim pixels(bmp.Width * bmp.Height - 1) As Integer
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length)
        bmp.UnlockBits(data)
        Return pixels
    End Function

    Private Sub BuildTextures()
        For t = 1 To 7
            textures(t) = New Integer(64 * 64 - 1) {}
        Next

        Dim r As New Random(5)
        For y = 0 To 63
            For x = 0 To 63
                Dim n As Integer = r.Next(-14, 15)
                Dim i As Integer = y * 64 + x

                ' 1 = brick
                Dim mortar As Boolean = (y Mod 16 < 2) OrElse ((x + If((y \ 16) Mod 2 = 0, 0, 16)) Mod 32 < 2)
                textures(1)(i) = If(mortar, Rgb(80 + n, 80 + n, 85 + n), Rgb(150 + n, 62 + n, 42 + n))

                ' 2 = stone blocks
                Dim edge As Boolean = (x Mod 32 < 1) OrElse (y Mod 32 < 1)
                textures(2)(i) = If(edge, Rgb(58, 58, 64), Rgb(112 + n, 112 + n, 120 + n))

                ' 3 = tech panel with little lights
                Dim border As Boolean = (x Mod 32 < 2) OrElse (y Mod 32 < 2)
                Dim light As Boolean = (x Mod 32 >= 12 AndAlso x Mod 32 < 20 AndAlso y Mod 32 >= 12 AndAlso y Mod 32 < 16)
                If light Then
                    textures(3)(i) = Rgb(90, 230, 230)
                ElseIf border Then
                    textures(3)(i) = Rgb(28, 38, 58)
                Else
                    textures(3)(i) = Rgb(52 + n, 76 + n, 108 + n)
                End If

                ' 4 = metal door with a hazard stripe
                If y >= 24 AndAlso y < 40 Then
                    textures(4)(i) = If(((x + y) \ 8) Mod 2 = 0, Rgb(230, 190, 30), Rgb(30, 30, 30))
                ElseIf x = 31 OrElse x = 32 Then
                    textures(4)(i) = Rgb(70, 72, 78)
                Else
                    textures(4)(i) = Rgb(135 + n, 138 + n, 146 + n)
                End If

                ' 6 = green industrial plate with rivets
                Dim rivet As Boolean = (x Mod 32 = 5 OrElse x Mod 32 = 26) AndAlso (y Mod 32 = 5 OrElse y Mod 32 = 26)
                If rivet Then
                    textures(6)(i) = Rgb(190, 200, 150)
                ElseIf border Then
                    textures(6)(i) = Rgb(18, 48, 28)
                Else
                    textures(6)(i) = Rgb(44 + n, 100 + n, 58 + n)
                End If

                ' 7 = red rock with glowing cracks
                Dim crack As Boolean = ((x * 3 + y * 5) Mod 41 < 2) OrElse ((x * 5 - y * 2 + 200) Mod 37 < 1)
                If x Mod 16 = 8 AndAlso y Mod 16 = 8 Then
                    textures(7)(i) = Rgb(255, 170, 40)
                ElseIf crack Then
                    textures(7)(i) = Rgb(40, 10, 10)
                Else
                    textures(7)(i) = Rgb(120 + n, 34 + n, 28 + n)
                End If
            Next
        Next

        ' 5 = exit switch, drawn with GDI+
        Using bmp As New Bitmap(64, 64, PixelFormat.Format32bppArgb)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.Clear(Color.FromArgb(20, 90, 40))
                g.DrawRectangle(New Pen(Color.FromArgb(120, 255, 150), 3), 2, 2, 59, 59)
                Using f As New Font("Courier New", 15, FontStyle.Bold)
                    g.DrawString("EXIT", f, Brushes.White, 3, 20)
                End Using
            End Using
            textures(5) = BitmapToArray(bmp)
        End Using
    End Sub

    ' Original monsters and items, painted with a few shapes (index = Thing.Kind)
    Private Sub BuildSprites()
        For k = 0 To 4
            Using bmp As New Bitmap(64, 64, PixelFormat.Format32bppArgb)
                Using g As Graphics = Graphics.FromImage(bmp)
                    g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                    Select Case k
                        Case 0   ' drone: a floating red orb with one big eye and fins
                            g.FillPolygon(Brushes.Firebrick, New Point() {New Point(4, 30), New Point(18, 20), New Point(18, 44)})
                            g.FillPolygon(Brushes.Firebrick, New Point() {New Point(60, 30), New Point(46, 20), New Point(46, 44)})
                            g.FillEllipse(Brushes.DarkRed, 10, 8, 44, 46)
                            g.FillEllipse(Brushes.Crimson, 16, 12, 24, 18)
                            g.FillEllipse(Brushes.White, 20, 22, 24, 20)
                            g.FillEllipse(Brushes.Gold, 27, 25, 12, 14)
                            g.FillEllipse(Brushes.Black, 31, 28, 5, 8)
                        Case 1   ' guard: a blocky robot with a visor and a gun arm
                            g.FillRectangle(Brushes.DimGray, 20, 24, 24, 26)
                            g.FillRectangle(Brushes.DarkSlateGray, 24, 8, 16, 16)
                            g.FillRectangle(Brushes.Red, 26, 13, 12, 4)
                            g.FillRectangle(Brushes.DarkSlateGray, 20, 50, 9, 14)
                            g.FillRectangle(Brushes.DarkSlateGray, 35, 50, 9, 14)
                            g.FillRectangle(Brushes.Gray, 10, 24, 10, 24)
                            g.FillRectangle(Brushes.Gray, 44, 26, 10, 16)
                            g.FillRectangle(Brushes.Black, 50, 28, 14, 6)
                            g.FillEllipse(Brushes.OrangeRed, 29, 32, 6, 6)
                        Case 2   ' health pack
                            g.FillRectangle(Brushes.WhiteSmoke, 6, 14, 52, 46)
                            g.DrawRectangle(Pens.DimGray, 6, 14, 52, 46)
                            g.FillRectangle(Brushes.LimeGreen, 27, 20, 10, 34)
                            g.FillRectangle(Brushes.LimeGreen, 15, 32, 34, 10)
                        Case 3   ' ammo box
                            g.FillRectangle(Brushes.SaddleBrown, 6, 24, 52, 36)
                            g.DrawRectangle(Pens.Black, 6, 24, 52, 36)
                            For b = 0 To 4
                                g.FillRectangle(Brushes.Gold, 11 + b * 9, 12, 6, 14)
                            Next
                        Case Else   ' fireball
                            g.FillEllipse(Brushes.OrangeRed, 8, 8, 48, 48)
                            g.FillEllipse(Brushes.Orange, 16, 16, 32, 32)
                            g.FillEllipse(Brushes.Yellow, 24, 24, 16, 16)
                    End Select
                End Using
                sprites(k) = BitmapToArray(bmp)
            End Using
        Next
    End Sub

    ' ---------------------------------------------------------------- the 3D renderer
    Private Sub Render()
        CastWalls()
        DrawThings()

        Dim data As BitmapData = screen.LockBits(New Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb)
        Marshal.Copy(frame, 0, data.Scan0, frame.Length)
        screen.UnlockBits(data)
    End Sub

    ' For every column of the screen: shoot a ray into the map until it hits a wall,
    ' then draw a vertical strip of that wall (the farther away, the shorter and darker).
    Private Sub CastWalls()
        Dim shift As Integer = CInt(pitch)             ' looking up pushes everything down the screen
        Dim horizon As Integer = H \ 2 + shift

        For x = 0 To W - 1
            Dim camX As Double = 2.0 * x / W - 1.0
            Dim rdx As Double = dirX + planeX * camX
            Dim rdy As Double = dirY + planeY * camX
            Dim mx As Integer = CInt(Math.Floor(posX))
            Dim my As Integer = CInt(Math.Floor(posY))
            Dim ddx As Double = If(rdx = 0, 1.0E+30, Math.Abs(1.0 / rdx))
            Dim ddy As Double = If(rdy = 0, 1.0E+30, Math.Abs(1.0 / rdy))
            Dim stepX, stepY As Integer
            Dim sideX, sideY As Double

            If rdx < 0 Then
                stepX = -1
                sideX = (posX - mx) * ddx
            Else
                stepX = 1
                sideX = (mx + 1.0 - posX) * ddx
            End If
            If rdy < 0 Then
                stepY = -1
                sideY = (posY - my) * ddy
            Else
                stepY = 1
                sideY = (my + 1.0 - posY) * ddy
            End If

            Dim side As Integer = 0
            Dim hit As Integer = 0
            Do While hit = 0
                If sideX < sideY Then
                    sideX += ddx
                    mx += stepX
                    side = 0
                Else
                    sideY += ddy
                    my += stepY
                    side = 1
                End If
                hit = world(my, mx)
            Loop

            Dim perp As Double = If(side = 0, sideX - ddx, sideY - ddy)
            If perp < 0.05 Then perp = 0.05
            zbuf(x) = perp

            Dim lineH As Integer = CInt(H / perp)
            Dim top As Integer = horizon - lineH \ 2

            Dim wallX As Double = If(side = 0, posY + perp * rdy, posX + perp * rdx)
            wallX -= Math.Floor(wallX)
            Dim texX As Integer = CInt(wallX * 63)
            ' the picture must not be mirrored: flip it for walls we see from the "other" side
            If (side = 0 AndAlso rdx < 0) OrElse (side = 1 AndAlso rdy > 0) Then texX = 63 - texX

            Dim fog As Double = Math.Max(0.15, 1.0 - perp / 14.0) * If(side = 1, 0.72, 1.0)
            Dim tex As Integer() = textures(hit)

            For y = 0 To H - 1
                If y < top Then
                    frame(y * W + x) = ceilingColor(Math.Max(0, Math.Min(H - 1, y - shift)))
                ElseIf y >= top + lineH Then
                    frame(y * W + x) = floorColor(Math.Max(0, Math.Min(H - 1, y - shift)))
                Else
                    Dim texY As Integer = ((y - top) * 64) \ lineH
                    frame(y * W + x) = Shade(tex(texY * 64 + texX), fog)
                End If
            Next
        Next
    End Sub

    Private Function Shade(c As Integer, f As Double) As Integer
        Dim r As Integer = CInt(((c >> 16) And &HFF) * f)
        Dim g As Integer = CInt(((c >> 8) And &HFF) * f)
        Dim b As Integer = CInt((c And &HFF) * f)
        Return (255 << 24) Or (r << 16) Or (g << 8) Or b
    End Function

    Private Function DistSq(t As Thing) As Double
        Return (t.X - posX) ^ 2 + (t.Y - posY) ^ 2
    End Function

    ' Enemies, pickups and fireballs are flat pictures that always face you.
    ' They are drawn far to near, and hidden wherever a wall is closer (zbuf).
    Private Sub DrawThings()
        things.Sort(Function(a, b) DistSq(b).CompareTo(DistSq(a)))
        Dim invDet As Double = 1.0 / (planeX * dirY - dirX * planeY)
        Dim horizon As Integer = H \ 2 + CInt(pitch)

        For Each t In things
            Dim sx As Double = t.X - posX
            Dim sy As Double = t.Y - posY
            Dim tx As Double = invDet * (dirY * sx - dirX * sy)
            Dim ty As Double = invDet * (-planeY * sx + planeX * sy)
            If ty < 0.15 Then Continue For

            Dim scale As Double, lift As Double
            Select Case t.Kind
                Case 0
                    scale = 0.65 : lift = 0.2
                Case 1
                    scale = 0.85 : lift = 0
                Case 2, 3
                    scale = 0.35 : lift = 0
                Case Else
                    scale = 0.3 : lift = 0.35
            End Select

            Dim lineH As Integer = CInt(H / ty)
            Dim size As Integer = Math.Max(1, CInt(lineH * scale))
            Dim screenX As Integer = CInt((W / 2.0) * (1 + tx / ty))
            Dim startX As Integer = screenX - size \ 2
            Dim startY As Integer = (horizon + lineH \ 2) - size - CInt(lineH * lift)
            Dim fog As Double = If(t.Kind = 4, 1.0, Math.Max(0.25, 1.0 - ty / 14.0))
            Dim spr As Integer() = sprites(t.Kind)

            For stripe = Math.Max(0, startX) To Math.Min(W - 1, startX + size - 1)
                If ty >= zbuf(stripe) Then Continue For
                Dim texX As Integer = ((stripe - startX) * 64) \ size

                For y = Math.Max(0, startY) To Math.Min(H - 1, startY + size - 1)
                    Dim c As Integer = spr((((y - startY) * 64) \ size) * 64 + texX)
                    If ((c >> 24) And &HFF) > 128 Then frame(y * W + stripe) = Shade(c, fog)
                Next
            Next
        Next
    End Sub

    ' ---------------------------------------------------------------- drawing on the form
    Private Sub frmLevel3_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim g As Graphics = e.Graphics
        g.InterpolationMode = Drawing2D.InterpolationMode.NearestNeighbor
        g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Half
        g.DrawImage(screen, 0, 0, ViewW, ViewH)

        g.SmoothingMode = Drawing2D.SmoothingMode.None
        g.SetClip(New Rectangle(0, 0, ViewW, ViewH))

        If state = StatePlaying Then
            DrawWeapon(g)
            g.DrawLine(Pens.White, ViewW \ 2 - 8, ViewH \ 2, ViewW \ 2 + 8, ViewH \ 2)
            g.DrawLine(Pens.White, ViewW \ 2, ViewH \ 2 - 8, ViewW \ 2, ViewH \ 2 + 8)
            DrawMagazine(g)
            DrawPrompt(g)
        End If

        If hurtFlash > 0 Then
            Using red As New SolidBrush(Color.FromArgb(CInt(Math.Min(1.0, hurtFlash / 0.35) * 110), 200, 0, 0))
                g.FillRectangle(red, 0, 0, ViewW, ViewH)
            End Using
        End If

        If showMap Then DrawMiniMap(g)
    End Sub

    ' a simple blaster, bobbing while you walk and kicking back when you shoot
    Private Sub DrawWeapon(g As Graphics)
        Dim bobX As Single = CSng(Math.Cos(walkTime * 6) * 8)
        Dim bobY As Single = CSng(Math.Abs(Math.Sin(walkTime * 6)) * 8) + If(muzzle > 0, 16, 0)
        If reloadTimer > 0 Then bobY += CSng(Math.Sin((1 - reloadTimer / ReloadTime) * Math.PI) * 150)   ' the gun dips while reloading
        Dim cx As Single = ViewW / 2.0F + bobX

        If muzzle > 0 Then
            g.FillEllipse(Brushes.Gold, cx - 32, 220 + bobY, 64, 52)
            g.FillEllipse(Brushes.White, cx - 15, 234 + bobY, 30, 26)
        End If

        g.FillRectangle(gunDark, cx - 13, 262 + bobY, 26, 90)
        g.FillRectangle(gunLight, cx - 9, 262 + bobY, 6, 90)
        g.FillRectangle(gunDark, cx - 32, 340 + bobY, 64, 70)
        g.FillRectangle(gunLight, cx - 32, 340 + bobY, 64, 8)
        g.FillRectangle(gunGrip, cx - 18, 392 + bobY, 36, 30)
    End Sub

    ' one little bar for every bullet in the magazine
    Private Sub DrawMagazine(g As Graphics)
        For i = 0 To MagSize - 1
            Dim x As Integer = ViewW - 130 + i * 14
            If i < mag Then
                g.FillRectangle(Brushes.Gold, x, ViewH - 36, 9, 22)
            Else
                g.DrawRectangle(Pens.DimGray, x, ViewH - 36, 9, 22)
            End If
        Next
    End Sub

    ' a pulsing "E" key and what it does, shown when you stand in front of a door or the exit
    Private Sub DrawPrompt(g As Graphics)
        Dim text As String = InteractText()
        If text = "" Then Return

        Dim pulse As Integer = 200 + CInt(55 * Math.Sin(clock.Elapsed.TotalSeconds * 6))
        Dim textWidth As Single = g.MeasureString(text, promptFont).Width
        Dim x As Single = (ViewW - (46 + 12 + textWidth)) / 2
        Dim y As Integer = 214

        Using keyBg As New SolidBrush(Color.FromArgb(220, 15, 15, 25))
            g.FillRectangle(keyBg, x, y, 46, 46)
        End Using
        Using edge As New Pen(Color.FromArgb(pulse, 255, 215, 0), 3)
            g.DrawRectangle(edge, x, y, 46, 46)
        End Using
        g.DrawString("E", keyFont, Brushes.Gold, x + 8, y + 6)
        g.DrawString(text, promptFont, Brushes.Black, x + 60, y + 13)
        g.DrawString(text, promptFont, Brushes.White, x + 58, y + 11)
    End Sub

    Private Sub DrawMiniMap(g As Graphics)
        Const cell As Integer = 6
        g.FillRectangle(Brushes.Black, 6, 6, 24 * cell + 4, 24 * cell + 4)

        For y = 0 To 23
            For x = 0 To 23
                If world(y, x) = 4 Then
                    g.FillRectangle(Brushes.Goldenrod, 8 + x * cell, 8 + y * cell, cell, cell)
                ElseIf world(y, x) <> 0 Then
                    g.FillRectangle(Brushes.DimGray, 8 + x * cell, 8 + y * cell, cell, cell)
                End If
            Next
        Next

        For Each t In things
            If t.Kind < 2 Then g.FillRectangle(Brushes.Red, CSng(8 + t.X * cell - 2), CSng(8 + t.Y * cell - 2), 4, 4)
        Next

        Dim px As Single = CSng(8 + posX * cell)
        Dim py As Single = CSng(8 + posY * cell)
        g.FillRectangle(Brushes.Yellow, px - 2, py - 2, 4, 4)
        g.DrawLine(Pens.Yellow, px, py, px + CSng(dirX * 10), py + CSng(dirY * 10))
    End Sub

End Class