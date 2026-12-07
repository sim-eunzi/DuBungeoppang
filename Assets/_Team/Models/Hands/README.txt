두 손 (플레이어 손)

지금 게임에서 보이는 회색 컨트롤러(XRI 기본 UniversalController) 대신 쓰는 손 모델이다.
실제 붕어빵 노점처럼 흰 목장갑 위에 투명 위생 비닐장갑을 낀 손이다. 목장갑 손목 끝에는 노란 테두리가 있다.
비닐 없이 목장갑만 낀 버전도 있다(파일 이름 끝이 _NoVinyl). 둘 중 하나를 골라 쓴다.
손 모양은 캐릭터 그림(발표자료/캐릭터_bake.png)처럼 통통하다. 팔과 소매는 없다(카메라 가까이에서 화면을 가려서 뺐다).
비닐장갑은 목장갑보다 조금 크고, 손가락 끝이 조금 남고, 손목에서 넓게 벌어진다.

파일
- Hand_L_Open.glb / Hand_L_Grab.glb : 왼손, 편 손 / 쥔 손
- Hand_R_Open.glb / Hand_R_Grab.glb : 오른손, 편 손 / 쥔 손
- Hand_*_NoVinyl.glb : 위 4개와 같고 비닐만 없는 버전 (목장갑만)
- HandPose.cs : 그립 버튼을 쥐면 쥔 손, 놓으면 편 손으로 바꾼다
- Source~/ : 모델을 만든 스크립트와 미리보기 그림 preview_*.jpg (Unity는 ~로 끝나는 폴더를 읽지 않는다)

크기는 실제 크기(m)라 배율은 1 그대로 둔다. 원점은 쥔 손 안쪽(컨트롤러 손잡이 자리)이다.
머티리얼: Glove_Cotton(목장갑 미색), Glove_Cuff(손목 시보리), Glove_Hem(손목 끝 노란 테두리), Glove_Vinyl(투명 비닐, _NoVinyl에는 없음).
비닐이 너무 진하거나 안 보이면 Glove_Vinyl의 색 알파(지금 약 0.27)와 Smoothness만 바꾼다.
삼각형은 비닐 버전 약 3,800개, _NoVinyl 약 2,100개.
.glb라서 glTFast 패키지가 있어야 열린다(팀 프로젝트에는 있다).

넣는 법 (메인 씬의 XR Origin (XR Rig)에서, 왼손, 오른손 모두 같다)
1. XR Origin (XR Rig) > Camera Offset > Left Controller 아래의 "Left Controller Visual"을 끈다(체크 해제).
2. Left Controller에 빈 오브젝트 "Left Hand"를 만들고, Hand_L_Open.glb와 Hand_L_Grab.glb를 그 아래로 끌어다 놓는다.
   두 모델의 Position, Rotation은 0, Scale은 1.
   목장갑만 쓰려면 이 두 파일 대신 Hand_L_Open_NoVinyl.glb와 Hand_L_Grab_NoVinyl.glb를 쓴다(3, 4번도 이 이름으로).
3. "Left Hand"에 HandPose 컴포넌트를 붙이고 칸을 채운다.
   Grip: XRI Left Interaction/Select Value, Open Hand: Hand_L_Open, Grab Hand: Hand_L_Grab
4. Hand_L_Grab은 꺼 둔다(처음에는 편 손). 그립을 안 쥐었는데 주먹이 보이면 이 단계나 3번 Grip 칸을 확인한다.
5. 오른손은 Right Controller, Right Controller Visual, Hand_R_*, XRI Right Interaction/Select Value로 똑같이 한다.

손이 컨트롤러와 어긋나 보이면 "Left Hand"/"Right Hand"의 Position, Rotation만 고친다(모델 파일은 그대로).
XR Device Simulator(키보드)에서는 G 키가 그립이다.
