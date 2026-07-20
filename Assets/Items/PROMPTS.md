# Prompt tạo icon vật phẩm - GamePvP3D-HaiNam

Tổng hợp prompt đã dùng để tạo 5 icon vật phẩm hiện có trong `Assets\Items\`.
Giữ lại để tạo thêm vật phẩm mới hoặc tạo lại ảnh lỗi thì có sẵn khung mà sửa.

## Quy ước đặt tên file (khớp với `InitItemCatalog()` trong `Form1.vb`)

| File | Item Id | Dùng cho |
|---|---|---|
| `dagger.png` | `dagger` | Dao găm (Weapon, cận chiến) |
| `sword.png` | `sword` | Kiếm (Weapon, cận chiến) |
| `bow.png` | `bow` | Cung (Weapon, tầm xa) |
| `potion.png` | `potion` | Bình thuốc (Consumable) |
| `arrow.png` | - | Mũi tên bay (Projectile khi bắn cung, không phải icon inventory) |

Khung sườn chung: *"game item icon"*, phong cách tranh vẽ game fantasy (painted fantasy
game texture style), ánh sáng viền ấm, góc nhìn hơi chéo từ trên xuống (slight top-down
angle), nền trong suốt hoàn toàn, không bóng đổ, bố cục căn giữa, chỉ 1 vật phẩm duy nhất.

---

### `dagger.png` — Dao găm
```
Game item icon of a single dagger, short curved blade with worn leather-wrapped
handle, painted fantasy game texture style, warm rim lighting, viewed from a
slight top-down angle, centered composition, isolated on a fully transparent
background, no other objects, no text, no watermark, no shadow cast on ground,
single item only
```

### `sword.png` — Kiếm
```
Game item icon of a single longsword, straight steel blade with simple crossguard
and leather-wrapped grip, painted fantasy game texture style, warm rim lighting,
viewed from a slight top-down angle, centered composition, isolated on a fully
transparent background, no other objects, no text, no watermark, no shadow cast
on ground, single item only
```

### `potion.png` — Bình thuốc
```
Game item icon of a single glass potion bottle filled with glowing red healing
liquid, cork stopper, small bubbles inside, painted fantasy game texture style,
warm rim lighting, viewed from a slight top-down angle, centered composition,
isolated on a fully transparent background, no other objects, no text, no
watermark, no shadow cast on ground, single item only
```

### `bow.png` — Cung
```
Game item icon of a single wooden recurve bow with a taut bowstring, carved wood
grain detail, painted fantasy game texture style, warm rim lighting, viewed from
a slight top-down angle, centered composition, isolated on a fully transparent
background, no other objects, no text, no watermark, no shadow cast on ground,
single item only
```

### `arrow.png` — Mũi tên (ảnh gốc vẽ ngang, đầu nhọn bên phải)
```
Game item icon of a single arrow lying horizontal, pointing right, sharp
metallic arrowhead (diamond-shaped steel tip) on the right end, straight
wooden shaft with carved wood grain detail in the middle, fletching of
three fanned feathers on the left tail end, painted fantasy game texture
style, warm rim lighting, viewed from a slight top-down angle, centered
composition, isolated on a fully transparent background, no other objects,
no text, no watermark, no shadow cast on ground, single item only
```

**Lưu ý về `arrow.png`**: Form1.vb load ảnh này với quy ước đầu nhọn quay bên PHẢI
(xem comment dòng ~164 `Assets\Items\arrow.png`), code sẽ tự xoay ảnh theo hướng bay
thực tế khi bắn - nếu generate lại mà đầu mũi tên quay sai hướng (trái thay vì phải)
thì mũi tên bay trong game sẽ bị lộn ngược.

---

## Ghi chú khi nâng cấp sau này

- Muốn thêm vật phẩm mới (vd rìu, khiên, thuốc độc...): viết prompt theo đúng khung trên,
  đặt tên file mới, rồi thêm 1 dòng `AddCatalogItem(New ItemDefinition() With {...})` trong
  `InitItemCatalog()` (`Form1.vb`) trỏ `.IconFileName` tới file đó.
- Vật phẩm tầm xa (`IsRanged = True` như cung) cần thêm cả ảnh projectile bay riêng (như
  `arrow.png`) nếu muốn hình ảnh khi bay khác với icon trong túi đồ.
- Muốn nhân vật cầm đúng vũ khí đang trang bị khi người khác nhìn thấy (thay vì luôn tay
  không như hiện tại) thì đây là nâng cấp lớn hơn, xem ghi chú cuối file
  `Assets\Characters\PROMPTS.md`.

---

## Bản Battle Royale: 5 icon súng (pistol/smg/rifle/shotgun/sniper)

Khac voi 5 icon fantasy o tren (painted fantasy style), 5 icon sung nay CO CHU DICH
dung phong cach REALISTIC/3D render (nhu icon vu khi trong PUBG Mobile/Free Fire) de
tao doi lap ro rang voi vu khi can chien fantasy con lai - hop ly vi day la ban BR
(chuyen sang "sung dan" hien dai), khong can dong bo phong cach voi dao/kiem/cung.

Quy uoc huong dat sung (DE DONG BO CA 5 KHAU VOI NHAU): sung nam CHEO GOC ~45 do, NONG
SUNG chi ve phia TREN-PHAI, BANG SUNG/TAY CAM o phia DUOI-TRAI.

| File | Item Id | Sung |
|---|---|---|
| `pistol.png` | `pistol` | Sung luc (Glock 17) |
| `smg.png` | `smg` | Tieu lien (MP5) |
| `rifle.png` | `rifle` | Sung truong (M4A1) |
| `shotgun.png` | `shotgun` | Sung hoa cai (Remington 870) |
| `sniper.png` | `sniper` | Sung ban tia (AWM) |

Khung sườn chung (dien [TEN SUNG] va [VI DU] theo bang duoi):
```
A realistic 3D render of a [TEN SUNG], like [VI DU], weapon oriented
diagonally pointing from lower-left to upper-right, muzzle facing toward
the upper-right corner, grip/stock in the lower-left, consistent 45-degree
angle, photorealistic weapon design with detailed metal texture, matte
black and dark gunmetal finish with subtle scratches and wear, realistic
lighting with soft studio shadow beneath it, rendered like a modern mobile
FPS game weapon icon, centered composition with padding, transparent
background, square 1:1 icon, no text, no watermark, no hands
```

- `pistol.png`: `[TEN SUNG]` = "a realistic semi-automatic pistol", `[VI DU]` = "a Glock 17"
- `smg.png`: `[TEN SUNG]` = "a realistic tactical submachine gun with a folding stock", `[VI DU]` = "an MP5"
- `rifle.png`: `[TEN SUNG]` = "a realistic modern assault rifle with a magazine and red dot sight", `[VI DU]` = "an M4A1"
- `shotgun.png`: `[TEN SUNG]` = "a realistic pump-action combat shotgun" (doi "detailed metal texture" thanh "detailed metal and wood texture"), `[VI DU]` = "a Remington 870"
- `sniper.png`: `[TEN SUNG]` = "a realistic bolt-action sniper rifle with a long scope", `[VI DU]` = "an AWM"

Sau khi tao anh: cat theo bbox alpha that (KHONG threshold mau trang thu cong - anh AI
tao ra da co san alpha trong suot dung, threshold mau trang se an nham cac vung sang/
highlight kim loai o giua vu khi), resize giu ti le vao khung 128x128 co le (~8px moi
canh), dan giua canvas RGBA 128x128 trong suot.

---

## Hieu ung loe dau nong (muzzle flash) - dung chung cho ca 5 khau sung

File: `muzzleflash.png` - KHONG BAT BUOC (Form1.vb tu load qua TryLoadBitmap, thieu
file thi tu ve hieu ung thay the bang GDI+, game van chay binh thuong). Chi 1 anh
dung chung cho ca 5 khau (khong can rieng tung khau) vi tia lua dau nong trong deu
giong nhau du sung khac nhau. Xem GameWeaponFx.vb (TriggerMuzzleFlash/DrawWeaponFx).

```
Game item icon of a single muzzle flash, bright yellow-orange gunfire burst
with sharp star-shaped light rays radiating outward, small wisps of gray
smoke around the edges, painted fantasy game texture style, viewed from a
slight top-down angle, centered composition, isolated on a fully transparent
background, no gun visible, no other objects, no text, no watermark, single
effect only
```

Luu thanh `muzzleflash.png`, cat/resize giong cac icon khac (128x128, RGBA, canh giua).
