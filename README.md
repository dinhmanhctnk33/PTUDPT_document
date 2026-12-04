# Tổng hợp Kiến thức & Câu lệnh Cisco Packet Tracer (Công nghệ Mạng LAN — Bài 1 đến Bài 4 & Nâng cao)

Tài liệu hệ thống hóa toàn bộ kiến thức cốt lõi, câu lệnh Cisco IOS và các kỹ thuật mở rộng chuyên sâu cho học phần **Công nghệ Mạng LAN** (từ **Bài 1** đến **Bài 4**, kèm phần mở rộng liên VLAN và chuyển mạch đa Switch), phục vụ học tập, ôn thi và thực hành trên **Cisco Packet Tracer**.

---

## Mục lục
- [1. Bài 1: Tổng quan Mạng LAN, Hạ tầng Vật lý & Làm quen Cisco Packet Tracer](#1-bài-1-tổng-quan-mạng-lan-hạ-tầng-vật-lý--làm-quen-cisco-packet-tracer)
  - [1.1. Kiến trúc mạng LAN, Mô hình OSI / TCP-IP & Miền đụng độ / Quảng bá](#11-kiến-trúc-mạng-lan-mô-hình-osi--tcp-ip--miền-đụng-độ--quảng-bá)
  - [1.2. Phương tiện truyền dẫn, Chuẩn bấm cáp & Lựa chọn cáp trong Packet Tracer](#12-phương-tiện-truyền-dẫn-chuẩn-bấm-cáp--lựa-chọn-cáp-trong-packet-tracer)
  - [1.3. Phân cấp chế độ Cisco IOS CLI & Lệnh cấu hình/kiểm tra nền tảng](#13-phân-cấp-chế-độ-cisco-ios-cli--lệnh-cấu-hìnhkiểm-tra-nền-tảng)
- [2. Bài 2: Tìm hiểu & Cấu hình Switch (Cơ bản đến Chuyên sâu)](#2-bài-2-tìm-hiểu--cấu-hình-switch-cơ-bản-đến-chuyên-sâu)
  - [2.1. Nguyên lý hoạt động & Bảng địa chỉ MAC (CAM Table)](#21-nguyên-lý-hoạt-động--bảng-địa-chỉ-mac-cam-table)
  - [2.2. Phương pháp chuyển mạch & Bộ đệm (Buffer)](#22-phương-pháp-chuyển-mạch--bộ-đệm-buffer)
  - [2.3. Thiết kế mạng LAN phân cấp 3 tầng](#23-thiết-kế-mạng-lan-phân-cấp-3-tầng)
  - [2.4. Cấu hình quản trị cơ bản, Khôi phục mật khẩu Switch & Sao lưu TFTP](#24-cấu-hình-quản-trị-cơ-bản-khôi-phục-mật-khẩu-switch--sao-lưu-tftp)
- [3. Bài 3: Mạng LAN ảo (VLAN)](#3-bài-3-mạng-lan-ảo-vlan)
  - [3.1. Nguyên lý hoạt động & Quy tắc ánh xạ IP](#31-nguyên-lý-hoạt-động--quy-tắc-ánh-xạ-ip)
  - [3.2. Phân loại VLAN & Dải VLAN ID](#32-phân-loại-vlan--dải-vlan-id)
  - [3.3. VLAN đầu cuối vs. VLAN theo địa lý & Chia địa chỉ VLSM](#33-vlan-đầu-cuối-vs-vlan-theo-địa-lý--chia-địa-chỉ-vlsm)
  - [3.4. Cấu hình, Lưu, Xóa & Kiểm tra VLAN](#34-cấu-hình-lưu-xóa--kiểm-tra-vlan)
- [4. Bài 4: Cấu hình MAC tĩnh & Cổng bảo mật (Port Security)](#4-bài-4-cấu-hình-mac-tĩnh--cổng-bảo-mật-port-security)
  - [4.1. Bối cảnh phần cứng & Quản lý bản ghi MAC động / tĩnh](#41-bối-cảnh-phần-cứng--quản-lý-bản-ghi-mac-động--tĩnh)
  - [4.2. Nguyên lý Port Security & Phân loại Secure MAC](#42-nguyên-lý-port-security--phân-loại-secure-mac)
  - [4.3. Các chế độ xử lý vi phạm (Violation Modes)](#43-các-chế-độ-xử-lý-vi-phạm-violation-modes)
  - [4.4. Cấu hình chi tiết, Kiểm tra & Khôi phục cổng err-disabled](#44-cấu-hình-chi-tiết-kiểm-tra--khôi-phục-cổng-err-disabled)
- [5. Nội dung Chuyên sâu Mở rộng (Trunking, Inter-VLAN & Đa Switch)](#5-nội-dung-chuyên-sâu-mở-rộng-trunking-inter-vlan--đa-switch)
  - [5.1. IEEE 802.1Q Tagging, Native VLAN & Allowed VLAN](#51-ieee-8021q-tagging-native-vlan--allowed-vlan)
  - [5.2. Định tuyến liên VLAN (Inter-VLAN Routing) & DHCP Relay](#52-định-tuyến-liên-vlan-inter-vlan-routing--dhcp-relay)
  - [5.3. DTP, VTP, STP & Xác thực 802.1X trong mạng chuyển mạch](#53-dtp-vtp-stp--xác-thực-8021x-trong-mạng-chuyển-mạch)
- [6. Quy trình Xử lý Sự cố Nhanh (Troubleshooting Checklist)](#6-quy-trình-xử-lý-sự-cố-nhanh-troubleshooting-checklist)
- [7. Ghi chú Thực hành Cá nhân & Nguồn Tham chiếu](#7-ghi-chú-thực-hành-cá-nhân--nguồn-tham-chiếu)

---

## 1. Bài 1: Tổng quan Mạng LAN, Hạ tầng Vật lý & Làm quen Cisco Packet Tracer

### 1.1. Kiến trúc mạng LAN, Mô hình OSI / TCP-IP & Miền đụng độ / Quảng bá

- **Mạng LAN (Local Area Network):** Mạng cục bộ kết nối các thiết bị đầu cuối trong phạm vi địa lý hẹp (văn phòng, tòa nhà, khuôn viên trường học) với tốc độ cao, độ trễ thấp và quản trị tập trung.
- **Ánh xạ thiết bị theo mô hình phân tầng:**
  - **Lớp 1 (Physical):** Cáp đồng xoắn đôi (UTP/STP), cáp quang (Single-mode/Multi-mode), Repeater, Hub — truyền tải tín hiệu bit vật lý.
  - **Lớp 2 (Data Link — Ethernet IEEE 802.3):** Switch Layer 2, Card mạng (NIC) — đóng gói frame, định danh và chuyển mạch dựa trên địa chỉ **MAC (48-bit)**.
  - **Lớp 3 (Network — IPv4/IPv6):** Router, Switch Layer 3 — định danh logic bằng địa chỉ **IP** và định tuyến gói tin giữa các mạng con khác nhau.
- **So sánh Miền đụng độ (Collision Domain) và Miền quảng bá (Broadcast Domain):**

| Thiết bị | Số Collision Domain | Số Broadcast Domain | Đặc điểm hoạt động |
| :--- | :--- | :--- | :--- |
| **Hub** | 1 (dùng chung toàn bộ cổng) | 1 | Bán song công (Half-duplex), dễ xảy ra xung đột |
| **Switch Layer 2** | Mỗi cổng là 1 Collision Domain | 1 (mặc định, khi chưa chia VLAN) | Song công (Full-duplex), chuyển tiếp theo bảng MAC |
| **Router** | Mỗi cổng là 1 Collision Domain | Mỗi cổng là 1 Broadcast Domain | Chặn broadcast Layer 2, định tuyến gói tin Layer 3 |

### 1.2. Phương tiện truyền dẫn, Chuẩn bấm cáp & Lựa chọn cáp trong Packet Tracer

- **Chuẩn đấu nối cáp xoắn đôi T568A và T568B:**
  - **T568B (phổ biến nhất):** Trắng Cam – Cam – Trắng Xanh lá – Xanh dương – Trắng Xanh dương – Xanh lá – Trắng Nâu – Nâu.
  - **T568A:** Trắng Xanh lá – Xanh lá – Trắng Cam – Xanh dương – Trắng Xanh dương – Cam – Trắng Nâu – Nâu.
- **Quy tắc chọn cáp trong Cisco Packet Tracer:**
  - **Cáp thẳng (Copper Straight-Through — 2 đầu cùng chuẩn B):** Nối hai thiết bị **khác nhóm lớp** (`PC ↔ Switch`, `Switch ↔ Router`, `Server ↔ Switch`).
  - **Cáp chéo (Copper Cross-Over — 1 đầu A, 1 đầu B):** Nối hai thiết bị **cùng nhóm lớp** (`Switch ↔ Switch`, `Router ↔ Router`, `PC ↔ PC`, `PC ↔ Router`). *(Thiết bị đời mới hỗ trợ Auto-MDIX tự đảo cực nhưng khi làm lab với dòng cũ vẫn nên chọn đúng chuẩn cáp).*
  - **Cáp Console (màu xanh nhạt):** Nối từ cổng **RS-232** của PC tới cổng **Console** của Router/Switch để cấu hình trực tiếp ban đầu (qua Terminal: `9600 bps, 8 data bits, None parity, 1 stop bit, None flow control`).

### 1.3. Phân cấp chế độ Cisco IOS CLI & Lệnh cấu hình/kiểm tra nền tảng

| Lệnh chuyển chế độ | Chế độ hiện tại | Chế độ đích | Ý nghĩa |
| :--- | :--- | :--- | :--- |
| `enable` | `>` (User EXEC) | `#` (Privileged EXEC) | Vào chế độ đặc quyền để xem cấu hình/kiểm tra |
| `disable` | `#` | `>` | Quay về chế độ người dùng thông thường |
| `configure terminal` (`conf t`) | `#` | `(config)#` | Vào chế độ cấu hình toàn cục |
| `interface <tên_cổng>` | `(config)#` | `(config-if)#` | Vào cấu hình một cổng vật lý hoặc giao diện ảo |
| `line console 0` / `line vty 0 4` | `(config)#` | `(config-line)#` | Vào cấu hình đường truy cập Console / từ xa |
| `exit` | Chế độ con | Lùi 1 cấp | Thoát khỏi chế độ hiện tại |
| `end` hoặc `Ctrl + Z` | Bất kỳ chế độ cấu hình nào | `#` | Quay thẳng về Privileged EXEC |

> **Phím tắt CLI hữu ích:** Nhấn `Tab` để hoàn tất lệnh tự động, gõ `?` để tra cứu cú pháp/tham số, và dùng `Ctrl + Shift + 6` để hủy lệnh `ping` hoặc `traceroute` đang treo.

```ios
! Cấu hình cơ bản trên Router/Switch
hostname R1
no ip domain-lookup
enable secret cisco123
service password-encryption
banner motd # Authorized Access Only! #

! Gán IP cho cổng Router và kích hoạt cổng
interface g0/0
 description Link to LAN Switch
 ip address 192.168.1.1 255.255.255.0
 no shutdown
exit

! Định tuyến tĩnh cơ bản (khi kiểm tra thông mạng nhiều phân đoạn)
ip route 10.0.0.0 255.255.255.0 192.168.1.2
ip route 0.0.0.0 0.0.0.0 192.168.1.2

! Các lệnh kiểm tra cơ bản trong Bài 1 (trên CLI & PC Command Prompt)
show version                     ! Xem phiên bản IOS, model phần cứng, uptime
show ip interface brief          ! Xem danh sách cổng, IP và trạng thái up/up
show running-config              ! Xem cấu hình đang chạy trên RAM
show cdp neighbors               ! Xem thiết bị Cisco láng giềng kết nối trực tiếp
ping 192.168.1.10                ! Kiểm tra thông mạng ICMP
traceroute 192.168.1.10          ! Theo dõi đường đi qua từng chặng (trên PC dùng: tracert)
```

---

## 2. Bài 2: Tìm hiểu & Cấu hình Switch (Cơ bản đến Chuyên sâu)

### 2.1. Nguyên lý hoạt động & Bảng địa chỉ MAC (CAM Table)

- **Bảng CAM (Content Addressable Memory):** Lưu liên kết giữa địa chỉ MAC, VLAN và cổng chuyển tiếp. Khi tra cứu frame đích, Switch xét **đồng thời địa chỉ MAC và VLAN**; cùng một địa chỉ MAC ở hai VLAN khác nhau là hai ngữ cảnh chuyển tiếp độc lập.
- **Bốn trường cốt lõi** (`show mac address-table`): `VLAN`, `MAC Address`, `Type` (DYNAMIC, STATIC...), và `Ports`.
- **Cơ chế Learning & Forwarding/Filtering:**
  - **Học (Learning):** Khi nhận frame tại một cổng, Switch đọc **Source MAC** và lưu bộ ba `(Source MAC, Port, VLAN)` kèm bộ đếm lão hóa (**aging timer**, mặc định **300 giây**).
  - **Chuyển tiếp / Lọc:** Nếu **Destination MAC** khớp bản ghi trong bảng CAM và khác cổng nhận, Switch gửi unicast ra đúng cổng đó; nếu trùng cổng nhận thì hủy (drop) frame; nếu chưa có trong bảng (Unknown Unicast) hoặc là Broadcast/Multicast: **Flood** ra toàn bộ cổng khác trong cùng VLAN (trừ cổng nhận và cổng bị STP chặn).
- **MAC Flapping:** Nếu cùng một địa chỉ MAC xuất hiện luân phiên trên hai cổng khác nhau liên tục, mạng đang gặp vòng lặp Layer 2 (loop).

```ios
show mac address-table
show mac address-table aging-time
clear mac address-table dynamic
```

### 2.2. Phương pháp chuyển mạch & Bộ đệm (Buffer)

| Phương pháp | Cơ chế xử lý | Độ trễ | Kiểm tra lỗi FCS | Ứng dụng điển hình |
| :--- | :--- | :--- | :--- | :--- |
| **Store-and-Forward** | Nhận toàn bộ frame, kiểm tra FCS trước khi gửi | Cao hơn (tùy kích thước frame) | Có | Chuẩn mặc định trên Switch doanh nghiệp, hỗ trợ tốt QoS & cổng khác tốc độ |
| **Cut-Through** | Đọc 6 byte MAC đích rồi chuyển tiếp ngay | Cực thấp | Không | Trung tâm dữ liệu yêu cầu độ trễ siêu thấp |
| **Fragment-Free** | Đọc 64 byte đầu (tránh runt/collision fragment) rồi gửi | Thấp | Một phần | Cân bằng giữa tốc độ và lọc lỗi va chạm |

- **Chuyển mạch bất đối xứng (Asymmetric Switching):** Kết hợp cổng tốc độ khác nhau (ví dụ Access 100 Mbps lên Uplink 1 Gbps) nhờ **bộ đệm (packet buffer)** lưu tạm frame. Khi nghẽn kéo dài làm đầy buffer, Switch sẽ loại bỏ gói tin (tail drop).

### 2.3. Thiết kế mạng LAN phân cấp 3 tầng

1. **Tầng Truy nhập (Access Layer):** Kết nối thiết bị đầu cuối (PC, IP Phone, AP); cấu hình Access port, VLAN, Port Security.
2. **Tầng Phân phối (Distribution Layer):** Gom lưu lượng từ tầng Access, thực hiện Inter-VLAN Routing, áp dụng chính sách ACL và đảm bảo dự phòng.
3. **Tầng Trục chính (Core Layer):** Chuyển mạch tốc độ cao, độ trễ cực thấp kết nối các khối phân phối; tránh đặt ACL phức tạp gây nghẽn.

### 2.4. Cấu hình quản trị cơ bản, Khôi phục mật khẩu Switch & Sao lưu TFTP

**Cấu hình quản trị cơ bản trên Switch (SVI quản lý & Default Gateway):**
```ios
Switch(config)# hostname SW1
Switch(config)# enable secret cisco123
Switch(config)# service password-encryption
Switch(config)# line console 0
Switch(config-line)# password cisco
Switch(config-line)# login
Switch(config-line)# logging synchronous
Switch(config-line)# exit

Switch(config)# line vty 0 15
Switch(config-line)# password cisco
Switch(config-line)# login
Switch(config-line)# exit

Switch(config)# interface vlan 1
Switch(config-if)# ip address 192.168.1.2 255.255.255.0
Switch(config-if)# no shutdown
Switch(config-if)# exit
Switch(config)# ip default-gateway 192.168.1.1
Switch(config)# end
Switch# copy running-config startup-config
```

**Quy trình khôi phục mật khẩu khi quên `enable` / `console`:**
1. Ngắt nguồn Switch, cắm cáp Console, giữ nút **Mode** khi cấp nguồn lại cho tới khi xuất hiện dấu nhắc `switch:`.
2. Khởi tạo Flash và đổi tên file cấu hình:
   ```text
   switch: flash_init
   switch: dir flash:
   switch: rename flash:config.text flash:config.text.old
   switch: boot
   ```
3. Nạp lại cấu hình cũ vào RAM, đặt mật khẩu mới và lưu lại:
   ```ios
   Switch# copy flash:config.text.old system:running-config
   Switch# configure terminal
   Switch(config)# enable secret MatKhauMoi
   Switch(config)# line console 0
   Switch(config-line)# password MatKhauConsoleMoi
   Switch(config-line)# login
   Switch(config-line)# exit
   Switch(config)# copy running-config startup-config
   ```

**Sao lưu và khôi phục cấu hình qua TFTP:**
```ios
Switch# copy running-config tftp:
Switch# copy startup-config tftp:
Switch# copy tftp: running-config
```

---

## 3. Bài 3: Mạng LAN ảo (VLAN)

### 3.1. Nguyên lý hoạt động & Quy tắc ánh xạ IP

- **Miền quảng bá Layer 2:** Mỗi VLAN tạo một không gian broadcast và flooding riêng biệt.
- **Giới hạn của VLAN:** VLAN **không** tự mã hóa lưu lượng và **không** thay thế Router hoặc Firewall. Hai VLAN khác nhau không thể tự giao tiếp ở Layer 2.
- **Quy tắc 1–1 với IPv4:** Thiết kế chuẩn ánh xạ **1 VLAN = 1 Subnet IPv4** để phân tách rõ ranh giới Layer 2 và Layer 3, đơn giản hóa cấp phát IP, Default Gateway và xử lý sự cố.

### 3.2. Phân loại VLAN & Dải VLAN ID

- **Theo chức năng:**
  - **Data VLAN:** Phục vụ lưu lượng người dùng và ứng dụng.
  - **Management VLAN:** Dành riêng cho quản trị thiết bị mạng (SSH, SNMP...).
  - **Default VLAN:** Mặc định trên Cisco Switch là **VLAN 1**.
- **Theo dải số ID:**
  - **Normal Range (`1 – 1005`):** Lưu trong file `flash:vlan.dat`. Các VLAN `1`, `1002 – 1005` được dành sẵn và không thể xóa/đổi tên.
  - **Extended Range (`1006 – 4094`):** Dành cho hạ tầng quy mô lớn.

### 3.3. VLAN đầu cuối vs. VLAN theo địa lý & Chia địa chỉ VLSM

- **VLAN đầu cuối (End-to-End VLAN):** Nhóm người dùng theo phòng ban/chức năng xuyên suốt nhiều tầng/khu vực; linh hoạt khi nhân sự di chuyển nhưng đòi hỏi trunking rộng.
- **VLAN theo địa lý (Geographic VLAN):** Nhóm theo vị trí vật lý (tầng, phòng); dễ kiểm soát cục bộ, giới hạn phạm vi broadcast tốt.
- **Chia địa chỉ bằng VLSM:** Tính toán kích thước subnet sát số lượng host thực tế của từng VLAN để tối ưu không gian IPv4.

### 3.4. Cấu hình, Lưu, Xóa & Kiểm tra VLAN

```ios
Switch> enable
Switch# configure terminal

! Tạo và đặt tên VLAN
Switch(config)# vlan 10
Switch(config-vlan)# name GiaoVu
Switch(config-vlan)# vlan 20
Switch(config-vlan)# name KyThuat
Switch(config-vlan)# exit

! Gán dải cổng vào chế độ Access và VLAN tương ứng
Switch(config)# interface range f0/1 - 5
Switch(config-if-range)# switchport mode access
Switch(config-if-range)# switchport access vlan 10
Switch(config-if-range)# exit

Switch(config)# interface range f0/6 - 10
Switch(config-if-range)# switchport mode access
Switch(config-if-range)# switchport access vlan 20
Switch(config-if-range)# end

! Kiểm tra & Lưu cấu hình
Switch# show vlan brief
Switch# show interfaces f0/1 switchport
Switch# copy running-config startup-config
```

**Xóa VLAN hoặc đưa Switch về trạng thái VLAN sạch:**
```ios
Switch(config)# no vlan 20

! Reset sạch toàn bộ VLAN và cấu hình
Switch# delete flash:vlan.dat
Switch# erase startup-config
Switch# reload
```

---

## 4. Bài 4: Cấu hình MAC tĩnh & Cổng bảo mật (Port Security)

### 4.1. Bối cảnh phần cứng & Quản lý bản ghi MAC động / tĩnh

- **Nền tảng phần cứng & mô phỏng:**
  - Tài liệu lý thuyết tham chiếu dòng **Catalyst 9200/9300** (giao diện `GigabitEthernet1/0/x` hoặc `Gi1/0/x`).
  - Thực hành mô phỏng trên Cisco Packet Tracer sử dụng **Catalyst 2960** (giao diện `FastEthernet0/x`). Khi triển khai thực tế cần đối chiếu đúng tên cổng và tập lệnh của phiên bản IOS / IOS XE tương ứng.
- **Phạm vi kiểm soát:** Port Security kiểm soát truy cập theo địa chỉ MAC ở lớp 2 (chống tấn công tràn bảng MAC — MAC Flooding và cắm thiết bị trái phép), **không thay thế** xác thực người dùng, NAC hay chuẩn `802.1X`.
- **Quản lý MAC động và MAC tĩnh trong bảng CAM:**
  - **MAC động (Dynamic):** Switch tự học từ Source MAC của khung đến, hết hạn sau *aging timer* (300 giây).
  - **MAC tĩnh (Static):** Khai báo thủ công ánh xạ cố định `(MAC, VLAN, Interface)`, không lão hóa theo thời gian thông thường; khi thiết bị đổi cổng cần cập nhật lại cấu hình để tránh sai lệch ngữ cảnh chuyển tiếp.
  ```ios
  ! Khai báo và xóa bản ghi MAC tĩnh trong bảng CAM
  Switch(config)# mac address-table static 0011.2233.4455 vlan 10 interface f0/1
  Switch(config)# no mac address-table static 0011.2233.4455 vlan 10 interface f0/1
  ```

### 4.2. Nguyên lý Port Security & Phân loại Secure MAC

- **Điều kiện hoạt động:** Cấu hình trên cổng truy cập (`switchport mode access`). Port Security kiểm tra **Source MAC** của khung Ethernet đi vào cổng.
- **Điều kiện xảy ra vi phạm (Security Violation):**
  1. Khung đến mang địa chỉ MAC nguồn không nằm trong danh sách được phép của cổng, **hoặc**
  2. Số lượng địa chỉ MAC học/cấu hình vượt quá giới hạn tối đa (`maximum`) cho phép trên cổng.
- **Thông số mặc định trên Cisco IOS / IOS XE:**
  - Trạng thái Port Security: **Disabled** (chỉ kích hoạt khi gõ lệnh `switchport port-security`).
  - Số MAC tối đa (`maximum`): **1** địa chỉ.
  - Chế độ xử lý vi phạm (`violation mode`): **Shutdown**.
- **Ba loại địa chỉ MAC bảo mật (Secure MAC):**
  - **Secure Static (`switchport port-security mac-address <mac>`):** Khai báo tĩnh địa chỉ MAC được phép, lưu trực tiếp vào cấu hình.
  - **Secure Dynamic:** Switch tự học khi bật `switchport port-security` (không dùng `sticky`); không lưu vào cấu hình tĩnh khi khởi động lại Switch.
  - **Secure Sticky (`switchport port-security mac-address sticky`):** Học động các địa chỉ MAC hợp lệ đầu tiên kết nối vào cổng và tự động ghi vào `running-config` dưới dạng `switchport port-security mac-address sticky <mac>`. **Cần lưu cấu hình (`copy running-config startup-config`)** để giữ bền vững sau khi khởi động lại Switch.

### 4.3. Các chế độ xử lý vi phạm (Violation Modes)

| Chế độ | Xử lý khung vi phạm | Trạng thái cổng | Ghi log / Bộ đếm / Cảnh báo |
| :--- | :--- | :--- | :--- |
| **Protect** | Loại bỏ khung vi phạm; khung hợp lệ vẫn đi bình thường. | Vẫn **Up** (`secure-up`), không sang `err-disabled`. | **Không** tăng bộ đếm vi phạm, **không** gửi syslog/SNMP trap. |
| **Restrict** | Loại bỏ khung vi phạm; khung hợp lệ vẫn đi bình thường. | Vẫn **Up** (`secure-up`), không sang `err-disabled`. | **Có** tăng bộ đếm vi phạm (`Security Violation Count`), gửi syslog và SNMP trap. |
| **Shutdown** *(mặc định)* | Đưa cổng vào **`err-disabled`** (`secure-shutdown`) và chặn toàn bộ lưu lượng trên cổng. | Chuyển sang **`err-disabled`**. | **Có** tăng bộ đếm vi phạm, gửi syslog và SNMP trap. |

### 4.4. Cấu hình chi tiết, Kiểm tra & Khôi phục cổng err-disabled

**Cấu hình Port Security trên Access Port:**
```ios
Switch(config)# interface f0/1
Switch(config-if)# switchport mode access
Switch(config-if)# switchport port-security
Switch(config-if)# switchport port-security maximum 2
Switch(config-if)# switchport port-security mac-address sticky
Switch(config-if)# switchport port-security violation shutdown
Switch(config-if)# end
Switch# copy running-config startup-config
```

**Lệnh kiểm tra trạng thái Port Security:**
```ios
Switch# show port-security
Switch# show port-security interface f0/1
Switch# show port-security address
Switch# show interfaces status
```

**Khôi phục cổng `err-disabled` & Thay đổi thiết bị hợp lệ:**
```ios
! Cách 1: Khôi phục thủ công sau khi đã rút thiết bị vi phạm
Switch(config)# interface f0/1
Switch(config-if)# shutdown
Switch(config-if)# no shutdown

! Cách 2: Cấu hình tự động khôi phục ở chế độ Global
Switch(config)# errdisable recovery cause psecure-violation
Switch(config)# errdisable recovery interval 300

! Thay thiết bị hợp lệ mới khi đang dùng Sticky MAC
Switch(config)# interface f0/1
Switch(config-if)# no switchport port-security mac-address sticky 0011.2233.4455
Switch(config-if)# end
Switch# copy running-config startup-config
```

---

## 5. Nội dung Chuyên sâu Mở rộng (Trunking, Inter-VLAN & Đa Switch)

### 5.1. IEEE 802.1Q Tagging, Native VLAN & Allowed VLAN

- **802.1Q Tag:** Trên cổng **Trunk**, Switch chèn thêm thẻ 4 byte (chứa **12-bit VLAN ID**, hỗ trợ tối đa 4094 VLAN) vào header Ethernet để phân biệt lưu lượng của nhiều VLAN đi chung một đường liên kết vật lý.
- **Native VLAN:** VLAN truyền dưới dạng **untagged** trên cổng trunk 802.1Q (mặc định là VLAN 1). Hai đầu trunk phải cấu hình trùng Native VLAN để tránh lỗi *Native VLAN mismatch* và nguy cơ tấn công nhảy VLAN (VLAN hopping).
- **Allowed VLAN:** Chỉ cho phép các VLAN cần thiết đi qua cổng trunk.

```ios
Switch(config)# interface g0/1
Switch(config-if)# switchport mode trunk
Switch(config-if)# switchport trunk native vlan 99
Switch(config-if)# switchport trunk allowed vlan 10,20,99
Switch(config-if)# switchport nonegotiate
```

### 5.2. Định tuyến liên VLAN (Inter-VLAN Routing) & DHCP Relay

**Cách 1: Router-on-a-Stick (ROAS) — Dùng Sub-interface trên Router:**
```ios
Router(config)# interface g0/0
Router(config-if)# no shutdown
Router(config-if)# exit

Router(config)# interface g0/0.10
Router(config-subif)# encapsulation dot1Q 10
Router(config-subif)# ip address 192.168.10.1 255.255.255.0
Router(config-subif)# exit

Router(config)# interface g0/0.20
Router(config-subif)# encapsulation dot1Q 20
Router(config-subif)# ip address 192.168.20.1 255.255.255.0
Router(config-subif)# exit
```

**Cách 2: Switch Layer 3 — Dùng SVI (Switched Virtual Interface):**
```ios
Switch(config)# ip routing

Switch(config)# interface vlan 10
Switch(config-if)# ip address 192.168.10.1 255.255.255.0
Switch(config-if)# no shutdown
Switch(config-if)# exit

Switch(config)# interface vlan 20
Switch(config-if)# ip address 192.168.20.1 255.255.255.0
Switch(config-if)# no shutdown
Switch(config-if)# exit
```

**DHCP Relay (`ip helper-address`):** Chuyển tiếp gói broadcast `DHCPDISCOVER` từ VLAN máy trạm sang DHCP Server nằm ở subnet/VLAN khác:
```ios
Router(config-subif)# ip helper-address 192.168.100.10
```

### 5.3. DTP, VTP, STP & Xác thực 802.1X trong mạng chuyển mạch

- **DTP (Dynamic Trunking Protocol):** Giao thức đàm phán trunk tự động của Cisco. Trong triển khai an toàn, nên cấu hình tĩnh `switchport mode access` hoặc `switchport mode trunk` kèm `switchport nonegotiate`.
- **VTP (VLAN Trunking Protocol):** Đồng bộ cơ sở dữ liệu VLAN giữa các Switch (`server`, `client`, `transparent`). Cần kiểm soát chặt `configuration revision number` để tránh ghi đè nhầm cấu hình VLAN toàn mạng.
- **STP (Spanning Tree Protocol):** Ngăn chặn vòng lặp Layer 2 (broadcast storm, bất ổn bảng MAC) khi thiết kế các liên kết dự phòng giữa nhiều Switch bằng cách khóa (Block) các cổng dư thừa.
- **IEEE 802.1X:** Xác thực người dùng/thiết bị qua máy chủ RADIUS trước khi cấp quyền truy cập mạng hoặc gán VLAN động theo chính sách.

---

## 6. Quy trình Xử lý Sự cố Nhanh (Troubleshooting Checklist)

1. **Kiểm tra lớp vật lý & trạng thái cổng:**
   - Chạy `show ip interface brief` hoặc `show interfaces status` để đảm bảo trạng thái `up/up` (`connected`).
   - Nếu cổng ở trạng thái `err-disabled` (do vi phạm Port Security hoặc lỗi loop), khắc phục nguyên nhân rồi chạy `shutdown` sau đó `no shutdown` trên cổng đó.
2. **Kiểm tra phân bổ VLAN, Trunk & Bảng MAC:**
   - Chạy `show vlan brief` để xác nhận cổng đã nằm đúng VLAN ID và VLAN đang ở trạng thái `active`.
   - Chạy `show interfaces trunk` để kiểm tra cổng trunk đã hoạt động, trùng Native VLAN và cho phép đúng dải Allowed VLAN.
   - Chạy `show mac address-table` và `show port-security interface <cổng>` để kiểm tra việc học MAC hoặc bộ đếm vi phạm.
3. **Kiểm tra cấu hình IP đầu cuối & Định tuyến liên VLAN:**
   - Đảm bảo các PC cùng VLAN thuộc cùng một mạng con IPv4 (đúng Subnet Mask).
   - Đảm bảo máy trạm trỏ đúng Default Gateway tới Sub-interface (Router) hoặc SVI (Switch L3) khi giao tiếp khác VLAN.

---

## 7. Ghi chú Thực hành Cá nhân & Nguồn Tham chiếu

### Nhật ký thực hành Packet Tracer / Thiết bị thật
- **Tên topo / file lab:** `...`
- **Cổng sử dụng và địa chỉ MAC thử nghiệm:** `...`
- **Kết quả kiểm tra trước và sau vi phạm:** `...`
- **Ghi chú / Bẫy lệnh cần lưu ý khi ôn tập:** `...`

### Nguồn tài liệu đối chiếu
1. Tài liệu học tập LMS: **Công nghệ Mạng LAN — Bài 1, Bài 2, Bài 3 & Chương 4 (Cấu hình MAC tĩnh, cổng bảo mật)**, hệ thống `lms.ictu.edu.vn`.
2. Tài liệu kỹ thuật chính thức Cisco:
   - [Cisco IOS XE Security Configuration Guide — Port Security (Catalyst 9600)](https://www.cisco.com/c/en/us/td/docs/switches/lan/catalyst9600/software/release/17-9/configuration_guide/sec/b_179_sec_9600_cg/port_security.html)
   - [Cisco IOS Configuration Guide — Port Security (Catalyst 6500 / 15.4SY)](https://www.cisco.com/c/en/us/td/docs/switches/lan/catalyst6500/ios/15-4SY/config_guide/sup6T/15_3_sy_swcg_6T/port_security.pdf)
   - [Cisco Support — Recover Errdisable Port State on Cisco IOS Platforms](https://www.cisco.com/c/en/us/support/docs/lan-switching/spanning-tree-protocol/69980-errdisable-recovery.html)
3. Tài liệu tham khảo bổ sung:
   - [Achievable — CCNA Layer 2 Security Features: Port Security](https://app.achievable.me/study/ccna/learn/network-security-fundamentals-layer2-security-features-port-security)
   - [BuildTheNet — `show port-security interface` Command Reference](https://www.buildthenet.io/commands/show-port-security-interface)