Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

' =====================================================================
'  Form1 - Hieu ung ban sung: loe dau nong (muzzle flash) + vet dan
'  (tracer). THUAN TUY HINH ANH - khong tinh toan trung/duot o day,
'  FireHitscanWeapon (GameCombat.vb) da quyet dinh trung ai roi, file
'  nay chi lo phan "nhin cho dep".
'  (Mot phan cua Form1 - xem README.md muc 'Cau truc code')
' =====================================================================

Partial Public Class Form1

    ' Goi 1 lan moi phat ban (khong phai moi vien dan cua shotgun) de bat hieu ung
    ' loe dau nong; xoay/scale ngau nhien nhe moi lan cho do lap lai nham chan.
    Private Sub TriggerMuzzleFlash()
        muzzleFlashTimeRemaining = MUZZLE_FLASH_DURATION
        muzzleFlashRotationDeg = CSng(rng.NextDouble() * 30.0 - 15.0)
        muzzleFlashScale = 0.85F + CSng(rng.NextDouble() * 0.35)
    End Sub

    ' Goi 1 lan MOI VIEN DAN (vd shotgun ban 6 vien = goi 6 lan) de ve 1 vet sang
    ' tu dau nong toi huong ban ra (deltaAngleFromAim = do lech so voi huong ngam
    ' chinh giua, chinh la "spread" da dung de tinh trung/duot trong FireHitscanWeapon
    ' - dung LAI gia tri nay de vet dan ve dung huong da ban, khong ve rieng).
    Private Sub SpawnTracerEffect(deltaAngleFromAim As Double)
        ' Diem dau nong xap xi vi tri sung tren tay phai luc dang cam do (xem
        ' DrawViewmodel) - khong can chinh xac tuyet doi vi vet dan chi hien ~0.09s.
        Dim bobX As Single = CSng(Math.Sin(bobPhase * 0.5) * 5.0 * bobAmount)
        Dim bobY As Single = CSng(Math.Sin(bobPhase) * 8.0 * bobAmount)
        Dim startX As Single = WIN_W * 0.60F + bobX * 0.6F
        Dim startY As Single = WIN_H * 0.60F + bobY * 0.6F

        ' Quy doi goc lech (spread) sang toa do X tren man hinh, dung DUNG cong thuc
        ' nghich dao cua cach raycaster map cameraX -> goc tia (xem RenderFrame trong
        ' GameRender.vb: angle = playerAngle + atan(FOV_SCALE * cameraX)).
        Dim cameraX As Double = Math.Tan(deltaAngleFromAim) / FOV_SCALE
        cameraX = Math.Max(-1.2, Math.Min(1.2, cameraX)) ' ke phong khi spread qua lon (khong nen xay ra thuc te)
        Dim endX As Single = CSng(WIN_W * (cameraX + 1.0) / 2.0)
        Dim endY As Single = CSng(RES_H \ 2 + viewShiftPx) * SCREEN_SCALE ' cung do cao voi duong chan troi (sung ban thang, khong ngam len/xuong)

        tracerEffects.Add(New TracerEffect() With {.StartX = startX, .StartY = startY, .EndX = endX, .EndY = endY,
                                                     .Life = TRACER_LIFE, .MaxLife = TRACER_LIFE})
    End Sub

    ' Goi moi frame (gameTimer_Tick): dem nguoc thoi gian song cua flash + tung vet dan,
    ' xoa vet dan da het han.
    Private Sub UpdateWeaponFx(dt As Double)
        If muzzleFlashTimeRemaining > 0.0 Then muzzleFlashTimeRemaining = Math.Max(0.0, muzzleFlashTimeRemaining - dt)
        If tracerEffects.Count = 0 Then Return
        For i As Integer = tracerEffects.Count - 1 To 0 Step -1
            tracerEffects(i).Life -= dt
            If tracerEffects(i).Life <= 0.0 Then tracerEffects.RemoveAt(i)
        Next
    End Sub

    ' Goi trong Form1_Paint (sau DrawViewmodel, truoc HUD chi so) de ve len tren tay/sung.
    Private Sub DrawWeaponFx(g As Graphics)
        ' ---- Vet dan: duong sang mong, mo dan theo thoi gian con lai ----
        For Each t As TracerEffect In tracerEffects
            Dim alphaFrac As Single = CSng(Math.Max(0.0, t.Life / t.MaxLife))
            Dim coreAlpha As Integer = CInt(220 * alphaFrac)
            Dim glowAlpha As Integer = CInt(90 * alphaFrac)
            Using glowPen As New Pen(Color.FromArgb(glowAlpha, 255, 235, 160), 5.0F)
                g.DrawLine(glowPen, t.StartX, t.StartY, t.EndX, t.EndY)
            End Using
            Using corePen As New Pen(Color.FromArgb(coreAlpha, 255, 255, 235), 1.6F)
                g.DrawLine(corePen, t.StartX, t.StartY, t.EndX, t.EndY)
            End Using
        Next

        ' ---- Loe dau nong: anh muzzleflash.png neu co, khong thi tu ve hieu ung thay the ----
        If muzzleFlashTimeRemaining <= 0.0 Then Return
        Dim flashAlphaFrac As Single = CSng(muzzleFlashTimeRemaining / MUZZLE_FLASH_DURATION)

        Dim bobX As Single = CSng(Math.Sin(bobPhase * 0.5) * 5.0 * bobAmount)
        Dim bobY As Single = CSng(Math.Sin(bobPhase) * 8.0 * bobAmount)
        Dim cx As Single = WIN_W * 0.60F + bobX * 0.6F
        Dim cy As Single = WIN_H * 0.60F + bobY * 0.6F
        Dim baseSize As Single = 90.0F * muzzleFlashScale

        Dim oldTransform As Drawing2D.Matrix = g.Transform
        g.TranslateTransform(cx, cy)
        g.RotateTransform(muzzleFlashRotationDeg)

        If muzzleFlashBmp IsNot Nothing Then
            Dim cm As New Imaging.ColorMatrix()
            cm.Matrix33 = flashAlphaFrac
            Using ia As New Imaging.ImageAttributes()
                ia.SetColorMatrix(cm, Imaging.ColorMatrixFlag.Default, Imaging.ColorAdjustType.Bitmap)
                Dim half As Single = baseSize / 2.0F
                Dim destRect As New Rectangle(CInt(-half), CInt(-half), CInt(baseSize), CInt(baseSize))
                g.DrawImage(muzzleFlashBmp, destRect, 0, 0, muzzleFlashBmp.Width, muzzleFlashBmp.Height, GraphicsUnit.Pixel, ia)
            End Using
        Else
            ' Fallback: khong co anh muzzleflash.png -> tu ve 1 chum tia sang toa tron
            ' bang GDI+ thuan tuy (khong can file anh, game van chay binh thuong).
            Dim outerAlpha As Integer = CInt(160 * flashAlphaFrac)
            Dim innerAlpha As Integer = CInt(230 * flashAlphaFrac)
            Using outerBrush As New SolidBrush(Color.FromArgb(outerAlpha, 255, 200, 80))
                Dim r As Single = baseSize * 0.5F
                g.FillEllipse(outerBrush, -r, -r, r * 2, r * 2)
            End Using
            Using rayPen As New Pen(Color.FromArgb(outerAlpha, 255, 220, 120), 4.0F)
                For k As Integer = 0 To 5
                    Dim ang As Double = k * Math.PI / 3.0
                    Dim rx As Single = CSng(Math.Cos(ang) * baseSize * 0.55)
                    Dim ry As Single = CSng(Math.Sin(ang) * baseSize * 0.55)
                    g.DrawLine(rayPen, 0, 0, rx, ry)
                Next
            End Using
            Using innerBrush As New SolidBrush(Color.FromArgb(innerAlpha, 255, 250, 210))
                Dim r As Single = baseSize * 0.22F
                g.FillEllipse(innerBrush, -r, -r, r * 2, r * 2)
            End Using
        End If

        g.Transform = oldTransform
    End Sub

End Class
