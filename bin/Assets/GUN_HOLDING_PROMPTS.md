# Prompt tạo sprite CẦM SÚNG - GamePvP3D-FreeFire

Code đã hỗ trợ **mỗi khẩu súng 1 bộ ảnh riêng** (không còn dùng chung 1 pose
`"gun"` như bản trước) - xem `src\GameAssets.vb` (`LoadCharacterHoldingTextures`,
`LoadHandTextures`) và `src\GameHud.vb` (`DrawViewmodel`). Thiếu ảnh khẩu nào
thì khẩu đó tự fallback về tư thế tay không / badge icon nhỏ, không crash -
nên làm xong khẩu nào là khẩu đó có hiệu lực ngay, không cần đủ cả 5 khẩu.

Theo yêu cầu, làm **Rifle** và **Pistol** trước. Rifle là súng 2 tay (đại
diện cho SMG/Shotgun/Sniper sau này - xem hướng dẫn nhân bản ở cuối), Pistol
là súng 1 tay (dáng cầm gọn hơn hẳn, không có tay đỡ).

Đích lưu:
- Ảnh nhân vật (người chơi khác nhìn thấy): `Assets\Characters\`
- Ảnh tay (góc nhìn thứ nhất của chính mình): `Assets\Hands\`

---

# PHẦN A - RIFLE (súng trường, cầm 2 tay)

## A1. Sprite nhân vật cầm rifle (12 ảnh: front/side/back x slot 0-3)

Tư thế: súng đưa ngang trước ngực, tay phải (thuận) nắm báng súng gần cò,
tay trái đỡ dưới ốp lót nòng, nòng súng hướng thẳng ra trước mặt (front) hoặc
theo đúng hướng nhìn (side/back).

### Slot 0 (xanh dương)

**File cần tạo: `character_holding_rifle_front_0.png`**

Image 1 = `Assets\Characters\character_0.png`, Image 2 = `Assets\Items\rifle.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the rifle asset to insert.

Do NOT create a new character. Do NOT change the face, hair, clothing, or
camera angle. Do NOT change canvas size. Do NOT add a second character.

The character in Image 1 is front-facing with both hands relaxed at the
sides. Keep everything about Image 1 unchanged - skin tone, deep-blue leather
straps and bracers, tribal outfit, hairstyle, lighting, proportions, and
painted fantasy art style - except for BOTH hands and forearms.

Insert the rifle from Image 2 held with BOTH hands raised in front of the
character's chest, in a natural ready/aiming stance: the right hand (viewer's
left) gripping the rear grip near the trigger, the left hand (viewer's right)
supporting the barrel/foregrip further forward. The rifle should point
straight forward, roughly horizontal, held close to the body. Modify ONLY the
hands, forearms, and elbow angles enough to create this natural two-handed
grip. Keep the rest of the body, torso, legs, and stance exactly as in
Image 1.

Fit the rifle to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the rifle seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**File cần tạo: `character_holding_rifle_side_0.png`**

Image 1 = `Assets\Characters\character_0_side.png`, Image 2 = `Assets\Items\rifle.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the rifle asset to insert.

CRITICAL - CAMERA ANGLE: Image 1 shows the character in a STRICT 90-degree
side profile, facing to the right. The character's nose, chest, and toes all
point toward the RIGHT edge of the canvas. You are viewing them exactly from
the side - NOT from the front, NOT from a 3/4 angle, NOT from behind. This
exact camera angle is the single most important thing to preserve.

Do NOT create a new character. Do NOT change the pose, body, face, hair, or
clothing. Do NOT rotate the character toward the viewer. Do NOT turn the
side profile into a front-facing or 3/4 view. Do NOT mirror or flip the
character. Do NOT change canvas size. Do NOT add a second character.

Keep everything about Image 1 pixel-identical - skin tone, deep-blue leather
straps and bracers, tribal outfit, hairstyle, silhouette outline, head
direction, spine angle, lighting, proportions, and painted fantasy art style
- except for both arms/hands, which are currently empty at the sides.

Insert the rifle from Image 2 held with both hands raised in front of the
character, pointed forward in the same direction the character is facing
(to the right), stock tucked near the shoulder/chest, in a natural
ready-to-fire side-profile stance. Modify ONLY the arms, forearms, and hands
enough to create this grip. Do not modify any other part of the body or the
camera framing.

If you are unsure whether your output still matches this exact 90-degree
side angle, prioritize NOT rotating the character at all over making the
weapon grip look perfect.

Fit the rifle to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the rifle seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**File cần tạo: `character_holding_rifle_back_0.png`**

Image 1 = `Assets\Characters\character_0_back.png`, Image 2 = `Assets\Items\rifle.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the rifle asset to insert.

Do NOT create a new character. Do NOT change the pose, body, hair, or
clothing. Do NOT change the camera angle or canvas size. Do NOT add a second
character.

The character in Image 1 is shown from behind with both hands relaxed at
the sides. Keep everything about Image 1 unchanged - skin tone, deep-blue
leather straps and bracers, tribal outfit, hairstyle, lighting, proportions,
and painted fantasy art style - except for both hands/forearms.

Insert the rifle from Image 2 held with both hands raised in front of the
character's body (mostly hidden behind the torso from this back view, with
the elbows and forearms visible pointing forward/outward on both sides),
consistent with a two-handed aiming stance seen from behind. Modify ONLY the
arms/hands enough to create this grip. Keep the rest of the body exactly as
in Image 1.

Fit the rifle to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the rifle seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**Slot 1 (đỏ/crimson), Slot 2 (xanh lá/forest green), Slot 3 (vàng cam/amber)**:
lặp lại đúng 3 prompt trên, đổi `character_0...` thành `character_1/2/3...`,
đổi `deep-blue` thành `crimson-red`/`forest green`/`amber orange`, đổi tên
file xuất ra thành `character_holding_rifle_front/side/back_1/2/3.png`.

## A2. Ảnh tay cầm rifle - góc nhìn thứ nhất (8 ảnh: grip + support x slot 0-3)

Dùng `hand_open_N.png` làm ảnh gốc. Rifle cần **2 ảnh tay riêng biệt**:

- `hand_holding_rifle_N.png` - tay PHẢI (bóp cò), vẽ theo khung tay TRÁI
  (code tự lật gương sang tay phải).
- `hand_holding_rifle_support_N.png` - tay TRÁI (đỡ nòng/ốp lót), dùng
  trực tiếp không lật.

### `hand_holding_rifle_0.png` (tay bóp cò) - Image 1 = `hand_open_0.png`, Image 2 = `Assets\Items\rifle.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the rifle asset to insert.

Do NOT create a new hand.
Do NOT generate a different pose.
Do NOT mirror the hand.
Do NOT replace the hand.
Do NOT convert it into a right hand.
Do NOT add a second hand.

The existing LEFT hand in Image 1 is the ONLY hand allowed in the final image.

Keep the forearm, wrist, leather bracer, straps, skin tone, proportions,
first-person game viewmodel perspective, lighting, and fantasy painted
texture exactly as they appear in Image 1.

Insert the rear grip (the part near the trigger) of the rifle from Image 2
into the existing LEFT hand, as if this hand is gripping the trigger area of
the gun. Modify ONLY the fingers, thumb, and wrist enough to create a natural
trigger-hand grip around the grip/trigger guard area. Keep the rest of the
hand unchanged. Only a portion of the rifle (the grip and rear receiver area)
needs to be visible near the hand - the barrel can extend off-frame.

Fit the rifle grip to the hand.
Do NOT fit the hand to the rifle.

Position the rifle so it points forward and slightly to the right, in a
natural first-person combat stance, large and close to the camera like a
modern FPS game weapon viewmodel. Do NOT change the canvas to portrait or
square - keep the exact same landscape canvas dimensions and aspect ratio as
Image 1, and keep the hand at the same position within the frame.

Blend the rifle seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

### `hand_holding_rifle_support_0.png` (tay đỡ nòng) - Image 1 = `hand_open_0.png`, Image 2 = `Assets\Items\rifle.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the rifle asset to insert.

Do NOT create a new hand.
Do NOT generate a different pose.
Do NOT mirror the hand.
Do NOT replace the hand.
Do NOT add a second hand.

The existing LEFT hand in Image 1 is the ONLY hand allowed in the final image.

Keep the forearm, wrist, leather bracer, straps, skin tone, proportions,
first-person game viewmodel perspective, lighting, and fantasy painted
texture exactly as they appear in Image 1.

Insert the barrel/foregrip area of the rifle from Image 2 resting in the
existing LEFT hand's open palm, as if this hand is supporting the gun's
foregrip from underneath (NOT gripping the trigger). Modify ONLY the fingers
and wrist enough to create a natural open-palm support grip cradling the
foregrip from below. Keep the rest of the hand unchanged. Only a portion of
the rifle (the foregrip/barrel area) needs to be visible resting in the
hand - the rest of the gun can extend off-frame in both directions.

Fit the rifle to the hand.
Do NOT fit the hand to the rifle.

Position the rifle so it points forward, in a natural first-person combat
stance, large and close to the camera like a modern FPS game weapon
viewmodel. Do NOT change the canvas to portrait or square - keep the exact
same landscape canvas dimensions and aspect ratio as Image 1, and keep the
hand at the same position within the frame.

Blend the rifle seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**Slot 1, 2, 3**: lặp lại 2 prompt trên, đổi `hand_open_0.png` thành
`hand_open_1/2/3.png`, đổi tên file xuất ra thành
`hand_holding_rifle_1/2/3.png` và `hand_holding_rifle_support_1/2/3.png`.
Không cần đổi mô tả màu vì Image 1 theo slot đã tự mang đúng màu rồi.

---

# PHẦN B - PISTOL (súng lục, cầm 1 tay)

Khác rifle: pistol chỉ cầm bằng **1 TAY PHẢI**, tay trái buông tự nhiên bên
hông (game không dùng tay đỡ cho pistol) - tư thế gọn, gần giống hệt dao/kiếm
nhưng cánh tay đưa thẳng ra trước hơn (aim) thay vì để dọc thân người.

## B1. Sprite nhân vật cầm pistol (12 ảnh: front/side/back x slot 0-3)

### Slot 0 (xanh dương)

**File cần tạo: `character_holding_pistol_front_0.png`**

Image 1 = `Assets\Characters\character_0.png`, Image 2 = `Assets\Items\pistol.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the pistol asset to insert.

Do NOT create a new character. Do NOT change the face, hair, clothing, or
camera angle. Do NOT change canvas size. Do NOT add a second character.

The character in Image 1 is front-facing with both hands relaxed at the
sides. Keep everything about Image 1 unchanged - skin tone, deep-blue leather
straps and bracers, tribal outfit, hairstyle, lighting, proportions, and
painted fantasy art style - except for the RIGHT hand and forearm only. The
LEFT arm and hand must stay exactly as in Image 1, relaxed at the side.

Insert the pistol from Image 2 gripped in the character's RIGHT hand, arm
raised and extended forward at chest height in a natural one-handed aiming
stance, pistol pointing straight forward. Modify ONLY the right hand,
forearm, and elbow angle enough to create this grip and pose. Keep the left
arm, torso, legs, and stance exactly as in Image 1.

Fit the pistol to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the pistol seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**File cần tạo: `character_holding_pistol_side_0.png`**

Image 1 = `Assets\Characters\character_0_side.png`, Image 2 = `Assets\Items\pistol.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the pistol asset to insert.

CRITICAL - CAMERA ANGLE: Image 1 shows the character in a STRICT 90-degree
side profile, facing to the right. The character's nose, chest, and toes all
point toward the RIGHT edge of the canvas. You are viewing them exactly from
the side - NOT from the front, NOT from a 3/4 angle, NOT from behind. This
exact camera angle is the single most important thing to preserve.

Do NOT create a new character. Do NOT change the pose, body, face, hair, or
clothing. Do NOT rotate the character toward the viewer. Do NOT turn the
side profile into a front-facing or 3/4 view. Do NOT mirror or flip the
character. Do NOT change canvas size. Do NOT add a second character.

Keep everything about Image 1 pixel-identical - skin tone, deep-blue leather
straps and bracers, tribal outfit, hairstyle, silhouette outline, head
direction, spine angle, lighting, proportions, and painted fantasy art style
- except for the arm/hand currently facing the viewer (the near arm), which
is empty at the side. The far arm stays hidden/unchanged as in Image 1.

Insert the pistol from Image 2 gripped in the near hand, arm raised and
extended forward in the same direction the character is facing (to the
right), in a natural one-handed aiming side-profile stance. Modify ONLY that
arm/hand enough to create this grip. Do not modify any other part of the
body or the camera framing.

If you are unsure whether your output still matches this exact 90-degree
side angle, prioritize NOT rotating the character at all over making the
weapon grip look perfect.

Fit the pistol to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the pistol seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**File cần tạo: `character_holding_pistol_back_0.png`**

Image 1 = `Assets\Characters\character_0_back.png`, Image 2 = `Assets\Items\pistol.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the pistol asset to insert.

Do NOT create a new character. Do NOT change the pose, body, hair, or
clothing. Do NOT change the camera angle or canvas size. Do NOT add a second
character.

The character in Image 1 is shown from behind with both hands relaxed at
the sides. Keep everything about Image 1 unchanged - skin tone, deep-blue
leather straps and bracers, tribal outfit, hairstyle, lighting, proportions,
and painted fantasy art style - except for the RIGHT hand and forearm only.
The LEFT arm and hand must stay exactly as in Image 1.

Insert the pistol from Image 2 gripped in the character's RIGHT hand, arm
raised and extended forward (mostly hidden behind the torso from this back
view, with the elbow and forearm visible pointing forward), consistent with
a one-handed aiming stance seen from behind. Modify ONLY the right arm/hand
enough to create this grip. Keep the rest of the body exactly as in Image 1.

Fit the pistol to the character at a scale proportional to the character's
body size in Image 1 - do NOT make the weapon oversized. Do NOT change the
canvas dimensions or the character's position within the frame.

Blend the pistol seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**Slot 1, 2, 3**: lặp lại như Phần A1, đổi ảnh gốc + màu + tên file thành
`character_holding_pistol_front/side/back_1/2/3.png`.

## B2. Ảnh tay cầm pistol - góc nhìn thứ nhất (4 ảnh: 1 tay x slot 0-3)

Pistol chỉ cần **1 ảnh tay** (không có support) - `hand_holding_pistol_N.png`,
vẽ theo khung tay TRÁI, code tự lật gương sang tay phải, giống hệt dao/kiếm.

### `hand_holding_pistol_0.png` - Image 1 = `hand_open_0.png`, Image 2 = `Assets\Items\pistol.png`

```
Edit Image 1 only.

Image 1 is the BASE image and must remain the final image.
Image 2 is the pistol asset to insert.

Do NOT create a new hand.
Do NOT generate a different pose.
Do NOT mirror the hand.
Do NOT replace the hand.
Do NOT convert it into a right hand.
Do NOT add a second hand.

The existing LEFT hand in Image 1 is the ONLY hand allowed in the final image.

Keep the forearm, wrist, leather bracer, straps, skin tone, proportions,
first-person game viewmodel perspective, lighting, and fantasy painted
texture exactly as they appear in Image 1.

Insert the pistol from Image 2 gripped firmly in the existing LEFT hand, as
if this hand is holding the pistol's grip with a finger on the trigger.
Modify ONLY the fingers, thumb, and wrist enough to create a natural pistol
grip. Keep the rest of the hand unchanged.

Fit the pistol to the hand.
Do NOT fit the hand to the pistol.

Position the pistol so it points forward and slightly to the right, in a
natural first-person combat stance, large and close to the camera like a
modern FPS game weapon viewmodel. Do NOT change the canvas to portrait or
square - keep the exact same landscape canvas dimensions and aspect ratio as
Image 1, and keep the hand at the same position within the frame.

Blend the pistol seamlessly into Image 1 with perfectly matched lighting,
shadows, perspective, texture quality, and fantasy painted style.

The background must be fully transparent (alpha channel), not black, not
white, and not any solid color. Export as a PNG image with a transparent
background.
```

**Slot 1, 2, 3**: lặp lại, đổi `hand_open_0.png` thành `hand_open_1/2/3.png`,
đổi tên file xuất ra thành `hand_holding_pistol_1/2/3.png`.

---

# PHẦN C - Làm sau: SMG / SHOTGUN / SNIPER

Cả 3 khẩu còn lại đều là vũ khí **2 tay**, dùng lại **y hệt** cấu trúc Phần A
(rifle) - không cần đọc lại từ đầu, chỉ cần:

1. Copy toàn bộ 6 prompt ở mục A1 (character, 3 hướng x đại diện slot 0, rồi
   nhân bản cho slot 1-3) và 2 prompt ở mục A2 (tay grip + support).
2. Đổi Image 2 từ `rifle.png` thành `smg.png` / `shotgun.png` / `sniper.png`
   tương ứng.
3. Đổi mọi chữ "rifle" trong câu lệnh prompt và tên file xuất ra thành
   "smg"/"shotgun"/"sniper" (ví dụ `character_holding_smg_front_0.png`,
   `hand_holding_shotgun_support_2.png`...).
4. Vì shotgun/sniper có hình dáng khác rifle khá nhiều (nòng ngắn+to / nòng
   rất dài+có ống ngắm), có thể cần chỉnh câu "supporting the barrel/foregrip"
   cho hợp hình dáng thật của súng đó, nhưng không bắt buộc - vẫn ra ảnh dùng
   được nếu giữ nguyên.

Không cần sửa code gì thêm - `LoadCharacterHoldingTextures`/`LoadHandTextures`
đã quét sẵn theo danh sách `{"pistol", "smg", "rifle", "shotgun", "sniper"}`,
cứ đúng tên file là tự nhận.

---

## Nếu ảnh bị lỗi

Xem mục "Nếu v2 vẫn lỗi" ở cuối `character_holding_prompts.md` (áp dụng y hệt
cho hướng side ở đây) và mục troubleshooting trong `Hands_PROMPTS.md` (lỗi
lỗ thủng xuyên bàn tay khi chèn vật cầm).
