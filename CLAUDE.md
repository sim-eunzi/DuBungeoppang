# DuBungeoppang (두의 붕어빵가게)

- 매 작업을 시작할 때 [DEV_PLAN.md](DEV_PLAN.md)(작업 순서·숫자·완료 기준)와 [PROGRESS.md](PROGRESS.md)(진행표·정할 것)를 읽는다.
- 작업을 끝내면: DEV_PLAN.md 체크박스 → PROGRESS.md 진행률 표·진행 기록·다음 할 일 → 작업 묶음이 끝났으면 `unity-screenshot` 스킬로 스크린샷 → 커밋.
- PROGRESS.md는 사람이 읽는 문서라 짧고 쉬운 말로 쓴다. 상세 단계와 숫자는 DEV_PLAN.md에만 쓴다.
- 사용자는 심은지다. 끝낸 담당: 공통 준비, 굽기(F1), 시작 안내·프롤로그(F5). 판매(F2)는 아현. 지금 담당은 A: 지은 지나가기·전화(F3·F4, `feature/jieun`, `Test_Jieun`, 12/5 23시 마감). B 엔딩·타이머(F6·F7, `feature/ending-hud`)는 아현이라 요청 없이 손대지 않는다(12/3 역할 배분, `Docs/Plan/`). 메인 씬·통합은 두원 담당이라 손대지 않는다.
- 작업 전에 브랜치를 확인한다: 공통 준비와 `Assets/_Project/Shared/`·`Packages/`·`ProjectSettings/`·`Base_Stall`은 `main`, 기능은 DEV_PLAN "담당과 브랜치"의 `feature/*`. 기능 브랜치에서는 그 기능 폴더와 그 테스트 씬만 고친다. 공용 파일을 고쳐야 하면 멈추고 사용자에게 알린다. 진행 문서(PROGRESS.md, DEV_PLAN.md)도 공용 파일이라 `main`에서 고쳐 커밋하고, 기능 브랜치에서는 `git merge main`으로 받는다.
- 사용자는 Unity 초보 웹(TypeScript) 개발자다. 단계마다 웹 비유로 짧게 설명한다.
- Unity 작업은 Unity MCP(`unityMCP`, HTTP `127.0.0.1:8080`)로 한다. 바꾼 뒤 `read_console`로 에러를 확인하고 씬을 저장한다.
- 메인 씬은 선두원만 저장한다. 내 작업은 테스트 씬(`Assets/Scenes/Test_Eunji_*.unity`)과 `INT_` 프리팹으로 한다.
- 같이 쓰는 값(`Fish.state`, `Mold.*`, `Shop.*`)의 이름은 바꾸지 않는다.
- 외부 패키지 설치, 빌드, 팀원 파일 수정은 사용자에게 먼저 묻는다.
- git(로컬 `main`)에 작업 단위가 끝날 때마다 알아서 커밋한다. 씬은 저장한 뒤에 커밋하고, 메시지는 한국어로 `feat:`/`fix:`/`chore:`/`docs:` 접두어를 쓴다. 원격은 `origin` = https://github.com/sim-eunzi/DuBungeoppang (공개 저장소). push는 사용자가 요청할 때 한다.
- 파일 이름은 영어로만 쓴다(한글 이름은 Unity에서 글자가 풀려 보인다).
- 이 맥에서는 Unity가 git을 실행하지 못한다. git URL 패키지는 터미널로 받아 Install package from disk로 넣는다.
