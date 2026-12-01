# DuBungeoppang (두의 붕어빵가게)

- 매 작업을 시작할 때 [PROGRESS.md](PROGRESS.md)부터 읽고, 끝나면 "진행 기록"과 "다음 할 일"을 고친다.
- 사용자는 Unity 초보 웹(TypeScript) 개발자다. 단계마다 웹 비유로 짧게 설명한다.
- Unity 작업은 Unity MCP(`unityMCP`, HTTP `127.0.0.1:8080`)로 한다. 바꾼 뒤 `read_console`로 에러를 확인하고 씬을 저장한다.
- 메인 씬은 선두원만 저장한다. 내 작업은 테스트 씬(`Assets/Scenes/Test_Eunji_*.unity`)과 `INT_` 프리팹으로 한다.
- 같이 쓰는 값(`Fish.state`, `Mold.*`, `Shop.*`)의 이름은 바꾸지 않는다.
- 외부 패키지 설치, 빌드, 팀원 파일 수정은 사용자에게 먼저 묻는다.
- 이 맥에서는 Unity가 git을 실행하지 못한다. git URL 패키지는 터미널로 받아 Install package from disk로 넣는다.
