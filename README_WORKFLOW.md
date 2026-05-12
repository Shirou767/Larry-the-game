# 🎮 Hướng dẫn Workflow cho Team (Unity + Git)

Chào anh em! Để dự án chạy mượt mà và không bị "banh" code Unity, chúng ta sẽ tuân thủ workflow dưới đây.

---

## 1. Trước khi bắt đầu làm (Mỗi ngày)
Luôn cập nhật code mới nhất từ nhánh `dev` về máy mình:

```bash
# Chuyển về nhánh dev
git checkout dev

# Lấy code mới nhất
git pull origin dev
```

## 2. Làm việc trên nhánh riêng của mình
Tuyệt đối **KHÔNG** code trực tiếp trên `main` hay `dev`. Hãy chuyển sang nhánh feature đã được tạo sẵn cho bạn:

*   **Bình:** `git checkout feature/binh-fps-controller`
*   **Lộc:** `git checkout feature/loc-ui-dialogue`
*   **Tâm:** `git checkout feature/tam-alley-environment`
*   **Bảo:** `git checkout feature/bao-game-design-doc`

> [!TIP]
> Nếu bạn muốn tạo thêm nhánh mới cho task nhỏ hơn: `git checkout -b feature/ten-cua-ban-ten-task`

## 3. Quy trình Đẩy code (Push) lên GitHub
Sau khi làm xong một phần việc hoặc cuối ngày, hãy thực hiện các bước sau:

```bash
# 1. Kiểm tra các file đã thay đổi
git status

# 2. Add các file muốn push (dấu chấm là add tất cả)
git add .

# 3. Commit kèm nội dung (viết ngắn gọn việc đã làm)
git commit -m "Mô tả việc bạn đã làm (VD: Thêm script di chuyển)"

# 4. Push lên nhánh của bạn trên GitHub
git push origin [ten-nhanh-cua-ban]
```
*(Ví dụ: `git push origin feature/binh-fps-controller`)*

## 4. Tạo Pull Request (PR) để Merge vào `dev`
Sau khi push xong, bạn lên GitHub:
1.  Vào repo **Don't Let Evil Larry Lick Your Toes**.
2.  Nhấn nút **"Compare & pull request"** hiện lên ở đầu trang.
3.  Chọn base là `dev`, compare là nhánh của bạn.
4.  Gửi PR và đợi Bảo hoặc Bình review rồi mới merge.

---

## ⚠️ QUY TẮC VÀNG (Cực quan trọng với Unity)

1.  **KHÔNG sửa cùng một Scene (.unity) cùng lúc:**
    *   Nếu Tâm đang sửa `MainScene`, người khác tuyệt đối không đụng vào file đó.
    *   Nên báo lên nhóm: "Tâm đang giữ Scene Main nhé" để mọi người tránh.
2.  **Sử dụng Prefabs:**
    *   Chia nhỏ mọi thứ thành Prefab. Thay vì sửa trực tiếp trong Scene, hãy sửa trong file Prefab. Điều này giúp giảm thiểu xung đột file Scene.
3.  **Lưu ý về .meta files:**
    *   Khi add/commit, luôn để ý các file `.meta`. Tuyệt đối không xóa hoặc bỏ qua chúng, nếu không Unity sẽ bị mất link asset.
4.  **Luôn Pull trước khi Push:**
    *   Để tránh xung đột, hãy pull `dev` về nhánh của mình thường xuyên.

---

**Cố lên anh em! Làm đúng workflow là 50% thắng lợi rồi! 🚀**
