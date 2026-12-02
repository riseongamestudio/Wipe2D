# Wiper

[← RiseOn.Wipe2D](../../README.md)

## Cách dùng

- Đặt `Wiper` và một provider trên một GameObject riêng làm vật cầm cọ.
- Tự điều khiển cọ từ code: gọi `Move(world)` mỗi frame trong lúc kéo, `EndMove()`
  khi nhấc cọ. Giữa hai lần `Move`, cọ đi thành một đoạn liền, không đứt nét.
- Hiệu ứng đi theo cọ (bọt, tia nước…) đọc `IWiper.Radius` để khớp vùng cọ phủ:
  khoảng cách theo world từ đường đi của cọ tới mép ngoài nét lau.
- Kéo bằng ngón tay: thêm `WiperDrag`.
  - Trong scene: cần một Collider2D trên vật và raycaster 2D trên camera.
  - Trong canvas: cần một Graphic bật Raycast Target.
  - Camera orthographic và perspective đều chiếu con trỏ lên mặt phẳng XY tại Z
    của cọ. Chọn camera có ray cắt mặt phẳng này; nếu ray song song hoặc hướng ra
    xa mặt phẳng, pack báo lỗi phép chiếu.
  - Cọ giữ một pointer từ lúc nhấn đến lúc nhả. Tắt driver hoặc GameObject giữa
    nét sẽ kết thúc nét và giải phóng pointer; lần bật lại nhận được ngón tay mới.
  - Người viết driver riêng có thể override `PointerToWorld`; khi override
    `OnDisable`, gọi base để kết thúc nét và giải phóng pointer.

## Không có hit test, và đó là chủ ý

`Wiper.Move` gọi `Stroke` lên **mọi** target mà provider đưa ra, không kiểm cọ có đè
lên target hay không. Nét nằm ngoài mask bị loại ngay bằng một phép so AABB trong
`WipeMask.Stroke`, rẻ hơn bất kỳ raycast hay `OverlapPoint` nào. Vì thế target không
cần collider và wiper không cần biết gì về physics.

Muốn "chỉ lau cái đang chạm" thì viết một [provider](../Provider/README.md), đừng
thêm hit test vào wiper.
