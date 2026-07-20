Imports System
Imports System.Collections.Generic
Imports System.Drawing

' =====================================================================
'  Form1 - Maps: dinh nghia toan bo cac map co the choi.
'  (Mot phan cua Form1 - xem README.md muc 'Cau truc code' de biet
'  toan bo cac file partial class va vai tro cua tung file)
'
'  CAU TRUC (tu 2026-07, refactor lai tu Select Case rai rac sang list):
'  Moi map la 1 MapDefinition (ten + layout + den duoc + diem spawn), gom
'  lai trong ham BuildMaps() ben duoi. Muon THEM MAP MOI thi:
'    1) Viet 1 ham Layout_TenMap() rieng tra ve Integer(,) 32x32
'       (dam bao o (1,1) = 0 - dat trong - de khong ket vao tuong luc spawn).
'    2) (Tuy chon) viet 1 ham Torches_TenMap() tra ve TorchLight() - map
'       ngoai troi ban ngay thi tra ve mang rong New TorchLight() {}.
'    3) Them 1 dong .Add(New MapDefinition With {...}) trong BuildMaps().
'  CHI CAN SUA 1 CHO DUY NHAT (BuildMaps) - khong con phai dong bo thu
'  tu giua nhieu Select Case va mot mang ten rieng nhu truoc nua, nen se
'  khong bao gio bi lech idx giua ten/layout/den/spawn.
'
'  LUU Y KICH THUOC: MAP_W/MAP_H = 32x32 (Form1.vb), CHUNG cho moi map.
'  3 map me cung dau tien (0,1,2) la mang 16x16 GOC, chi duoc DEM THEM
'  tuong da (gia tri 1) o nua duoi/nua phai cho du 32x32 - khu vuc choi
'  thuc te cua chung khong doi. Map "Canh Dong Rong" dung het 32x32.
' =====================================================================

Partial Public Class Form1

    ' Mot dinh nghia map day du: ten hien thi, layout o, den duoc, diem spawn.
    Private Structure MapDefinition
        Public Name As String
        Public Layout As Integer(,)
        Public Torches As TorchLight()
        Public Spawn As PointF
        Public FogDistance As Double ' tam nhin (so o) truoc khi suong che het - 12 = kin nhu me cung, cang lon cang nhin xa
    End Structure

    ' Danh sach map, khoi tao 1 lan duy nhat (Shared - dung chung cho moi Form1,
    ' khong doi trong luc choi). Them map moi CHI CAN sua ham BuildMaps() ben duoi.
    Private Shared ReadOnly Maps As List(Of MapDefinition) = BuildMaps()

    ' Ten hien thi cho ComboBox chon map trong ConnectForm (Form1.MapNames van
    ' dung duoc y het truoc day - chi doi tu mang co dinh sang property tinh
    ' tu Maps de khong bao gio lech voi du lieu layout/spawn thuc te).
    Public Shared ReadOnly Property MapNames As String()
        Get
            Dim names(Maps.Count - 1) As String
            For i As Integer = 0 To Maps.Count - 1
                names(i) = Maps(i).Name
            Next
            Return names
        End Get
    End Property

    Private Shared Function BuildMaps() As List(Of MapDefinition)
        Dim list As New List(Of MapDefinition)

        list.Add(New MapDefinition With {
            .Name = "Me Cung Co (map goc)",
            .Layout = Layout_MeCungCo(),
            .Torches = Torches_MeCungCo(),
            .Spawn = New PointF(1.5F, 1.5F),
            .FogDistance = 12.0
        })

        list.Add(New MapDefinition With {
            .Name = "Rung Mo",
            .Layout = Layout_RungMo(),
            .Torches = Torches_RungMo(),
            .Spawn = New PointF(1.5F, 1.5F),
            .FogDistance = 12.0
        })

        list.Add(New MapDefinition With {
            .Name = "Hang Da Reu",
            .Layout = Layout_HangDaReu(),
            .Torches = Torches_HangDaReu(),
            .Spawn = New PointF(1.5F, 1.5F),
            .FogDistance = 12.0
        })

        ' FogDistance 40.0: nhin xa gan sat duong cheo ban do 32x32 (~45.3) - thay 26 cu, mo rong tam nhin
        list.Add(New MapDefinition With {
            .Name = "Canh Dong Rong (ngoai troi)",
            .Layout = Layout_CanhDongRong(),
            .Torches = Torches_CanhDongRong(),
            .Spawn = New PointF(1.5F, 1.5F),
            .FogDistance = 40.0
        })

        Return list
    End Function

    ' Goi 1 lan luc chon map (Sub New, hoac khi Client nhan WELCOME bao map that cua
    ' Host khac voi map dang dung). Gan lai toan bo du lieu phu thuoc map: mapData,
    ' torchLights, vi tri spawn cua CHINH MINH, roi tinh lai trang tri (SpawnDecorations
    ' dung Random seed CO DINH + mapData hien tai nen ket qua giong het nhau tren moi may
    ' mien la cung mapData - xem ghi chu o SpawnDecorations trong GameWorld.vb).
    Private Sub ApplyMapSelection(idx As Integer)
        If idx < 0 OrElse idx >= Maps.Count Then idx = 0
        currentMapIndex = idx
        Dim def As MapDefinition = Maps(idx)
        mapData = def.Layout
        torchLights = def.Torches
        mapFogDist = def.FogDistance

        playerX = def.Spawn.X
        playerY = def.Spawn.Y
        playerAngle = 0.3
        playerZ = 0.0 : crouchAmount = 0.0 : zVelocity = 0.0 : isJumping = False

        SpawnDecorations()
    End Sub

    ' ---- Map 0/1/2: Me Cung Co, Rung Mo, Hang Da Reu - sinh me cung TU DONG bang
    ' thuat toan recursive backtracker, lap day trong 32x32 (truoc day chi la mang
    ' 16x16 goc dem them tuong o nua duoi/nua phai cho du 32x32, nen khu vuc choi
    ' thuc te rat nho). Moi map dung 1 SEED CO DINH rieng (xem GenerateMazeLayout /
    ' GenerateMazeTorches o cuoi file) nen ket qua sinh ra GIONG HET NHAU moi lan
    ' chay - khong bi doi map ngau nhien giua cac lan mo game.
    Private Shared Function Layout_MeCungCo() As Integer(,)
        Return GenerateMazeLayout(1001)
    End Function

    Private Shared Function Torches_MeCungCo() As TorchLight()
        Return GenerateMazeTorches(1001)
    End Function

    ' ---- Map 1: Rung Mo ----
    Private Shared Function Layout_RungMo() As Integer(,)
        Return GenerateMazeLayout(2002)
    End Function

    Private Shared Function Torches_RungMo() As TorchLight()
        Return GenerateMazeTorches(2002)
    End Function

    ' ---- Map 2: Hang Da Reu ----
    Private Shared Function Layout_HangDaReu() As Integer(,)
        Return GenerateMazeLayout(3003)
    End Function

    Private Shared Function Torches_HangDaReu() As TorchLight()
        Return GenerateMazeTorches(3003)
    End Function

    ' ---- Map 3: Canh Dong Rong - khong gian mo 32x32, vien rung thua bao quanh,
    '      cay/kien hang/go dat rai rac thay vi hanh lang chat hep - lay cam hung
    '      tu cac map ngoai troi kieu Perfect World/PUBG/Free Fire, nhung van la
    '      engine raycasting o vuong (khong co terrain cao do that, khong co
    '      phuong tien/vong bo sinh ton). ----
    Private Shared Function Layout_CanhDongRong() As Integer(,)
        Return New Integer(,) {
                    {11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 3, 5, 7, 5, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 7, 0, 0, 0, 7, 0, 0, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 3, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 5, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 3, 3, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 0, 0, 0, 0, 0, 3, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 6, 0, 0, 0, 0, 0, 0, 0, 4, 0, 0, 0, 0, 0, 0, 7, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10},
                    {8, 0, 0, 0, 0, 0, 7, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 7, 0, 0, 7, 0, 0, 0, 10},
                    {9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9}
        }
    End Function

    Private Shared Function Torches_CanhDongRong() As TorchLight()
        ' Ngoai troi ban ngay: khong dung den duoc, anh sang la fog nen co dinh
        ' (mau suong xanh xam nhat da khai bao san trong Form1.vb).
        Return New TorchLight() {}
    End Function

    ' =====================================================================
    '  SINH ME CUNG TU DONG (dung cho Map 0/1/2 ben tren) - thuat toan
    '  "recursive backtracker" chay tren luoi o logic (MAP_W-1)\2 x (MAP_H-1)\2,
    '  moi o logic chiem 1 vi tri le (1,3,5,...) trong grid 32x32, tuong nam
    '  giua 2 o (vi tri chan). Ket qua la 1 me cung "cay" (chi 1 duong duy nhat
    '  giua 2 diem bat ky), sau do PHA BOT ~10% tuong con giua 2 o san de tao
    '  vong lap (do choi bot bi dan vao ngo cut, giong cach cac map cu duoc ve
    '  tay truoc day). Cuoi cung rai rac vat can (3=kien hang nhay qua, 4=khe
    '  chui cui qua, 5/6=buc thap/cao di xuyen) tren cac o san.
    '  QUAN TRONG: dung SEED CO DINH (Random(seed)) nen ket qua GIONG HET NHAU
    '  moi lan chay game - khong bi doi map ngau nhien giua cac lan mo lai.
    ' =====================================================================
    Private Shared Function GenerateMazeLayout(seed As Integer) As Integer(,)
        Dim grid(MAP_H - 1, MAP_W - 1) As Integer
        For y As Integer = 0 To MAP_H - 1
            For x As Integer = 0 To MAP_W - 1
                grid(y, x) = 7
            Next
        Next

        Dim rows As Integer = (MAP_H - 1) \ 2
        Dim cols As Integer = (MAP_W - 1) \ 2
        Dim visited(rows - 1, cols - 1) As Boolean
        Dim rnd As New Random(seed)

        Dim dr() As Integer = {-1, 1, 0, 0}
        Dim dc() As Integer = {0, 0, -1, 1}

        Dim stack As New Stack(Of Point)
        visited(0, 0) = True
        grid(1, 1) = 0
        stack.Push(New Point(0, 0)) ' Point.X = cot logic, Point.Y = hang logic

        While stack.Count > 0
            Dim cur As Point = stack.Peek()
            Dim options As New List(Of Integer)
            For i As Integer = 0 To 3
                Dim nr As Integer = cur.Y + dr(i)
                Dim nc As Integer = cur.X + dc(i)
                If nr >= 0 AndAlso nr < rows AndAlso nc >= 0 AndAlso nc < cols AndAlso Not visited(nr, nc) Then
                    options.Add(i)
                End If
            Next
            If options.Count > 0 Then
                Dim pick As Integer = options(rnd.Next(options.Count))
                Dim nr As Integer = cur.Y + dr(pick)
                Dim nc As Integer = cur.X + dc(pick)
                grid(cur.Y * 2 + 1 + dr(pick), cur.X * 2 + 1 + dc(pick)) = 0 ' pha tuong giua 2 o
                grid(nr * 2 + 1, nc * 2 + 1) = 0
                visited(nr, nc) = True
                stack.Push(New Point(nc, nr))
            Else
                stack.Pop()
            End If
        End While

        ' Pha bot ~10% tuong con lai giua 2 o san de tao vong lap
        Const braidChance As Double = 0.1
        For y As Integer = 1 To MAP_H - 2
            For x As Integer = 1 To MAP_W - 2
                If grid(y, x) = 7 Then
                    Dim betweenH As Boolean = (y Mod 2 = 1) AndAlso (x Mod 2 = 0) AndAlso grid(y, x - 1) = 0 AndAlso grid(y, x + 1) = 0
                    Dim betweenV As Boolean = (x Mod 2 = 1) AndAlso (y Mod 2 = 0) AndAlso grid(y - 1, x) = 0 AndAlso grid(y + 1, x) = 0
                    If (betweenH OrElse betweenV) AndAlso rnd.NextDouble() < braidChance Then
                        grid(y, x) = 0
                    End If
                End If
            Next
        Next

        ' Rai rac vat can tren o san (tru vung gan spawn (1,1) de khong ket loi ra)
        Dim floorCells As New List(Of Point)
        For y As Integer = 1 To MAP_H - 2
            For x As Integer = 1 To MAP_W - 2
                If grid(y, x) = 0 AndAlso Not (x <= 2 AndAlso y <= 2) Then floorCells.Add(New Point(x, y))
            Next
        Next
        Dim decorTypes() As Integer = {3, 4, 5, 6}
        Dim decorCount As Integer = floorCells.Count \ 35
        For i As Integer = 1 To decorCount
            If floorCells.Count = 0 Then Exit For
            Dim idx As Integer = rnd.Next(floorCells.Count)
            Dim p As Point = floorCells(idx)
            floorCells.RemoveAt(idx)
            grid(p.Y, p.X) = decorTypes(rnd.Next(decorTypes.Length))
        Next

        Return grid
    End Function

    ' Rai duoc trong cac hanh lang cua me cung sinh tu Layout tuong ung (CUNG SEED
    ' nen luon khop dung vi tri o san). So luong ti le theo dien tich san, giu
    ' khoang cach toi thieu giua cac den de anh sang trai deu khap me cung.
    Private Shared Function GenerateMazeTorches(seed As Integer) As TorchLight()
        Dim grid As Integer(,) = GenerateMazeLayout(seed)
        Dim rnd As New Random(seed * 7 + 13)

        Dim floorCells As New List(Of Point)
        For y As Integer = 1 To MAP_H - 2
            For x As Integer = 1 To MAP_W - 2
                If grid(y, x) = 0 Then floorCells.Add(New Point(x, y))
            Next
        Next
        If floorCells.Count = 0 Then Return New TorchLight() {}

        Dim targetCount As Integer = Math.Max(6, floorCells.Count \ 45)
        Dim result As New List(Of TorchLight)
        Dim attempts As Integer = 0
        While result.Count < targetCount AndAlso attempts < targetCount * 25
            attempts += 1
            Dim p As Point = floorCells(rnd.Next(floorCells.Count))
            Dim tooClose As Boolean = False
            For Each t As TorchLight In result
                If Math.Abs(t.X - (p.X + 0.5)) < 3.0 AndAlso Math.Abs(t.Y - (p.Y + 0.5)) < 3.0 Then
                    tooClose = True
                    Exit For
                End If
            Next
            If Not tooClose Then
                result.Add(New TorchLight With {
                    .X = p.X + 0.5,
                    .Y = p.Y + 0.5,
                    .Radius = 3.5 + rnd.NextDouble() * 1.5,
                    .FlickerSeed = rnd.NextDouble() * 6.0
                })
            End If
        End While
        Return result.ToArray()
    End Function

End Class
