# User Stories - EduHub

**US-01 · Sinh viên tham gia CLB**
1. Thông tin hợp lệ → gửi yêu cầu → được thêm vào CLB.
2. Email sai hoặc đã là thành viên → gửi yêu cầu → bị từ chối.

**US-02 · Sinh viên đăng ký sự kiện**
1. Còn chỗ → đăng ký → tạo phiếu Pending.
2. Hết chỗ hoặc đã đăng ký → đăng ký → bị từ chối.

**US-03 · Sinh viên check-in**
1. Phiếu Confirmed → check-in → ghi nhận thời gian.
2. Phiếu chưa xác nhận hoặc đã check-in → check-in → bị từ chối.

**US-04 · Ban CLB tạo sự kiện**
1. Tiêu đề và sức chứa hợp lệ → tạo → sự kiện gắn với CLB.
2. Sức chứa ≤ 0 → tạo → báo lỗi.

**US-05 · Ban CLB xem báo cáo**
1. Có đăng ký → xem → hiện số đăng ký, số check-in và danh sách.
2. Chưa có đăng ký → xem → hiện 0.

**US-06 · Admin tạo CLB**
1. Có tên và mô tả → tạo → CLB được lưu.
2. Thiếu tên hoặc mô tả → tạo → báo lỗi.
