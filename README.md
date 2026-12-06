## 백업 정보

- **한 줄 설명**: 스마트 횡단보도 AI 연계 서버(창 제목)예요. 요청으로 받은 영상 이미지에서 YOLOv5(ONNX) 모델로 차량을 검출하고, 영역마다 가장 아래쪽에 있는 차량만 골라 결과를 돌려주는 웹 서버예요(커밋 기록 기준).
- **소속과 시기**: ㈜서경산업 R&D 부서 재직 중(2020–2024) 개발. 커밋 기간 2022-11-17 ~ 2023-01-25.
- **내 기여**: 전체 커밋 4개 중 3개(작성자 이름 `최성훈`). 나머지 1개는 동료의 은평 배포 커밋이에요.
- **브랜치**: `main`(기본), `feature/2023-01-18-은평-배포`.

### 주요 구성

| 위치 | 하는 일 |
|---|---|
| `IctSKAISvr/IctSKAISvr/` | 서버 본체 — 내장 웹 서버로 요청을 받아 영역(`Areainfo`)별 차량 검출 결과를 돌려주고, 요청·처리 시간을 화면에 표시 |
| `IctSKAISvr/IctSKAISvr/weight/yolov5s.onnx` | 실제로 쓰는 검출 모델(YOLOv5s, ONNX) |
| `IctSKAISvr/IctSKAISvr/cfg/` | `yolov3.cfg`, `coco.names` — 이전 YOLOv3 방식 설정(코드에서는 주석 처리) |
| `IctSKAISvr/SetupIctSKAISvr/` | 설치 프로젝트(`.vdproj`) |

### 기술

- C# / WPF, .NET Framework 4.7.1, Visual Studio 2017 솔루션
- Yolov5Net 1.0.9, Microsoft.ML.OnnxRuntime 1.13.1, Watson(WatsonWebserver) 4.3.4, Telerik UI for WPF, Newtonsoft.Json

### 빌드 메모

- `IctSKAISvr/IctSKAISvr.sln`이 옆 저장소 `..\..\ictskcommon\IctSkCommon\IctSkCommon.csproj`를 참조해요. `ictskcommon` 저장소를 같은 상위 폴더에 받아 두면 돼요.
- Telerik UI for WPF(상용)가 설치돼 있어야 해요.

### 백업 메모

- 원본 위치: Google Drive `내 드라이브/main_archive/2026-11-05/원본파일/ictsk/Main/Git/ictskaisvr` (회사 Git 서버에서 받아 둔 작업 사본)
- 백업일: 2026-12-06 — 전체 커밋 4개와 브랜치 2개(`feature/2023-01-18-은평-배포`는 서버 추적 브랜치에서 가져옴)를 옮겼어요.
- 이력에서 뺀 파일: `IctSKAISvr/IctSKAISvr/weight/yolov3.weights`(약 237MB, 공개된 YOLOv3 가중치 파일) — GitHub의 파일당 100MB 제한 때문에 모든 커밋에서 뺐어요. 원본에는 그대로 있어요. 코드에서 YOLOv3를 불러오는 부분은 주석 처리돼 있고 실제 검출은 `yolov5s.onnx`를 써요. csproj에는 복사 설정이 없는 항목으로만 남아 있어요. 이 파일이 들어 있던 커밋부터는 커밋 ID가 원본과 달라요.
- 공개 저장소예요(2026-12-06 공개). 공개 전에 전체 이력에서 비밀번호·키·접속 정보를 검사했고, 걸리는 값이 없어 그대로 공개했어요.

---

# IctSKAISvr

스마트 횡단보도 AI 처리 웹 서버