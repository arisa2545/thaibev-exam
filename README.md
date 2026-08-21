## 🛠️ Tech Stack

| ส่วน | เทคโนโลยี | เวอร์ชัน |
|---|---|---|
| Frontend | Angular | 22.1.5 |
| Backend | .NET Core | 10 (net10.0) |
| Database | SQLite | — |

---

## 🚀 How to Run

### สิ่งที่ต้องมีก่อน

| | เวอร์ชันขั้นต่ำ | ตรวจสอบด้วย |
|---|---|---|
| .NET SDK | 10.0 | `dotnet --version` |
| Node.js | `^22.22.3` หรือ `^24.15.0` ขึ้นไป | `node --version` |

### 1. Backend

```bash
cd backend/ExamApi
dotnet restore
dotnet run --launch-profile http
```

รันที่ **http://localhost:5176**

ไฟล์ฐานข้อมูล `exam.db` จะถูกสร้างและ migrate ให้อัตโนมัติตอนรันครั้งแรก (ไม่ต้องสั่ง `dotnet ef database update` เอง) โดยเริ่มต้นจะยังไม่มีข้อมูลใดๆ

เปิด Swagger UI เพื่อทดสอบ API ได้ที่ **http://localhost:5176/swagger**

### 2. Frontend

เปิด terminal อีกหน้าต่าง

```bash
cd frontend/exam-app
npm install
npm start
```

เปิดเบราว์เซอร์ที่ **http://localhost:4200**

---

## 🗄️ Database Design

### ER Diagram

```mermaid
erDiagram
    QUESTION ||--o{ CHOICE : "มี 2-4 ตัวเลือก"

    QUESTION {
        int     Id PK "AUTOINCREMENT"
        text    QuestionText "NOT NULL, max 500"
        int     IsDeleted "NOT NULL, DEFAULT 0 — soft delete"
        text    CreatedDate "NOT NULL"
        text    UpdatedDate "nullable"
    }

    CHOICE {
        int     Id PK "AUTOINCREMENT"
        int     QuestionId FK "→ QUESTION.Id, ON DELETE CASCADE"
        int     ChoiceNo "ลำดับตัวเลือก 1-4"
        text    ChoiceText "NOT NULL, max 255"
    }
```

### Data Dictionary

#### ตาราง `Questions` — ข้อสอบ

| คอลัมน์ | ชนิดข้อมูล | ความยาว | Null | Key | ค่าเริ่มต้น | คำอธิบาย |
|---|---|---|---|---|---|---|
| `Id` | INTEGER | — | ไม่ได้ | PK | AUTOINCREMENT | รหัสข้อสอบ ระบบสร้างให้อัตโนมัติ |
| `QuestionText` | TEXT | 500 | ไม่ได้ | — | — | ข้อความคำถาม |
| `IsDeleted` | INTEGER | — | ไม่ได้ | — | `0` | สถานะการลบ · `0` = ใช้งานอยู่ · `1` = ถูกลบแล้ว |
| `CreatedDate` | TEXT | — | ไม่ได้ | — | — | วันเวลาที่สร้าง |
| `UpdatedDate` | TEXT | — | ได้ | — | `NULL` | วันเวลาที่แก้ไขล่าสุด (บันทึกตอนลบ) |

#### ตาราง `Choices` — ตัวเลือกคำตอบ

| คอลัมน์ | ชนิดข้อมูล | ความยาว | Null | Key | ค่าเริ่มต้น | คำอธิบาย |
|---|---|---|---|---|---|---|
| `Id` | INTEGER | — | ไม่ได้ | PK | AUTOINCREMENT | รหัสตัวเลือก ระบบสร้างให้อัตโนมัติ |
| `QuestionId` | INTEGER | — | ไม่ได้ | FK | — | อ้างอิง `Questions.Id` |
| `ChoiceNo` | INTEGER | — | ไม่ได้ | — | — | ลำดับตัวเลือกที่แสดงผล เริ่มจาก 1 (สูงสุด 4) |
| `ChoiceText` | TEXT | 255 | ไม่ได้ | — | — | ข้อความตัวเลือก |

#### ความสัมพันธ์

| ตารางแม่ | ตารางลูก | ความสัมพันธ์ | เมื่อลบตารางแม่ |
|---|---|---|---|
| `Questions` | `Choices` | 1 : N (2-4 ตัวเลือกต่อ 1 ข้อสอบ) | `CASCADE` — ตัวเลือกถูกลบตาม |

---

## 🔌 API

Base URL: `http://localhost:5176/api`

| Method | Endpoint | คำอธิบาย |
|---|---|---|
| `GET` | `/questions` | ดึงข้อสอบทั้งหมดที่ยังไม่ถูกลบ เรียงตาม `Id` |
| `POST` | `/questions` | เพิ่มข้อสอบใหม่ |
| `DELETE` | `/questions/{id}` | ลบข้อสอบ (soft delete) |
| `GET` | `/health` | ตรวจสอบสถานะ API |

---
