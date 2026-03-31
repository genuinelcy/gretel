# RogueAction2D Next Tasks By File

## 상태 업데이트 (2026-03-26)

- 이 문서에 적혀 있던 `P1 / P2 미적용 항목`은 1차 반영을 완료했다.
- 실제 반영된 핵심은 아래다.
  - HUD 게임형 레이아웃 전환
  - `PlayerAbilityState`, `SaveGameData`, `SaveGameService` 추가 및 checkpoint save 연결
  - `EnemyShooter` 추가 및 runtime 전투 편입
  - `EnemyWalker` 근접 공격 cadence 추가
  - `Health`, `DamageOnTouch` 확장
  - `PlayerReferencePoseLibrary`와 `PrototypeAnimatorAssetBootstrap` 확장
  - `ForestIntro.unity` 씬 파일 및 생성 메뉴 추가
- 즉 이 문서는 이제 `미적용 목록`이라기보다 `추가 다듬기/검증 목록`으로 봐야 한다.
- 현재 남은 건 주로
  - Unity 에디터에서 실제 플레이 밸런스 최종 확인
  - reference pose 실제 다중 포즈 교체
  - 플레이어 공격 포즈를 원본 에셋 기준으로 다시 제작
  - `Ability Shrine` 이후 상단 루트/보상 동선 추가 polish
  - 원거리 적 projectile 연출 추가 polish
  - vertical slice 연출/아트 추가 다듬기
  쪽이다.

## 문서 목적

- 이 문서는 지금 시점에서 내가 다음으로 작업할 항목들을 `파일 기준`으로 정리한 실행 계획서다.
- [GAME_DEVELOPMENT_ROADMAP.md](/Users/genuinelcy/projectAlpha/RogueAction2D/GAME_DEVELOPMENT_ROADMAP.md)가 전체 여정 문서라면, 이 문서는 `지금부터 어떤 파일을 어떤 순서로 바꿀지`에 초점을 맞춘다.
- 우선순위는 `P0 -> P1 -> P2` 순서로 진행한다.

## 현재 기준 가장 먼저 할 일

- 플레이어 원본 포즈 에셋 확보 후 공격 전용 포즈 재작업
- `ForestIntro` 실제 플레이 밸런스 재확인
- 적 전투 손맛과 projectile readability 추가 보강
- `Ability Shrine` 획득 후 이어지는 상단 루트/보상 구조 polish
- reference art 다중 포즈 체계 연결

## P0: 바로 손댈 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`

- 목적: 플레이어 비주얼의 중심 파일
- 다음 작업
- reference 아트 모드와 임시 리그 모드를 더 명확히 분리
- 포크가 공격 순간에만 손에서 자연스럽게 앞으로 찌르도록 정리
- 대시, 피격, 공격 중 사각형 틴트나 잔여 파츠가 튀지 않게 정리
- 원본 포크 이미지와 분리 포크 이미지의 역할 분담을 고정
- 추후 `Idle / Run / Jump / Fall / Attack / Hurt` 포즈별 스프라이트 교체 구조 준비
- 완료 기준
- 공격 시 포크가 정확히 전방으로 나간다
- 피격/대시 때 네모 색변화 아티팩트가 없다
- 원본 아트가 바뀌어도 이 파일만 조정하면 된다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

- 목적: 지금 프로젝트의 런타임 보정 중심 파일
- 다음 작업
- 플레이어 reference 아트 강제 적용 로직 정리
- 공격 박스, 공격 피벗, 텔레그래프, 포크 오버레이 강제값을 정리
- `CombatSandbox`에서만 필요한 임시 보정과 실제 게임 공통 로직을 분리
- 나중에 프리팹 기반 구조로 옮기기 쉽게 역할 축소
- 완료 기준
- 씬 직렬화값이 달라도 테스트 상태가 일관된다
- 너무 많은 임시값이 여기 몰려 있지 않다
- `sandbox 전용 보정`과 `실제 게임 구조`가 구분된다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`

- 목적: 실제 공격 판정과 공격 입력 처리
- 다음 작업
- `공격 시작`, `히트 판정 활성 구간`, `회수 구간`을 분리
- 단순 박스 겹침에서 `포크 찌르기` 타이밍에 맞는 구조로 정리
- 나중에 공중 공격, 차지 공격, 연속 공격을 넣기 쉬운 구조로 변경
- 적중 시 손맛과 연결되는 이벤트 분리
- 완료 기준
- 공격이 눌렀을 때 바로 다 끝나는 느낌이 아니라 `찌르고 맞는` 흐름으로 느껴진다
- 판정이 시각 모션과 더 잘 맞는다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`

- 목적: 플레이어 공격 가시성 표시
- 다음 작업
- 현재 사각형 예고선을 포크 찌르기 스타일에 맞게 변경
- reference 아트 사용 시 과한 네모 박스 느낌 제거
- 필요하면 `전방 얇은 선`, `포크 반짝임`, `짧은 찌르기 잔상` 기반으로 교체
- 완료 기준
- 공격 방향은 잘 읽히지만 네모 UI처럼 보이지 않는다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs`

- 목적: 공격 중심축 제어
- 다음 작업
- 현재 단순 좌우 pivotDistance 구조를 공격 특화 구조로 확장
- 필요 시 `평상시 위치`와 `공격 시 위치` 분리
- 추후 아래 찌르기, 공중 공격, 차지 찌르기용 확장 포인트 준비
- 완료 기준
- 포크 시작점이 손 위치와 자연스럽게 맞는다
- 공격 종류가 늘어나도 이 파일에서 제어 가능하다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Shaders/ReferenceSpriteChroma.shader`

- 목적: 원본 그림 배경 처리
- 다음 작업
- 현재 흰 배경/종이 톤/원본 포크 마스크 처리 안정화
- 내일 투명 PNG가 오기 전까지 임시 배경 처리 품질 최대한 유지
- reference 아트 적용 시 사각 배경이 어색하게 남지 않도록 보정
- 완료 기준
- 현재 원본 그림 기반 캐릭터가 장면에 자연스럽게 섞인다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Char1Pose5.png`

- 목적: 현재 플레이어 아트의 핵심 이미지
- 다음 작업
- 내일 받을 원본 PNG로 교체
- 여백, 잘림, 피벗, 크기 기준 다시 정리
- 이후 `Idle / Run / Attack`용 다중 포즈 파일 체계로 확장
- 완료 기준
- 지금 임시 잘라낸 버전이 아니라 게임용 기준 포즈 원본으로 교체됨

## P1: P0 다음으로 이어질 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`

- 목적: 이동감과 조작감 핵심
- 다음 작업
- 공격 중 이동 제약과 대시 연결감 조정
- 피격 넉백과 이동 충돌 정리
- 더 자연스러운 점프, 낙하, 벽 점프 감각 다듬기
- 완료 기준
- 이동과 공격이 따로 노는 느낌이 줄어든다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs`

- 목적: 점프, 착지, 대시, 공격 이펙트
- 다음 작업
- 포크 찌르기 전용 이펙트 추가
- 적중 시 작은 번쩍임, 찌르기 잔상, 금속 느낌 연출 강화
- reference 아트와 어울리는 톤으로 조정
- 완료 기준
- 공격 손맛이 시각적으로 살아난다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Camera/CameraFollow2D.cs`

- 목적: 카메라 추적과 흔들림
- 다음 작업
- 대시와 공격 순간의 카메라 반응 보강
- 하강 시 look-ahead 또는 착지 예측 검토
- 과한 흔들림을 줄이고 더 자연스럽게 조정
- 완료 기준
- 손맛은 살아 있고 화면은 덜 인위적이다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerRespawnPresentation.cs`

- 목적: 사망/리스폰 연출
- 다음 작업
- 리스폰 페이드와 체크포인트 복귀 흐름 개선
- 현재 시스템을 더 완성형처럼 보이게 다듬기
- 완료 기준
- 죽어도 프로토타입 느낌보다 실제 게임 느낌이 난다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

- 목적: HUD
- 다음 작업
- 현재 프로토타입 문구 중심 HUD를 실제 게임형 레이아웃으로 정리
- 체력 표시, 체크포인트 상태, 능력 표시 구조 고민
- 완료 기준
- HUD가 임시 디버그처럼 보이지 않는다

## P1: 적과 전투 다양화 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs`

- 목적: 기본 근접 적
- 다음 작업
- 추적 템포, 회전, 끼임 복구, 공격 타이밍 개선
- 전투 리듬을 읽기 좋게 보강
- 완료 기준
- 일반 적이 너무 멍청하거나 끼이지 않는다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyCharger.cs`

- 목적: 차지형 적
- 다음 작업
- 현재 정상 동작 상태를 유지하면서 전조와 돌진 밸런스 다듬기
- 보스/엘리트 패턴으로 확장 가능한 구조 정리
- 완료 기준
- 차지형 적이 위협적이지만 불공정하지 않다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyVisuals.cs`

- 목적: 일반 적 비주얼
- 다음 작업
- 현재 네모 기반 비주얼에서 좀 더 개성 있는 실루엣으로 발전
- 피격, 경직, 사망 반응 정리
- 완료 기준
- 플레이어만 바뀐 게 아니라 적도 같은 게임처럼 보인다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyChargerVisuals.cs`

- 목적: 차지형 적 비주얼
- 다음 작업
- windup, charge, cooldown 상태가 더 읽히게 개선
- 덜덜 떨림 같은 물리 루트 오염 다시 방지
- 완료 기준
- 차지형 적의 전조가 보기만 해도 이해된다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/Health.cs`

- 목적: 체력과 사망 처리 공통 구조
- 다음 작업
- 적/플레이어 공통 처리와 개별 처리 경계 정리
- 차후 보스나 방어 타입 적을 넣을 수 있게 확장 고려
- 완료 기준
- 체력 시스템이 더 다양한 적에도 재사용 가능하다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/DamageOnTouch.cs`

- 목적: 접촉 데미지
- 다음 작업
- 현재 단순 접촉 구조를 적별로 확장 가능하게 정리
- 공격 중/돌진 중/위험 상태별 데미지 차등 검토
- 완료 기준
- 적의 위협 방식이 다양해질 기반이 된다

## P1: 첫 번째 완성형 구간 제작 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CombatSandbox.unity`

- 목적: 현재 메인 테스트 씬
- 다음 작업
- 단순 샌드박스에서 `첫 완성형 테스트 구간`으로 발전
- 시작 지점, 튜토리얼, 전투, 벽 점프, 체크포인트, 목표 흐름 정리
- 완료 기준
- 5~10분짜리 짧은 완성형 플레이 구간이 된다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`

- 목적: 전투 구역 흐름
- 다음 작업
- 전투 구역 시작과 종료를 더 명확히 만들기
- 문 닫힘, 전투 중, 클리어 상태 연출 강화
- 완료 기준
- 구역 전투가 테스트가 아니라 게임 이벤트처럼 느껴진다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/SimpleStageGate.cs`

- 목적: 게이트 제어
- 다음 작업
- 시각적 존재감 보강
- 열림/닫힘 상태가 더 읽히게 조정
- 완료 기준
- 플레이어가 지금 길이 막혔는지 열렸는지 바로 이해한다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`

- 목적: 구간 완료 처리
- 다음 작업
- 목표 지점 연출 보강
- 추후 지역 전환 또는 보상 흐름과 연결
- 완료 기준
- 테스트 종료가 아니라 실제 구간 클리어처럼 느껴진다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`

- 목적: 씬 생성 도구
- 다음 작업
- 현재 테스트용 자동 생성 구조를 `첫 vertical slice 블록아웃 생성기`처럼 확장할지 검토
- 필요 시 sandbox 전용 기능만 유지
- 완료 기준
- 반복 테스트에 필요한 씬 생성은 편하고, 실제 씬은 덜 오염된다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`

- 목적: 플레이어/적 생성 보조
- 다음 작업
- 프리팹 구조로 옮기기 전 임시 생성 코드 정리
- reference 아트 기반 플레이어 생성 규칙 정리
- 완료 기준
- 테스트용 자동 생성과 실제 게임용 구조가 덜 충돌한다

## P2: 아트와 애니메이션 확장 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/PrototypeAnimatorAssetBootstrap.cs`

- 목적: Animator 컨트롤러와 임시 클립 생성
- 다음 작업
- 현재 임시 클립 구조를 reference 아트 포즈 기반 구조로 발전
- 추후 `원본 포즈`를 실제 클립처럼 연결할 수 있게 준비
- 완료 기준
- 원본 포즈만 들어오면 애니메이션 교체 작업이 쉬워진다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Animation/Player/PrototypePlayer.controller`

- 목적: 플레이어 상태 전이
- 다음 작업
- 실제 포즈 기반 `Idle / Run / Jump / Attack / Hurt` 연결
- 임시 곡선 기반 상태에서 실제 프레임 기반 상태로 이동
- 완료 기준
- 플레이어 움직임이 진짜 애니메이션처럼 느껴진다

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Animation/Enemy/PrototypeEnemy.controller`

- 목적: 적 상태 전이
- 다음 작업
- 적도 최소한 idle/walk/hit/dead가 시각적으로 구분되게 정리
- 완료 기준
- 적 상태가 프로토타입 네모 수준에서 벗어난다

## P2: 앞으로 새로 만들 파일

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerReferencePoseLibrary.cs`

- 목적: 주인공 원본 포즈 관리용
- 만들 이유
- 여러 포즈 png를 한 곳에서 관리
- 상태별 스프라이트 참조를 코드 여기저기 흩어두지 않기 위함

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Progression/PlayerAbilityState.cs`

- 목적: 능력 해금 상태 관리
- 만들 이유
- 더블 점프, 강화 대시, 특수 찌르기 등 성장 구조 준비

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`

- 목적: 저장 데이터 구조
- 만들 이유
- 체크포인트, 능력 해금, 수집품, 진행 상태 저장 필요

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`

- 목적: 저장/불러오기 처리
- 만들 이유
- 실제 게임 단계로 넘어가려면 필수

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs`

- 목적: 다음 적 타입 후보
- 만들 이유
- 전투 다양화를 위해 원거리 적이 필요

### `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity`

- 목적: 첫 번째 실제 지역 씬 후보
- 만들 이유
- 현재 sandbox에서 벗어나 분위기 있는 첫 완성형 구간이 필요

## 실제 작업 순서 제안

1. `PlayerVisuals.cs`
2. `PrototypeSceneRuntime.cs`
3. `PlayerAttack.cs`
4. `PlayerAttackTelegraph.cs`
5. `PlayerCombatPivot.cs`
6. `ReferenceSpriteChroma.shader`
7. `Char1Pose5.png` 교체 또는 다중 포즈 분리
8. `PlayerMover.cs`, `PlayerEffects.cs`, `CameraFollow2D.cs`
9. `EnemyWalker.cs`, `EnemyCharger.cs`, `EnemyVisuals.cs`
10. `CombatSandbox.unity`와 `Prototype` 계열 파일
11. `PrototypeAnimatorAssetBootstrap.cs`와 애니메이션 자산
12. 저장/성장/새 적 관련 신규 파일

## 파일 기준으로 봤을 때 다음 검토 포인트

- 플레이어 아트 반영 구조를 계속 런타임 강제 방식으로 갈지
- reference 아트와 게임용 아트를 공존시키는 구조로 갈지
- 공격 예고선을 완전히 없앨지, 더 자연스러운 연출로 바꿀지
- sandbox 중심 개발을 조금 더 이어갈지, 바로 첫 실제 지역 씬으로 넘어갈지
- 포크 찌르기를 기본 공격 1종으로 고정할지, 연속 공격으로 확장할지

## 가장 먼저 승인받고 싶은 실제 다음 작업

- [PlayerVisuals.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs)
- [PrototypeSceneRuntime.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs)
- [PlayerAttack.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs)
- [PlayerAttackTelegraph.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs)
- [PlayerCombatPivot.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs)

- 이 다섯 파일을 먼저 정리하면, 플레이어의 공격 비주얼과 손맛, 그리고 이후 애니메이션 확장 구조가 같이 안정된다.
