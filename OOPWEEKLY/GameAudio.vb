Imports System.Text

' Plays the WAV files in the Sounds folder with the Windows MCI (winmm.dll).
' Every sound has its own channel, so sound effects never cut off the music.
Public Class GameAudio

    Private Declare Unicode Function mciSendString Lib "winmm.dll" Alias "mciSendStringW" (
        ByVal command As String, ByVal returnString As StringBuilder, ByVal returnLength As Integer, ByVal callback As IntPtr) As Integer

    Private Const Copies As Integer = 3          ' lets the same effect overlap itself
    Private effects As String()
    Private ReadOnly nextCopy As New Dictionary(Of String, Integer)
    Private ReadOnly folder As String = IO.Path.Combine(Application.StartupPath, "Sounds")

    Private musicLength As Integer
    Private wantMusic As Boolean
    Private _muted As Boolean
    Private _paused As Boolean

    ' True = no sound at all
    Public Property Muted As Boolean
        Get
            Return _muted
        End Get
        Set(value As Boolean)
            _muted = value
            ApplyMusicState()
        End Set
    End Property

    ' True = the music is held (the game is paused)
    Public Property MusicPaused As Boolean
        Get
            Return _paused
        End Get
        Set(value As Boolean)
            _paused = value
            ApplyMusicState()
        End Set
    End Property

    Private Function Send(command As String) As String
        Dim reply As New StringBuilder(64)
        mciSendString(command, reply, reply.Capacity, IntPtr.Zero)
        Return reply.ToString()
    End Function

    Private Sub OpenFile(channel As String, fileName As String)
        Dim path As String = IO.Path.Combine(folder, fileName)
        If IO.File.Exists(path) Then
            Send("open """ & path & """ type waveaudio alias " & channel)
        End If
    End Sub

    ' Level 2 sounds
    Public Sub LoadAll()
        LoadAll(New String() {"shoot", "explode", "hit", "start", "wave", "gameover"}, "music.wav")
    End Sub

    ' Opens every sound once. A missing file is simply silent.
    Public Sub LoadAll(effectNames As String(), musicFile As String)
        effects = effectNames

        For Each name In effects
            nextCopy(name) = 0
            For i = 1 To Copies
                OpenFile(name & i.ToString(), name & ".wav")
            Next
        Next

        OpenFile("bgm", musicFile)
        Integer.TryParse(Send("status bgm length"), musicLength)
    End Sub

    Public Sub PlayEffect(name As String)
        If _muted OrElse Not nextCopy.ContainsKey(name) Then Return

        nextCopy(name) = (nextCopy(name) + 1) Mod Copies
        Send("play " & name & (nextCopy(name) + 1).ToString() & " from 0")
    End Sub

    ' Switch to another song file (every stage has its own music)
    Public Sub ChangeMusic(fileName As String)
        Send("close bgm")
        musicLength = 0
        OpenFile("bgm", fileName)
        Integer.TryParse(Send("status bgm length"), musicLength)
    End Sub

    Public Sub StartMusic()
        wantMusic = True
        Send("play bgm from 0")
        ApplyMusicState()
    End Sub

    Public Sub StopMusic()
        wantMusic = False
        Send("stop bgm")
    End Sub

    Private Sub ApplyMusicState()
        If Not wantMusic Then Return

        If _muted OrElse _paused Then
            Send("pause bgm")
        Else
            Send("resume bgm")
        End If
    End Sub

    ' Call this often: when the song reaches its end it starts again (a loop)
    Public Sub UpdateMusic()
        If Not wantMusic OrElse _muted OrElse _paused OrElse musicLength <= 0 Then Return

        Dim position As Integer
        Integer.TryParse(Send("status bgm position"), position)

        If position >= musicLength - 40 OrElse Send("status bgm mode") = "stopped" Then
            Send("play bgm from 0")
        End If
    End Sub

    Public Sub CloseAll()
        Send("close all")
    End Sub

End Class