# คำสั่งและโค้ดจากสไลด์ · Docker วันที่ 1

รวมทุกคำสั่งและโค้ดในสไลด์ เรียงตามลำดับที่สอน รันจากโฟลเดอร์รากของ repo นี้ (ในสไลด์เรียกว่า `C:\lab`)

### โฟลเดอร์แลบ (C:\lab)

ทุกคำสั่งในวันนี้รันจากโฟลเดอร์นี้

`โครงสร้างไฟล์`

```text
lab/
├─ sales-api-py/      FastAPI + Dockerfile
├─ sales-api-dotnet/  .NET minimal API
├─ mock-payment/      ระบบรับชำระเงินจำลอง
├─ db/init.sql        ตารางและข้อมูลตัวอย่าง
├─ compose.yaml       รันทั้งระบบ (Module 3)
├─ .env               ค่ารหัสผ่านของแลบ
└─ k8s/               ไฟล์ Kubernetes (วันที่ 2)
```

### ตรวจเครื่องก่อนเริ่ม

```powershell
docker version --format 'Client: {{.Client.Version}}  Server (Engine): {{.Server.Version}}'
kind version
kubectl version --client
git --version
code --version
```

**ผลลัพธ์ที่ควรเห็น**

- Client และ Server ของ Docker ขึ้นเลขเวอร์ชันทั้งคู่ (เครื่องผู้สอน 29.9.3)
- kind, kubectl, git, VS Code ตอบเลขเวอร์ชันกลับมา
- ถ้า Server ขึ้น error แปลว่า Docker Desktop ยังไม่เปิด


## Module 1 · Container คืออะไร

แพ็กแอปพร้อมของที่ต้องใช้ ย้ายไปเครื่องไหนก็รันได้เหมือนเดิม

### Demo 1 · Container แรก: hello-world

```powershell
docker run --rm hello-world
```

**ผลลัพธ์ที่ควรเห็น**

- Hello from Docker!
- This message shows that your installation appears to be working correctly.

`--rm` = ลบ Container ทิ้งทันทีเมื่อทำงานเสร็จ

### Demo 2 · ดึง Image ของ nginx

```powershell
docker pull nginx:1.27
docker images nginx
```

**ผลลัพธ์ที่ควรเห็น**

- Status: Image is up to date for nginx:1.27 (หรือ Downloaded newer image)
- nginx 1.27  DISK USAGE 282MB  CONTENT SIZE 75.5MB

### Demo 3 · รันเว็บเซิร์ฟเวอร์ nginx

```powershell
docker run -d --name web1 -p 8080:80 nginx:1.27
docker ps --filter name=web1
```

**ผลลัพธ์ที่ควรเห็น**

- ได้รหัส Container ยาว ๆ กลับมา 1 บรรทัด
- docker ps แสดง web1 สถานะ Up และ PORTS 0.0.0.0:8080->80/tcp

### Demo 4 · เรียกเว็บจาก PowerShell

```powershell
(Invoke-WebRequest http://localhost:8080 -UseBasicParsing).StatusCode
(Invoke-WebRequest http://localhost:8080 -UseBasicParsing).Content -split "`n" | Select-String '<title>|<h1>'
```

**ผลลัพธ์ที่ควรเห็น**

- 200
- <title>Welcome to nginx!</title>
- <h1>Welcome to nginx!</h1>

### Demo 5 · เข้าไปดูข้างใน Container

```powershell
docker exec web1 cat /etc/os-release
docker exec web1 ls /usr/share/nginx/html
docker exec web1 whoami
docker top web1
```

**ผลลัพธ์ที่ควรเห็น**

- PRETTY_NAME="Debian GNU/Linux 12 (bookworm)"
- 50x.html  index.html
- root
- nginx: master process และ worker process

### Demo 6 · ดู Log ของ Container

```powershell
docker logs web1 --tail 4
```

**ผลลัพธ์ที่ควรเห็น**

- บรรทัด "GET / HTTP/1.1" 200 จากการเรียกเว็บเมื่อกี้
- Log คือสิ่งที่โปรแกรมพิมพ์ออกหน้าจอ Docker เก็บไว้ให้

### Demo 7 · แก้ไฟล์ข้างใน Container

```powershell
docker exec web1 sh -c 'echo HELLO-INNOLIGENT > /usr/share/nginx/html/index.html'
(Invoke-WebRequest http://localhost:8080 -UseBasicParsing).Content
```

**ผลลัพธ์ที่ควรเห็น**

- HELLO-INNOLIGENT

### Demo 8 · ลบแล้วสร้างใหม่ ของที่แก้หายไหม

```powershell
docker rm -f web1
docker run -d --name web1 -p 8080:80 nginx:1.27
(Invoke-WebRequest http://localhost:8080 -UseBasicParsing).Content -split "`n" | Select-String '<h1>'
```

**ผลลัพธ์ที่ควรเห็น**

- <h1>Welcome to nginx!</h1>  (ข้อความ HELLO-INNOLIGENT หายไปแล้ว)

### Demo 9 · หยุดและลบ Container

```powershell
docker stop web1
docker ps -a --filter name=web1
docker rm web1
```

**ผลลัพธ์ที่ควรเห็น**

- STATUS = Exited (0) หลัง stop
- docker rm ตอบชื่อ web1 กลับมา = ลบแล้ว


## พัก 15 นาที

กลับมา 10:45 เริ่ม Module 2 · Dockerfile


## Module 2 · เขียน Dockerfile

สร้าง Image ของแอปเราเอง ทั้ง Python FastAPI และ .NET

### แอปตัวอย่าง: Sales API (FastAPI)

`sales-api-py/app/main.py (ย่อ)`

```text
APP_VERSION = os.getenv("APP_VERSION", "1.0.0")
app = FastAPI(title="Sales API", version=APP_VERSION)

@app.get("/")
def root():
    return {"app": "sales-api", "version": APP_VERSION,
            "host": os.uname().nodename}

@app.get("/health")
def health():
    return {"status": "ok"}
```

มี endpoint /sales สำหรับบันทึกและดูยอดขาย และ /reports/daily สำหรับรายงานรายวัน

### ไลบรารีที่แอปใช้

`requirements.txt`

```text
fastapi==0.115.6
uvicorn[standard]==0.34.0
pymysql==1.1.1
httpx==0.28.1
cryptography==44.0.0
```

ล็อกเวอร์ชันทุกตัว ทุกเครื่องจะได้ไลบรารีรุ่นเดียวกัน

### Dockerfile แบบแรก (เขียนง่ายที่สุด)

`Dockerfile.simple`

```dockerfile
FROM python:3.13
WORKDIR /app
COPY . .
RUN pip install -r requirements.txt
CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "8000"]
```

ใช้ได้ แต่มีปัญหา 3 ข้อ: Image ใหญ่ · แก้โค้ดนิดเดียวต้องติดตั้งไลบรารีใหม่ทั้งหมด · รันด้วย root

### Demo 1 · build แบบแรก

`PowerShell (cd C:\lab\sales-api-py)`

```text
docker build -f Dockerfile.simple -t sales-api:simple .
```

**ผลลัพธ์ที่ควรเห็น**

- ขั้นตอน [1/4] ถึง [4/4] ทำงานจนจบ
- บรรทัดท้าย naming to docker.io/library/sales-api:simple

จุด `.` ท้ายคำสั่ง = ใช้ไฟล์ในโฟลเดอร์ปัจจุบันเป็นวัตถุดิบ (build context)

### Dockerfile แบบที่ดีกว่า

`Dockerfile`

```dockerfile
FROM python:3.13-slim
WORKDIR /app
ENV PYTHONDONTWRITEBYTECODE=1 PYTHONUNBUFFERED=1
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt
COPY app ./app
RUN useradd --uid 10001 --no-create-home appuser
USER appuser
EXPOSE 8000
CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "8000"]
```

### Demo 2 · build แบบที่ดีกว่า

```powershell
docker build -t sales-api:1.0.0 .
```

**ผลลัพธ์ที่ควรเห็น**

- build จบโดยไม่มี error
- ได้ Image ชื่อ sales-api tag 1.0.0

### Demo 3 · build ซ้ำ ดู cache

```powershell
docker build --progress=plain -t sales-api:1.0.1 . 2>&1 |
  Select-String 'CACHED|DONE [0-9.]+s$|^#[0-9]+ \[' | Select-Object -First 16
```

**ผลลัพธ์ที่ควรเห็น**

- ขั้น COPY requirements.txt และ RUN pip install ขึ้นคำว่า CACHED
- build ครั้งนี้เสร็จในไม่กี่วินาที

### Demo 4 · เทียบขนาด Image

```powershell
docker images sales-api
```

**ผลลัพธ์ที่ควรเห็น**

- sales-api:simple  DISK USAGE 1.76GB  CONTENT SIZE 459MB
- sales-api:1.0.0   DISK USAGE 254MB   CONTENT SIZE 61MB

### Demo 5 · ดูประวัติ Layer

```powershell
docker history sales-api:1.0.0 --format 'table {{.Size}}\t{{.CreatedBy}}'
```

**ผลลัพธ์ที่ควรเห็น**

- แต่ละบรรทัดคือ Layer หนึ่งชั้น เรียงจากบนสุด (ล่าสุด) ลงไป
- ชั้น pip install ใหญ่ที่สุด ชั้น COPY app เล็กมาก

### Demo 6 · รัน Sales API

```powershell
docker run -d --name api-test -p 8000:8000 sales-api:1.0.0
Invoke-RestMethod http://localhost:8000/
Invoke-RestMethod http://localhost:8000/health
```

**ผลลัพธ์ที่ควรเห็น**

- app = sales-api, version = 1.0.0, host = รหัส Container
- status = ok

### Demo 7 · ส่งค่าด้วย -e

```powershell
docker rm -f api-test
docker run -d --name api-test -p 8000:8000 -e APP_VERSION=2.0.0 sales-api:1.0.0
Invoke-RestMethod http://localhost:8000/
docker rm -f api-test
```

**ผลลัพธ์ที่ควรเห็น**

- version = 2.0.0 ทั้งที่ใช้ Image 1.0.0 ตัวเดิม

### ค่าหลายตัวใช้ --env-file

`.env และคำสั่ง`

```text
# .env (อยู่บนเครื่อง ไม่ใส่ใน Image และไม่ commit ขึ้น Git)
APP_VERSION=2.0.0
DB_HOST=db

docker run -d -p 8000:8000 --env-file .env sales-api:1.0.0
```

### Demo 8 · .dockerignore กันไฟล์ลับ

```powershell
Get-ChildItem -Force -Name
Get-Content .dockerignore
docker run --rm sales-api:1.0.0 ls -a /app
```

**ผลลัพธ์ที่ควรเห็น**

- ในเครื่องมีไฟล์ .env (มีรหัสผ่าน) อยู่ในโฟลเดอร์
- .dockerignore มี .venv  __pycache__  *.pyc  .env  .git  tests
- ใน /app ของ Image มีแค่ app ไม่มี .env

### Dockerfile .NET แบบ stage เดียว

`sales-api-dotnet/Dockerfile.single`

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /out
WORKDIR /out
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "SalesApi.dll"]
```

ใช้ SDK ทั้งตัว (มีเครื่องมือ compile) ติดไปกับ Image ที่ใช้รันจริง

### Demo 9 · build .NET แบบ stage เดียว

`PowerShell (cd C:\lab\sales-api-dotnet)`

```text
docker build -f Dockerfile.single -t sales-api-dotnet:single .
```

**ผลลัพธ์ที่ควรเห็น**

- dotnet publish ทำงานจนจบ ได้ Image sales-api-dotnet:single

### Dockerfile .NET แบบ multi-stage

`sales-api-dotnet/Dockerfile`

```dockerfile
# Stage 1: build with the full SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SalesApi.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /out

# Stage 2: run with the small runtime only
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
USER app
ENTRYPOINT ["dotnet", "SalesApi.dll"]
```

### Demo 10 · build .NET แบบ multi-stage

```powershell
docker build -t sales-api-dotnet:1.0.0 .
```

**ผลลัพธ์ที่ควรเห็น**

- เห็นทั้งขั้น build (sdk) และขั้น runtime (aspnet)
- ได้ Image sales-api-dotnet:1.0.0

### Demo 11 · เทียบขนาด .NET

```powershell
docker images sales-api-dotnet
docker images sales-api
```

**ผลลัพธ์ที่ควรเห็น**

- sales-api-dotnet:single  ประมาณ 1.31GB (content 359MB)
- sales-api-dotnet:1.0.0   342MB (content 97.7MB)

### Demo 12 · รัน .NET API

```powershell
docker run -d --name dotnet-test -p 8081:8080 sales-api-dotnet:1.0.0
Invoke-RestMethod http://localhost:8081/sales | Format-Table
docker exec dotnet-test whoami
docker rm -f dotnet-test
```

**ผลลัพธ์ที่ควรเห็น**

- ตารางยอดขายตัวอย่างจาก .NET API
- whoami = app (ไม่ใช่ root)


## พักกลางวัน

กลับมา 13:00 เริ่ม Module 3 · Docker Compose


## Module 3 · Docker Compose

รัน API + MySQL + Mock Payment ทั้งชุดด้วยไฟล์เดียว

### compose.yaml ส่วนที่ 1: ฐานข้อมูล

`compose.yaml`

```yaml
services:
  db:
    image: mysql:8.4
    environment:
      MYSQL_ROOT_PASSWORD: ${DB_ROOT_PASSWORD}
      MYSQL_DATABASE: salesdb
      MYSQL_USER: sales
      MYSQL_PASSWORD: ${DB_PASSWORD}
    volumes:
      - dbdata:/var/lib/mysql
      - ./db/init.sql:/docker-entrypoint-initdb.d/init.sql:ro
    healthcheck:
      test: ["CMD", "mysqladmin", "ping", "-h", "localhost"]
      interval: 5s
```

`${DB_PASSWORD}` อ่านค่าจากไฟล์ .env ข้าง ๆ ไม่เขียนรหัสผ่านไว้ในไฟล์นี้

### compose.yaml ส่วนที่ 2: Mock Payment

`compose.yaml`

```yaml
  payment:
    build: ./mock-payment
    environment:
      API_KEY: ${PAYMENT_API_KEY}
```

`build:` = ให้ Compose build Image จาก Dockerfile ในโฟลเดอร์นั้นเอง

### compose.yaml ส่วนที่ 3: Sales API

`compose.yaml`

```yaml
  api:
    build: ./sales-api-py
    ports:
      - "8000:8000"
    environment:
      DB_HOST: db
      DB_PASSWORD: ${DB_PASSWORD}
      PAYMENT_URL: http://payment:8080
      PAYMENT_API_KEY: ${PAYMENT_API_KEY}
    depends_on:
      db:
        condition: service_healthy

volumes:
  dbdata:
```

### ไฟล์ .env ของแลบ

`C:\lab\.env`

```text
DB_ROOT_PASSWORD=rootpass-lab
DB_PASSWORD=salespass-lab
PAYMENT_API_KEY=demo-key-123
```

เป็นค่าสำหรับแลบเท่านั้น งานจริงห้าม commit ไฟล์ .env ขึ้น Git (ใส่ไว้ใน .gitignore)

### Demo 1 · เปิดทั้งระบบ

`PowerShell (cd C:\lab)`

```text
docker compose up -d --build
```

**ผลลัพธ์ที่ควรเห็น**

- build Image ของ api และ payment
- Network lab_default และ Volume lab_dbdata ถูกสร้าง
- db Healthy แล้ว api จึง Started

### Demo 2 · ดูสถานะทั้งชุด

```powershell
docker compose ps --format 'table {{.Service}}\t{{.Image}}\t{{.Status}}\t{{.Ports}}'
```

**ผลลัพธ์ที่ควรเห็น**

- db: Up (healthy)
- api: Up และมีพอร์ต 0.0.0.0:8000->8000/tcp
- payment: Up ไม่มีพอร์ตเปิดออกมา

### Demo 3 · ดูยอดขายจากฐานข้อมูล

```powershell
Invoke-RestMethod http://localhost:8000/sales | Format-Table id,product,qty,price,paid
```

**ผลลัพธ์ที่ควรเห็น**

- 1 Sensor A 2 × 1500.0
- 2 PLC Module 1 × 12900.0
- 3 Cable 5m 10 × 120.0  (ทุกรายการ paid = 0)

### Demo 4 · บันทึกยอดขายใหม่

```powershell
$body = @{product='Servo Motor'; qty=3; price=4500} | ConvertTo-Json
Invoke-RestMethod http://localhost:8000/sales -Method Post -Body $body -ContentType 'application/json'
Invoke-RestMethod http://localhost:8000/reports/daily | Format-Table
```

**ผลลัพธ์ที่ควรเห็น**

- ได้ id = 4 กลับมา
- รายงานวันนี้: 4 orders รวม 30600.0

3000 + 12900 + 1200 + 13500 = 30,600

### Demo 5 · down แล้ว up ข้อมูลยังอยู่ไหม

```powershell
docker compose down
docker compose up -d
Invoke-RestMethod http://localhost:8000/sales | Format-Table id,product,qty,price
```

**ผลลัพธ์ที่ควรเห็น**

- down ลบ Container และ Network แต่ไม่ลบ Volume
- หลัง up ใหม่ ยังเห็น 4 รายการ รวม Servo Motor

### Demo 6 · ดู Volume

```powershell
docker volume ls --filter name=dbdata
docker volume inspect lab_dbdata --format '{{.Mountpoint}}'
```

**ผลลัพธ์ที่ควรเห็น**

- local  lab_dbdata
- /var/lib/docker/volumes/lab_dbdata/_data

ชื่อ Volume = ชื่อโปรเจกต์ (lab) + ชื่อที่ตั้งใน compose (dbdata)

### Demo 7 · service เรียกกันด้วยชื่อ

```powershell
docker network ls --filter name=lab
docker compose exec api python -c "import socket; print('db ->', socket.gethostbyname('db')); print('payment ->', socket.gethostbyname('payment'))"
```

**ผลลัพธ์ที่ควรเห็น**

- มี network ชื่อ lab_default
- db -> 172.19.0.3
- payment -> 172.19.0.2 (เลข IP เครื่องอื่นอาจต่างได้)

### Demo 8 · ชำระเงินผ่าน Mock Payment

```powershell
Invoke-RestMethod http://localhost:8000/sales/4/pay -Method Post | ConvertTo-Json
Invoke-RestMethod http://localhost:8000/sales | Format-Table id,product,paid
```

**ผลลัพธ์ที่ควรเห็น**

- amount = 13500.0, status = approved, transaction_id = TX-xxxxxxxx
- รายการที่ 4 paid = 1

### Demo 9 · ดู Log ของแต่ละ service

```powershell
docker compose logs api --tail 6
docker compose logs payment --tail 3
```

**ผลลัพธ์ที่ควรเห็น**

- api: POST /sales/4/pay 200
- payment: POST /charge 200

### Demo 10 · down -v ลบทั้งหมดรวมข้อมูล

```powershell
docker compose down -v
docker volume ls --filter name=dbdata
```

**ผลลัพธ์ที่ควรเห็น**

- Volume lab_dbdata ถูกลบ
- volume ls ว่างเปล่า = ข้อมูลยอดขายหายหมด


## พัก 15 นาที

กลับมา 14:45 เริ่ม Module 4 · Image พร้อมขึ้นระบบ


## Module 4 · Image ที่พร้อมขึ้นระบบจริง

ปลอดภัย ระบุเวอร์ชันชัด และส่งต่อให้ทีมหรือเซิร์ฟเวอร์ได้

### Demo 1 · ตรวจผู้ใช้ใน Image

```powershell
docker run --rm sales-api:simple whoami
docker run --rm sales-api:1.0.0 whoami
docker run --rm sales-api:1.0.0 id
```

**ผลลัพธ์ที่ควรเห็น**

- sales-api:simple → root
- sales-api:1.0.0 → appuser
- uid=10001(appuser)

### Demo 2 · push Image ขึ้น Registry

```powershell
docker run -d --name registry -p 5000:5000 registry:2
docker tag sales-api:1.0.0 localhost:5000/sales-api:1.0.0
docker push localhost:5000/sales-api:1.0.0
Invoke-RestMethod http://localhost:5000/v2/_catalog
Invoke-RestMethod http://localhost:5000/v2/sales-api/tags/list
```

**ผลลัพธ์ที่ควรเห็น**

- push ขึ้นทีละ Layer จนได้ digest
- repositories = {sales-api}
- tags = {1.0.0}

### Demo 3 · ลบในเครื่องแล้ว pull กลับมา

```powershell
docker rmi localhost:5000/sales-api:1.0.0
docker pull localhost:5000/sales-api:1.0.0
```

**ผลลัพธ์ที่ควรเห็น**

- Untagged: localhost:5000/sales-api:1.0.0
- pull สำเร็จ ได้ digest เดียวกับตอน push


## ถาม-ตอบ

ขอบคุณครับ · เจอกันพรุ่งนี้ 09:00 วันที่ 2 Kubernetes
