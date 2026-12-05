# 선두원 개발일지 · 두의 붕어빵가게

**2026년 12월 2일 기준** · 1차 마감 12월 6일 · 작업 씬 [Main.unity](../Assets/Scenes/Main.unity)

## 기능별 진행표

| ID | 담당 작업 | 상태 | 확인한 내용 | 작업 화면 |
| --- | --- | --- | --- | --- |
| F8 | 거실·포장마차 그레이박스 | 완료 | 소파에서 TV를 보는 거실, 판매자 기준의 매대·가림판·선반, 겨울 도심과 손님 동선을 배치했습니다. | [거실](Screenshots/F8_WinterSofaTV.png) · [거리 전체](Screenshots/F8_SnowyCityBlock_v3.png) |
| F9 | 물건 자리 표시 | 완료 | 거실 2곳과 포장마차 11곳을 빈 오브젝트로 확인했습니다. | [착석 시점의 휴대폰과 리모컨](Screenshots/F9_SeatedTable.png) |
| F10 | 손 닿음과 숨기 높이 확인 | 시뮬레이터 사전 점검 완료 · Quest 실착 대기 | 맥 Play 모드에서 착석 115cm, 기립 160cm, 숙임 140cm 시점을 확인했습니다. 실착 결과 기록은 0/2명입니다. | [서 있을 때](Screenshots/F10_StallEyeStanding.png) · [20cm 숙였을 때](Screenshots/F10_StallEyeCrouched.png) |

## 메인 씬의 물건 자리

아래 이름은 저장된 씬의 Hierarchy와 같습니다. 포장마차의 좌우는 판매자가 손님을 바라보는 방향을 기준으로 합니다.

| 위치 | 빈 오브젝트 이름 | 배치 |
| --- | --- | --- |
| 거실 탁자 | `Spot_Phone`, `Spot_Remote` | 소파에서 봤을 때 휴대폰은 왼쪽, 리모컨은 오른쪽 |
| 포장마차 조리대 | `Spot_MoldA`, `Spot_MoldB`, `Spot_BeanScoop`, `Spot_Kettle` | 가운데 틀 두 개, 왼쪽 팥 주걱, 오른쪽 주전자 |
| 포장마차 판매 자리 | `Spot_Tray`, `Spot_Bag_L`, `Spot_Bag_R`, `Spot_DeskBell` | 손님 쪽 쟁반과 좌우 봉투, 판매자 가까이에 탁상 벨 |
| 포장마차 양옆 | `Spot_PhoneStand`, `Spot_MenuBoardHook`, `Spot_TrashBin` | 왼쪽 폰 거치대와 메뉴판 고리, 오른쪽 쓰레기통 |

손님 위치는 `Street/CustomerSpot_L`과 `CustomerSpot_R`, 지은의 이동 구간은 `Street/JieunPath_Start`와 `JieunPath_End`로 표시했습니다. 최종 씬 정리에서 작업대 프리뷰와 다이얼 전용 자리(`Spot_DialA/B`)를 제거했습니다.

## 이번 주 개발일지 · 선두원

1. **공간 배치** — 소파에 앉으면 정면에 TV가 보이도록 거실을 구성했습니다. 책과 화분을 선반 높이에 맞추고 거실 오른쪽 벽을 뚫고 들어온 거리 건물 두 채를 뒤로 옮겼습니다. 포장마차 앞에는 눈 덮인 보도와 상가, 가로등을 배치했습니다.
2. **측정과 동작 확인** — 매대 높이 100cm, 가림판 상단 145cm입니다. 판매자 기준점에서 가장 먼 봉투 중심까지 수평 59.4cm, 손님까지 앞쪽 1m, 지은 경로까지 5m입니다. 시뮬레이터에서 왼손으로 휴대폰을, 오른손으로 리모컨을 집었다 놓았습니다. 매대 앞에서 눈높이를 160cm에서 140cm로 낮추면 5m 앞 시야 확인용 표적이 가림판 뒤로 가려졌습니다.
3. **작업 화면**

   | 소파에서 본 TV | 포장마차와 겨울 거리 | 거실 오른쪽 벽 수정 후 |
   | --- | --- | --- |
   | ![소파 정면의 TV와 창밖 겨울 저녁](Screenshots/F8_WinterSofaTV.png) | ![눈 쌓인 상가 앞에 배치한 포장마차](Screenshots/F8_SnowyCityBlock_v3.png) | ![거리 건물과의 겹침을 고친 거실 벽과 조명](Screenshots/F8_LivingRightWall.png) |

   | 탁자 위 물건 자리 | 오른손으로 리모컨 잡기 |
   | --- | --- |
   | ![소파에서 내려다본 왼쪽 휴대폰과 오른쪽 리모컨](Screenshots/F9_SeatedTable.png) | ![모의 컨트롤러로 탁자 위 리모컨을 들어 올린 모습](Screenshots/F9_RemoteGrip.png) |

   XR Device Simulator에서 5m 앞에 초록 표적을 두고 같은 자리에서 눈높이만 바꿔 촬영했습니다.

   | 기립 · 눈높이 160cm | 숙임 · 눈높이 140cm |
   | --- | --- |
   | ![가림판 위로 5m 앞 초록 표적이 보이는 시야](Screenshots/F10_StallEyeStanding.png) | ![눈높이를 20cm 낮춰 가림판이 표적을 가린 시야](Screenshots/F10_StallEyeCrouched.png) |

4. **남은 실기기 확인** — 키 150cm대와 180cm대 각 한 명이 Quest를 착용해 아래 다섯 항목을 확인한 뒤 결과를 기록합니다.

## Quest 착용 확인표

| 확인할 항목 | 150cm대 | 180cm대 |
| --- | --- | --- |
| 서는 자리에서 모든 물건에 손이 닿는다. | 대기 | 대기 |
| 눈높이를 20cm 낮추면 앞 가림판 뒤에 숨을 수 있다. | 대기 | 대기 |
| 서면 손님과 지은이 보인다. | 대기 | 대기 |
| 왼손으로 폰을 귀에 댄 채 오른손으로 굽거나 벨을 누를 수 있다. | 대기 | 대기 |
| 안경을 벗고 TV와 말풍선 글자를 읽을 수 있다. | 대기 | 대기 |
