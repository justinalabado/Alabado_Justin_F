' One thing that moves on the screen: the ship, a bullet, an enemy, a star or an explosion
Public Class Sprite

    Public Property X As Single
    Public Property Y As Single
    Public Property Width As Integer
    Public Property Height As Integer
    Public Property SpeedX As Single
    Public Property SpeedY As Single
    Public Property Health As Integer = 1
    Public Property Kind As Integer        ' enemies: 0 = scout, 1 = fighter
    Public Property Age As Integer         ' how many ticks it has been alive

    Public Function Bounds() As RectangleF
        Return New RectangleF(X, Y, Width, Height)
    End Function

End Class