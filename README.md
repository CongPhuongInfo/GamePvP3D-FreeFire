# GamePvP3D_HaiNam — Free Fire Style (bản test)

Game bắn súng sinh tồn 3D góc nhìn thứ nhất kiểu raycasting (giống
Wolfenstein 3D đời đầu), lấy cảm hứng **Free Fire/PUBG thu nhỏ**: nhặt
súng/đồ trên bản đồ, đấu súng PvP, vòng bo (safe zone) thu hẹp dần, ai
sống sót cuối cùng thắng. Toàn bộ phần render là GDI+ thuần (không dùng
DirectX/OpenGL/thư viện ngoài), biên dịch trực tiếp bằng `vbc.exe`,
không cần Visual Studio.

**Lưu ý quan trọng**: đây vẫn là **bản test/demo**, không phải sản phẩm
hoàn chỉnh. Chế độ Solo (1 mình) dùng để thử nghiệm nhanh, PvP tối đa
4 người (1 Host + 3 Client) qua LAN.

## Đã đổi những gì so với bản game "nhặt nấm" cũ

- Nấm (`MushroomItem`) vẫn còn trong code (dùng cho hệ điểm/lên cấp cũ)
  nhưng trọng tâm gameplay giờ là **vũ khí + sinh tồn**, không còn xoay
  quanh việc gom nấm nữa.
- Chế độ chơi chuyển từ "arena hồi sinh vô hạn" sang **Battle Royale
  thật sự**: hết máu là bị loại vĩnh viễn (`ProcessElimination`), không
  tự `RESPAWN` như bản PvP cũ.
- Có thêm **vòng bo thu hẹp dần theo thời gian**, đứng ngoài vòng bị
  trừ máu tăng dần theo từng đợt.
- Vũ khí giờ có **5 khẩu súng bắn đạn tức thời (hitscan)** kiểu
  Free Fire, thay vì chỉ có cận chiến (dao/kiếm) và cung tên (bay chậm,
  kéo-nhả) như trước.

## Vũ khí hiện có (`InitItemCatalog` trong `GameCombat.vb`)

| Vũ khí | Sát thương | Tầm bắn | Kiểu bắn | Ghi chú |
|---|---|---|---|---|
| Dao găm | 15 | 0.9 ô (cận chiến) | Vung theo hình nón hướng nhìn | Cooldown 0.35s |
| Kiếm | 30 | 1.15 ô (cận chiến) | Vung theo hình nón hướng nhìn | Cooldown 0.6s |
| Cung | 22 (x2 nếu kéo hết cỡ) | Mũi tên bay, hết tầm sau 3s | Giữ chuột để kéo dây, nhả để bắn | Kéo tối đa 1.1s, càng kéo lâu càng mạnh + bay nhanh |
| Súng lục (pistol) | 18 | 14 ô | Hitscan, bắn từng phát | Cooldown 0.32s |
| Tiểu liên (SMG) | 9/viên | 10 ô | Hitscan, **full-auto** (giữ chuột bắn liên tục) | Cooldown 0.09s giữa các viên |
| Súng trường (rifle) | 19 | 22 ô | Hitscan, full-auto | Cooldown 0.14s |
| Súng hoa cải (shotgun) | 13/viên x 6 viên | 6 ô | Hitscan, bắn 1 chùm 6 viên tán xạ rộng | Cooldown 0.9s, không full-auto |
| Súng bắn tỉa (sniper) | 75 | 40 ô | Hitscan, độ chính xác gần tuyệt đối | Cooldown 1.5s, không full-auto |
| Bình thuốc | Hồi 40 máu | - | Tiêu hao khi dùng | Cooldown 0.3s |

Cơ chế bắn súng (`FireHitscanWeapon` trong `GameCombat.vb`):
- Bắn trúng ngay lập tức trong tầm và trong "hình nón ngắm" hẹp
  (`GUN_HIT_CONE_RAD` ~2.9°, đòi hỏi ngắm thật sự, khác với cận chiến
  dễ trúng hơn nhiều).
- Có kiểm tra **tường chắn** giữa 2 người chơi (`HasWallBetween`) —
  không bắn xuyên tường được.
- Súng hoa cải bắn nhiều viên cùng lúc (`PelletCount`), mỗi viên lệch
  hướng ngẫu nhiên theo `BulletSpreadRad` riêng.
- Giữ chuột trái với vũ khí `FullAuto = True` (SMG, súng trường) sẽ tự
  bắn liên tục cho tới khi nhả chuột (`isFiringGun`).
- **Không có hệ thống đạn/nạp đạn (ammo/reload)** — súng chỉ giới hạn
  bằng cooldown giữa các phát, bắn "vô hạn đạn".
- Có hiệu ứng loe đầu nòng (muzzle flash) và vệt đạn (tracer), thuần
  hình ảnh, không ảnh hưởng logic trúng/trượt (`GameWeaponFx.vb`).

Súng và cận chiến/cung dùng chung 5 ô hotbar (phím 1-5), bấm số vừa
trang bị vừa dùng ngay (giữ nguyên hành vi cũ).

## Battle Royale — vòng bo & loại người chơi (`GameBattleRoyale.vb`)

- Vòng an toàn co dần qua **5 đợt** định sẵn, mỗi đợt có thời gian chờ
  rồi thời gian thu hẹp riêng; sát thương/giây khi đứng ngoài vòng tăng
  dần từ 2 lên 15 ở đợt cuối.
- Mỗi máy (Host/Client/Solo) tự tính trạng thái vòng bo dựa trên
  `matchStartTime` cục bộ của riêng nó — **không đồng bộ vòng bo qua
  mạng**, chấp nhận lệch vài giây giữa các máy (đủ dùng cho phòng LAN
  nhỏ, chưa chính xác tuyệt đối).
- Hết máu (do súng/cận chiến/vòng bo) → bị loại vĩnh viễn, không hồi
  sinh (`ProcessElimination`), khác hẳn bản PvP "arena" gốc.
- Điều kiện thắng: chỉ Host mới phân xử (`CheckBattleRoyaleWinner`) —
  khi chỉ còn ≤ 1 người sống trong số những người từng vào phòng thì
  công bố người thắng qua `WIN|slot`. Chế độ Solo (chưa từng có đối
  thủ vào phòng) thì không có khái niệm "thắng", chỉ có "sống sót".

## Bản đồ

4 bản đồ hiện có (`GameMaps.vb`), chọn được ở màn hình kết nối
(`ConnectForm.vb`):

| Tên | Đặc điểm |
|---|---|
| Mê Cung Cổ (map gốc) | Mê cung tường đá/tường đá tím trong nhà, có bục nhảy qua/khe chui qua để test trục Z |
| Rừng Mờ | Dùng texture rừng thật (`Assets/Forest/`): vách đá nứt, bờ suối, cây, bụi rậm |
| Hang Đá Rêu | Hang động, tường rêu |
| Cánh Đồng Rộng (ngoài trời) | Không gian mở 32x32, viền rừng thưa bao quanh, tầm nhìn xa hơn |

Loại ô bản đồ hiện tại: `0` đất trống, `1`/`2` tường đá thường/tím,
`3` kiện hàng thấp (nhảy qua), `4` khe chui (ngồi qua), `5`/`6` bục/tầng
cao đi lên được (không cần nhảy), `7` thân cây (đi vòng quanh được),
`10` vách nứt, `11` bờ suối (dùng texture Forest thật).

## Nhân vật & hoạt ảnh người chơi khác

- 4 skin nhân vật, mỗi skin có hoạt ảnh nhún khi đi/thở khi đứng yên/đổi
  frame sải chân, tư thế ngồi và nhảy riêng theo 3 hướng (front/side/back).
- Có bộ ảnh "đang cầm vũ khí" riêng cho **dao găm, kiếm, cung**
  (`character_holding_{dagger,sword,bow}_{front,side,back}_N.png`).
- **Code đã hỗ trợ sprite cầm súng, nhưng ảnh thật thì CHƯA CÓ** (đang
  chờ generate). Từ bản này, **mỗi khẩu súng có 1 bộ pose riêng**
  (không dùng chung 1 pose "gun" như trước nữa) — Pistol là vũ khí 1
  tay (giống dao/kiếm), Rifle/SMG/Shotgun/Sniper là vũ khí 2 tay (có
  thêm tay đỡ nòng). Đang làm trước **Rifle** và **Pistol**, 3 khẩu
  còn lại (SMG/Shotgun/Sniper) sẽ dùng chung cấu trúc Rifle sau. Thiếu
  ảnh khẩu nào thì khẩu đó tự fallback về tư thế tay không, không
  crash. **Đã có badge tạm thời**: khi chưa có sprite cầm súng thật,
  người chơi khác cầm súng sẽ hiện 1 icon súng nhỏ cạnh người (tái
  dùng icon có sẵn trong `Assets/Items/`) để vẫn phân biệt được đang
  cầm súng gì. Prompt tạo ảnh (theo từng khẩu, tách riêng Rifle/Pistol,
  kèm hướng dẫn nhân bản cho 3 khẩu còn lại) đã có sẵn trong
  `Assets/GUN_HOLDING_PROMPTS.md`.
- Icon vật phẩm cho cả 5 khẩu súng + muzzle flash đã có sẵn trong
  `Assets/Items/` (`pistol.png`, `smg.png`, `rifle.png`, `shotgun.png`,
  `sniper.png`, `muzzleflash.png`).

## Điều khiển

| Phím / Chuột | Chức năng |
|---|---|
| W/A/S/D hoặc mũi tên | Di chuyển / đi ngang (strafe) |
| Di chuột | Xoay camera (mouse-look, khóa con trỏ) |
| Chuột trái (súng) | Bắn ngay; giữ chuột = bắn liên tục nếu súng full-auto (SMG/rifle) |
| Chuột trái (cung) | Giữ để kéo dây, nhả để bắn |
| Chuột trái (dao/kiếm) | Vung cận chiến |
| Chuột trái (bình thuốc) | Uống hồi máu |
| Chuột phải | Nhảy |
| Ctrl / C (giữ) | Ngồi xuống |
| Phím 1-5 | Trang bị ô hotbar tương ứng (đồng thời dùng luôn) |
| Del | Vứt vật phẩm đang cầm ra ngoài |
| ESC | Thoát game |

## Cấu trúc thư mục và code

```
GamePvP3D-HaiNam/
├── src/            <- toàn bộ mã nguồn .vb, sửa code thì vào đây
│   ├── Form1.vb            (lõi: fields, constructor, entry point)
│   ├── GameInput.vb         (bàn phím/chuột, di chuyển, va chạm, bấm bắn)
│   ├── GameCombat.vb        (vũ khí cận chiến/cung/súng, sát thương, inventory)
│   ├── GameWeaponFx.vb      (hiệu ứng loe đầu nòng + vệt đạn - thuần hình ảnh)
│   ├── GameBattleRoyale.vb  (vòng bo, loại người chơi, điều kiện thắng)
│   ├── GameHub.vb           (đồng bộ mạng Host/Client)
│   ├── GameAssets.vb        (nạp texture/sprite)
│   ├── GameWorld.vb         (vòng lặp game, spawn nấm/item)
│   ├── GameMaps.vb          (định nghĩa 4 bản đồ)
│   ├── GameRender.vb        (engine raycasting + vẽ sprite)
│   ├── GameHud.vb           (HUD, viewmodel tay cầm, minimap)
│   ├── ConnectForm.vb       (form chọn Solo/Host/Join + chọn map)
│   ├── GameModels.vb        (định nghĩa class dữ liệu, gồm cờ IsHitscan/FullAuto/PelletCount)
│   ├── NetworkHub.vb        (mạng: phía Host)
│   └── NetworkPeer.vb       (mạng: phía Client)
├── Assets/         <- texture/sprite gốc, KHÔNG động chạm, chỉ đọc
│   ├── Characters/  (4 skin, nhiều tư thế/hướng, ảnh cầm dao/kiếm/cung)
│   ├── Hands/       (viewmodel tay cầm góc nhìn thứ nhất)
│   ├── Items/       (icon vật phẩm, gồm 5 khẩu súng + muzzleflash)
│   ├── Forest/      (texture rừng: vách đá, bờ suối, cây, bụi)
│   ├── Textures/, Sprites/, Sky/  (texture tường/sàn, nấm/cỏ/hoa, bầu trời)
├── bin/            <- KẾT QUẢ BUILD, tự động sinh ra, xóa được, build.bat tạo lại
│   ├── GamePvP3D_HaiNam.exe
│   └── Assets/
├── build.bat
└── README.md
```

Dùng kỹ thuật **Partial Class** của VB.NET (`Partial Public Class Form1`
trong nhiều file `.vb` gộp lại thành đúng 1 class duy nhất) — sửa vũ
khí/combat thì mở `GameCombat.vb`, sửa vòng bo/luật thắng thì mở
`GameBattleRoyale.vb`, sửa hiệu ứng bắn thì mở `GameWeaponFx.vb`, không
cần đụng các phần khác.

## Build

Chạy `build.bat` ở thư mục gốc (yêu cầu đã cài .NET Framework 4.x,
script tự dò tìm `vbc.exe` trong `Framework64` hoặc `Framework`). Script
sẽ biên dịch toàn bộ file `.vb` trong `src\`, xuất `bin\GamePvP3D_HaiNam.exe`,
và tự động copy `Assets\` vào `bin\Assets\`. Build xong chỉ cần mở
`bin\GamePvP3D_HaiNam.exe` là chơi được ngay.

## Mạng (giao thức PvP, phân cách bằng "|")

Kiểu ngôi sao (star-topology): Host chạy `NetworkHub` (tối đa 3 khách),
Client chạy `NetworkPeer` kết nối vào Host. Host luôn là nguồn dữ liệu
gốc (authoritative) cho HP, nhặt đồ, và loại người chơi.

| Message | Chiều | Ý nghĩa |
|---|---|---|
| `POS\|slot\|x\|y\|angle\|z\|crouch` | 2 chiều | Vị trí + tư thế 1 người chơi (kèm ngầm `HeldItemId` để vẽ đúng vũ khí đang cầm) |
| `ATKREQ\|attacker\|target\|dmg` | Client → Host | Xin xử lý 1 đòn đánh (cận chiến/súng/cung) |
| `SHOOTREQ` / `ARROW` | 2 chiều | Đồng bộ vị trí mũi tên cung đang bay |
| `DMG\|slot\|newHp\|attacker` | Host → tất cả | Báo HP mới sau khi trúng đòn |
| `HPSELF\|slot\|hp` | 2 chiều | Tự báo HP (uống thuốc, tự trừ máu do vòng bo) |
| `ELIM\|slot` | Host → tất cả | 1 người bị loại khỏi trận (không hồi sinh) |
| `ELIMREQ\|slot` | Client → Host | Client tự dự đoán bị loại (do vòng bo), xin Host xác nhận |
| `WIN\|slot` | Host → tất cả | Công bố người thắng trận Battle Royale |
| `PICKREQ` / `PICKOK` / `MSYNC` | 2 chiều | Nhặt nấm (hệ thống điểm cũ, vẫn còn hoạt động song song) |
| `ITEMDROPREQ` / `ITEMSYNC` | 2 chiều | Vứt/đồng bộ vật phẩm nằm ngoài thế giới |
| `WELCOME\|slot\|...` | Host → khách mới | Giao slot + trạng thái hiện có của phòng |
| `LEAVE\|slot` | Host → tất cả | 1 người rời phòng |

## Việc còn thiếu / có thể làm tiếp

- **Ảnh sprite cầm súng** (code đã sẵn sàng, xem mục trên) — cần generate
  20 ảnh theo `Assets/GUN_HOLDING_PROMPTS.md` rồi thả vào đúng thư mục
  `Assets/Characters/` và `Assets/Hands/`, không cần sửa code gì thêm.
- Hệ thống đạn/nạp đạn (hiện súng bắn vô hạn, chỉ giới hạn bằng cooldown).
- Đồng bộ vòng bo qua mạng cho chính xác tuyệt đối giữa các máy (hiện
  mỗi máy tự tính cục bộ theo đồng hồ riêng).

(Súng rải ngẫu nhiên trên bản đồ đã có sẵn — `SpawnWorldItems` trong
`GameWorld.vb` chọn ngẫu nhiên từ toàn bộ `itemCatalogKeys`, bao gồm cả
5 khẩu súng, nên không cần làm thêm phần này.)
