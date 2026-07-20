Imports System
Imports System.Collections.Generic

' =====================================================================
'  Form1 - Battle Royale: vong bo (safe zone) thu hep dan theo thoi gian
'  + he thong loai khoi tran (khong hoi sinh, khac ban PvP "arena" goc)
'  + dieu kien thang cuoc (nguoi cuoi cung con song).
'  (Mot phan cua Form1 - xem README.md muc 'Cau truc code')
'
'  THIET KE VONG BO: tam co dinh o giua ban do (zoneCenterX/Y = tam ban
'  do), thu hep qua 5 dot theo lich trinh dinh san (ZONE_RADII/WAIT/
'  SHRINK_DUR/DMG_PER_SEC ben duoi). moi may (Host/Client/Solo) tu tinh
'  lay trang thai vong bo dua tren "matchStartTime" CUC BO cua rieng no
'  (khong dong bo qua mang) - don gian hoa toi da, chap nhan lech vai
'  giay giua cac may trong 1 phong LAN nho, du dung cho ban test.
' =====================================================================

Partial Public Class Form1

    ' Ban kinh vong bo (don vi = 1 o ban do) qua tung moc: [0]=ban dau (phu het
    ' ban do 32x32), roi thu hep dan xuong [5]=vong cuoi cung rat nho.
    Private Shared ReadOnly ZONE_RADII() As Double = {24.0, 16.0, 10.0, 6.0, 3.0, 1.5}
    ' Thoi gian CHO (giay) truoc khi bat dau thu hep dot thu i+1
    Private Shared ReadOnly ZONE_WAIT() As Double = {30.0, 20.0, 18.0, 16.0, 14.0}
    ' Thoi gian THU HEP (giay) cho moi dot (vong tu tu nho lai trong khoang nay)
    Private Shared ReadOnly ZONE_SHRINK_DUR() As Double = {15.0, 13.0, 11.0, 9.0, 8.0}
    ' Sat thuong/giay khi dung NGOAI vong an toan trong dot tuong ung (cang ve sau cang dau)
    Private Shared ReadOnly ZONE_DMG_PER_SEC() As Double = {2.0, 4.0, 7.0, 10.0, 15.0}

    ' Tinh trang thai vong bo hien tai dua tren thoi gian da troi qua tu matchStartTime.
    Private Sub GetZoneState(ByRef outRadius As Double, ByRef outNextRadius As Double,
                              ByRef outDamagePerSec As Double, ByRef outLabel As String,
                              ByRef outSecToNext As Double)
        Dim elapsed As Double = (DateTime.Now - matchStartTime).TotalSeconds
        Dim t As Double = 0.0
        For i As Integer = 0 To ZONE_WAIT.Length - 1
            Dim waitEnd As Double = t + ZONE_WAIT(i)
            Dim shrinkEnd As Double = waitEnd + ZONE_SHRINK_DUR(i)
            If elapsed < waitEnd Then
                outRadius = ZONE_RADII(i)
                outNextRadius = ZONE_RADII(i + 1)
                outDamagePerSec = ZONE_DMG_PER_SEC(i)
                outLabel = "Vong bo #" & (i + 1) & " sap thu hep"
                outSecToNext = waitEnd - elapsed
                Return
            ElseIf elapsed < shrinkEnd Then
                Dim frac As Double = (elapsed - waitEnd) / ZONE_SHRINK_DUR(i)
                outRadius = ZONE_RADII(i) + (ZONE_RADII(i + 1) - ZONE_RADII(i)) * frac
                outNextRadius = ZONE_RADII(i + 1)
                outDamagePerSec = ZONE_DMG_PER_SEC(i)
                outLabel = "Vong bo dang thu hep!"
                outSecToNext = shrinkEnd - elapsed
                Return
            End If
            t = shrinkEnd
        Next
        ' Da qua het cac dot dinh san: giu nguyen vong cuoi cung vinh vien
        outRadius = ZONE_RADII(ZONE_RADII.Length - 1)
        outNextRadius = outRadius
        outDamagePerSec = ZONE_DMG_PER_SEC(ZONE_DMG_PER_SEC.Length - 1)
        outLabel = "Vong bo cuoi cung"
        outSecToNext = 0.0
    End Sub

    ' Goi moi frame (gameTimer_Tick). Tu tinh vi tri cua CHINH MINH so voi vong bo, tru
    ' mau NEU dang o ngoai (moi may tu tru mau cho ban than minh - giong het co che tin
    ' tuong "tu bao HP" da dung cho binh thuoc/HPSELF, khong can Host xac nhan tung frame).
    Private Sub ApplyZoneDamageTick(dt As Double)
        If matchEnded OrElse playerEliminated OrElse playerHealth <= 0 Then Return

        Dim zr As Double, znext As Double, dmgRate As Double, lbl As String, secToNext As Double
        GetZoneState(zr, znext, dmgRate, lbl, secToNext)
        currentZoneRadius = zr
        currentZoneNextRadius = znext
        currentZonePhaseLabel = lbl
        currentZoneSecondsToNext = secToNext

        Dim dx As Double = playerX - zoneCenterX
        Dim dy As Double = playerY - zoneCenterY
        Dim dist As Double = Math.Sqrt(dx * dx + dy * dy)
        isOutsideZone = dist > zr

        If isOutsideZone Then
            zoneDamageAccum += dmgRate * dt
            If zoneDamageAccum >= 1.0 Then
                Dim dmgInt As Integer = CInt(Math.Floor(zoneDamageAccum))
                zoneDamageAccum -= dmgInt
                playerHealth = Math.Max(0, playerHealth - dmgInt)
                lastDamageTakenTime = DateTime.Now
                BroadcastOwnHealth()
                If playerHealth <= 0 Then
                    If curNetMode = NetMode.Host OrElse curNetMode = NetMode.None Then
                        ProcessElimination(localSlot)
                    ElseIf curNetMode = NetMode.Client Then
                        ' Du doan cuc bo (cho HUD/dieu khien dung ngay lap tuc), Host se xac
                        ' nhan chinh thuc qua ELIM sau khi nhan duoc ELIMREQ ben duoi.
                        playerEliminated = True
                        If peer IsNot Nothing AndAlso peer.IsConnected Then peer.SendLine("ELIMREQ|" & localSlot)
                    End If
                End If
            End If
        Else
            zoneDamageAccum = Math.Max(0.0, zoneDamageAccum - dt * 2.0) ' vao lai vung an toan: xoa don damage cu, khong cong don
        End If
    End Sub

    ' ---- Loai 1 nguoi choi khoi tran (Battle Royale: KHONG hoi sinh nua) ----

    ' Host/Solo goi ham nay khi 1 nguoi (co the la chinh minh) vua het mau, do CAN CHIEN/
    ' SUNG (tu ApplyDamage) hoac do VONG BO (tu ApplyZoneDamageTick). Danh dau loai, phat
    ' (neu la Host) cho tat ca biet, roi kiem tra xem tran da co nguoi thang chua.
    Private Sub ProcessElimination(slot As Integer)
        ApplyEliminationLocally(slot)
        If curNetMode = NetMode.Host Then hub.Broadcast("ELIM|" & slot)
        CheckBattleRoyaleWinner()
    End Sub

    ' Cap nhat trang thai cuc bo (dung o ca Host/Client/Solo) - KHONG tu goi mang o day,
    ' de ProcessElimination (Host) hoac Peer_LineReceived (Client nhan ELIM) tu quyet dinh.
    Private Sub ApplyEliminationLocally(slot As Integer)
        If slot = localSlot Then
            playerHealth = 0
            playerEliminated = True
        Else
            Dim rp As RemotePlayerState = GetOrCreateRemote(slot)
            rp.Health = 0
            rp.Eliminated = True
        End If
    End Sub

    ' Chi Host moi co du du lieu de phan xu thang cuoc (Client tin tuong hoan toan vao
    ' thong bao WIN tu Host, xem Peer_LineReceived). Dieu kien: chi con dung 1 nguoi con
    ' song trong so nhung nguoi TUNG o trong phong (remotePlayers.Count > 0 nghia la day
    ' KHONG phai Solo/chua co doi thu - Solo thi khong co "thang cuoc", chi co "song sot").
    Private Sub CheckBattleRoyaleWinner()
        If curNetMode <> NetMode.Host Then Return
        If Not hadOpponentsEver Then Return ' Solo / chua tung co doi thu nao vao phong

        Dim aliveCount As Integer = If(playerEliminated, 0, 1)
        Dim winnerSlot As Integer = If(playerEliminated, -1, 0)
        For Each kv In remotePlayers
            If Not kv.Value.Eliminated Then
                aliveCount += 1
                winnerSlot = kv.Key
            End If
        Next

        If aliveCount <= 1 AndAlso Not matchEnded Then
            matchWinnerSlot = winnerSlot
            matchEnded = True
            hub.Broadcast("WIN|" & winnerSlot)
        End If
    End Sub

End Class
