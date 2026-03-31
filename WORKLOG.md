# RogueAction2D Worklog

## 프로젝트 개요

- 프로젝트명: `RogueAction2D`
- 경로: `/Users/genuinelcy/projectAlpha/RogueAction2D`
- 엔진: `Unity 2023.2.20f1`
- 방향성: 초기 탑다운 로그라이크 프로토타입에서 `Ori` 느낌의 2D 액션 플랫폼 스타일로 전환

## 개발 환경 구성

- 설치 완료
  - `Unity Hub`
  - `Unity Editor 2023.2.20f1`
  - `Visual Studio Code`
  - Unity/C# 관련 VS Code 확장
  - `Android Studio`
  - 주요 빌드 모듈 일부
- Unity 프로젝트 생성 완료
- Unity Hub 로그인 완료
- 최근 상태 기준 Unity 라이선스 활성화 정상 확인

## 진행 흐름 요약

### 최신 업데이트: 아이템/몬스터 시각 리파인

- 챕터 1 아이템 픽업 실루엣을 `네모 조합`에서 `병 / 실타래 / 골무 / 리본 / 열쇠 조각 / 접시 파편` 등 읽히는 아이콘형으로 교체
- 아이템 픽업 오브젝트를 더 크게 보이도록 글로우/받침/본체 비율 재조정
- 아이템 획득 카드:
  - 오른쪽 중간 위치 유지
  - 한글 폰트 강제 적용
  - 표시 시간 약 `2초`로 정리
- 인간형 하인 몬스터 실루엣 차별화 강화
  - `Crumb Maid`, `Cage Warden`, `Ash Butler`, `Thread Penitent`, `Candy Butcher`
  - `Sugar Seamstress`, `Wax Cantor`, `Plate Augur`, `Bone Ladler`, `Doll Caller`
- 몬스터 크기도 전반적으로 키워서 `작은 잡몹`보다 `불길한 하인`처럼 읽히도록 수정
- 악세서리/머리장식/턱장식/도구형 파츠를 추가해 같은 게임 안의 서로 다른 적처럼 보이게 정리
- Unity Editor 로그 기준 최근 강제 리컴파일에서 새 `CS` 컴파일 오류 없음 확인

### 1. 프로젝트 시작

- 새 Unity 프로젝트 생성
- 2D 작업 기준 기본 설정 반영
- 패키지 구성 추가
  - `com.unity.inputsystem`
  - `com.unity.cinemachine`
  - `com.unity.2d.animation`
  - `com.unity.2d.tilemap.extras`

### 2. 초기 전투 프로토타입

- 테스트 플레이어 생성 구조 추가
- 기본 공격 판정 추가
- 적 더미 생성 기능 추가
- 간단한 체력과 피격 반응 추가
- 테스트용 샌드박스 씬 생성 메뉴 추가

### 3. 방향 전환: Ori 스타일

- 탑다운 이동에서 횡스크롤 플랫폼 액션 구조로 전환
- 이동과 점프 기반 조작으로 수정
- 카메라 추적 구조 추가
- 플랫폼과 벽이 있는 테스트 씬으로 변경

### 4. 플레이어 이동 확장

- 좌우 이동
- 점프
- 짧게/길게 누름에 따른 점프감 조정
- 공중 대시
- 벽 슬라이드
- 벽 점프
- 코요테 타임과 점프 버퍼 적용

### 5. 플레이어 비주얼 반응

- 이동 시 바운스와 기울기
- 점프 시 늘어나는 형태
- 낙하 시 눌리는 형태
- 대시 시 밝기와 실루엣 변화
- 공격 시 짧은 색 반응
- 대시 트레일 적용

### 6. 이펙트 추가

- 점프 이펙트
- 착지 이펙트
- 대시 이펙트
- 상태 이벤트 기반 연동

### 7. 전투와 생존 시스템

- 플레이어 체력 처리
- 적 접촉 데미지
- 무적 시간
- 피격 넉백
- 낙사 처리
- 리스폰 처리
- 체크포인트 등록 기능

### 8. 최근 보강 작업

- 저장된 씬이 예전 상태여도 플레이가 되도록 런타임 보정 추가
- 체크포인트가 씬에 없으면 자동 생성
- 플레이어 체력 HUD 추가
- 체크포인트 활성화 및 리스폰 상태 문구 표시

### 9. 전투 확장 및 밸런스

- 일반 보행형 적 AI 추가
  - 순찰
  - 플레이어 감지
  - 추적
  - 구석/벽 stuck recovery
- 차지형 적 추가
  - 예고선 표시
  - 돌진 패턴
  - 벽 판정 및 차지 진입 버그 수정
- 전투 구역 게이트와 목표 지점 추가
- 플레이어/적 공격 가시성 개선
  - 플레이어 공격 텔레그래프
  - 차지형 적 돌진 텔레그래프
- 전투 밸런스 1차 조정
  - 플레이어 체력 5
  - 플레이어 공격 반경 및 템포 조정
  - 일반 적 체력/속도 조정
  - 차지형 적 체력/속도/쿨다운 조정

### 10. 애니메이션 구조 및 임시 캐릭터 리그

- 플레이어 애니메이션 상태기 구조 추가
  - `Idle`
  - `Run`
  - `Jump`
  - `Fall`
  - `Dash`
  - `WallSlide`
  - `Attack`
  - `Hurt`
  - `Dead`
- 적 애니메이션 상태기 구조 추가
  - `Idle`
  - `Walk`
  - `Alert`
  - `Hit`
  - `Dead`
- `Animator` 컨트롤러/클립 자동 생성 도구 추가
- 플레이어 임시 리그 추가
  - 몸통
  - 머리
  - 앞/뒤 팔
  - 앞/뒤 다리
  - 눈
  - 검
  - 망토
- 플레이어가 더 이상 단일 네모 1개처럼만 보이지 않도록 프로토타입 실루엣 업그레이드 진행

### 11. 2026-03-26 추가 정리

- 플레이어 reference 아트 상태를 크게 휘지 않도록 소폭 전진/반동 중심으로 안정화
- HUD를 디버그 박스 느낌에서 `실제 게임 정보판`처럼 재구성
  - 씬 타이틀
  - 체력/대시 미터
  - 능력 목록
  - 현재 목표
  - 전투 구역 진행도
- `ArenaEncounterTrigger`, `SimpleStageGate`, `StageGoalTrigger`에 목표/상태 정보를 추가해서 HUD와 씬 흐름이 더 잘 연결되도록 정리
- `CombatSandbox`와 `ForestIntro`의 적 배치, 게이트 색, 목표 문구를 씬별로 분리
- 일반 적에 ally spacing을 넣어 서로 뭉개지며 달라붙는 현상 완화
- 원거리 적에 근접 시 살짝 물러나는 동작을 추가해서 역할 차이가 더 읽히게 조정
- 카메라가 멈춰 있을 때도 플레이어 바라보는 방향을 약하게 따라가도록 look-ahead 개선
- 공격 기즈모에 원형 범위도 다시 표시해서 시각 확인이 쉬워짐

### 12. 2026-03-26 다음 스텝 진행

- `ForestIntro`에 능력 획득 지점 추가
  - `Double Jump`를 주는 `Ability Shrine` 구조 추가
  - 획득 즉시 HUD 문구, 능력 상태, 저장 데이터에 반영되도록 연결
- 원거리 적 발사 가독성 개선
  - 발사 직후 muzzle flash 반응 추가
  - projectile trail 추가
  - 플레이어가 너무 가까우면 살짝 물러나는 동작 추가
- `ForestIntro` 씬 생성 메뉴와 런타임 배치를 일치시키도록 적 배치 갱신
- HUD 목표 우선순위 정리
  - 전투 중이면 encounter
  - 전투 종료 후에는 능력 신전
  - 마지막에는 goal/shrine 완료 흐름으로 연결

### 13. 2026-03-26 Double Jump 연동

- `Double Jump`가 이제 HUD 표시만이 아니라 실제 이동 능력으로 동작
- `ForestIntro`에 상단 루트 플랫폼 추가
  - `Platform G`
  - `Platform H`
- 상단 루트용 체크포인트 추가
- 최종 goal을 상단 숲 구역 쪽으로 올려서 능력 획득 후 이동 흐름이 생기도록 수정
- 원거리 적 발사 직후 muzzle flash와 projectile trail을 추가해 공격 가독성 강화

### 14. 2026-03-26 플레이어 reference 아트 반영

- 사용자 제공 `clip` 원본에서 플레이어 포즈 이미지를 추출해 프로젝트에 반영
- 임시 네모 리그 대신 reference 아트를 기준으로 플레이어가 보이도록 변경
- 흰 배경이 너무 도드라지지 않도록 크롭, 어두운 배경 합성, 표시 크기 조정 진행
- 머리 잘림, 과도한 색 틴트, 대시/피격 시 네모 색변화 문제 수정
- 포크 찌르기 오버레이는 여러 차례 실험했으나 아직 만족스럽지 않아 일단 롤백
- 현재는 `reference 아트 + 공격선` 방식으로 안정화된 상태

### 15. 2026-03-26 진행 상태/세이브/안정화

- 저장 데이터 구조 추가
  - `PlayerAbilityState`
  - `SaveGameData`
  - `SaveGameService`
- 오래된 저장에서 `dashUnlocked`, `wallJumpUnlocked`가 잠기는 문제 수정
- `CombatSandbox`, `ForestIntro`에서는 대시/벽점프 기본 보장
- HUD에 능력 목록 표시
  - `Dash`
  - `Wall Jump`
  - `Double Jump`
- 런타임 강제 보정으로 씬이 오래된 상태여도 플레이가 되도록 유지

### 16. 2026-03-26 적 비주얼/전투 정리

- 적 실루엣을 단순 네모 + 이상한 갈색 블록에서 읽기 쉬운 임시 실루엣으로 교체
- 일반 적, 차지형 적, 원거리 적에 각각 다른 비주얼 구조 적용
- 차지형 적 전조와 돌진 구조를 안정화
- 일반 적이 서로 과하게 뭉쳐 밀어붙이지 않도록 spacing 조정
- 원거리 적이 플레이어가 너무 가까우면 살짝 물러나는 동작 추가
- 전투 구역, 게이트, 목표 지점 흐름을 HUD와 연결해 읽기 쉽게 정리

### 17. 2026-03-26 ForestIntro 분위기 강화

- `ForestIntro` 맵 크기를 크게 확장
- 상단 숲 루트를 실제 플레이 구간처럼 확장
  - `Platform I`

### 18. 2026-03-26 그레텔 세계관 1차 고정

- 게임 이름을 `그레텔`로 정리
- 핵심 서사를 확정
  - 헨젤은 마녀의 `99번째 재물`
  - 그레텔은 `100번째 재물`이 되기 전에 숲으로 들어가 헨젤을 구하려 함
- 다크 동화 톤을 `유혹하는 숲`, `사탕집`, `의식의 길`, `백 번째 식탁` 축으로 정리
- 괴물 1차 라인업 초안 확정
  - `부스러기 까마귀`
  - `감초 늑대`
  - `진저브레드 시종`
  - `설탕실 감시자`
  - `오븐 재 봉사자`
  - `새장지기`
  - `사탕집 사냥개`
  - `설탕 유인등`
  - `그림자 헨젤`
  - `오븐의 마녀`
- 지역 구성 1차 초안 확정
  - `Thornwood Verge`
  - `Candy Trail Hollow`
  - `The Crooked Cottage`
  - `Cage Walk / Procession Path`
  - `Oven Hall`
  - `The Hundredth Table`
- 별도 기획 문서 작성
  - [GRETEL_FIRST_PASS_WORLD_BIBLE.md](/Users/genuinelcy/projectAlpha/RogueAction2D/GRETEL_FIRST_PASS_WORLD_BIBLE.md)

### 19. 2026-03-27 P0 실제 반영

- `ForestIntro` HUD 문구와 목표 문구를 `그레텔` 세계관 표현으로 교체
  - 헨젤의 흔적
  - `100번째 아이`
  - `Second Step Relic`
  - `Licorice Wolf`
  - `Crumb Crow`
- 숲 장식에 `Hansel Traces` 오브젝트 추가
  - 긁힌 화살표
  - 스크래치 표식
  - 작은 리본 조각
- 일반 적 실루엣을 `부스러기 까마귀` 방향으로 재구성
- 차지형 적 실루엣과 팔레트를 `감초 늑대` 방향으로 재구성
- 원거리 적도 `Sugar Thread Watcher` 톤으로 팔레트/레이블 정리
- `ForestIntro`를 다시 생성해도 같은 세계관 문구가 유지되도록 씬 생성기 문자열 동기화
  - `Platform J`
  - `Platform K`
  - `Platform L`
- 상단/깊은 상단 체크포인트 추가
- 뒤쪽 원경, 안개, 나무 줄기, 캐노피, 반딧불, 낙엽, 양치식물, 덩굴, 이끼, 뿌리, 버섯 추가
- 체크포인트, 신전, 게이트, goal도 숲 오브젝트처럼 스타일링
- 숲 색감을 더 어둡고 위험한 다크 동화 방향으로 변경
- `헨젤과 그레텔` 분위기를 위한 요소 추가
  - 기울어진 사탕집 실루엣
  - 유혹하는 빛
  - 사탕 부스러기 길
  - 뒤틀린 표지판
  - 붉은 안개층
  - 가시 장식 게이트

### 18. 2026-03-26 ForestIntro BGM 추가

- 별도 오디오 에셋 없이도 분위기를 만들 수 있도록 프로시저럴 BGM 추가
- 낮은 drone, 희미한 음악상자 톤, 바람/속삭임, 펄스성 저역이 섞인 구조
- `ForestIntro` 플레이 시 자동 재생
- 다른 씬에서는 자동 제거되도록 런타임 처리
- 카메라에 `AudioListener`가 없으면 자동으로 붙도록 보강

### 19. 2026-03-26 Unity 실행/라이선스 정리

- Unity 라이선스 entitlement 파일 재생성 흐름으로 라이선스 오류 복구
- 바탕화면 실행 아이콘을 프로젝트용 런처 기반으로 정리
- 런처에서 Hub/에디터/프로젝트 열기 흐름을 안정화

### 20. 현재 판단

- 플레이어는 `reference 아트`로 꽤 안정화됨
- 적은 현재 임시 비주얼 기준으로 충분히 읽히는 상태
- `ForestIntro`는 이제 테스트맵을 넘어 `분위기 있는 vertical slice`에 가까워짐
- 플레이어의 최종 `포크 찌르기 전용 공격 포즈`는 제대로 된 원본 에셋을 받은 뒤 다시 만드는 것이 가장 좋음
- 다음 큰 전환점은 `정식 플레이어 공격 포즈/애니메이션 에셋 반영`과 `실제 숲 타일/배경 아트 제작` 단계

## 현재 조작

- 이동: `A / D`
- 점프: `Space`
- 대시: `Left Shift`
- 공격: `J`

## 현재 테스트 씬

- 메인 테스트 씬: `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CombatSandbox.unity`
- 완성형 구간 테스트 씬: `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity`

## 현재 테스트 방법

1. Unity에서 프로젝트를 연다.
2. `CombatSandbox` 씬을 연다.
3. `Play`를 누른다.
4. 아래 항목을 확인한다.

- 좌상단 HUD에 체력 표시가 보이는지
- 플레이어가 이동, 점프, 대시, 공격이 되는지
- 벽에서 슬라이드와 벽 점프가 되는지
- 적과 닿으면 체력이 줄고 넉백이 들어가는지
- 체크포인트를 밟은 뒤 사망하면 그 위치에서 리스폰되는지

## 주요 파일

### 게임 전반

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/GameBootstrap.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

### 플레이어

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAnimationState.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAnimationController.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHealthController.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerRespawnController.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerRespawnPresentation.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCheckpoint.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/CheckpointTrigger.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

### 전투/적

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/IDamageable.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/Health.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/SimpleHitFlash.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/DamageOnTouch.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/HitStopController.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyDummy.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyBillboardHealth.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyCharger.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyChargerTelegraph.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyChargerVisuals.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyAnimationState.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyAnimationController.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyVisuals.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooterVisuals.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemySpriteFactory.cs`

### 카메라

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Camera/CameraFollow2D.cs`

### 진행/세이브

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Progression/AbilityShrine.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Progression/PlayerAbilityState.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`

### 숲 연출/오디오

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestAmbientElement.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestLeafDrifter.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Audio/DarkFairyTaleMusic.cs`

### 에디터 도구

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateTestPlayerMenu.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/PrototypeAnimatorAssetBootstrap.cs`

### 프로토타입 진행/스테이지

- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/SimpleStageGate.cs`
- `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`

## 확인된 최근 상태

- Unity 프로젝트 열림 정상
- `CombatSandbox.unity` 로드 정상
- 스크립트 컴파일 에러 없음
- 경고 1개 존재
  - `PlayerSetupGuide.cs`의 사용되지 않는 필드 경고
- Unity 라이선스 갱신 정상

## 2026-03-23 최근 작업 메모

- 차지형 적이 예고만 하고 돌진하지 않던 버그 수정
  - 플레이어나 다른 적을 벽으로 오인하던 판정 수정
  - 예고 종료 후 돌진으로 넘어가지 못하던 재진입 로직 수정
- 샌드박스 맵 끼임 구간 여러 곳 조정
  - 하단 발판 높이 조정
  - 우측 하단 발판 높이 조정
  - 우측 상단 차지형 적 배치 포기 후 지상 레인으로 재배치
- 플레이어 공격/적 공격 텔레그래프 추가
- 적/플레이어 `Animator` 골격과 빈 클립 생성 구조 추가
- 플레이어 몸통 크기 축소 작업 진행
- 플레이 중 `Animator` 클립이 몸통 스케일을 덮어쓰는 문제 수정
- 플레이어 파츠를 몸통 종속 구조에서 분리하는 방향으로 수정

## 현재 상태 요약

- 전체 게임 루프는 동작
  - 이동
  - 점프
  - 벽 슬라이드 / 벽 점프
  - 대시
  - 공격
  - 적 전투
  - 체크포인트
  - 사망 / 리스폰
- 차지형 적 동작 정상

## 2026-03-25 최근 작업 메모

- 장기 개발 문서 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/GAME_DEVELOPMENT_ROADMAP.md`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/NEXT_TASKS_BY_FILE.md`
- 플레이어 공격 구조 1차 정리
  - `PlayerAttack.cs`
  - 단발 즉시 판정 구조에서 `windup / active / recovery` 단계 기반 구조로 확장
  - 공격 시각 연출과 실제 히트 판정 타이밍을 맞추기 위한 기반 추가
- 플레이어 애니메이션 상태 지속시간 정리
  - `PlayerAnimationController.cs`
  - 공격 상태 지속시간이 실제 공격 총 길이를 따르도록 수정
  - 런타임에서 필드 주입되는 경우에도 이벤트 구독이 유지되도록 보강
- 공격 피벗 구조 정리
  - `PlayerCombatPivot.cs`
  - 평상시 거리와 공격 시 전진 거리를 분리
  - 포크 찌르기 모션에 맞춰 공격 포인트가 앞으로 뻗도록 변경
- 공격 텔레그래프 정리
  - `PlayerAttackTelegraph.cs`
  - 공격 진행도에 따라 길이가 변하도록 보강
  - 런타임 주입 구조에서도 이벤트 구독이 유지되도록 수정
- reference 아트용 포크 찌르기 비주얼 정리
  - `PlayerVisuals.cs`
  - 공격 시 포크 오버레이가 몸 앞에서 전방으로 뻗도록 계산 방식 변경
  - 공격 중 플레이어 몸의 전진량도 공격 진행도와 함께 움직이도록 수정
- 런타임 강제 보정 상수 정리
  - `PrototypeSceneRuntime.cs`
  - reference 아트 크기/위치와 공격 박스/피벗/공격 단계 시간을 상수화
  - sandbox 시작 시 일관된 공격 세팅이 강제로 들어가도록 정리

## 현재 후속 확인 포인트

- Unity가 열려 있는 상태라 배치 모드 중복 실행 검증은 불가
- 현재 `Editor.log`에서는 최근 스크립트 에러가 잡히지 않음
- 다음 실제 확인 항목
  - 포크가 공격 중 더 직선적으로 전방으로 뻗는지
  - 공격 판정이 시각과 더 잘 맞는지
  - 텔레그래프가 과하게 네모처럼 보이지 않는지

## 2026-03-25 P1 1차 작업 메모

- 플레이어 감각 보강
  - `PlayerMover.cs`
  - 방향 전환 가속 강화
  - 공중 제어량 분리
  - 공격 중 이동 속도 감소
  - 대시 종료 후 약간의 관성 유지
  - 대시 쿨다운 진행도와 착지 임팩트 값 노출
- 플레이어 이펙트와 반응 보강
  - `PlayerEffects.cs`
  - 점프/착지/대시 시 카메라 반응 추가
  - 공격 적중 이펙트 위치를 공격 포인트 기준으로 정리
  - 런타임 주입 구조에서도 이벤트 구독이 유지되도록 수정
- 카메라 반응 보강
  - `CameraFollow2D.cs`
  - 수평/수직 look-ahead 추가
  - 낙하 시 아래쪽을 더 보는 보정 추가
  - 랜덤 흔들림 대신 더 부드러운 noise 기반 shake로 변경
- 리스폰/배너 연출 보강
  - `PlayerRespawnPresentation.cs`
  - 배너 알파 페이드와 그림자 텍스트 추가
  - 이벤트 구독 갱신 구조 정리
- HUD 가독성 보강
  - `PlayerHudOverlay.cs`
  - 대시 준비 상태 표시 추가
  - 기본 상태 문구를 실제 플레이 목표 문구로 교체
  - 이벤트 구독 갱신 구조 정리
- 적 읽기 쉬움 보강
  - `EnemyWalker.cs`
  - 플레이어 근처에서 과하게 밀착하지 않도록 속도 완화
  - awareness 값 노출
  - chase 상태에서 더 부드럽게 다가오도록 조정
  - `EnemyVisuals.cs`
  - awareness 기반 idle pulse와 색 변화 추가
- 차지형 적 전조 보강
  - `EnemyCharger.cs`
  - windup/charge/cooldown progress 값 노출
  - 너무 가까우면 즉시 charge 하지 않도록 최소 거리 추가
  - `EnemyChargerVisuals.cs`
  - windup, charge, cooldown 상태에 따른 더 읽기 쉬운 실루엣 변화 추가
  - `EnemyChargerTelegraph.cs`
  - windup 진행도에 따라 예고선 길이와 알파가 변화하도록 수정
- 접촉 데미지 공정성 보강
  - `DamageOnTouch.cs`
  - 같은 대상에게 연속으로 프레임 단위 중복 데미지가 들어가지 않도록 간격 제한 추가
- 전투 밸런스는 현재 기준 사용자 피드백상 "좋은 편"
- 플레이어 비주얼은 이전보다 생동감 있게 바뀌었음
- 다만 플레이어 실루엣은 아직 다듬는 중
  - 몸통 비율이 아직 완전히 만족스럽지 않음
  - `Body`와 파츠 부모 구조를 조정하는 작업을 막 진행한 상태

## 내일 바로 이어서 볼 포인트

1. `CombatSandbox.unity`를 열고 `Play` 해서 플레이어 몸통/머리/팔/다리 비율이 자연스러운지 먼저 확인
2. 여전히 어색하면 `Body`를 단일 박스가 아니라 `가슴 + 골반` 2조각으로 분리
3. 플레이어 실루엣이 만족스러워지면 적 실루엣도 같은 방식으로 업그레이드
4. 그 다음에는 실제 임시 아트 감각 강화
   - 후드/망토 느낌
   - 검 타격 시 시각 강조
   - 점프/대시 포즈 더 정교화

## 마지막 저장 기준

- 저장 시각: `2026-03-23 01:11:01 KST`
- 다음 시작 추천 씬: `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CombatSandbox.unity`

## 다음 단계 후보

- 적 기본 AI 추가
- 공격/피격 이펙트 강화
- 플레이어 실제 스프라이트 애니메이션 구조 도입
- 체크포인트 이후 저장/리스폰 연출 개선
- 작은 스테이지 흐름과 전투 구간 설계

## 2026-03-24 작업 메모

### Unity 실행/환경

- 바탕화면에 Unity 실행 바로가기 생성
  - `/Users/genuinelcy/Desktop/Unity 2023.2.20f1.app`
- Unity 라이선스가 Hub에는 보이는데 Editor에서 인식되지 않던 문제 점검
- Hub 재기동 및 로컬 라이선스 갱신 흐름을 통해 다시 정상 상태 확인

### 주인공 레퍼런스 반영 시도

- 사용자가 제공한 캐릭터 디자인 이미지를 프로젝트 내부에 레퍼런스로 보관
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/CharacterDesignReference.jpg`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/GretelPose5.jpg`
- 사진 기반 캐릭터를 바로 게임에 반영하는 실험 수행
- 흰 배경/종이 질감 제거용 셰이더 추가 및 조정
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Shaders/ReferenceSpriteChroma.shader`
- 플레이어 비주얼 스크립트에서 사진 기반 레퍼런스 로딩 경로 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`

### 사진 기반 반영에서 확인된 한계

- 원본이 `그림 파일 export`가 아니라 `화면을 찍은 사진`이라
  - 종이/캔버스 질감
  - 화면 모아레
  - 밝기 얼룩
  - 배경색 잔여
  가 남아서 게임 안에서 자연스럽지 않게 보임
- 결론: 내일 원본 PNG 또는 투명 배경 export 파일을 받아오는 것이 가장 중요

### 임시 게임용 플레이어 리그 전환

- 사진 기반 직접 사용은 기본값에서 비활성화
- 대신 아드님 디자인을 기준으로 한 `클린한 임시 게임용 실루엣`으로 재구성
- 핵심 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

### 임시 리그에서 반영한 디자인 요소

- 검은 헝클어진 머리 실루엣 강화
  - 뒷머리
  - 아래쪽 머리 덩어리
  - 윗머리 삐침
  - 앞머리/Bang
- 붉은 판초 실루엣 강화
  - 메인 판초
  - 좌우 플레어
  - 목 부분 끈
- 검은 치마/부츠 느낌 강화
  - 스커트 폭 확대
  - 다리 길이 확장
  - 부츠 끈 라인 추가
- 얼굴 특징 보강
  - 눈
  - 입
  - 옆 얼굴 자국
- 포크 무기 특징 강화
  - 손잡이 길이 확대
  - 3갈래 포크 날 추가

### 스케일 및 가독성 조정

- 캐릭터가 너무 작게 보이던 문제 대응
- `VisualRoot` 전체 크기 확대 및 위치 상향
- 몸통/머리/판초/다리/포크 비율을 한 번 더 크게 조정
- 공격 자세도 `베기`보다 `전방 포크 찌르기` 쪽으로 더 읽히게 수정

### 공격 관련 보정

- 플레이어 공격 판정을 원형에서 전방 박스형 찌르기 판정으로 전환
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
- 공격 텔레그래프도 좁고 긴 찌르기 형태로 맞춤
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`
- 공격 피벗 위치를 더 전방으로 이동

### 오늘 작업 후 상태

- 사진을 직접 붙인 방식은 기본 경로로 쓰지 않음
- 현재는 디자인을 닮은 임시 실루엣 기반 플레이어를 사용
- 캐릭터는 이전보다 훨씬 작지 않게 키웠고, 머리/판초/포크 특징을 더 살린 상태
- 다만 최종 퀄리티는 내일 받을 원본 export가 들어와야 크게 올라갈 예정

### 내일 바로 이어서 할 일

1. 원본 PNG 또는 투명 배경 export 파일 받기
2. 원본 기준으로 배경 없는 실제 스프라이트 생성
3. 포즈 분리 가능하면 `Idle / Run / Attack / Jump / Fall` 프레임 구성
4. 현재 임시 리그 대신 실제 스프라이트로 교체
5. 포크 찌르기 애니메이션과 공격 판정을 더 정교하게 맞추기

### 오늘 마지막 기준 확인 포인트

- 추천 시작 씬
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CombatSandbox.unity`
- 확인 항목
  - 캐릭터 크기가 충분한지
  - 머리카락과 판초 실루엣이 읽히는지
  - 포크가 무기로 명확히 보이는지
  - 공격 시 찌르기 느낌이 나는지

### 오늘 마지막 저장 기준

- 저장 시각: `2026-03-24 KST`

## 2026-03-25 추가 작업

### P1 미적용 항목 반영

- HUD를 프로토타입 텍스트 박스에서 게임형 레이아웃으로 개편
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- 플레이어 능력 해금 상태 컴포넌트 실제 연결
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Progression/PlayerAbilityState.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`
- 체크포인트 진입 시 저장 캡처와 세이브 파일 기록 연결
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/CheckpointTrigger.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- 전투 구역 클리어 상태를 저장 데이터에 남기도록 연결
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`
- 접촉 데미지를 `Passive / Alert / Attack` 상태별로 확장
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/DamageOnTouch.cs`
- 체력 시스템에 임시 무적, 라벨, 데미지 감소, 최대 체력 변경 API 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/Health.cs`
- 일반 근접 적에 실제 공격 템포 추가
  - windup
  - lunge
  - cooldown
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyAnimationController.cs`
- 일반 적 / 차지형 적 비주얼을 자동 액세서리 기반 실루엣으로 확장
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyVisuals.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyChargerVisuals.cs`
- 게이트 시각 상태를 더 읽기 쉽게 펄스 처리
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/SimpleStageGate.cs`

### P2 기반 반영

- reference 포즈 라이브러리 실제 코드 추가 및 플레이어 비주얼 연결
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerReferencePoseLibrary.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`
- Animator 자산 부트스트랩을 pose library 기반으로 확장
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/PrototypeAnimatorAssetBootstrap.cs`
- 저장 데이터 / 저장 서비스 실제 코드 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- 원거리 적 타입 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs`
- 런타임에서 shooter를 실제 전투 구성에 편입
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- `ForestIntro` 씬 생성 메뉴 추가 및 씬 파일 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity`

### 런타임 구조 정리

- `PrototypeSceneRuntime`에서
  - sandbox 전용 레이아웃과 `ForestIntro` 레이아웃 분기
  - progression / save 적용
  - shooter 보정 및 밸런스 보정
  - encounter id 저장 연결
  를 추가함

### 확인 중인 점

- Unity 배치 생성으로 `ForestIntro`를 실제 생성하려 했지만, 같은 프로젝트를 이미 열고 있는 Unity 인스턴스 때문에 배치 모드는 거부됨
- 그래서
  - 생성 메뉴는 코드로 추가했고
  - 씬 파일은 우선 `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity` 로 확보해둠
- 최종 컴파일/리임포트 확인은 현재 열려 있는 Unity 에디터에서 한 번 더 재생성/재생 테스트가 필요

### 다음 열었을 때 우선 확인할 것

1. `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CombatSandbox.unity`
2. `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity`
3. `Tools > RogueAction2D > Refresh Prototype Animator Assets`
4. `Tools > RogueAction2D > Create Forest Intro Scene`
5. 플레이 시
   - HUD 표시
   - 일반 적 근접 공격
   - shooter 발사
   - checkpoint save
   - gate clear 상태

### 20. 2026-03-27 P1 실제 반영

- `Crumb Crow` 행동 차이를 강화
  - 짧게 `쪼고`
  - 바로 `물러나는` retreat 동작 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyVisuals.cs`
- `Licorice Wolf` 행동 차이를 강화
  - 플레이어를 보면 바로 돌진하지 않고
  - 거리 재며 `stalk`
  - 가까우면 물러나고 적정 거리에서 웅크린 뒤 돌진하도록 조정
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyCharger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyChargerVisuals.cs`
- 숲 far grove 쪽에 `Cage Keeper` 존재감 추가
  - crooked cottage 근처에
    - tall keeper silhouette
    - hanging cage
    - empty cage
    - red eye glow
    - Hansel ribbon hint
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`
- `ForestIntro` 문구도 P1 분위기에 맞게 보강
  - hanging cage
  - crooked cottage watcher
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

### 21. 2026-03-27 P2 1차 실제 반영

- `Crooked Cottage` 외곽을 실제 플레이 구간처럼 확장
  - `Platform S~V`
  - 더 먼 goal
  - threshold checkpoint 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- `99 / 100` 상징을 숲 끝 구간에 배치
  - procession glow
  - plate row
  - candle lights
  - hundredth seat glow
  - hanging cages
  - thorn fence
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`
- Hansel 흔적을 직접 밟는 이야기 트리거 추가
  - `ForestWhisperTrigger`
  - `99 plates already laid`
  - `hundredth place is still warm`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestWhisperTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- HUD 목표도 `cage walk / hundredth threshold` 기준으로 업데이트
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

### 22. 2026-03-27 Hundredth Threshold 도착 연출

- `StageGoalTrigger`에 실제 도착 연출을 연결
  - 스토리 배너 표시
  - 화면 어둡게 눌리는 임시 페이드
  - goal id 기반 저장 처리
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerRespawnPresentation.cs`
- 저장 데이터에 `clearedGoalIds` 추가
  - threshold 도달 여부를 다시 열어도 기억하도록 확장
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- `ForestIntro` goal이 실제로 새 도착 연출을 쓰도록 런타임 연결
  - `goal_hundredth_threshold`
  - 배너 텍스트 `The Hundredth Threshold`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- goal 도달 후 HUD 문구도 세계관 기준으로 정리
  - 단순 `Route Complete` 대신 threshold 도달 문구 사용
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

### 23. 2026-03-27 Cage Keeper Reveal

- 재사용 가능한 저장형 `StoryBeatTrigger` 추가
  - 스토리 배너
  - HUD 메시지
  - 저장 후 재진입 시 상태 유지
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StoryBeatTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- `ForestIntro` 끝에 `Cage Keeper Reveal` 트리거 배치
  - `goal_hundredth_threshold`를 지나야 반응
  - `The Cage Keeper Sees Gretel` 배너 출력
  - `Keeper Eye Glow`를 강조 포인트로 연결
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- HUD도 threshold 도달 이후와 `새장지기에게 들킨 뒤`를 구분
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

### 24. 2026-03-27 Crooked Cottage Yard 확장

- `ForestIntro` 끝 구간을 오른쪽으로 더 확장
  - `Platform W~Z`
  - 더 넓어진 ground / 더 오른쪽 wall
  - yard checkpoint 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- `Crooked Cottage Yard` 세트피스 추가
  - lantern
  - thorn arch
  - Hansel cage
  - Hansel ribbon
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`
- 두 번째 저장형 스토리 비트 추가
  - `Hansel Is Here`
  - `story_hansel_cage_sighted`
  - `story_cage_keeper_reveal` 이후에만 반응
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StoryBeatTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- HUD도 `Hansel's Cage` 상태까지 읽히도록 확장
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`

### 25. 2026-03-27 구역 분리 전투 구조

- `ForestIntro` 전투를 두 구간으로 분리
  - 앞 숲 전투 `forest_trail_encounter_01`
  - 앞마당 전투 `forest_cottage_yard_01`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- `PrototypeSceneRuntime`에서 forest 전용 stage flow 분기 추가
  - legacy 단일 trigger / gate / goal 정리
  - named trigger / gate / goal 생성
  - 구역별 적 분류 연결
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- HUD가 여러 encounter 중 현재 relevant 구간을 따라가도록 변경
  - active encounter 우선
  - nearest uncleared fallback
  - yard 전투 전용 설명/팁 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- `ForestIntro` 후반부 적/플랫폼을 더 추가해 앞마당이 비지 않게 확장
  - `Platform W~Z`
  - yard enemy 3체 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`

### 26. 2026-03-27 Cage Keeper 미니보스 구간

- `ForestIntro` 뒤쪽을 `Cage Keeper` 미니보스 구간으로 확장
  - `Platform AA~AC`
  - 보스 arena 길이만큼 ground / right wall 확장
  - boss checkpoint 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- 새장지기 전용 보스 적 추가
  - charge rush
  - lantern volley
  - phase 2 강화
  - dormant -> encounter start 시 활성화
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBossVisuals.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemySpriteFactory.cs`
- 보스 전용 stage flow 추가
  - `Cage Keeper Boss Trigger`
  - `Cage Keeper Entry Gate`
  - `Cage Keeper Exit Gate`
  - `Crooked Door Goal`
  - 보스 시작 시 활성화 타깃 연결
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- HUD도 새장지기 미니보스 전용으로 확장
  - 보스 시작 전 objective 표시
  - 보스 체력 기반 progress bar
  - `goal_crooked_door` 완료 상태 반영
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- 숲 세트피스 추가
  - `Cage Keeper Arena`
  - hanging cages
  - crooked door glow
  - thorn curtain / candles
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`

### 27. 2026-03-27 마감 정리

- 현재 플레이 가능한 흐름
  - `ForestIntro` 시작
  - 앞숲 전투
  - `Double Jump` 활용 루트
  - `Hundredth Threshold`
  - `Cage Keeper` reveal
  - `Hansel Is Here`
  - cottage yard 전투
  - `Cage Keeper` 미니보스
  - `Crooked Door` 도착
- 현재 세계관 방향
  - 게임 이름: `그레텔`
  - 설정: 헨젤은 마녀의 99번째 재물, 그레텔은 100번째 재물
  - 현재 톤: `헨젤과 그레텔` 기반의 다크 동화 숲
  - 숲 요소: crooked cottage, candy trail, twisted sign, hanging cage, lure lights, thorn gate
- 현재 반영된 적 콘셉트
  - `Crumb Crow`
  - `Licorice Wolf`
  - `Sugar Thread Watcher`
  - `Cage Keeper`
- 현재 플레이어 상태
  - 아드님이 만든 `char1.clip` 원본 기반 reference 아트 적용
  - 기본 이동 / 대시 / 벽점프 / 이단점프 지원
  - 공격은 일단 안정성 위주로 롤백된 임시 상태
  - 제대로 된 포크 찌르기 포즈는 후속 에셋 확보 후 재작업 예정
- 현재 기술 상태
  - Unity 런처 / 라이선스 재활성 흐름 정리 완료
  - 저장 / 능력 상태 / HUD / checkpoint / respawn 기본 루프 동작
  - 컨트롤러 입력 기본 지원
- 다음 큰 전환점
  - 플레이어 공격 전용 원본 포즈 반영
  - `Crooked Cottage` 내부 구간 제작
  - 헨젤 구출로 이어지는 mid-game 구조 설계

### 28. 2026-03-28 맵 에디터 추가

- Unity 에디터 안에서 직접 맵을 배치할 수 있는 `Map Editor` 창 추가
  - 메뉴 위치: `Tools > RogueAction2D > Map Editor`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/RogueMapEditorWindow.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/RogueMapEditorUtility.cs`
- 현재 지원하는 직접 배치 기능
  - `Player`, `Camera`
  - `Checkpoint`, `Ability Shrine`
  - `Crumb Crow`, `Licorice Wolf`, `Sugar Watcher`
  - `Platform`, `Wall`, `Gate`
  - `Stage Goal`, `Story Beat Trigger`, `Encounter Trigger`
- 숲 씬 편집 지원
  - `Ensure Forest Backdrop`
  - `Ensure Forest Interactives`
  - 선택 오브젝트에 `Forest Terrain` 스타일 적용
- 씬 작업 편의 기능
  - `CombatSandbox`, `ForestIntro` 빠른 생성
  - `Use SceneView Pivot`, `Use Selection Position`
  - 현재 씬 저장
- 사용 안내 문서 추가
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/MAP_EDITOR_GUIDE.md`

### 29. 2026-03-28 idle 애니메이션 적용

- 아드님이 만든 idle 프레임 5장을 프로젝트에 반영
  - 원본 위치
    - `/Users/genuinelcy/projectAlpha/design/idle_1.png`
    - `/Users/genuinelcy/projectAlpha/design/idle_2.png`
    - `/Users/genuinelcy/projectAlpha/design/idle_3.png`
    - `/Users/genuinelcy/projectAlpha/design/idle_4.png`
    - `/Users/genuinelcy/projectAlpha/design/idle_5.png`
  - 적용 위치
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Idle/`
- `PlayerVisuals`에서 reference 아트 상태의 `Idle`일 때 프레임 순환 재생 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`

### 30. 2026-03-28 주인공 전투 감각 1차 상향

- 플레이어 기본 공격을 3단 콤보 구조로 확장
  - `First Jab / Second Jab / Finisher`
  - 공격별 hitbox 크기, forward reach, knockback, camera shake, hit stop 분리
  - 공격 입력 버퍼와 콤보 체인 타이밍 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
- 공격 피벗이 콤보 단계별 reach와 방향 고정을 따라가도록 정리
  - 공격 중에는 이동 반전과 상관없이 attack facing 유지
  - later hit일수록 attack pivot이 조금 더 앞으로 / 위로 나감
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`
- 공격선(telegraph)을 콤보 단계에 맞게 가독성 강화
  - 2타/3타일수록 약간 더 길고 강하게 보이도록 조정
  - finisher는 색감을 더 따뜻하게 변경
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`
- 적중 이펙트도 콤보 강도에 맞게 확대되도록 조정
  - finisher가 더 강하게 보이도록 effect scale 차등 적용
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs`
- 적 피격 반응에서 잘못된 원점 기준 knockback 제거
  - 기존 `EnemyDummy`의 월드 원점 기준 밀림 로직 제거
  - 이제 플레이어 공격 쪽 physical knockback만 사용
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyDummy.cs`
- reference 아트 기준 공격 자세도 콤보 단계별로 아주 미세하게 차등
  - reference 아트는 과하게 꺾지 않고
  - 2타/3타일수록 약간 더 앞으로 나가는 정도만 적용
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`

### 31. 2026-03-28 Crooked Cottage 내부 구간 1차 구현

- 숲 끝 `Crooked Door`에서 실제 다음 씬으로 넘어갈 수 있는 구조 추가
  - `StageGoalTrigger`에 씬 전환 타깃 / 스폰 좌표 / 전환 메시지 지원 추가
  - 전환 전에 세이브 데이터에 다음 씬과 스폰 위치를 미리 기록하도록 확장
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- `CrookedCottageInterior` 씬 이름과 HUD 문구 추가
  - 씬 타이틀: `Crooked Cottage`
  - 내부 목표: `The Oven Stair`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- 내부 구간 전용 런타임 레이아웃 추가
  - `Ground`, `Table Platform`, `Shelf Lower/Upper`, `Oven Ledge`, `Rafter A/B/C`, `Back Passage`, 좌우 벽
  - pantry / oven hall 전투 구간과 `Oven Stair Goal` 구성
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 내부 구간 전용 체크포인트 / 적 배치 규칙 추가
  - entry checkpoint, oven checkpoint 보장
  - interior 전용 crow / shooter / wolf 스폰 좌표 분리
  - 복제된 기본 씬에 남아 있는 여분 dummy는 제거
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 집 안 비주얼 스타일러 추가
  - 배경 벽, 천장 음영, 달빛 창, 설탕 증기, 오븐 불빛, 식탁, 팬트리, hanging cage, inner door, ribbon clue
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/CottageInteriorStyler.cs`
- 내부 씬 생성 메뉴 추가
  - `Tools > RogueAction2D > Create Crooked Cottage Interior Scene`
  - forest 생성 시 interior도 함께 생성 시도
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- 실제 씬 자산과 build settings 연결
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CrookedCottageInterior.unity`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CrookedCottageInterior.unity.meta`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/ProjectSettings/EditorBuildSettings.asset`

### 32. 2026-03-28 그레텔 확정 전투 방향 문서화 및 코어 기능 구현

- 확정 전투 방향 문서 작성
  - 기본 축을 `2단 점프 + 대시 + 포크 찌르기 3단 콤보 + Y 화살 + 차징 찌르기`로 고정
  - 패링은 후순위로 명시
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/GRETEL_CONFIRMED_COMBAT_DIRECTION.md`
- 컨트롤러 설정 메뉴 확장
  - `Jump / Dash / Attack` 외에 `Arrow`, `Charged Thrust` 바인딩 추가
  - 메뉴 설명과 기본 버튼 표기도 갱신
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/ControllerAction.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/InputBindingManager.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/ControllerSettingsMenu.cs`
- 원거리 보조 무기 `Thread Arrow` 구현
  - `K` / 컨트롤러 `Y-Triangle` 기본
  - projectile, cooldown, knockback, hit stop, camera shake 포함
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerArrowShooter.cs`
- 강공격 `Charged Thrust` 구현
  - `L` / 컨트롤러 `R1` 기본
  - 홀드 충전, windup, active, recovery, cooldown, box hit, 넉백 포함
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs`
- 기존 플레이어 시스템과 신규 전투 기능 연결
  - 이동 중 속도 제약, 공격 방향 유지, telegraph/visual/combat pivot 연동
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAnimationController.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`
- HUD 확장
  - `Thread Arrow`, `Charged Thrust` 상태 표시 추가
  - arrow / charged 준비도 meter 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- 런타임 및 테스트 플레이어 생성기 업데이트
  - prototype 씬에서 새 능력을 기본 해금 상태로 보장
  - 기존 씬 플레이어에도 신규 컴포넌트를 자동 부착/배선
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Progression/PlayerAbilityState.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
- 배치 컴파일 검증
  - Unity batch compile exit code `0`
  - 현재 기준 새 컴파일 에러 없이 종료 확인

### 33. 2026-03-28 Crooked Cottage 내부 보스 구간 확장

- `Crooked Cottage Interior`를 보스실까지 확장
  - `Ground` 폭 확장
  - `Spice Shelf`, `Hearth Bridge`, `Boss Catwalk A/B`, `Grate Ledge` 추가
  - 우측 벽과 체크포인트를 보스 구간 기준으로 재배치
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`
- 집 안 전투 흐름을 `Pantry -> Oven Hall -> Oven Matron -> Hansel's Iron Grate`로 재구성
  - `Pantry Encounter Trigger`
  - `Oven Hall Encounter Trigger`
  - `Oven Matron Boss Trigger`
  - `Hansel Grate Goal`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs`
- 내부 보스 `Oven Matron` 추가
  - 근거리 sweep
  - ember burst fan projectile
  - dormant -> activation target 기반 등장
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBossVisuals.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemySpriteFactory.cs`
- 보스실/집 안 세트피스 추가
  - `Matron Hearth`
  - `Hook Rail`
  - `Hansel Grate`
  - `Hansel Candle`
  - 기존 setpiece보다 더 넓은 back wall / haze / grate glow 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/CottageInteriorStyler.cs`
- 집 안 스토리 비트 추가
  - `The Oven Matron Wakes`
  - `Hansel Beneath the Grate`
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StoryBeatTrigger.cs`
- HUD 목적/보스 진행 표시 갱신
  - 집 안 목표를 `Hansel's Iron Grate` 기준으로 교체
  - `Oven Matron` 보스 체력형 progress 표시 추가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
- 보스 넉백 저감 연결
  - light attack / charged thrust 모두 `Oven Matron`에 보스 계수 적용
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs`
- 검증
  - Unity batch compile exit code `0`
  - 코드 기준 컴파일 정상
  - batch scene regeneration은 에디터가 프로젝트를 열고 있을 때 readonly database로 막힐 수 있어서, 실제 확인은 Unity에서 `/Assets/Scenes/ForestIntro.unity` 또는 `/Assets/Scenes/CrookedCottageInterior.unity`를 다시 열고 `Play`하는 방식이 안전함

### 34. 2026-03-28 보스 난이도 / 실루엣 상향

- `Cage Keeper` 보스 강화
  - 체력 대폭 상향
  - phase two 연속 charge chain 추가
  - volley를 fan projectile 패턴으로 확장
  - recovery 축소, 추적/돌진 속도 상승
  - 실루엣 크기 확대
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- `Oven Matron` 보스 강화
  - 체력 상향
  - phase two ember burst chain 추가
  - phase two double sweep 추가
  - 추적/돌진/ember 수치 강화
  - 실루엣 크기 확대
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 플레이어 공격 넉백 보정
  - `Oven Matron`도 보스 넉백 저감 대상에 포함
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs`
- 검증
  - Unity batch compile exit code `0`

### 35. 2026-03-28 보스 위압감 2차 상향

- 보스 크기 추가 상향
  - `Cage Keeper`와 `Oven Matron`의 런타임 스케일을 다시 크게 조정
  - 보스 체력바 오프셋과 폭도 새 크기에 맞게 조정
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- `Cage Keeper` 압박 강화
  - 더 가까운 거리에서도 바로 공격 전환
  - 더 빠른 돌진 windup / recovery
  - 더 많은 charge chain
  - 더 넓고 촘촘한 fan projectile 패턴
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- `Oven Matron` 압박 강화
  - 더 가까운 거리에서도 burst / sweep 전환
  - ember projectile 수와 spread 확대
  - burst chain / sweep chain 추가 상향
  - 접촉 데미지와 체력 증가
  - 관련 파일
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs`
    - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 검증
  - 최신 `Editor.log` 기준 새 `CS` 오류/예외 없음
  - batch compile은 에디터가 프로젝트를 열고 있을 때 readonly database로 끝까지 종료되지 않을 수 있음

### 36. 2026-03-28 Cottage boss visibility fix

- `Oven Matron`이 바닥 아래나 전경 뒤에 묻혀 보이던 문제를 줄이기 위해 보스 스폰 높이를 올림
- `Cage Keeper`, `Oven Matron` 루트 renderer sorting order를 높여 지형 앞에서 더 확실히 보이게 조정
- `Oven Matron` 보스 스폰 위치를 cottage 보스방의 같은 바닥 전투선 쪽으로 당겨와, 아래층에 갇힌 것처럼 보이지 않게 수정
- dormant 보스가 collider 비활성 상태로 아래로 떨어지던 문제를 막기 위해, 비활성 보스는 `Kinematic + collider 유지` 상태로 서 있게 변경
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBoss.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs`

### 37. 2026-03-28 Forest boss lane visibility fix

- `Cage Keeper`가 upper-right 보스 발판 안으로 묻혀서 거의 보이지 않던 문제를 수정
- 숲 보스방 진입 루트를 더 읽기 쉽게 하기 위해 `Platform Z~AC` 상단 구간을 넓히고 보스 바닥 전투선을 확장
- 숲 보스 트리거와 입구/출구 게이트 위치를 새 보스방 레이아웃에 맞게 재배치
- `Cage Keeper`를 `Platform AB` 윗면 기준으로 정확히 스냅시키는 런타임 보정 추가
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 검증
  - 최신 `Editor.log` 기준 새 `CS` 오류/예외 없음

### 38. 2026-03-28 Forest boss encounter replay fix

- 숲 보스전이 저장 파일에 이미 클리어로 남아 있으면 다시 시작되지 않던 문제를 수정
- `ArenaEncounterTrigger`에 `alwaysReplayEncounter` 옵션 추가
- 보스 트리거는 저장 상태와 무관하게 항상 다시 시작되도록 설정
- 체크포인트가 보스 트리거 안에 있어도 `OnTriggerStay2D`로 즉시 인카운터가 시작되게 수정
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

### 39. 2026-03-28 Forest boss gate placement fix

- 숲 보스 트리거 범위가 너무 왼쪽까지 넓어서, 플레이어가 보스방에 들어가기 전에 입구 게이트가 닫히던 문제를 수정
- `Cage Keeper` 보스 트리거를 더 안쪽으로 이동하고 크기를 줄여, 게이트가 플레이어 뒤에서 닫히도록 재배치
- 이제 숲 보스방에서는 플레이어와 보스 사이에 입구 게이트가 끼지 않게 조정
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`

### 40. 2026-03-28 Forest boss retry flow fix

- 숲 보스 체크포인트를 보스방 안쪽 전투선으로 옮겨, 재도전 시 게이트 밖에 갇히지 않게 조정
- 숲 보스 발판과 보스 스폰 위치를 더 오른쪽의 평평한 상단 구간으로 이동
- 숲 씬 생성 메뉴의 기본 보스 체크포인트 위치도 새 값으로 동기화
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs`

### 41. 2026-03-28 Combat track pass 1

- `그레텔` 전투 트랙 1차 완성도 상향 진행
- 포크 기본 공격 3단을 `Snap Jab -> Thread Poke -> Table Breaker`로 재튜닝
  - 1타는 빠르고 짧게 확인
  - 2타는 더 깊게 찌르기
  - 3타는 더 긴 reach, 더 큰 hit stop, 더 강한 knockback의 피니시
- 차징 공격은 완충 후 약간 더 모으면 더 강해지는 overcharge 보너스를 추가
  - reach, hitbox, knockback, shake, hit stop이 더 커짐
- 화살은 더 빠른 견제기로 재조정
  - 발사 속도 상향
  - trail/실루엣 개선
  - 발사 및 적중 이벤트 추가
- 전투 이펙트도 확장
  - 차징 시작
  - 차징 해방
  - 차징 적중
  - 화살 발사
  - 화살 적중
- attack pivot과 telegraph를 콤보/차징 단계별로 더 읽히게 조정
- reference art 공격 포즈도 과하게 밀리지 않는 선에서 더 또렷하게 보정
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerArrowShooter.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`

### 42. 2026-03-28 Controller parry and projectile reflect

- 패드 `B / Circle`를 `Parry / Guard`로 재배치하고, 대시는 `LB / L1` 기본으로 이동
- 컨트롤러 설정 메뉴에 `Parry / Guard` 바인딩 행 추가
- HUD 오른쪽 조작 안내도 새 패드 매핑 기준으로 갱신
- 새 `PlayerParry` 컴포넌트 추가
  - 짧은 패링 윈도우
  - 짧은 가드 유지
  - 회복 시간
  - 전방 박스 판정으로 투사체 반사
- 적과 보스 투사체를 `IParryableProjectile`로 통일해, 성공 시 플레이어 소유 반사탄으로 되돌아가게 구현
- 패링 성공 시 hit stop, camera shake, 짧은 무적, 반사 이펙트 추가
- 가드 성공 시 근접/투사체 히트를 무효화하고 짧은 블록 반응 재생
- 기존 저장된 컨트롤러 설정이 예전 기본값일 경우
  - `B`는 패링
  - `LB`는 대시
  로 자동 마이그레이션되게 보정
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/ControllerAction.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/InputBindingManager.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/ControllerSettingsMenu.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Combat/IParryableProjectile.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerParry.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHealthController.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/TestEntityFactory.cs`
- 검증
  - Unity batch compile `exit code 0`
  - 최신 `Editor.log` 기준 새 `CS` 오류/예외 없음

### 43. 2026-03-28 Visible parry shield telegraph

- 패링/가드가 실제로 보이도록 플레이어 전방에 반투명 실드 비주얼 추가
- 가드 중에는 얇은 청록빛 보호막이 유지되고
- 패링 시작/성공/가드 블록 순간에는 더 밝은 플래시가 뜨도록 조정
- 실드 크기는 실제 패링 박스(`parryBoxSize`)를 기준으로 맞춰, 보이는 판정과 실제 판정이 크게 어긋나지 않게 정리
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerParry.cs`
- 검증
  - Unity batch compile `exit code 0`

### 44. 2026-03-28 Dark fairy-tale world polish and scene-specific music

- `ForestIntro`를 더 다크 동화적으로 밀어붙임
  - `Witch Feast` 제물 식탁 추가
  - `Hundredth Plate`, 사탕 사과, 설탕 스틱, 빈 의자와 의자 glow 추가
  - 검은 까마귀 실루엣을 여러 구간에 배치해 유혹/감시 분위기 강화
- `Crooked Cottage` 내부도 더 이야기성 있게 확장
  - 식탁 위 빈 접시와 잼 자국
  - pantry 쪽 stitched doll, thread spool
  - oven hall 쪽 oven peel, sugar sack, bone spoon
  - 안쪽 문 위 sugar garland, recipe board
  - hearth sigil, offering bowl, ash heap
  - Hansel grate 주변 plate / breadcrumb 단서 추가
- 프로시저럴 BGM을 장면별로 분리
  - 숲: `ForestLament`
    - 슬픈 자장가 느낌의 music box와 드론
  - 집 내부: `CottageDirge`
    - 더 낮고 무거운 drone과 불길한 lament 모티프
- 런타임에서 씬별 음악 프로필을 자동 적용하도록 연결
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/CottageInteriorStyler.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Audio/DarkFairyTaleMusic.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 검증
  - Unity batch compile `exit code 0`

### 45. 2026-03-28 Gretel run animation sequence hookup

- `projectAlpha/design` 폴더에 넣어둔 `Run_1~Run_12` PNG를 프로젝트 `Resources`로 복사
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Run`
- `PlayerVisuals`가 이동 상태(`Run`)일 때 전용 run 시퀀스를 읽도록 확장
- 파일명이 `Run_10`처럼 두 자리여도 `1 -> 2 -> ... -> 12` 순서로 재생되도록 숫자 기준 정렬 함수 추가
- idle 전용 시퀀스는 그대로 유지하고, run 상태에서만 새 시퀀스를 우선 적용
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Run/Run_1.png`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Run/Run_12.png`
- 검증
  - Unity batch compile `exit code 0`

### 46. 2026-03-30 Chapter 1 item system and servant enemy pass

- 챕터 1 아이템 시스템 1차 구현
  - 저장 데이터에 `collectedItemIds` 추가
  - 아이템 획득 여부를 저장/복원하는 API 추가
  - `ChapterOneItemLoadout`로 플레이어 영구 효과/즉시 효과 적용
  - `ChapterOneItemPickup`으로 월드 픽업 오브젝트 처리
  - 아이템 획득 시 HUD 다이얼로그로 제목, 분위기 문구, 효과 설명이 뜨도록 연결
- 챕터 1 추천 확정안 아이템 반영
  - `Crumb Vial`
  - `Sugar Apple Slice`
  - `Iron Thimble`
  - `Thread Bundle`
  - `Kitchen Fork Charm`
  - `Licorice Knot`
  - `Hansel's Ribbon`
  - `Silver Tine`
  - `Crimson Cloak Scrap`
  - `Cage Key Shard`
  - `Torn Sleeve Scrap`
  - `Ninety-Ninth Plate Shard`
- 아이템 효과
  - `Crumb Vial`, `Sugar Apple Slice`: 즉시 체력 회복
  - `Thread Bundle`: 화살 쿨다운 즉시 초기화
  - `Iron Thimble`: 패링 윈도우 증가
  - `Kitchen Fork Charm`: 기본 포크 공격 리치/넉백 증가
  - `Licorice Knot`: 차징 공격 준비 시간 감소, 차징 리치/넉백 증가
  - `Hansel's Ribbon`: 최대 체력 +1
  - `Silver Tine`: 포크/차징 공격 피해 및 리치 증가
  - `Crimson Cloak Scrap`: 대시 쿨다운 감소
  - 나머지 3개는 스토리 수집품으로 사용
- 챕터 1 월드 배치
  - `ForestIntro`
    - `Crumb Vial`
    - `Thread Bundle`
    - `Iron Thimble`
    - `Hansel's Ribbon`
    - `Torn Sleeve Scrap`
    - `Ninety-Ninth Plate Shard`
    - `Cage Key Shard`
  - `CrookedCottageInterior`
    - `Sugar Apple Slice`
    - `Kitchen Fork Charm`
    - `Licorice Knot`
    - `Silver Tine`
    - `Crimson Cloak Scrap`
- 신규 인간형 하인 몬스터 5종 추가
  - 근접 2종
    - `Crumb Maid`
    - `Cage Warden`
  - 원거리 3종
    - `Sugar Seamstress`
    - `Wax Cantor`
    - `Plate Augur`
- 몬스터 패턴/역할
  - `Crumb Maid`
    - 빠른 접근
    - 짧은 찌르기
    - 공격 후 뒤로 빠짐
  - `Cage Warden`
    - 느리지만 단단함
    - 더 긴 사거리로 압박
    - 근거리 유지 능력
  - `Sugar Seamstress`
    - 빠른 3발 바늘 탄막
    - 가벼운 후퇴 움직임
  - `Wax Cantor`
    - 느리지만 무거운 단발 투사체
    - 체력/위협도 상승
  - `Plate Augur`
    - 2발 부채꼴 접시탄
    - 중거리 공간 압박
- 적 비주얼도 archetype 기반으로 분기
  - 몸체 스프라이트, 컬러, 얼굴/장식 위치를 타입별로 다르게 처리
- 관련 파일
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameData.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Save/SaveGameService.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Items/ChapterOneItemId.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Items/ChapterOneItemDefinition.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Items/ChapterOneItemLoadout.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Items/ChapterOneItemPickup.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerArrowShooter.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerParry.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalkerArchetype.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooterArchetype.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyVisuals.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooterVisuals.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemySpriteFactory.cs`
  - `/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs`
- 검증
  - 현재 열린 Unity 에디터 로그 기준 새 `CS` 컴파일 오류 없음
  - 헤드리스 batch compile은 동일 프로젝트가 이미 열려 있어 readonly/중복 인스턴스 제한으로 끝까지 확인하지 못함

## 2026-03-31 - 아이템 패널 확대 + 챕터 1 하인 로스터 10종 확장

- 아이템
  - 획득 시 `PlayerHudOverlay`에 오른쪽 큰 카드형 패널이 뜨도록 호출 구조를 정리
  - 카드에 `카테고리`, `영구/즉시`, `Flavor`, `효과 요약`이 함께 표시되도록 연결
  - 획득 시 상태 메시지도 같이 띄워서 효과를 더 읽기 쉽게 정리
- 하인 몬스터 5종 추가
  - 근접
    - `Ash Butler`
    - `Thread Penitent`
    - `Candy Butcher`
  - 원거리
    - `Bone Ladler`
    - `Doll Caller`
- 패턴 차별화
  - `Ash Butler`: 느리고 무거운 압박형
  - `Thread Penitent`: 매우 빠른 찌르고 빠지기형
  - `Candy Butcher`: 큰 체구, 강한 근접 압박
  - `Bone Ladler`: 곡사 투척형
  - `Doll Caller`: 다발 탄막 견제형
- 비주얼
  - `EnemySpriteFactory`에 신규 실루엣 5종 추가
  - `EnemyVisuals`, `EnemyShooterVisuals`에서 각 몬스터별 팔레트/장식/얼굴 위치를 다르게 설정
- 챕터 1 배치 확장
  - `ForestIntro`
    - `Ash Butler`
    - `Thread Penitent`
    - `Bone Ladler`
  - `CrookedCottageInterior`
    - `Candy Butcher`
    - `Doll Caller`


## 2026-03-31 - Forest Intro Item Density Fix
- `ForestIntro`에서 저장값 때문에 사라져 보이던 아이템 문제를 완화하기 위해 반복 소모품 픽업 구조를 추가했습니다.
- `Crumb Vial`, `Thread Bundle`은 일부 배치를 `save 비기록` 픽업으로 두어 스테이지 1에서 항상 눈에 띄게 보이도록 했습니다.
- 숲 초반, 중반, 상단 루트, 보스방 전 구간에 소모품 픽업을 더 배치해 테스트와 실제 플레이 흐름 모두에서 아이템 밀도를 높였습니다.


## 2026-03-31 - Item Dialog Visibility Fix
- 아이템 획득 카드가 잘 안 보이던 문제를 줄이기 위해 HUD 아이템 다이얼로그를 우측 패널형에서 중앙 대형 오버레이형으로 변경했습니다.
- 아이템 카드 표시 시간을 늘리고, `PlayerHudOverlay.Instance`를 통해 로드아웃이 HUD를 더 안정적으로 찾도록 보강했습니다.
- `ForestIntro`에는 반복 소모품 픽업을 추가해서 테스트 중에도 아이템 카드 확인이 쉬워지도록 밀도를 높였습니다.
# 2026-03-31 - Forest Enemy Manual Placement Mode

- Disabled automatic enemy spawning in `ForestIntro` runtime flow so the forest can stay empty for manual placement.
- Updated `GenerateForestIntroScene()` to create the forest without default enemies.
- Added `Clear All Enemies In Scene` to the map editor and `Tools > RogueAction2D > Clear Enemies In Current Scene` for one-click cleanup before manual placement.
