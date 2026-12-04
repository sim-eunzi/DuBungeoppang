# DEV_PLAN — 작업 순서와 상세 (AI가 보고 작업하는 문서)

사람이 보는 진행표와 개발일지는 [PROGRESS.md](PROGRESS.md). 이 문서는 무엇을 어떤 순서로, 어떤 숫자로 만드는지 적는다.

기준 문서(`Docs/Design/`): [개발명세서 DevSpec.pdf](Docs/Design/DevSpec.pdf), [개발안내 DevGuide.pdf](Docs/Design/DevGuide.pdf), [설계서 DesignDoc.pdf](Docs/Design/DesignDoc.pdf). 아래 "설계서: pN"은 DesignDoc.pdf의 쪽, "개발안내 pN"은 DevGuide.pdf의 쪽이다. PDF를 읽을 때는 `uvx --from pypdf`로 글자를 뽑아 읽는다.

## 쓰는 법

1. 작업을 시작하기 전에 이 문서에서 해당 작업 ID(예: `F2-05`)와 설계서 쪽수를 확인한다.
2. 설계서 숫자를 그대로 쓴다. 숫자를 바꿔야 하면 PROGRESS.md "같이 정할 것"에 적고 사용자에게 알린다.
3. 체크박스는 이 문서에서 고친다(`- [x]`). 고친 뒤 PROGRESS.md의 진행률 표도 같이 고친다.
4. 작업 묶음이 끝나면 `unity-screenshot` 스킬로 스크린샷을 찍고(이름은 각 묶음의 "스크린샷"), 커밋한다.
5. 작업 전에 지금 브랜치가 그 기능의 브랜치인지 확인한다(아래 "담당과 브랜치").

## 담당과 브랜치

| 기능 | 담당 | 브랜치 | 폴더 | 테스트 씬 |
|---|---|---|---|---|
| S 공통 준비 (S-01~S-12) | 은지 | `main` | `Assets/_Project/Shared/` | `Base_Stall` |
| F2 판매 | 아현 | `feature/sales` | `Assets/_Project/Sales/` | `Test_Ahyeon_Sales` |
| F1 굽기 | 은지 | `feature/baking` | `Assets/_Project/Baking/` | `Test_Eunji_Baking` |
| F3 지은 지나가기 + F4 전화 (A) | 은지 (A) | `feature/jieun` | `Assets/_Project/Jieun/` | `Test_Jieun` |
| F5 시작 안내·프롤로그 | 은지 | `feature/prologue` | `Assets/_Project/Prologue/` | `Test_Eunji_Prologue` |
| F6 결과·엔딩 + F7 타이머·동전 (B) | 은지 (B, 12/4 아현에게서 넘겨받음) | `feature/ending-hud` | `Assets/_Project/EndingHUD/` | `Test_Ending` |
| F8~F10 메인 씬 옮기기 | 두원 | `feature/main-scene` | `Assets/_Project/Layout/` | `Main` (+ `Docs/DevLog_Duwon.md`) |
| F14 통합 | 두원 | `feature/integration` | 메인 씬에 `INT_` 6개 | `Main` |

12/3 역할 배분([Docs/Plan/RemainingWork_Roles_1203.pdf](Docs/Plan/RemainingWork_Roles_1203.pdf)): 끝난 것은 공통 준비·굽기·프롤로그(은지), 판매(아현). 남은 네 기능은 은지·아현이 **A(지은 F3·F4)**와 **B(엔딩 F6·F7)**로 나눠 맡는다(12/4: A = 은지, B = 아현). A와 B는 서로 기다리지 않는다: B는 테스트 키로 `Shop.Caught("테스트")`를 불러 들킨 상황을 만든다. 12/4 23시까지 A가 지은 등장·경고를 못 끝내면 12/5에 B가 전화(F4)를 맡는다. 두원은 메인 씬 옮기기·Quest 확인·통합·최종 빌드, 진혁은 결정·에셋·체험 테스트·결과물 확정·발표 준비. 사람별 가이드: [은지·아현](Docs/Plan/Guide_EunjiAhyeon_1203.pdf), [두원](Docs/Plan/Guide_Duwon_1203.pdf), [진혁](Docs/Plan/Guide_Jinhyeok_1203.pdf).

### 마감 (12/3 개정, 모두 밤)

| 언제 | 무엇 |
|---|---|
| 12/4 23시 | 두원 메인 씬 PR(`feature/main-scene`), A 지은 등장·경고 진행 공유, B 타이머 |
| **12/5 23시** | **만들기 마감**: `feature/jieun`(INT_Jieun), `feature/ending-hud`(INT_HUD, INT_Ending) PR. 24시까지 서로 확인하고 `main`에 합침. 이후 새 기능 없음 |
| 12/6 20시 | 두원 통합 PR(`feature/integration`) → 은지·아현이 바로 합치고 버그 수정, 큐브 → 팀 모델 시작. 21시부터 체험자 3명 |
| 12/7 21시 | 팀 모델 교체·버그 수정 `main`에. 22시 `main` 고정 → 최종 빌드 |
| 12/8 | 작업 없음(급한 버그는 진혁에게 먼저) · 12/9 최종발표 |

공용 파일(`Shop`, `Fish`, `Mold`)은 공통 준비 담당(은지)이 `main`에서만 고친다. 다른 기능은 이 값을 읽거나 정해진 함수만 불러서, 공용 파일에서 컨플릭트가 나지 않게 한다.

### 컨플릭트를 막는 규칙

1. **공용 파일은 `main`에서만 고친다.** `Assets/_Project/Shared/`(Shop.cs, Fish.cs, Mold.cs), `Packages/`, `ProjectSettings/`(태그·레이어 포함), `Base_Stall.unity`. 기능 브랜치에서는 읽기만 한다.
2. **브랜치는 S-01~S-12가 `main`에 올라간 뒤에 딴다.** 그 전에 딴 브랜치는 `git merge main`으로 받아 온다.
3. **각 브랜치는 자기 폴더와 자기 테스트 씬만 만든다/고친다.** 테스트 씬은 `Base_Stall`을 복사해서 만든다. 메인 씬(`Main`)은 선두원만 저장한다.
4. **공용 값이 더 필요하면** 공통 준비 담당(은지)에게 요청하거나 `chore/shared-<내용>` 작은 브랜치 → `main`에 먼저 합친 뒤, 각 기능 브랜치에서 `git merge main`.
5. **작게 자주 합친다.** `INT_` 프리팹 하나가 돌아가면 PR → `main`. 12/6에 한꺼번에 합치지 않는다.
6. 같은 에셋(머티리얼, 그림)을 두 브랜치에서 각자 새로 만들지 않는다. 둘 다 쓸 것은 `Shared/`에 `main`으로 먼저.

## 규칙

- 씬: 각자 테스트 씬에서만 작업(위 표). 메인 씬은 선두원만 저장.
- 결과물: 기능마다 `INT_이름` 프리팹(그 기능 폴더의 `Prefabs/`).
- 스크립트: 그 기능 폴더의 `Scripts/`. 같이 쓰는 값 이름은 바꾸지 않는다(아래 표).
- 고칠 숫자는 인스펙터 public 필드로 둔다. 다른 사람이 읽을 값은 `Awake`에서 static으로 옮기고, static은 `Awake`에서 처음 값으로 돌린다.
- 판정은 거리, 각도, 트리거 상자, 타이머로만. 물리·유체 시뮬레이션, 음성 인식, 무작위는 쓰지 않는다.
- 모든 순간에 소리와 화면 표시를 같이 낸다(설계서 p27~29).
- 큐브로 먼저 돌아가게 만들고, 모델 교체는 12/7 이후(F15).
- 테스트: XR Device Simulator. 손 선택 T(왼)/Y(오), 잡기 G, 트리거 마우스 왼쪽, Primary B, Secondary N.

## 같이 쓰는 값

| 값 | 형태 | 쓰는 쪽 | 읽는 쪽 |
|---|---|---|---|
| `Fish.state` | enum `BakeState { Raw, Perfect, Burnt }` | 굽기 (뒤집는 순간 한 번) | 판매 (결제값, 손님 반응) |
| 태그 `"Fish"` | Tag | 굽기 (프리팹에 미리) | 판매 (봉투 상자) |
| `Mold.Combo`, `Mold.BurntCount`, `Mold.Tray` | static int, int, `Fish[12]`(쟁반 칸, 빈 칸은 null) | 굽기 | 결과 카드 |
| `Shop.Phase` | enum `Intro, Tutorial, Business, Result` | 판매·엔딩 | 전원 |
| `Shop.Money`, `Shop.AddMoney(int 만원, Vector3 위치)` | static | 판매 (콤보 보너스는 굽기가 호출) | 전원 |
| `Shop.PerfectPrice` | static int (인스펙터 `perfectPrice` 기본 500) | 판매 | 굽기 |
| `Shop.EventActive` | static bool | 지은 | 판매 (손님 멈춤) |
| `Shop.OrderIndex`, `Shop.Missed`, `Shop.SoldPerfect`, `Shop.SoldRaw` | static int | 판매 | 결과 카드 |
| `Shop.Caught(string 이유)` | static 함수 | 지은 | 엔딩 |
| `Shop.BaseEyeHeight` | static float (m) | 시작 안내 (키 측정) | 지은 (숨기 판정) |
| `Shop.TimeLeft` | static float (초, 120 → 0) | 판매 (`Shop`이 장사 중 줄임) | 타이머 |
| `Shop.OnEnded` | static `event Action<bool, string>` (들켰는지, 이유) | 판매 (`Shop`이 120초 끝·`Caught` 때 한 번) | 엔딩 |

파일 위치: `Shop.cs`, `Fish.cs`, `Mold.cs`는 `Assets/_Project/Shared/Scripts/`. `Shop`의 판매 로직(손님, 봉투)은 `Sales/` 폴더의 다른 스크립트에 두고, `Shop.cs`에는 같이 쓰는 값과 장사 시간·끝 처리만 둔다.

## 작업 순서

```
S  공통 준비 ──┬─ S-10 Shop.cs 뼈대 ── F2 판매 ─────────┐
               └─ S-11 Fish/Mold 뼈대 ── F1 굽기 ────────┤
                  F5 시작 안내·프롤로그 (S 다음 아무 때나) ┤
                  F3 지은 지나가기 → F4 전화 (Shop 뼈대 뒤) ┤
                  F7 타이머·동전 (Shop 뼈대 뒤)            ├─ F6 결과·엔딩 ── P1 통합
```

뼈대(S-10, S-11)를 먼저 올리면 F1·F2·F3·F5는 서로 기다리지 않고 동시에 만들 수 있다.

---

## S. 공통 준비 — 은지 · `main`

설계서: p2~3(범위), 개발안내 p6~7(배치)

- [x] S-01 프로젝트 폴더 `~/DuBungeoppang`, git, GitHub `sim-eunzi/DuBungeoppang`
- [x] S-02 MCP for Unity(OpenUPM 10.3.0), glTFast 6.21.0
- [x] S-03 에셋을 `Assets/_Team/`로 복사, 파일 이름 영어로
- [x] S-04 테스트 씬 `Test_Eunji_Layout`: Living·Stall·Street 계층, `Spot_*` 자리, 모델 배치
- [x] S-05 굽는 화면 설계: 눈높이 1.6m, 38° 내려다볼 때 틀·다이얼·주전자·주걱·쟁반·봉투·벨·글자판·손님이 한 화면, 모두 60cm 안
- [x] S-06 공용 기본 씬으로 정리: `Test_Eunji_Layout`을 `Assets/Scenes/Base_Stall.unity`로 복사, 각자 `Test_<이름>_<기능>`으로 복사해서 작업(은지는 `Test_Eunji_Baking`)
- [x] S-07 XR 패키지: XRI 3.1.3, OpenXR 1.16.1, XR Management 4.5.4, Oculus 4.5.4. XRI Samples "Starter Assets", "XR Device Simulator" 임포트 (설치 전 사용자 OK)
- [x] S-08 Android 빌드 타깃, Min SDK 32, ARM64, IL2CPP, Input System. XR Plug-in Management: Android → OpenXR(Meta Quest Support, Oculus Touch Controller Profile), Mac/PC → OpenXR(Oculus Touch Controller Profile)
- [x] S-09 XR Origin(XRI 기본 프리셋)을 `StandPoint`에 두고 Locomotion(Move, Turn, Teleportation, Climb, Jump) 끄기. 잡기는 Near-Far Interactor. 직접 추가한 Ray Interactor가 있으면 Select/Activate/UI Press 입력이 비어 있지 않은지 확인
- [x] S-10 `Assets/_Project/Shared/Scripts/Shop.cs` 뼈대: 위 표의 이름과 형태 그대로(`TimeLeft`, `OnEnded` 포함). 장사 120초 타이머(`TimeLeft`)와 `Caught`/120초 끝에 `Phase = Result` + `OnEnded` 한 번 부르기까지만. 태그 `Fish` 추가
- [x] S-11 `Assets/_Project/Shared/Scripts/Fish.cs`(`BakeState` enum, `state`), `Mold.cs`(static `Combo`, `BurntCount`, `Tray`) 뼈대
- [x] S-12 기능 폴더 6개(`Shared`, `Sales`, `Baking`, `Jieun`, `Prologue`, `EndingHUD`, 각 `Scripts/`·`Prefabs/`) 만들고 `main`에 push → 기능 브랜치 따기 (`feature/baking` 만듦, 나머지 브랜치는 담당이 정해지면)

완료 기준: 시뮬레이터로 Play 했을 때 서는 자리에서 손으로 큐브를 잡을 수 있고, 걷기·회전은 안 되고, 콘솔 에러 0.
스크린샷: `S-05_BakingView_Down38.png`, `S-05_Stall_CustomerSide.png`, `S-09_XR_Play.png`

---

## F2. 판매 — 아현 · `feature/sales`

설계서: p14~16(판매, 손님 규칙, 가격), p23~24(숫자 표)
완료 기준: 주문 수만큼 봉투에 넣으면 결제, 30초 지나면 손님 떠남.
먼저 할 것: 굽기를 기다리지 않는다. 상태를 인스펙터로 정한 큐브 붕어빵(태그 Fish, `Fish` 컴포넌트, XR Grab Interactable) 몇 개를 쟁반에 두고 시작한다.
만들 파일(`Sales/`): `Customer.cs`, `BagBox.cs`, `SalesManager.cs`(주문 목록·연습 손님), `INT_Sales.prefab`. `Shop.cs`(Shared)에 판매에 필요한 값이 더 생기면 `main`에서 고친다

- [x] F2-01 손님 자리 2곳(`CustomerSpot_L/R`)에 `Customer.cs` 1개씩. 위치는 테스트 씬 값(좌우 45cm, 앞 150cm. 설계서 35·100cm에서 바뀜, PM 확인 중)
- [x] F2-02 등장: 자리가 빈 뒤 3초, 0.3초 동안 크기 0→1(걷지 않음). 장사 시작 때는 두 자리 모두 3초 뒤
- [x] F2-03 주문: `Shop.OrderIndex`로 목록 `{2,1,3,2,2,1,3,2}`를 차례로, 끝나면 처음부터. 동시에 오면 왼쪽 먼저
- [x] F2-04 말풍선(World Space): 붕어빵 그림 n개 + "×n", 둘레 링(남은 시간), 봉투 숫자 "0/n"
- [x] F2-05 기다림 30초: 매 프레임 `Time.deltaTime`만큼 감소. 남은 15초 노란 링·땀방울, 남은 7초 빨간 링·느낌표·"빨리요!"
- [x] F2-06 시간 끝: "흥!" 하고 떠남, 0원, 봉투 속 붕어빵 버림, `Shop.Missed++`, 콤보는 그대로
- [x] F2-07 봉투 상자: 손님마다 1개, 20×20×20cm 트리거, `Spot_Bag_L/R`. `OnTriggerStay`에서 태그 "Fish"이고 `XRGrabInteractable.isSelected`인 것만 담음 → 값 합계에 더하고 Destroy, 숫자 오름, 바스락 소리, 짧은 진동. 쟁반 위·꺼내는 중인 붕어빵은 안 담음
- [x] F2-08 덤 없음: 주문 수를 넘으면 안 담음. 손님이 없거나 주문이 차면 상자를 끔
- [x] F2-09 결제: 봉투 수 = 주문 수가 된 프레임에 `Shop.AddMoney(완벽 수 × P + 덜 익음 수 × 0.4P, 손님 머리 위)`. P = `Shop.PerfectPrice`(500). 머리 위 "+900만" 1초, 동전 소리. `SoldPerfect/SoldRaw` 더하기
- [x] F2-10 반응: 모두 완벽이면 "와!"·하트·큰 동전 소리, 덜 익음이 있으면 시무룩 "덜 익었네…" 1초
- [x] F2-11 떠남: 봉투가 손님 쪽으로 0.5초, 손님이 1초 동안 뒤로 1m(`Vector3.MoveTowards`) 미끄러지며 사라짐, 자리 빔
- [x] F2-12 지은 이벤트 중(`Shop.EventActive`): 기다림과 다음 손님 3초가 멈추고 말풍선 "…". 담기·결제는 됨
- [x] F2-13 연습 손님(`Phase == Tutorial`): 왼쪽 1곳, 2마리, 재촉 없음. 첫 판매 또는 60초에 `Phase = Business`. 60초면 "다음에 올게요"(0원)
- [x] F2-14 `Shop`: Phase가 Result면 `AddMoney` 무시. 장사 120초 끝은 `LateUpdate`에서 확인(같은 프레임 결제가 먼저)
- [x] F2-15 장사 끝: 기다리던 손님은 놓친 손님 아님(멈췄다가 결과 카드와 함께 사라짐), 덜 찬 봉투·쟁반·손의 붕어빵은 0원
- [x] F2-16 `INT_Sales` 프리팹으로 묶고 단톡 "OO 올림"

테스트: 인스펙터에서 붕어빵 상태를 Perfect/Raw로 바꿔 두고, G로 잡아 봉투에 넣어 금액(완벽 2 = 1,000만, 덜 익음 2 + 완벽 1 = 900만) 확인. 30초 기다려 떠나는지, `Missed` 증가 확인.
스크린샷: `F2_Customer_Order.png`(말풍선·링·0/n), `F2_Payment.png`(+금액 글자), `F2_Leave_Angry.png`(빨간 링·흥)
상태: PR #3으로 `main`에 합침. 만든 파일: `BagBox`, `Customer`, `OrderBubble`, `SalesManager`, `SalesTestPhase`(테스트 전용), `INT_Sales`. 남은 것: 시뮬레이터 손 조작 확인, 헤드셋

---

## F1. 굽기 — 은지 · `feature/baking`

설계서: p8~11(굽기, 다이얼, 콤보), p21~23(숫자 표)
완료 기준: 기울이면 반죽, 팥 넣으면 다이얼, 손목 돌려 뒤집으면 상태 결정.
만들 파일(`Baking/`): `MoldStation.cs`(틀 하나의 굽기 단계), `Kettle.cs`, `BeanScoop.cs`, `Dial.cs`, `ReturnHome.cs`(놓으면 1초 뒤 제자리), `BakingTestPhase.cs`(테스트 씬 전용, 키보드 1·2·3으로 Phase 전환), `Fish.prefab`, `INT_Baking.prefab`. `Fish`/`Mold` 값 이름은 Shared 그대로 쓴다

- [x] F1-01 2구 틀 1개를 프리팹으로 만들어 2개 복사(틀 A, B → `Spot_MoldA/B`, 테스트 씬 기준 좌우 17cm·앞 21cm·높이 1.09m)
- [x] F1-02 반죽: 주전자 주둥이 끝(spout)과 칸의 거리 12cm 안 + 45° 넘게 기울임이 0.8초 누적
- [x] F1-03 팥: 주걱 끝과 칸 거리만, 0.3초 누적. 반죽 뒤 5초 지나면 주걱이 빛남(벌칙 없음)
- [x] F1-04 뚜껑 자동 닫힘 0.3초. 팥이 들어간 순간이 굽기 0초
- [x] F1-05 다이얼(`Spot_DialA/B`): 0~6초 흰색(144°), 6~10초 초록(96°, 6초에 김·빛·"띵"·진동), 8.5초부터 손잡이 주황 깜빡임·지글 소리 커짐, 10초부터 빨강(120°)·검은 연기, 15초 자동 버림(탄 채 뒤집혀 쓰레기통, 콤보 0)
- [x] F1-06 뒤집기: 틀을 잡은 순간 대비 컨트롤러 회전 75°. 잡은 동안 틀이 손목을 따라 돎. 그 순간 `Fish.state` 결정(6초 전 Raw, 6~10초 Perfect, 10초 뒤 Burnt)
- [x] F1-07 판정 표시 1초(허연 붕어빵 / 체크·빛 / 엑스·연기). 뒤집고 1초 뒤 0.5초 동안 쟁반으로 이동(탐은 쓰레기통). 쟁반이 꽉 차면 쓰레기통. 빈 칸은 그 칸 붕어빵이 null인지로 셈
- [x] F1-08 콤보: 완벽이 이어진 횟수(틀 구분 없이). 덜 익음·탐이면 0. 완벽으로 뒤집는 순간 `Shop.AddMoney(100 × (n-1), 틀 위치)` 최대 400, "콤보 3! +200만" 1초, 효과음 한 음씩 높아짐(5단계)
- [x] F1-09 연습 손님 동안: 바늘이 8초(초록 가운데)에서 멈춤, 6초 전에는 돌려도 안 뒤집힘 + "초록이 되면 돌려요". 장사 시작하면 8초부터 다시 움직임
- [x] F1-10 `INT_Baking` 프리팹

**12/4 변경: 2구 틀 2개 → 1구 틀 8개** (실제 노점처럼 틀 하나에 한 마리. 판 방식 8구는 쓰지 않음. A를 끝낸 뒤 `feature/baking`에서)
- [x] F1-11 `MoldStation`의 칸 수를 2 → 1로(배열 `cells`/`batter`/`beans` 크기 1), 틀마다 반죽 → 팥 → 다이얼 → 손목 75° 뒤집기는 그대로
- [x] F1-12 틀 8개를 2줄×4개로 배치(`Spot_Mold1~8`, 다이얼 자리 8곳). 서는 자리에서 모두 60cm 안인지 확인(펼친 틀 약 19×18cm라 깊이가 빠듯함)
- [x] F1-13 모델: 1구 틀 `Assets/_Team/Models/BungeoMold`(배율 약 0.10, 파일에서 세워져 있어 X -90°). 메시를 반으로 잘라 `Baking/Models/BungeoMold_L/R`로 반쪽 뚜껑을 만듦(새 모델 요청 안 함). 버너는 `Stovetop_1Burner` 4개(틀 2개당 1개)
- [x] F1-14 `INT_Baking` 갱신. 탄 수는 틀 1개 = 1마리라 결과 카드에서 `BurntCount` 그대로(B에 알림). 공급이 4 → 8마리로 늘어 쟁반 12칸·완벽 값은 12/6 체험 때 확인

테스트: 주전자를 G로 잡아 기울이기(마우스로 회전), 주걱 대기, 다이얼 색 변화, 틀 잡고 회전해서 상태 3가지 확인.
스크린샷: `F1_Dial_Green.png`, `F1_Flip_Result.png`, `F1_Combo.png`, GIF `F1_Baking_v2.gif` / 1구 틀 8개: `F1_8Molds_View.png`, `F1_8Molds.gif`·`.mp4`, `F1_FlipOut_Close.mp4`, `F1_Combo_v2.png`, `F1_Combo.mp4`
상태: PR #1로 `main`에 합침. 12/4 1구 틀 8개(F1-11~14) 끝, `feature/baking` [PR #4](https://github.com/sim-eunzi/DuBungeoppang/pull/4) 리뷰 중. 배치 B안(틀 중심 x ±0.095·±0.285, z 0.14/0.35, 붓는 점 가로 최대 0.45m). 같이 넣은 것: 붓는 동안 반죽이 퍼짐, 무쇠색 틀(`BK_MoldIron`), 동그란 다이얼, 나무 손잡이, 김 파티클(탈 때 검은 연기), 틀 밑 불빛, 뒤집은 뒤 틀을 바로 놓고 뚜껑을 열어 홈에서 꺼냄, 판정·콤보 글자 색·그림자·튀는 효과. 테스트 씬에서만 옮긴 공용 자리(`Spot_Mold1~8`, 버너·주걱·주전자·벨·쟁반)는 통합 때 `Base_Stall`·메인 씬에 반영. 남은 것: 시뮬레이터 손 조작·소리·헤드셋 확인, 튀는 동전. 진혁이 12/4에 8구 판 한 번에 굽기를 제안 → 의견 묻는 중

---

## F3. 지은 지나가기·숨기 — 은지(A) · `feature/jieun`

설계서: p17~19, p25(숫자 표)
완료 기준: 20cm 숙이면 숨음, 안 숨은 채 1초면 들킴.
만들 파일(`Jieun/`): `Jieun.cs`(전화와 같이), `INT_Jieun.prefab`. `Shop.EventActive`, `Shop.Caught(이유)`만 부른다

- [x] F3-01 시각표: 장사 30초(경고 5초, 보는 구간 35~38초, 끝 41초), 92초(경고 3초, 95~98초, 끝 101초). 먼저 30초·55초·92초로 건너뛰는 테스트 키부터 넣는다
- [x] F3-02 경고: 왼쪽 끝에서 가운데(앞 5m)까지 `Vector3.MoveTowards`(속도 = 4m ÷ 경고 초), 머리 위 빨간 경고 링·느낌표, 메뉴판 테두리 빛, 글자판 안내 + 3·2·1, 하이힐 발소리·경고음·양손 진동 0.3초
- [x] F3-03 숨음 판정(둘 중 하나): 머리 높이 `XROrigin.CameraInOriginSpaceHeight ≤ Shop.BaseEyeHeight - 0.20`, 또는 메뉴판(`isSelected`, 머리에서 30cm 안, 거리 쪽 방향에서 60° 안). 숨으면 화면 가장자리 어둡게 + "숨음" 아이콘
- [x] F3-04 보는 구간 3초: 매 프레임 판정, 안 숨은 시간 1.0초 연속이면 `Shop.Caught("숨지 않았어요")`. 다시 숨으면 0. 안 숨는 순간 "어…?"·심장 소리·빨간 테두리·강한 진동
- [x] F3-05 떠남 3초: 오른쪽으로 걸어 나감, "휴~", 초록 체크, "지나갔다!"
- [x] F3-06 `Shop.EventActive`: 경고 시작부터 떠남 끝까지 true
- [x] F3-07 메뉴판을 보는 구간에 놓으면 1초 뒤 고리로 돌아감
- [x] F3-08 `INT_Jieun` 프리팹

스크린샷: `F3_Warning_v2.png`, `F3_Hidden_v2.png`, `F3_Caught_v2.png`, 영상 `F3F4_Guide_Play.mp4` (12/4 PR #5로 `main`에 합침)

---

## F4. 지은 전화 — 은지(A) · `feature/jieun`

설계서: p19~20, p25~26(숫자 표)
완료 기준: 귀에 대면 받기, 질문 뒤 탁상 벨 치면 성공.

- [x] F4-01 장사 55초 울림 8초(왼쪽 거치대 폰 흔들림, 화면 "지은", 벨소리, 왼손 진동 0.3초 ×2) → 못 받으면 "부재중 1"·문자 "왜 안 받아?" → 2초 뒤 다시 울림 8초 "마지막!" → 못 받으면 `Caught("전화를 안 받았어요")`
- [x] F4-02 받기: 폰 `isSelected` + 카메라까지 20cm 안이 0.3초
- [x] F4-03 통화 0~6초: 녹음 대사 2초씩(`Audio/Voice_Temp/voice_temp_jieun_01`, `du_01`, `jieun_02`). 폰을 놓거나 45cm 밖이 2.0초면 `Caught("폰을 귀에서 뗐어요")`, 떨어지는 순간 "여보세요? 자기야?"
- [x] F4-04 둘러대기: 질문 뒤 4초 동안만 두 컨트롤러와 벨 윗면 거리 8cm 안이면 성공 → "띵!", 두 "아, 탕비실 전자레인지야.", 지은 "고생해♥ 일찍 와.". 4초 안에 못 치면 `Caught("전자레인지 핑계를 못 댔어요")`. 남은 2초부터 벨 빨간 깜빡임
- [x] F4-05 끝: "통화 성공!", 폰이 1초 뒤 거치대로, `EventActive = false`, 늦어도 87초
- [x] F4-06 벨은 둘러대기 4초 밖에서는 소리 없음

스크린샷: `F4_Ringing_v2.png`, `F4_Bell_v2.png`

---

## F5. 시작 안내·프롤로그 — 은지 · `feature/prologue`

설계서: p4~8(프롤로그), p26~27(숫자 표)
완료 기준: 대기 화면 → TV → 잔고 → 뉴스 → 결심 → 포장마차. 글자 화면으로 먼저.
만들 파일(`Prologue/`): `Prologue.cs`, `HeightCalibration.cs`, `ScreenFader.cs`(다른 기능은 `yield return ScreenFader.FadeOut(1f)`/`FadeIn(1f)`, `SetColor`만 부름), `INT_Prologue.prefab`. 테스트 키: Enter 단계 넘기기, P 거실 건너뛰기. `Shop.BaseEyeHeight`, `Shop.Phase`만 쓴다

- [x] F5-01 대기 화면: 트리거로 시작(`Phase = Intro`)
- [x] F5-02 시작 안내 15초: 안내 2초 → "똑바로 서서 앞의 TV를 보세요" 동안 키 측정 → 조작 그림 8초(`Art/Tutorial/Tutorial_Controller.png`)
- [x] F5-03 키 측정: 그동안 카메라 높이 최댓값 → `Shop.BaseEyeHeight`. 1.0~2.0m 밖이면 다시
- [x] F5-04 페이드 판: 메인 카메라 앞 1개(검은 판, 알파 0↔1). 엔딩 전환도 같이 씀
- [x] F5-05 가상 눈높이 1.60m: 페이드 중 XR Origin을 (1.60 - 잰 눈높이)m 옮김
- [x] F5-06 거실 4단계(`Prologue.cs`): 조작 없이 4초면 물건 빛·화살표, 8초면 자동 진행. 리모컨으로 TV 켜기 → 폰 집어 잔고(5,000만 → 1,500만, 6초) → 뉴스·인터뷰(`Art/Reuse/Story_News`, `Story_Balance`, `Story_Interview`) → 결심 "잔금일 60일 남았다♥" 4초
- [x] F5-07 페이드 2초 → 화면이 검을 때 XR Origin을 포장마차 `StandPoint`로(카메라 방향 맞춤) → `Phase = Tutorial`
- [x] F5-08 `INT_Prologue` 프리팹

스크린샷: `F5_TV_On.png`, `F5_Balance.png`, `F5_Decision.png`, GIF `F5_Prologue.gif`
상태: PR #2로 `main`에 합침(글자 화면 버전). 남은 것: 손으로 리모컨 트리거, 키 범위 밖 다시 재기, 헤드셋, 영상·그림으로 교체(F15)

---

## F6. 결과와 엔딩 3개 — 은지(B) · `feature/ending-hud`

설계서: p3~4(흐름·엔딩), p20(실패 순서)
완료 기준: 120초 끝 결과 카드 → 엔딩, 들키면 바로 현행범.

- [x] F6-01 결과 카드 8초: 모은 돈과 목표 대비 %, 완벽·덜 익음·탄 수, 최고 콤보, 놓친 손님. 탄 수는 `Mold.BurntCount`(마리 수). 지금 2구 틀이면 판 수는 `/ 2`지만, 1구 틀 8개로 바뀌면(F1-11) 마리 수 = 판 수라 그대로 씀
- [x] F6-02 엔딩 패널 프리팹 1개(매대 너머 World Space Canvas): 엔딩 이름, 그림 1장, 글자 2~3줄
  - 본전 같은 소리: 안 들키고 3,500만 이상 (`Art/Ending/Ending_Clear.png`)
  - 잔금 펑크: 안 들키고 3,500만 미만 (`Ending_Shortfall.png`)
  - 현행범: 들킨 순간
- [x] F6-03 `Shop.Caught(이유)`: 그 프레임에 `Phase = Result`, 굽기·손님·통화·타이머 멈춤, 같은 프레임 결제가 있어도 현행범. 빨간 화면에 지은 대사 + 이유 2초 → 현행범 엔딩 15초(결과 카드 없음)
- [x] F6-04 정상 종료: 결과 카드 8초 → 엔딩 12초
- [x] F6-05 엔딩 끝나면 `SceneManager.LoadScene`으로 다시 불러 대기 화면(static 초기화)

만들 파일(`EndingHUD/`): `ResultCard.cs`, `EndingPanel.cs`, `INT_Ending.prefab`. `Shop.OnEnded`를 구독하고 `Shop.Money`·`SoldPerfect`·`SoldRaw`·`Missed`, `Mold.Combo`를 읽기만 한다.

스크린샷: `F6_ResultCard.png`, `F6_Ending_Clear.png`, `F6_Ending_Caught.png`
상태: PR #6으로 `main`에 합침. 최고 콤보는 같이 쓰는 값에 없어(설계서 p31의 `Mold.MaxCombo`) `ResultCard`가 `Mold.Combo` 최댓값을 직접 센다. 들킨 이유가 "숨지 않았어요"면 지나가기 대사, 나머지는 전화 대사. 테스트 키(`Test_Ending`): 1 완벽, 2 덜 익음+탄, 3 놓침, 0 목표 채우기, 4 D-11, 5 시간 끝, 6 들킴(지나가기), 7 들킴(전화). 남은 것: 헤드셋 확인(글자 크기·자리, 소리), 판매·지은과 한 씬에서 같이, Main 씬을 Build Settings에 넣기(다시 불러오기가 빌드 번호를 씀)

---

## F7. 타이머·동전 카운터 — 은지(B) · `feature/ending-hud`

- [x] F7-01 기둥에 고정된 원형 타이머 + 잔금일까지 남은 날 "D-": 장사 120초 동안 D-60 → D-0(2초에 하루). `Shop.TimeLeft`를 읽기만
- [x] F7-02 "모은 돈 1,250만 / 3,500만" 표시, `AddMoney` 때 갱신

만들 파일(`EndingHUD/`): `TimerHUD.cs`(`Shop.TimeLeft`, `Shop.Money`를 읽기만), `INT_HUD.prefab`.

스크린샷: `F7_TimerMoney.png`
상태: PR #6으로 `main`에 합침. 기둥 안쪽 자리 `TimerAnchor` (-0.8, 1.5, 0.7), `MoneyAnchor` (0.8, 1.5, 0.7). D-10부터 빨강·째깍, 목표 넘으면 금색·"잔금 OK" 도장

---

## P1. 통합 이후 (12/6~7)

- [ ] F10 Quest 확인: 키 150cm대·180cm대 2명이 손 닿음, 20cm 숙여 숨기, 손님·지은 보임, 폰 귀에 대고 굽기·벨, 안경 없이 글자 — 두원·진혁 (12/5)
- [ ] F14 메인 씬 통합: `INT_Prologue` → `INT_Baking` → `INT_Sales` → `INT_Jieun` → `INT_HUD` → `INT_Ending` 순서로 넣고 처음부터 엔딩까지, 20시까지 `feature/integration` PR — 두원 (12/6). 메인 씬의 손님·봉투 모델은 끄고 `INT_Sales` 것을 씀
- [ ] F15 큐브 → 팀 모델, 글자 화면 → 영상·그림 — 은지·아현 (12/6 시작, 12/7 21시까지)
- [ ] F16 숫자 맞추기: 팀 밖 3명 중 2명 클리어, `perfectPrice`만 400~700 사이에서 — 진혁 (12/6 21시)
- [ ] F17 최종 빌드(12/7 22시 `main` 고정), 시연 영상(클리어 1판·들킴 1판), 발표 캡처 — 두원·진혁 (12/7)

P2(PM이 고를 때만): F18 인증샷·지인 손님·영상통화, F19 지은이 줄에 섬·엔딩 2개·밤 3번.
만들지 않는 것: 걷기·텔레포트 이동, 의심 게이지, 주식 재투자, 무작위 주문, 음성 인식, 글자 선택지.
