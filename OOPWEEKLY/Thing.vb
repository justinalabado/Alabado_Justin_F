' Anything in the 3D world that is not a wall: enemies, pickups and fireballs
Public Class Thing

    Public Property X As Double
    Public Property Y As Double
    Public Property VX As Double           ' speed (fireballs only)
    Public Property VY As Double
    Public Property Kind As Integer        ' 0 = drone, 1 = guard, 2 = health, 3 = ammo, 4 = fireball
    Public Property Health As Integer
    Public Property Cooldown As Double     ' seconds until it can attack again
    Public Property Awake As Boolean       ' enemies sleep until they see the player
    Public Property Alive As Boolean = True

End Class