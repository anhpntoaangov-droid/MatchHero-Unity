# Match Hero - bản mới / nguyên bản
Game match-3 + đối kháng 2 phe theo lượt (tựa game gốc tham khảo lối chơi "Loạn 12 Sứ Quân").
Được viết lại hoàn toàn với nội dung, tên và mỹ thuật nguyên bản — không sao chép asset của game gốc.

## Yêu cầu
- Unity 2022.3 LTS (bản dùng được để build Android)
- Module Android Build Support (SDK, JDK, NDK) đã cài trong Unity Hub

## Cách tạo project Unity (làm 1 lần)
Thư mục này chỉ chứa mã nguồn C# (Assets/Scripts). Để build APK, cần môi trường project Unity:
1. Unity Hub → New Project → chọn template **2D (Built-in Render Pipeline)** → đặt tên, tạo project.
2. Copy toàn bộ thư mục `Assets/Scripts` (từ đây) vào thư mục `Assets` của project vừa tạo.
3. Trong project: tạo một Scene trống (File → New Scene → Save as `Main`).
4. Trong Scene, tạo một **GameObject trống** (GameObject → Create Empty), đặt tên `GameManager`, rồi **Attach** component `MatchHero.UI.GameManager` (Add Component → gõ "GameManager").
5. Bấm **Play** để chơi trên Editor.

## Build APK Android
1. File → Build Settings → switch nền tảng **Android** → Add Open Scenes (thêm scene `Main`).
2. Player Settings: đặt ứng dụng tên, package name (Settings output tên game).
3. Bấm **Build** — chọn nơi lưu file `.apk`.

## Tệp code
- `Assets/Scripts/Core/MatchGrid.cs` : lưới match-3 (swap, phát hiện bộ, xoá + rơi).
- `Assets/Scripts/Core/BattleEngine.cs` : engine trận đấu (HP, lương thực, năng lượng, lên cấp).
- `Assets/Scripts/Data/` : loại ô + cấu hình cân bằng (GameSettings).
- `Assets/Scripts/UI/GameManager.cs` : điều khiển nhập liệu + dựng giao diện uGUI Full HD.

## Ghi chú
- Giao diện dùng **uGUI + CanvasScaler (reference 1920×1080, Full HD)**, sprite sinh runtime bằng code (phẳng/hình học, tông cartoon/2D) — không cần file ảnh hay kéo thả trong editor. Chạy ngay chỉ với 1 GameObject gắn script.
- Muốn chuyển sang mỹ thuật nghệ thuật cao hơn: bỏ ảnh vào `Assets/Sprites` với tên chuẩn rồi chỉnh hàm `TileVisuals` để map sprite — nền tảng đã sẵn (Image + icon overlay).
- `Tools/CompileCheck` : project .NET tạm để kiểm tra cú pháp/logic bằng `dotnet run` — không nằm trong build Unity.