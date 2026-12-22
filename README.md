# INNOLIGENT · Docker วันที่ 1

โค้ดแลบและคำสั่งทั้งหมดจากสไลด์ Docker วันที่ 1 (INNOLIGENT In-house Training)

| โฟลเดอร์ / ไฟล์ | คืออะไร | ใช้ใน |
|---|---|---|
| `sales-api-py/` | Sales API ด้วย Python FastAPI พร้อม Dockerfile 3 แบบ (simple, v2, ฉบับเต็ม) | Module 2 |
| `sales-api-dotnet/` | Sales API ด้วย .NET minimal API (single-stage และ multi-stage) | Module 2 |
| `mock-payment/` | ระบบรับชำระเงินจำลอง | Module 3 |
| `db/init.sql` | ตารางและข้อมูลตัวอย่างของ MySQL | Module 3 |
| `compose.yaml` | รัน API + MySQL + Mock Payment ทั้งชุด | Module 3 |
| `COMMANDS.md` | ทุกคำสั่งในสไลด์ เรียงตามลำดับ พร้อมผลลัพธ์ที่ควรเห็น | ทุก Module |

## เริ่มต้น (Windows PowerShell)

```powershell
git clone <url ของ repo นี้> C:\lab
cd C:\lab
copy .env.example .env
docker compose up -d --build
docker compose ps
```

เปิด http://localhost:8000/docs เพื่อดู API

## ต้องมีอะไรบ้าง

- Docker Desktop (Engine 29 ขึ้นไป)
- Git, VS Code

> ค่าใน `.env.example` เป็นค่าสำหรับแลบเท่านั้น งานจริงห้าม commit ไฟล์ `.env` ขึ้น Git
