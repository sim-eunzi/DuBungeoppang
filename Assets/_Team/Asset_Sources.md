# 에셋 출처

3조 두의 붕어빵가게. 2026-11-30 1차, 같은 날 2차·3차 추가(아래 "2차에 추가한 것", "3차: 실제 붕어빵집 기준"), 정리 배진혁.

폴더는 팀 프로젝트의 `Assets/_Team/`에 그대로 넣으면 된다. 에셋을 더 넣을 때마다 아래 표에 한 줄씩 적는다.

## 넣기 전에 알아 둘 것

- `.glb` 파일은 Unity에 glTFast 패키지(`com.unity.cloud.gltfast`)가 있어야 열린다. Tripo로 만든 모델은 같은 폴더에 `.obj`도 있어서 패키지 없이 쓸 수 있지만, 색 텍스처만 들어간다.
- Tripo 모델은 가장 긴 변이 1m, Hunyuan3D 모델은 1.9m로 나온다. 실제 크기로 줄이는 배율은 각 폴더의 README.txt에 있다.
- 붕어빵 머티리얼 3개는 `Models/Taiyaki/`의 `Taiyaki_Raw.png`(허연), `Taiyaki_Golden.png`(노릇), `Taiyaki_Burnt.png`(검은)로 만든다.
- 지은은 Kenney 캐릭터(`character-female-f`)를 쓴다. 베이지 코트와 빨간 목도리는 Unity에서 머티리얼 색으로 바꾼다. 목도리 모양은 없다.
- `Audio/Voice_Temp/`는 타이밍을 맞추기 위한 AI 임시 음성이다. 팀원 녹음이 나오면 같은 파일 이름으로 덮어쓴다. `voice_temp_jieun_06`("어…?")은 0.2초로 짧다.
- `loop_` 파일은 AudioSource의 Loop를 켠다. 소리는 아직 아무도 직접 들어 보지 않았다. 통합 전에 한 번 들어 본다.

## 2차에 추가한 것

설계서의 물건과 에셋 표, 소리 표와 비교해 빠진 것을 채웠다.

- 모델: 포장마차(선두원이 고를 후보), 가스 버너(틀 밑), 휴대폰 거치대, 팥 주걱 꽂이, 가로등, 붕어빵 틀 8구·12구(선택), 포장마차 소품 5개(`Models/_StallParts/`)
- 톤 맞추기: 팀이 고른 기준(Kettle_Alt, BeanSpatula, BakingTray처럼 단순한 로우폴리, 부분마다 단색)에 맞춰 붕어빵 틀 2구, 붕어빵, 쟁반 12칸, 포장마차를 Codex 콘셉트 그림 → Hunyuan3D 로우폴리로 다시 만들고, 주전자·버너·꽂이는 Tripo로 다시 만들었다. 지저분하던 돈통은 뺐다. 콘셉트 그림은 `Art/Concept/`
- 틀 8구·12구는 고를 수 있게 둔 것이다. 설계서는 2구 틀 2개 기준이므로, 바꾸려면 PM이 정하고 판정(손목 돌리기) 설명도 같이 고친다. 무료로 쓸 수 있는 8구·12구 틀 모델은 웹(Sketchfab, Poly Pizza, itch.io 등)에 없었다
- 그림: 조작 그림(설계서에서 배진혁이 새로 만들기로 한 1장, 글자 있는 판과 없는 판), 전화 오는 폰 화면, 아이콘 7개(허연·탄 붕어빵 판정, 받기·끊기, 화살표, 연기, 김)
- 파티클 텍스처: Kenney Particle Pack, Smoke Particles (김, 연기, 빛, 불꽃용)
- 소리: 장사 거리 소리, 장사 배경음 후보 2곡
- 글꼴: Jua, Do Hyeon, Noto Sans KR (`Fonts/`, SIL OFL, TextMeshPro 폰트 에셋 만들 때 씀)
- `Art/Reuse/`: 설계서 '발표 그림 다시 쓰기' 표의 그림 7장을 발표자료 폴더에서 복사해 둠 (팀 제작)

## 3차: 실제 붕어빵집 기준

실제 한국 길거리 붕어빵 노점 사진과 기계 판매 사이트를 보고 다시 맞췄다. 자세한 기준은 `붕어빵집_실물기준.md`에 있다. 무료로 쓸 수 있는 실제 노점·기계 3D 모델은 웹에 없어서, 실제 사진을 구조 참고로 Codex 콘셉트 그림을 그리고 Hunyuan3D 로우폴리로 만들었다.

- 붕어빵 기계: 실제 노점 기계는 둥근 가스 회전판에 틀 10개(틀 하나에 한 마리)다. `Models/BungeoMachine10/`(기계 전체)과 `Models/BungeoMold/`(틀 1개, 열린 상태)을 새로 만들었다. 전에 만든 네모난 2구·8구·12구 틀은 가게·카페용 모양이라 실물 노점과 다르다.
- 포장마차: 실제 노점처럼 철제 리어카, 스테인리스 상판, 빨강·노랑 줄무늬 천막, 투명 비닐, 주황 치마로 다시 만들었다(`Models/Pojangmacha/`, 전 버전은 뺌). 플레이어가 설 수 있게 뒷벽은 잘라 냈다.
- 반죽 주전자: 실제 노점은 금색 양은 주전자를 쓴다. Tripo 주전자 색을 금색으로 바꾼 `Models/Kettle_Gold/`를 추가했다. 실제 주전자는 이것보다 낮고 둥글다.
- 붕어빵: 실제 비율(길이:높이 약 1.8:1)로 늘이고 색을 실제처럼 연한 금색으로 바꿨다.
- 가격표·현수막: `Art/Signs/PriceSign_Handwritten.png`(손글씨 "팥 · 슈크림 3개 2,000원 / 계좌이체 가능"), `Art/Signs/Banner_Bungeoppang.png`(노란 바탕 파랑·분홍 글씨). 글꼴 나눔손글씨 펜, 검은고딕(SIL OFL)
- 설계서와 다른 점: 설계서는 "2구 틀 2개를 손목으로 돌려 뒤집기"다. 실제 노점은 갈고리로 틀을 열고 닫고 뒤집으며 회전판을 돌린다. 실물대로 바꿀지는 PM이 정한다.

## 같은 물건이 두 개 있는 것

| 물건 | 추천 | 다른 안 | 이유 |
|---|---|---|---|
| 탁상 벨 | `Models/DeskBell_Tripo/` | `Models/DeskBell/` (CC BY) | Poly Pizza 벨은 노란 덮개처럼 보인다. Tripo 벨은 은색 호출벨 모양이고 출처 표기도 필요 없다 |
| 반죽 주전자 | `Models/Kettle_Gold/` | `Models/Kettle_Tripo/`(회색), `Models/Kettle/BatterJug.glb` (CC BY), `Kettle_Alt.glb` (CC0) | 실제 노점처럼 금색 양은 주전자다. 위 손잡이를 잡고 기울인다 |
| 장사 배경음 | `Audio/BGM/bgm_business_bluesky.mp3` | `Audio/BGM/bgm_business_stepper.mp3` | 둘 다 CC0이고 아직 들어 보지 않았다. 들어 보고 하나만 남긴다. 장사 120초보다 짧으니 Loop를 켠다 |
| 쟁반 | `Models/Tray12/` | `Models/Tray/` (CC BY, 칸 없음) | 설계서대로 12칸이고 다른 모델과 톤이 같다. 칸 바닥이 뚫려 있어 밑에 얇은 판을 깐다 |
| 붕어빵 틀·기계 | `Models/BungeoMachine10/` + `Models/BungeoMold/` (실제 노점 기준) | `Models/TaiyakiMold/` (2구), `TaiyakiMold8/`, `TaiyakiMold12/` | 실제 노점은 둥근 회전판에 1구 틀 10개다. 네모난 틀은 가게용 모양이고 설계서의 2구 방식을 그대로 쓸 때만 쓴다 |

## 모델

| 물건 | 파일 | 출처 | 만든 사람 | 라이선스 | 메모 |
|---|---|---|---|---|---|
| 리모컨 (TV remote) | `Models/Remote/Remote_TV.glb` | Poly Pizza ([링크](https://poly.pizza/m/9veo7sZrcBZ)) | Alex Safayan | CC BY 3.0 | 692면. GLB |
| 휴대폰 (smartphone) | `Models/Phone/Phone_Smartphone.glb` | Poly Pizza ([링크](https://poly.pizza/m/k2kgBepoMU)) | Quaternius | CC0 1.0 | 224면. 거실과 포장마차 둘 다 이 파일. 화면은 Quad를 덮어 씀 |
| 반죽 주전자 (batter kettle / pouring pot) | `Models/Kettle/BatterJug.glb`<br>`Models/Kettle/Kettle_Alt.glb` | Poly Pizza ([링크](https://poly.pizza/m/fmkR92NffA7)) | BatterJug: Poly by Google; Kettle_Alt: MilkAndBanana | BatterJug: CC BY 3.0; Kettle_Alt: CC0 1.0 | 608면, 618면. 추천은 Kettle_Tripo |
| 쓰레기통 (small trash bin) | `Models/TrashBin/trashcan.fbx` | Kenney Furniture Kit 2.0 ([링크](https://kenney.nl/assets/furniture-kit)) | Kenney | CC0 1.0 | 68면. 텍스처 없이 머티리얼 색 |
| 종이 봉투 (paper bag) | `Models/PaperBag/bag.fbx`<br>`Models/PaperBag/bag-flat.fbx` | Kenney Food Kit 2.0 ([링크](https://kenney.nl/assets/food-kit)) | Kenney | CC0 1.0 | 46면. 옆 Textures/colormap.png 함께 넣기 |
| 탁상 벨 (desk/service bell) | `Models/DeskBell/DeskBell.glb` | Poly Pizza ([링크](https://poly.pizza/m/1BXI7wJyaG8)) | Jarlan Perez | CC BY 3.0 | 604면. 추천은 DeskBell_Tripo |
| TV (거실) | `Models/TV/televisionModern.fbx`<br>`Models/TV/televisionVintage.fbx` | Kenney Furniture Kit 2.0 ([링크](https://kenney.nl/assets/furniture-kit)) | Kenney | CC0 1.0 | 72면. 화면은 Quad를 따로 둠 |
| 손님 2명 (customers) | `Models/Customers/character-male-a.fbx`<br>`Models/Customers/character-female-b.fbx` | Kenney Mini Characters 2.0 ([링크](https://kenney.nl/assets/mini-characters)) | Kenney | CC0 1.0 | 약 800면씩. idle, walk 등 동작 포함. Rig는 Generic |
| 지은 베이스 캐릭터 (fiancée) | `Models/Jieun_Base/character-female-f.fbx` | Kenney Mini Characters 2.0 ([링크](https://kenney.nl/assets/mini-characters)) | Kenney | CC0 1.0 | 긴 갈색 머리. idle, walk 동작 포함. 코트와 목도리는 색만 바꿈 |
| 쟁반 (tray) | `Models/Tray/BakingTray.glb` | Poly Pizza ([링크](https://poly.pizza/m/8R4g1NPJjxu)) | Poly by Google | CC BY 3.0 | 332면. 칸 없음. 추천은 Tray12 |
| Kenney Furniture Kit 전체 (선두원 거실용) | `Models/_Kits/KenneyFurnitureKit/` | Kenney Furniture Kit 2.0 ([링크](https://kenney.nl/assets/furniture-kit)) | Kenney | CC0 1.0 | FBX 140개. 거실 가구용(선두원) |
| 붕어빵 틀 2구 | `Models/TaiyakiMold/TaiyakiMold.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield, Codex 콘셉트 그림에서 생성) | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 6,001면. 설계서의 2구 틀. 뚜껑 안쪽 홈은 평평하게 나옴. 한 덩어리. 배율 약 0.18 |
| 붕어빵 | `Models/Taiyaki/Taiyaki.glb`<br>`.obj`, `Taiyaki_Raw.png`, `Taiyaki_Golden.png`, `Taiyaki_Burnt.png` | Hunyuan3D 로우폴리 (Higgsfield, Codex 콘셉트 그림에서 생성) | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 4,145면. 텍스처 3장(허연, 노릇, 검은). 배율 약 0.07 |
| 팥 주걱 | `Models/BeanSpatula/BeanSpatula.glb`<br>`Models/BeanSpatula/BeanSpatula.obj`<br>`Models/BeanSpatula/BeanSpatula_BaseColor.png` | Tripo (Higgsfield로 생성) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 나무 주걱에 팥이 얹힌 모양 |
| 쟁반 12칸 | `Models/Tray12/Tray12.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield, Codex 콘셉트 그림에서 생성) | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 8,533면. 3×4칸에 붕어빵 2개가 붙어 있음. 칸 바닥이 뚫려 있어 Unity에서 얇은 판(Cube)을 밑에 깐다. 배율 약 0.21 |
| 메뉴판 | `Models/MenuBoard/MenuBoard.glb`<br>`Models/MenuBoard/MenuBoard.obj`<br>`Models/MenuBoard/MenuBoard_BaseColor.png` | Tripo (Higgsfield로 생성) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 세로형이고 두꺼움. 배율 X를 0.3쯤으로 줄이면 얇아짐. 앞면 그림은 Art/Textures/MenuBoard_Front.png |
| 호출벨 (Tripo판) | `Models/DeskBell_Tripo/DeskBell_Tripo.glb`<br>`Models/DeskBell_Tripo/DeskBell_Tripo.obj`<br>`Models/DeskBell_Tripo/DeskBell_Tripo_BaseColor.png` | Tripo (Higgsfield로 생성) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 5,812면. 추천 |
| 반죽 주전자 (Tripo판) | `Models/Kettle_Tripo/Kettle_Tripo.glb`<br>`.obj`, `_BaseColor.png` | Tripo 재생성 (Higgsfield, 로우폴리 톤) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 2,416면. 추천. 회색 주전자, 위 손잡이. 배율 약 0.25 |
| 포장마차 | `Models/Pojangmacha/Pojangmacha.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield), 실제 노점 사진 기준 Codex 콘셉트 그림에서 생성 | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 11,591면. 실제 노점 기준(리어카, 스테인리스 상판, 빨강·노랑 줄무늬 천막, 투명 비닐, 주황 치마, 노란 간판). 뒷벽은 잘라 냄. 배율 약 1.0 |
| 붕어빵 기계 (원형 10구) | `Models/BungeoMachine10/BungeoMachine10.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield), 실제 노점 사진 기준 Codex 콘셉트 그림에서 생성 | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 14,501면. 지름 61cm 회전판, 1구 틀 10개(하나 열림), 가운데 허브, 빨간 밸브 2개, 주황 호스. 한 덩어리라 판이 돌거나 틀이 열리지 않음. 배율 약 0.36 |
| 붕어빵 틀 1구 (실물형) | `Models/BungeoMold/BungeoMold.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield), 실제 노점 사진 기준 Codex 콘셉트 그림에서 생성 | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 7,092면. 책처럼 펼친 주물 틀, 물고기 무늬, 옆 경첩, 꼬리 꼭지, 갈고리 구멍. 파일에서 세워져 있어 X축 -90도로 눕힘. 배율 약 0.10 |
| 반죽 주전자 (금색) | `Models/Kettle_Gold/Kettle_Gold.glb`<br>`.obj`, `_BaseColor.png` | Kettle_Tripo 모양에 실제 양은 주전자 색을 입힘 | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 2,416면. 추천. 배율 약 0.25 |
| 가스 버너 (틀 밑) | `Models/GasBurner/GasBurner.glb`<br>`.obj`, `_BaseColor.png` | Tripo 재생성 (Higgsfield, 로우폴리 톤) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 1,888면. 화구 2개. 배율 약 0.45 |
| 휴대폰 거치대 | `Models/PhoneStand/PhoneStand.glb`<br>`.obj`, `_BaseColor.png` | Tripo (Higgsfield로 생성) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 2,764면. 포장마차 왼쪽 폰 자리. 배율 약 0.12 |
| 팥 주걱 꽂이 | `Models/SpatulaHolder/SpatulaHolder.glb`<br>`.obj`, `_BaseColor.png` | Tripo 재생성 (Higgsfield, 로우폴리 톤) | 팀 (Tripo AI 생성) | 팀 제작, Tripo(Higgsfield) 생성 | 1,122면. 배율 약 0.12 |
| 가로등 | `Models/StreetLight/StreetLight.glb` | Poly Pizza ([링크](https://poly.pizza/m/nFwrlcLvM5)) | Quaternius | CC0 1.0 | 324면. 높이 약 5.6m(실제 크기). 밤 거리용 |
| 붕어빵 틀 8구 (선택) | `Models/TaiyakiMold8/TaiyakiMold8.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield, Codex 콘셉트 그림에서 생성) | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 12,494면. 2줄×4칸, 뚜껑 열림, 받침대. 붕어빵 3개가 모델에 붙어 있음. 배율 약 0.24 |
| 붕어빵 틀 12구 (선택) | `Models/TaiyakiMold12/TaiyakiMold12.glb`<br>`.obj`, `_BaseColor.png` | Hunyuan3D 로우폴리 (Higgsfield, Codex 콘셉트 그림에서 생성) | 팀 (AI 생성) | 팀 제작, Hunyuan3D(Higgsfield) 생성 | 13,188면. 2줄×6칸, 뚜껑 열림, 받침대, 칸 비어 있음. 배율 약 0.32 |
| 포장마차 소품 - 소스통 빨강·노랑 | `Models/_StallParts/SqueezeBottle_Red.glb`<br>`SqueezeBottle_Yellow.glb` | Poly Pizza ([링크](https://poly.pizza/m/Yi64J2aKtI), [링크](https://poly.pizza/m/itJkZdvRFS)) | Kenney | CC0 1.0 | 96면씩. 뒤 선반용 |
| 포장마차 소품 - 펜던트 등 | `Models/_StallParts/PendantLamp.glb` | Poly Pizza ([링크](https://poly.pizza/m/S3HkX8iTl2)) | Quaternius | CC0 1.0 | 269면. 천막 안에 매다는 등 |
| 포장마차 소품 - 가스통 | `Models/_StallParts/GasTank.glb` | Poly Pizza ([링크](https://poly.pizza/m/3revwBHxDC)) | Quaternius | CC0 1.0 | 402면. 매대 밑 |
| 포장마차 소품 - 1구 버너 | `Models/_StallParts/Stovetop_1Burner.glb` | Poly Pizza ([링크](https://poly.pizza/m/kzZXymvTMG)) | MilkAndBanana | CC0 1.0 | 360면. 휴대용 버너. GasBurner 대신 틀마다 하나씩 써도 됨 |

## 그림

| 그림 | 파일 | 출처 | 라이선스 |
|---|---|---|---|
| 엔딩 일러스트 - 본전 같은 소리 (Ending_Clear) | `Art/Ending/Ending_Clear.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 엔딩 일러스트 - 잔금 펑크 (Ending_Shortfall) | `Art/Ending/Ending_Shortfall.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 손 메뉴판 앞면 텍스처 (MenuBoard_Front) |  | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 바닥 발자국 마커 (Floor_Footprints) |  | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 붕어빵 (Icon_Taiyaki) | `Art/UI/Icons/Icon_Taiyaki.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 콤보 불꽃 붕어빵 (Icon_TaiyakiFire) | `Art/UI/Icons/Icon_TaiyakiFire.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 하트 (Icon_Heart) | `Art/UI/Icons/Icon_Heart.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 식은땀 (Icon_Sweat) | `Art/UI/Icons/Icon_Sweat.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 느낌표 (Icon_Exclamation) | `Art/UI/Icons/Icon_Exclamation.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 감시 눈 (Icon_Eye) | `Art/UI/Icons/Icon_Eye.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 숨김 눈 (Icon_Hidden) | `Art/UI/Icons/Icon_Hidden.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 체크 (Icon_Check) | `Art/UI/Icons/Icon_Check.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - X (Icon_X) | `Art/UI/Icons/Icon_X.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 동전 (Icon_Coin) | `Art/UI/Icons/Icon_Coin.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 슬픈 얼굴 (Icon_SadFace) | `Art/UI/Icons/Icon_SadFace.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 잔금 OK 도장 (Stamp_JangeumOK) | `Art/UI/Icons/Stamp_JangeumOK.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| Kenney UI Pack (타이머 링·버튼·바) | `Art/UI/_KenneyUIPack/PNG`<br>`Art/UI/_KenneyUIPack/License.txt`<br>`Art/UI/_KenneyUIPack/Preview.png` | Kenney UI Pack ([링크](https://kenney.nl/assets/ui-pack)) | CC0 1.0 (Creative Commons Zero), per bundled License.txt |
| 조작 그림 (Tutorial_Controller) | `Art/Tutorial/Tutorial_Controller.png`(글자 없음)<br>`Art/Tutorial/Tutorial_Controller_Text.png`(글자 있음) | Codex 이미지 생성(gpt-image), 글자는 Jua 글꼴로 얹음 | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 전화 오는 폰 화면 (Phone_IncomingCall) | `Art/Phone/Phone_IncomingCall.png`(이름 칸 비움)<br>`Art/Phone/Phone_IncomingCall_Text.png`("지은") | Codex 이미지 생성(gpt-image), 글자는 Jua 글꼴로 얹음 | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 허연 붕어빵 (Icon_Taiyaki_Raw) | `Art/UI/Icons/Icon_Taiyaki_Raw.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 탄 붕어빵 (Icon_Taiyaki_Burnt) | `Art/UI/Icons/Icon_Taiyaki_Burnt.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 받기·끊기 (Icon_CallAccept, Icon_CallDecline) | `Art/UI/Icons/Icon_CallAccept.png`<br>`Art/UI/Icons/Icon_CallDecline.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 화살표 (Icon_Arrow) | `Art/UI/Icons/Icon_Arrow.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 아이콘 - 연기, 김 (Icon_Smoke, Icon_Steam) | `Art/UI/Icons/Icon_Smoke.png`<br>`Art/UI/Icons/Icon_Steam.png` | Codex 이미지 생성(gpt-image) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 파티클 텍스처 | `Art/Particles/_KenneyParticlePack/` (80장)<br>`Art/Particles/_KenneySmokeParticles/` (흰 김, 검은 연기, 빛) | Kenney Particle Pack, Smoke Particles ([링크](https://kenney.nl/assets/particle-pack), [링크](https://kenney.nl/assets/smoke-particles)) | CC0 1.0 |
| 발표 그림 다시 쓰기 7장 | `Art/Reuse/` | 발표자료 폴더에서 복사 | 팀 제작 |
| 모델 콘셉트 그림 10장 | `Art/Concept/` | Codex 이미지 생성(gpt-image). `Concept_Real*`은 실제 노점 사진을 구조 참고로 씀(사진은 넣지 않음) | 팀 제작, 이미지 생성 도구 사용(Codex gpt-image) |
| 가격표, 현수막 텍스처 | `Art/Signs/PriceSign_Handwritten.png`<br>`Art/Signs/Banner_Bungeoppang.png` | 팀이 글꼴로 만듦 | 팀 제작 |
| 한글 글꼴 나눔손글씨 펜, 검은고딕 | `Fonts/NanumPenScript-Regular.ttf`, `Fonts/BlackHanSans-Regular.ttf` | Google Fonts ([링크](https://github.com/google/fonts/tree/main/ofl/nanumpenscript), [링크](https://github.com/google/fonts/tree/main/ofl/blackhansans)) | SIL OFL 1.1 (`Fonts/OFL_NanumPenScript_BlackHanSans.txt`) |
| 한글 글꼴 Jua, Do Hyeon | `Fonts/Jua-Regular.ttf`, `Fonts/DoHyeon-Regular.ttf` | Google Fonts ([링크](https://github.com/google/fonts/tree/main/ofl/jua)) | SIL OFL 1.1 (`Fonts/OFL_Jua_DoHyeon.txt`) |
| 한글 글꼴 Noto Sans KR | `Fonts/NotoSansKR-Variable.ttf` | Google Fonts ([링크](https://github.com/google/fonts/tree/main/ofl/notosanskr)) | SIL OFL 1.1 (`Fonts/OFL_NotoSansKR.txt`) |

## 소리

| 파일 | 출처 | 제목 | 만든 사람 | 라이선스 |
|---|---|---|---|---|
| `Audio/SFX/sfx_countdown_beep.wav` | Freesound | [Beep Short](https://freesound.org/people/florianreichelt/sounds/459992) | florianreichelt | CC0 1.0 |
| `Audio/Loops/loop_livingroom_ambience.wav` | Freesound | [Quiet room tone captured from a small sized kitchen](https://freesound.org/people/jmbphilmes/sounds/129443) | jmbphilmes | CC0 1.0 |
| `Audio/SFX/sfx_tv_remote_click.wav` | Freesound | [MECHClik_Plastic Button on off remote_SonicAgency.wav](https://freesound.org/people/afectos.de.sonido/sounds/615059) | afectos.de.sonido | CC0 1.0 |
| `Audio/SFX/sfx_tv_news_sting.wav` | Freesound | [jingle breaking news radio.wav](https://freesound.org/people/Thejack288/sounds/156060) | Thejack288 | CC0 1.0 |
| `Audio/Loops/loop_phone_vibrate.wav` | Freesound | [cell phone vibrate glass_loopable.wav](https://freesound.org/people/mobaudio/sounds/384487) | mobaudio | CC0 1.0 |
| `Audio/SFX/sfx_message_notify.wav` | Freesound | [Notification Sound](https://freesound.org/people/yfjesse/sounds/235911) | yfjesse | CC0 1.0 |
| `Audio/SFX/sfx_customer_blip_01.wav` | Freesound | [Hm Mouse Squirrel Cartoon](https://freesound.org/people/dersuperanton/sounds/436158) | dersuperanton | CC BY 4.0 |
| `Audio/SFX/sfx_customer_blip_02.wav` | Freesound | [Hm Mouse Squirrel Cartoon](https://freesound.org/people/dersuperanton/sounds/436158) | dersuperanton | CC BY 4.0 |
| `Audio/SFX/sfx_customer_blip_03.wav` | Freesound | [E-oh.wav](https://freesound.org/people/davidou/sounds/88460) | davidou | CC0 1.0 |
| `Audio/SFX/sfx_business_start_jingle.wav` | Freesound | [8-bit Level Start Tune.wav](https://freesound.org/people/EVRetro/sounds/583627) | EVRetro | CC0 1.0 |
| `Audio/Loops/loop_batter_pour.wav` | Freesound | [Pour liquid - bottle - close - gloup - bubbles - alcohol.wav](https://freesound.org/people/ValentinPetiteau/sounds/610390) | ValentinPetiteau | CC0 1.0 |
| `Audio/SFX/sfx_redbean_plop.wav` | Freesound | [Plop Effect](https://freesound.org/people/marokki/sounds/569679) | marokki | CC0 1.0 |
| `Audio/SFX/sfx_mold_lid_shut.wav` | Freesound | [Metal Lid Close](https://freesound.org/people/LordForklift/sounds/448392) | LordForklift | CC0 1.0 |
| `Audio/Loops/loop_sizzle_small.wav` | Freesound | [Frying food](https://freesound.org/people/katfolker/sounds/426870) | katfolker | CC0 1.0 |
| `Audio/Loops/loop_sizzle_loud.wav` | Freesound | [Frying Bacon](https://freesound.org/people/Urkki69/sounds/633804) | Urkki69 | CC0 1.0 |
| `Audio/SFX/sfx_perfect_window_ding.wav` | Freesound | [Ding 1](https://freesound.org/people/greenvwbeetle/sounds/241288) | greenvwbeetle | CC0 1.0 |
| `Audio/SFX/sfx_burn_hiss.wav` | Freesound | [Steam/hiss](https://freesound.org/people/wubitog/sounds/234782) | wubitog | CC0 1.0 |
| `Audio/SFX/sfx_flip_clank.wav` | Freesound | [Metal Clank 4](https://freesound.org/people/JustInvoke/sounds/446128) | JustInvoke | CC BY 4.0 |
| `Audio/SFX/sfx_perfect_1.wav` | Freesound | [Toy Piano Key (G#)](https://freesound.org/people/Sirkoto51/sounds/363161) | Sirkoto51 | CC0 1.0 |
| `Audio/SFX/sfx_perfect_2.wav` | Freesound | [Toy Piano Key (G#)](https://freesound.org/people/Sirkoto51/sounds/363161) | Sirkoto51 | CC0 1.0 |
| `Audio/SFX/sfx_perfect_3.wav` | Freesound | [Toy Piano Key (G#)](https://freesound.org/people/Sirkoto51/sounds/363161) | Sirkoto51 | CC0 1.0 |
| `Audio/SFX/sfx_perfect_4.wav` | Freesound | [Toy Piano Key (G#)](https://freesound.org/people/Sirkoto51/sounds/363161) | Sirkoto51 | CC0 1.0 |
| `Audio/SFX/sfx_perfect_5.wav` | Freesound | [Toy Piano Key (G#)](https://freesound.org/people/Sirkoto51/sounds/363161) | Sirkoto51 | CC0 1.0 |
| `Audio/SFX/sfx_fail.wav` | Freesound | [fail down](https://freesound.org/people/jugraf/sounds/370209) | jugraf | CC0 1.0 |
| `Audio/SFX/sfx_coin_single.wav` | Freesound | [Coin GET!](https://freesound.org/people/plasterbrain/sounds/242857) | plasterbrain | CC0 1.0 |
| `Audio/SFX/sfx_coin_payout.wav` | Freesound | [Rain of coins](https://freesound.org/people/Sadiquecat/sounds/728429) | Sadiquecat | CC0 1.0 |
| `Audio/SFX/sfx_crowd_cheer.wav` | Freesound | [Crowd Cheering](https://freesound.org/people/SoundBiterSFX/sounds/730908) | SoundBiterSFX | CC0 1.0 |
| `Audio/SFX/sfx_tray_plop.wav` | Freesound | [Placing tray on the table](https://freesound.org/people/MilanKovanda/sounds/377051) | MilanKovanda | CC0 1.0 |
| `Audio/SFX/sfx_trash_drop.wav` | Freesound | [Umbrella Hit in Trash Can](https://freesound.org/people/evanmack01/sounds/216419) | evanmack01 | CC0 1.0 |
| `Audio/Loops/loop_foot_tapping.wav` | Freesound | [Foottap_Fast.wav](https://freesound.org/people/jaredpass24/sounds/235239) | jaredpass24 | CC0 1.0 |
| `Audio/SFX/sfx_paper_bag_rustle.wav` | Freesound | [Paper bag](https://freesound.org/people/srar9800/sounds/241034) | srar9800 | CC0 1.0 |
| `Audio/SFX/sfx_customer_pout_01.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/SFX/sfx_customer_pout_02.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/SFX/sfx_customer_pout_03.wav` | Freesound | [complain1](https://freesound.org/people/Alivvie/sounds/323190) | Alivvie | CC0 1.0 |
| `Audio/Loops/loop_clock_tick.wav` | Freesound | [Kitchen wall clock ticking](https://freesound.org/people/giddster/sounds/414470) | giddster | CC0 1.0 |
| `Audio/SFX/sfx_stamp_thump.wav` | Freesound | [es-stamp.wav](https://freesound.org/people/eddies2000/sounds/448474) | eddies2000 | CC0 1.0 |
| `Audio/Loops/loop_heels_footsteps.wav` | Freesound | [Walking in High Heels](https://freesound.org/people/NachtmahrTV/sounds/571801) | NachtmahrTV | CC0 1.0 |
| `Audio/SFX/sfx_warning_alarm.wav` | Freesound | [Beep warning](https://freesound.org/people/SamsterBirdies/sounds/467882) | SamsterBirdies | CC0 1.0 |
| `Audio/Loops/loop_heartbeat.wav` | Freesound | [heartbeat-120bpm.wav](https://freesound.org/people/loudernoises/sounds/332806) | loudernoises | CC0 1.0 |
| `Audio/SFX/sfx_relieved_sigh.wav` | Freesound | [relieved sigh.wav](https://freesound.org/people/Reitanna/sounds/242909) | Reitanna | CC0 1.0 |
| `Audio/SFX/sfx_heart_shatter.wav` | Freesound | [Glass Break 1.wav](https://freesound.org/people/mccormick_iain/sounds/371094) | mccormick_iain | CC0 1.0 |
| `Audio/Loops/loop_phone_ringtone.wav` | 직접 합성 | - | this team | 팀 제작 |
| `Audio/SFX/sfx_sms_alert.wav` | Freesound | [Notification 01](https://freesound.org/people/rhodesmas/sounds/342749) | rhodesmas | CC BY 4.0 |
| `Audio/SFX/sfx_desk_bell.wav` | Freesound | [service bell ring](https://freesound.org/people/AlaskaRobotics/sounds/221515) | AlaskaRobotics | CC0 1.0 |
| `Audio/SFX/sfx_success_jingle.wav` | Freesound | [success 1](https://freesound.org/people/Leszek_Szary/sounds/171671) | Leszek_Szary | CC0 1.0 |
| `Audio/SFX/sfx_business_end_bell.wav` | Freesound | [Bell ringing once.wav](https://freesound.org/people/Fenodyrie/sounds/583949) | Fenodyrie | CC0 1.0 |
| `Audio/BGM/bgm_ending_bittersweet.mp3` | Freesound | [acoustic guitar chords simple sad](https://freesound.org/people/Garuda1982/sounds/547451) | Garuda1982 | CC BY 4.0 |
| `Audio/Voice_Temp/voice_temp_jieun_01.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_jieun_02.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_jieun_03.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_jieun_04.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_jieun_05.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_jieun_06.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_du_01.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Voice_Temp/voice_temp_du_02.wav` | Higgsfield AI 생성 | - | AI-generated | 팀 제작, AI 생성 |
| `Audio/Loops/loop_street_nightmarket.wav` | Freesound | [Chiang Mai - Sunday Night Market Sounds](https://freesound.org/people/IN-NO-V8/sounds/681857) | IN-NO-V8 | CC0 1.0 |
| `Audio/BGM/bgm_business_bluesky.mp3` | Freesound | [Blue Sky.mp3](https://freesound.org/people/Sergmusic/sounds/639933) | Sergmusic | CC0 1.0 |
| `Audio/BGM/bgm_business_stepper.mp3` | Freesound | [Stepper - Piano Music with drums and a cow](https://freesound.org/people/supervanz/sounds/434164) | supervanz | CC0 1.0 |

## 엔딩 크레딧에 꼭 넣을 문구 (CC BY)

CC BY는 출처를 적어야 쓸 수 있다. 아래 문구를 최종 발표 자료와 게임 크레딧에 넣는다. 탁상 벨과 주전자를 Tripo판으로 쓰면 모델 쪽 두 줄은 빼도 된다.

- "Remote" by Alex Safayan, Poly Pizza (https://poly.pizza/m/9veo7sZrcBZ), CC BY 3.0
- "Jug" by Poly by Google, Poly Pizza (https://poly.pizza/m/fmkR92NffA7), CC BY 3.0 (BatterJug를 쓸 때만)
- "Desk Bell" by Jarlan Perez, Poly Pizza (https://poly.pizza/m/1BXI7wJyaG8), CC BY 3.0 (DeskBell을 쓸 때만)
- "Baking tray" by Poly by Google, Poly Pizza (https://poly.pizza/m/8R4g1NPJjxu), CC BY 3.0 (Tray를 쓸 때만)
- "Hm Mouse Squirrel Cartoon" by dersuperanton (https://freesound.org/s/436158/), CC BY 4.0, 편집함
- "Metal Clank 4" by JustInvoke (https://freesound.org/s/446128/), CC BY 4.0
- "Notification 01" by rhodesmas (https://freesound.org/s/342749/), CC BY 4.0
- "acoustic guitar chords simple sad" by Garuda1982 (https://freesound.org/s/547451/), CC BY 4.0, 편집함
- Kenney (kenney.nl) Furniture Kit, Food Kit, Mini Characters, UI Pack, Particle Pack, Smoke Particles, CC0 (표기 의무는 없음)
- 글꼴 Jua, Do Hyeon, Noto Sans KR: SIL Open Font License 1.1 (표기 의무는 없지만 라이선스 파일을 함께 둠)
