# 두의 붕어빵가게 (DuBungeoppang)

3조 확장현실디자인 VR 기말 프로젝트. 결혼자금을 날린 두가 지은 몰래 붕어빵을 팔아 120초 안에 3,500만 원을 모으는 메타 퀘스트 게임.

- Unity **6000.0.80f1**, URP, XRI 3.1.3 + OpenXR(Meta Quest), 테스트는 XR Device Simulator
- 지금 상태: 공통 준비·굽기(F1)·프롤로그(F5)·판매(F2) `main`에 합침. 남은 지은·전화(A)와 엔딩·타이머(B)는 은지·아현이 12/5 23시까지 만듦. 자세한 건 [PROGRESS.md](PROGRESS.md)
- 체험: 이동 없이 제자리에서 손과 숙이기만. 시작 안내 → 거실 프롤로그 → 연습 손님 → 장사 120초 → 결과·엔딩

## 문서 안내

| 문서 | 누가 보나 | 내용 |
|---|---|---|
| [README.md](README.md) | 처음 받는 사람 | 여는 법, 파일 구조, 읽을 것 |
| [PROGRESS.md](PROGRESS.md) | 팀원 (사람) | 사람별 진행률, 기능별 진행표, 개발일지 4항목, 같이 정할 것 |
| [DEV_PLAN.md](DEV_PLAN.md) | AI (Claude) | 작업 순서, 작업 ID별 단계·숫자·완료 기준·스크린샷 이름 |
| [CLAUDE.md](CLAUDE.md) | AI (Claude) | 작업 규칙 (자동으로 읽힘) |
| [Docs/Design/DevSpec.pdf](Docs/Design/DevSpec.pdf) | 전원 | 개발명세서(7쪽): 기능 F1~F19, 범위, 같이 쓰는 값 |
| [Docs/Design/DevGuide.pdf](Docs/Design/DevGuide.pdf) | 전원 | 개발안내(10쪽): 일정, 담당, 예상 결과물, 화면 예시 |
| [Docs/Design/DesignDoc.pdf](Docs/Design/DesignDoc.pdf) | 전원 | 설계서 초안(41쪽): 판정과 숫자의 기준 |
| [Docs/Design/AssetSources.pdf](Docs/Design/AssetSources.pdf) | 전원 | 에셋출처(4쪽) |
| [Docs/Design/PlanningPresentation.pptx](Docs/Design/PlanningPresentation.pptx) | 전원 | 기획발표 슬라이드 |
| [Docs/Plan/RemainingWork_Roles_1203.pdf](Docs/Plan/RemainingWork_Roles_1203.pdf) | 전원 | 남은 작업과 역할 배분(12/3, PM): 날짜표, 순서, 지금 상태, 사람별 할 일, 정할 것 6개 |
| [Docs/Plan/Guide_EunjiAhyeon_1203.pdf](Docs/Plan/Guide_EunjiAhyeon_1203.pdf) · [Guide_Duwon](Docs/Plan/Guide_Duwon_1203.pdf) · [Guide_Jinhyeok](Docs/Plan/Guide_Jinhyeok_1203.pdf) | 각자 | 사람별 가이드(Claude에게 할 말 예시 포함) |
| [Docs/DevLog/DevLog_1203.pdf](Docs/DevLog/DevLog_1203.pdf) | 전원 | 12/2 팀 개발일지 |
| [Assets/_Team/Asset_Sources.md](Assets/_Team/Asset_Sources.md) | 전원 | 에셋 출처·라이선스, 같은 물건 중 추천 모델 |
| [Assets/_Team/Bungeoppang_RealReference.md](Assets/_Team/Bungeoppang_RealReference.md) | 모델·배치 | 실제 붕어빵 노점 기준(모양, 크기, 색) |

## 처음 여는 법

1. Unity Hub에서 **6000.0.80f1** 설치(Android Build Support 포함 권장).
2. 저장소 받기: `git clone https://github.com/sim-eunzi/DuBungeoppang.git`
3. Hub → **Projects → Add** → 받은 폴더 선택 → 열기. 처음엔 패키지를 받느라 몇 분 걸려요.
4. 씬: 공용 기본 씬 `Assets/Scenes/Base_Stall.unity`(XR 설정 끝남). 새 기능은 이걸 복사해서 `Test_<이름>_<기능>.unity`로 작업. 굽기는 `Test_Eunji_Baking`, 프롤로그는 `Test_Eunji_Prologue`를 Play

### 받았을 때 패키지 에러가 나면

| 증상 | 원인 | 해결 |
|---|---|---|
| `com.coplaydev.unity-mcp`를 못 찾음 / Scoped registry 에러 | Claude가 Unity를 조작할 때 쓰는 MCP for Unity 패키지예요. OpenUPM(`https://package.openupm.com`)에서 받는데, 네트워크가 막히면 실패해요 | 게임 실행에는 필요 없어요. `Packages/manifest.json`에서 `"com.coplaydev.unity-mcp"` 줄과 아래 `scopedRegistries` 블록을 지우고 다시 열면 돼요. **지운 manifest는 커밋하지 마세요** |
| `file:/Users/sim-eunzi/...` 경로를 못 찾음 | 예전 커밋에서 MCP 패키지를 이 맥의 폴더로 연결했었어요 | 최신 `main`을 받으면 OpenUPM 방식으로 바뀌어 있어요. 그래도 남아 있으면 위처럼 그 줄을 지우세요 |
| `.glb` 모델이 안 보임 | glTFast 패키지가 필요해요 | `com.unity.cloud.gltfast`가 manifest에 있는지 확인. 없으면 Package Manager → Unity Registry에서 glTFast 설치 |
| Safe Mode로 열림 | 위 패키지 에러 또는 스크립트 컴파일 에러 | Ignore로 열고 Console의 첫 빨간 에러를 확인 |
| Unity가 git 명령을 못 실행(`xcrun: error ... need 'x86_64'`) | Apple Silicon 맥에서 Unity 패키지 관리 프로그램이 Intel 모드로 돌아서 생기는 문제 | git URL 패키지는 터미널로 받아서 Package Manager → **Install package from disk**로 넣기 |

## 파일 구조

```
DuBungeoppang/
├─ README.md · PROGRESS.md · DEV_PLAN.md · CLAUDE.md
├─ Docs/
│  ├─ Design/                 팀 기획 문서 (DevSpec, DevGuide, DesignDoc, AssetSources .pdf, PlanningPresentation .pptx)
│  ├─ Plan/                   남은 작업·역할 배분과 사람별 가이드 (12/3)
│  ├─ DevLog/                 팀 개발일지 PDF (두원 개인 일지는 Docs/DevLog_Duwon.md 예정)
│  └─ Screenshots/            작업 스크린샷·GIF (작업ID_보는곳.png/.gif, Unity가 임포트하지 않음)
├─ .claude/skills/
│  └─ unity-screenshot/       스크린샷 찍는 Claude 스킬
├─ Assets/
│  ├─ _Team/                  팀 에셋 (배진혁 1차)
│  │  ├─ Models/              모델 (폴더마다 README.txt에 실제 크기 배율)
│  │  ├─ Audio/               SFX · Loops(Loop 켜기) · BGM · Voice_Temp(임시 음성)
│  │  ├─ Art/                 Concept · Signs · Reuse(발표 그림) · Ending · Tutorial · Phone · Particles · UI
│  │  ├─ Fonts/               Jua, Do Hyeon, Noto Sans KR, 검은고딕, 나눔손글씨 펜 (SIL OFL)
│  │  ├─ Asset_Sources.md
│  │  └─ Bungeoppang_RealReference.md
│  ├─ _Project/               우리가 만드는 것 (기능마다 폴더, 각 폴더에 Scripts/ · Prefabs/)
│  │  ├─ Shared/              Shop.cs, Fish.cs, Mold.cs — 같이 쓰는 값 (main에서만 고침, 공통 준비 담당 은지)
│  │  ├─ Sales/               판매: Customer, BagBox, OrderBubble, SalesManager, SalesTestPhase, INT_Sales (아현 · PR #3 합침)
│  │  ├─ Baking/              굽기: MoldStation, Kettle, BeanScoop, Dial, ReturnHome, BakingTestPhase, Fish·INT_Baking 프리팹 (은지 · PR #1 합침)
│  │  ├─ Jieun/               지은 지나가기·전화: Jieun, INT_Jieun (은지 · feature/jieun · Test_Jieun)
│  │  ├─ Prologue/            시작 안내·프롤로그: Prologue, HeightCalibration, ScreenFader, INT_Prologue (은지 · PR #2 합침)
│  │  ├─ EndingHUD/           결과·엔딩·타이머: INT_HUD, INT_Ending (아현 · feature/ending-hud · Test_Ending)
│  │  └─ Layout/              메인 씬 에셋 (두원 · feature/main-scene, 예정)
│  ├─ Scenes/
│  │  ├─ Base_Stall.unity          공용 기본 씬, XR 설정 포함 (main에서만 고침)
│  │  ├─ Test_Eunji_Layout.unity   배치·굽는 화면 설계 씬 (XR 없음)
│  │  ├─ Test_Eunji_Baking.unity   굽기 테스트 (키보드 1 연습 / 2 장사 / 3 끝)
│  │  ├─ Test_Eunji_Prologue.unity 프롤로그 테스트 (Enter 단계 넘기기, P 거실 건너뛰기)
│  │  └─ Test_Jieun / Test_Ending   A·B 테스트 씬(Base_Stall 복사) · Main은 선두원
│  └─ Settings/               URP 설정
├─ Packages/manifest.json     패키지 목록
└─ ProjectSettings/
```

씬 안 계층(`Test_Eunji_Layout`): `Living`(거실, TV, `Spot_Remote`, `Spot_Phone`) · `Stall`(포장마차, `StandPoint`, `Spot_MoldA/B`, `Spot_DialA/B`, `Spot_Kettle`, `Spot_BeanScoop`, `Spot_Tray`, `Spot_Bag_L/R`, `Spot_PhoneStand`, `Spot_MenuBoardHook`, `Spot_DeskBell`, `TextBoard`) · `Street`(`CustomerSpot_L/R`, `JieunPath_Start/End`, 가로등, 배경). 물건은 `Spot_` 아래 자식으로 두어 자리만 옮기면 같이 움직인다.

## 설계서에서 읽을 곳

문서는 `Docs/Design/`에 있다: [개발명세서](Docs/Design/DevSpec.pdf)(7쪽), [개발안내](Docs/Design/DevGuide.pdf)(10쪽), [설계서](Docs/Design/DesignDoc.pdf)(41쪽, 숫자 기준), [에셋출처](Docs/Design/AssetSources.pdf), [기획발표](Docs/Design/PlanningPresentation.pptx). 아래 쪽수는 설계서 기준.

| 맡은 일 | 먼저 읽을 곳 (설계서 쪽) | 같이 볼 것 |
|---|---|---|
| 모두 | p1~3 범위·흐름·엔딩, p12~13 같이 쓰는 값 | 개발명세서 전체, 개발안내 p2~3 일정 |
| 판매 (F2) | p14~16 판매·손님 규칙·가격, p23~24 숫자 | 개발안내 p9 판매 장면 |
| 굽기 (F1) | p8~11 굽기·다이얼·콤보, p21~23 숫자 | `Bungeoppang_RealReference.md` |
| 지은 지나가기 (F3) | p17~19, p25 숫자 | 개발안내 p10 경고 글자판 |
| 전화 (F4) | p19~20 전화·실패, p25~26 숫자 | `Audio/Voice_Temp/lines.txt` |
| 시작 안내·프롤로그 (F5) | p4~8, p26~27 숫자 | 개발안내 p9 프롤로그 장면 |
| 결과·엔딩 (F6) | p3~4, p20 실패 순서 | 개발안내 p10 결과 카드·현행범 |
| 소리·진동·화면 표시 | p27~29 | `Audio/` 파일 이름 |
| 공간 배치 | 개발안내 p6~7, p23~26 위치 숫자 | [Docs/Screenshots/S-05_*](Docs/Screenshots/) |

세부 작업 순서와 숫자는 [DEV_PLAN.md](DEV_PLAN.md)에 옮겨 두었다. 설계서와 다르게 정한 것은 [PROGRESS.md](PROGRESS.md) "같이 정할 것"에 있다.

## 분담과 브랜치

| 사람 | 기능 | 브랜치 |
|---|---|---|
| 심은지 | 공통 준비, 굽기(F1), 프롤로그(F5) | `main`(공통), `feature/baking`, `feature/prologue` |
| 송아현 | 판매(F2) | `feature/sales` |
| 심은지 (A) | 지은 지나가기(F3)·전화(F4) | `feature/jieun` |
| 송아현 (B) | 엔딩(F6)·타이머(F7) | `feature/ending-hud` |
| 선두원 | 메인 씬 옮기기(F8·F9), Quest 확인(F10), 통합(F14), 최종 빌드 | `feature/main-scene`, `feature/integration` |
| 배진혁 | 결정·에셋·체험 테스트(F16)·결과물 확정(F17)·발표 | (저장소 밖) |

- 공용 파일(`_Project/Shared/`, `Packages/`, `ProjectSettings/`, `Base_Stall`)은 `main`에서만 고친다. 기능 브랜치에서는 자기 폴더와 자기 테스트 씬만.
- 공용 값이 더 필요하면 작은 브랜치로 `main`에 먼저 합치고, 기능 브랜치에서 `git merge main`.
- `INT_` 프리팹 하나가 돌아가면 바로 PR → `main`. 자세한 규칙은 [DEV_PLAN.md](DEV_PLAN.md) "담당과 브랜치".

## 팀 규칙 (개발안내 기준)

- 각자 자기 테스트 씬에서 작업, 메인 씬은 선두원만 저장
- 다 되면 `INT_이름` 프리팹 + 단톡 "OO 올림"
- 안 정한 건 설계서 추천안대로, 막히면 24시간 안에 단톡
- 파일 이름은 영어로만
- 12/5(토) 23시 만들기 마감(24시까지 `main`에 합침), 12/6 20시 통합 PR, 12/7 21시 팀 모델·22시 `main` 고정, 12/9 발표. 12/5 23시 이후 새 기능 없음
