# kiosk-server

카페 매장용 주문 키오스크의 서버 (ASP.NET Core Web API)

## 소개

- 키오스크 고객 화면([kiosk-client](https://github.com/nile27/kiosk-client))과 주방 화면(예정)이 쓰는 API 서버
- 메뉴·가격·품절의 정본을 갖고, 주문을 받아 저장하고 주문번호를 매김
- 주방 화면에 새 주문과 상태 변경을 실시간으로 알림 (SignalR, 예정)

주요 기능 (계획)

| 기능 | API | 상태 |
|---|---|---|
| 카테고리 목록 | `GET api/categories` | 예정 |
| 메뉴 목록 | `GET api/menus` | 예정 |
| 품절 변경 | `PATCH api/menus/{id}/sold-out` | 예정 |
| 주문 등록 (합계 계산, 날짜별 주문번호 101부터) | `POST api/orders` | 예정 |
| 진행 중 주문 | `GET api/orders/active` | 예정 |
| 주문 상태 변경 (Paid → Cooking → Ready → Done) | `PATCH api/orders/{id}/status` | 예정 |
| 실시간 알림 | `hubs/orders` | 예정 |

## 기술 스택

| 구분 | 사용 |
|---|---|
| 언어·런타임 | C#, .NET 9 |
| 웹 | ASP.NET Core Web API (Controller 방식) |
| API 문서 | Microsoft.AspNetCore.OpenApi 9.0.22 (+ Swagger UI 예정) |
| DB | MySQL 8.4 + EF Core (Pomelo.EntityFrameworkCore.MySql) (예정) |
| 실시간 | SignalR (예정) |
| 개발 도구 | Visual Studio 2022 |

## 실행 방법

### 준비

- .NET 9 SDK (Visual Studio 2022의 "ASP.NET 및 웹 개발" 워크로드)
- MySQL 8.4 (DB 연결 단계부터 필요)

### 실행

```powershell
git clone https://github.com/nile27/kiosk-server.git
cd kiosk-server
git switch dev
dotnet run --project Kiosk_Server
```

- Visual Studio: `Kiosk_Server.sln` 열기 → 실행 프로필 `http` → F5
- 주소: `http://localhost:5100`
- 확인: `http://localhost:5100/openapi/v1.json` (API 설명 JSON)
