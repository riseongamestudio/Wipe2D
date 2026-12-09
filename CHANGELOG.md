# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.wipe2d` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [2.0.2] - 2026-12-09

- Dev cài Utils tối thiểu 5.1.3 và Serializables 3.0.1; heading lịch sử xác nhận bản đã phát hành.

## [2.0.1] - 2026-12-07

### 2.0.1

- Dev cài dependency tối thiểu đã kiểm cùng pack: `com.riseon.utils` 5.1.1, `com.riseon.serializables` 3.0.0.
- Người bảo trì giữ `.meta` của tooling ngoài Git theo PackageTemplate; metadata của asset trong package vẫn được theo dõi.

## [2.0.0] - 2026-12-03

### Sửa

- Người bảo trì dùng cùng revision tooling cho launcher, lint và release; validator kiểm meta/GUID ở gốc plugin `.androidlib`.

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Đổi

- Người nâng package cần Utils 3.0.0 và Serializables 2.0.0. Xem CHANGELOG của hai
  dependency nếu project có gọi API Utils hoặc dùng attribute Serializables đã bỏ.
- `WipeInitState` thành internal; code consumer bỏ tham chiếu trực tiếp tới enum
  này và cấu hình Init State trong Inspector. Giá trị serialize Visible = 0,
  Hidden = 1 và field `initState` giữ nguyên, không cần sửa scene/prefab.

### Sửa

- Target kiểm GPU readback và định dạng trước khi khởi tạo; lỗi đọc baseline dừng
  khởi tạo, còn alpha rỗng có cảnh báo riêng. Callback lỗi giải phóng pending và
  báo dừng đo tiến độ, không tự thử lại.
- Callback của mask cũ không kéo Progress khỏi trạng thái cuối sau fade hoặc Clear.
- Target và clip dùng mesh/UV của sprite để giữ đúng alpha khi atlas trim, tight
  packing hoặc rotation. Shader target ánh xạ UV bằng affine; texture alpha riêng
  được giải phóng cùng target và chịu giới hạn Max Mask Size.
- Tắt WiperDrag hoặc GameObject giữa drag kết thúc nét và giải phóng pointer.
  Camera perspective và orthographic đều chiếu ray lên mặt phẳng XY tại Z của cọ.
- Đồng bộ chính tả field trạng thái ngưỡng; sửa tài liệu hook, ô Mask, shader prefab,
  lớp mở rộng và giới hạn atlas/uGUI theo code.

## [1.1.2] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.utils` 1.0.18,
  `com.riseon.serializables` 1.0.5.

## [1.1.1] - 2026-11-20

### Đổi

- Inspector của `WipeTarget` vẽ các nhóm field bằng `[SectionGroup]` của `com.riseon.utils`, cùng
  thanh và khung với trang settings của mọi pack RiseOn. Cần `com.riseon.utils` 1.0.15.

## [1.1.0] - 2026-10-29

### Thêm

- `IWiper.Radius`: bán kính cọ theo world, để hiệu ứng đi theo cọ khớp vùng cọ phủ.

## [1.0.2] - 2026-09-25

### Sửa

- Pack tự dùng Odin nên có assembly `RiseOn.Wipe2D.Requirements` của riêng nó: thiếu Odin Inspector,
  hoặc thiếu define `ODIN_INSPECTOR` ở nền tảng đang chọn, thì báo một lỗi nói rõ pack này cần Odin.

## [1.0.1] - 2026-09-25

### Sửa

- Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`: thiếu Odin thì chúng
  được bỏ qua, và lỗi giải thích nằm ở `RiseOn.Utils.Requirements`.
- Phụ thuộc tối thiểu `com.riseon.utils` 1.0.1.
- Phụ thuộc tối thiểu `com.riseon.serializables` 1.0.1.

## [1.0.0] - 2026-09-23

### Thêm

- `WipeTargetSprite`, `WipeTargetImage`: target bị lau, mask trên GPU, tiến độ, ngưỡng hoàn tất, hỗ trợ `SpriteMask` / `Mask`.
- `Wiper`, `WiperDrag`: cọ Erase / Reveal, kéo bằng ngón tay.
- `WipeTargetProviderRef`: chọn target cho wiper.