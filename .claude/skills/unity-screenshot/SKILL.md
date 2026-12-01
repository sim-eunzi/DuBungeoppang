---
name: unity-screenshot
description: 두의 붕어빵가게(DuBungeoppang) Unity 작업 화면을 Unity MCP로 찍어 Docs/Screenshots에 작업 ID 이름으로 저장하고 PROGRESS.md 진행표·개발일지에 링크한다. "스크린샷 찍어줘", "캡처해줘", "작업 화면 남겨줘", "개발일지용 사진", 또는 DEV_PLAN.md의 작업 묶음 하나를 끝냈을 때 쓴다.
---

# unity-screenshot

DEV_PLAN.md의 작업 묶음이 끝나면 화면을 찍어 남긴다. 개발일지(PROGRESS.md "이번 주 개발일지" 3번)와 단톡 보고에 그대로 쓴다.

## 순서

1. **준비**
   - `mcpforunity://instances`로 Unity 연결 확인. 없으면 사용자에게 Unity의 Window → MCP for Unity에서 Session Active인지 확인해 달라고 한다.
   - 찍을 씬이 열려 있고 저장됐는지 확인한다(`manage_scene` get_active, isDirty가 false).
   - Play 중이면 Play 화면을 찍을지, 멈추고 찍을지 사용자에게 맞춘다(Play 중 바뀐 값은 멈추면 사라진다).

2. **이름 정하기**: `작업ID_보는곳.png`
   - 작업 ID는 DEV_PLAN.md의 묶음 ID나 작업 ID(`S-05`, `F2`, `F2-09`). 묶음마다 적힌 "스크린샷" 이름이 있으면 그대로 쓴다.
   - 보는곳은 영어 PascalCase(`BakingView_Down38`, `CustomerSide`, `Payment`). 한글 금지.
   - 같은 이름이 이미 있으면 덮어쓰지 말고 `_v2`를 붙인다.

3. **찍기** (`mcp__unityMCP__manage_camera`, action `screenshot`)
   - 항상 `output_folder: "Docs/Screenshots"`, `screenshot_file_name: "<이름>"`(확장자 없이 또는 .png). 기본값(Assets/Screenshots)에 저장하지 않는다.
   - 플레이어 1인칭(굽는 화면 등): `view_position`을 `Stall/StandPoint` 위치 + 높이 1.6m, `view_rotation` 예: 내려다보기 `[38, 0, 0]`, 정면 `[10, 0, 0]`, 왼쪽 `[25, -60, 0]`. (StandPoint의 +Z가 손님 쪽)
   - 물건 하나 가까이: `view_target`에 오브젝트 경로(예: `Stall/Spot_MoldA`).
   - 배치 전체를 위에서: `capture_source: "scene_view"` + `view_target`.
   - UI(Screen Space Overlay)가 보여야 하면 `camera`를 지정하지 않는다.
   - `include_image: true`로 결과를 받아 직접 보고, 가려지거나 너무 어두우면 위치·각도를 고쳐 다시 찍는다.

4. **기록**
   - PROGRESS.md "기능별 진행표"의 그 기능 줄 "스크린샷" 칸에 `[짧은 설명](Docs/Screenshots/<이름>.png)` 추가.
   - 개발일지용이면 "이번 주 개발일지" 3번 줄에도 같은 링크.
   - 사용자에게 파일 경로와 한 줄 설명을 알려 준다.

5. **커밋**: `git add Docs/Screenshots/<이름>.png PROGRESS.md` 후 `docs: <작업ID> 스크린샷` 으로 커밋(push는 사용자가 요청할 때만).

## 하지 않는 것

- `Assets/` 아래에 스크린샷을 두지 않는다(Unity가 텍스처로 임포트하고 .meta가 생김).
- 씬의 카메라·오브젝트를 찍으려고 옮겨 놓고 그대로 저장하지 않는다. `view_position`/`view_target`은 임시 시점이라 씬을 바꾸지 않는다.
