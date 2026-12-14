# kiosk-server

카페 매장용 주문 키오스크의 서버 (ASP.NET Core Web API)

## 소개

- 키오스크 고객 화면([kiosk-client](https://github.com/nile27/kiosk-client))과 주방 화면(예정)이 쓰는 API 서버
- 메뉴·가격·품절의 정본을 갖고, 주문을 받아 저장하고 주문번호를 매김
- 메뉴와 카테고리는 코드에 고정하지 않고 관리 API로 추가·수정·삭제
- 주방 화면에 새 주문과 상태 변경을 실시간으로 알림 (SignalR, 예정)

주요 기능 (계획)

| 기능 | API | 상태 |
|---|---|---|
| 카테고리 조회·추가·수정·삭제 | `GET/POST api/categories`, `PUT/DELETE api/categories/{id}` | 완료 |
| 메뉴 조회·추가·수정·삭제 | `GET/POST api/menus`, `PUT/DELETE api/menus/{id}` | 완료 |
| 품절 변경 | `PATCH api/menus/{id}/sold-out` | 완료 |
| 주문 등록 (합계 계산, 날짜별 주문번호 101부터) | `POST api/orders` | 예정 |
| 진행 중 주문 | `GET api/orders/active` | 예정 |
| 주문 상태 변경 (Paid → Cooking → Ready → Done) | `PATCH api/orders/{id}/status` | 예정 |
| 실시간 알림 | `hubs/orders` | 예정 |

## 기술 스택

| 구분 | 사용 |
|---|---|
| 언어·런타임 | C#, .NET 9 |
| 웹 | ASP.NET Core Web API (Controller 방식) |
| API 문서 | Microsoft.AspNetCore.OpenApi 9.0.22, Swashbuckle.AspNetCore.SwaggerUI 10.2.1 (`/swagger`) |
| DB | MySQL 8.4 + EF Core (MySql.EntityFrameworkCore 9.0.x, MySQL 공식 공급자) |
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

## 컨벤션

### 디렉토리 구조

```
Kiosk_Server/
├─ Kiosk_Server.sln
├─ README.md
└─ Kiosk_Server/
   ├─ Program.cs                  서비스 등록 + 요청 처리 순서
   ├─ appsettings.json            비밀번호 없는 설정만
   ├─ Kiosk_Server.http           API 요청 예시
   ├─ Properties/
   │  └─ launchSettings.json      실행 주소 (http://localhost:5100)
   ├─ Controllers/                주소 ↔ 함수 연결, 응답 코드 결정
   ├─ Dtos/                       주고받는 JSON 모양 (클라이언트와 같은 이름)
   ├─ Services/                   검사, 계산, DB 읽기·쓰기
   ├─ Entities/                   DB 테이블 모양
   ├─ Data/                       DbContext, 처음 데이터
   ├─ Migrations/                 EF Core 자동 생성 (직접 수정 안 함)
   ├─ Mappings/                   Entity → Dto 변환
   └─ Hubs/                       SignalR 허브
```

- 폴더는 처음 쓰는 단계에서 만든다 (지금 있는 것: `Controllers/`, `Dtos/`, `Services/`, `Entities/`, `Data/`, `Migrations/`, `Mappings/`)

### 레이어 규칙

```
요청 → Controller → Service → DbContext → MySQL
```

- Controller는 `DbContext`를 직접 쓰지 않는다
- Service는 HTTP를 모른다 (응답 코드는 Controller가 정함)
- 응답은 항상 Dto. Entity를 그대로 내보내지 않는다

### 이름

| 대상 | 규칙 | 예 |
|---|---|---|
| 네임스페이스 | `Kiosk_Server.<폴더>`, 파일 범위 (`namespace X;`) | `Kiosk_Server.Services` |
| Controller | 리소스 복수형 + `Controller` | `OrdersController` |
| Service | `I~Service` / `~Service` | `IOrderService`, `OrderService` |
| 비동기 함수 | `~Async` | `CreateAsync` |
| 응답 Dto / 요청 Dto | `~Dto` / `동사~Request` (record) | `OrderDto`, `CreateOrderRequest` |
| Entity | 단수형 class | `Order`, `OrderItem` |
| private 필드 | `_camelCase` | `_db` |

### API

| 규칙 | 예 |
|---|---|
| `api/` + 복수 소문자 리소스 | `api/orders` |
| 여러 단어는 `-` | `api/menus/{id}/sold-out` |
| 성공 | 200 조회·변경, 201 생성 |
| 실패 | ProblemDetails (`detail`에 화면에 보여 줄 한국어 문장). 400 입력 오류, 404 없음, 409 상태 충돌 |

### 커밋 메시지

형식: `<종류>: <한국어 한 줄>`

| 종류 | 쓰는 때 | 예 |
|---|---|---|
| `feat` | 기능 추가 | `feat: 카테고리 목록 API 추가` |
| `fix` | 버그 수정 | `fix: 주문번호가 날짜별로 초기화되지 않는 문제 수정` |
| `docs` | 문서만 수정 (README 등) | `docs: README 컨벤션 추가` |

- 커밋은 **기능이 완성될 때** 한 번 (예: 카테고리·메뉴 조회가 DB까지 끝까지 동작할 때). 중간 단계는 커밋하지 않음
- 버그 수정은 그때그때 `fix:`, 문서만 바꾼 건 `docs:`
- `git add .` 대신 바꾼 파일만 지정

### 브랜치

```
main   정리된 상태
 └─ dev   작업 모음
     └─ feature/<영어-소문자-하이픈>   작업 1개 (예: feature/swagger)
```

- 작업 브랜치는 `dev`에서 만들고, 끝나면 `dev`에 `--ff-only`로 합친 뒤 삭제
- PR은 쓰지 않음 (1인 개발)
- 비밀번호(DB 연결 문자열)는 user-secrets에만 저장, 저장소에 올리지 않음
