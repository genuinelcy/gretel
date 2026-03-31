# Gretel Current Implementation And Future Plan

## 문서 목적

- 이 문서는 `그레텔` 프로젝트의 현재 구현 상태를 한 번에 확인하고, 앞으로 어떤 순서로 완성도를 높일지 정리한 기준 문서다.
- 긴 작업 기록은 [WORKLOG.md](/Users/genuinelcy/projectAlpha/RogueAction2D/WORKLOG.md)에 남기고, 이 문서는 `지금 무엇이 되어 있고`, `다음에 무엇을 만들지`에 집중한다.

## 프로젝트 한 줄 요약

- 장르: 2D 액션 플랫폼 어드벤처
- 핵심 감성: `Ori` 계열의 부드러운 이동감 + `헨젤과 그레텔` 기반의 다크 동화 분위기
- 현재 방향: `숲 -> Crooked Cottage -> Ritual Cellar`로 이어지는 챕터 1 vertical slice 제작

## 현재 플레이 가능한 흐름

1. [ForestIntro.unity](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/ForestIntro.unity)
2. `Crooked Door` 진입
3. [CrookedCottageInterior.unity](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/CrookedCottageInterior.unity)
4. `Hansel Grate Goal` 통과
5. [RitualCellar.unity](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/RitualCellar.unity)

즉, 이제는 `다음 맵이 실제로 존재하고 연결되는` 구조까지는 갖춰져 있다.

## 현재 구현된 핵심 시스템

### 1. 플레이어 조작

- 좌우 이동
- 기본 점프
- 이단 점프
- 공중 대시
- 기본 포크 공격
- 차징 공격
- 화살 발사
- 패링/가드
- 체크포인트 리스폰

관련 핵심 파일:

- [PlayerMover.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerMover.cs)
- [PlayerAttack.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttack.cs)
- [PlayerChargedAttack.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerChargedAttack.cs)
- [PlayerArrowShooter.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerArrowShooter.cs)
- [PlayerParry.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerParry.cs)

### 2. 플레이어 전투

- 포크 기본 공격 콤보 구조
- 차징 찌르기
- 원거리 화살
- 패링 시 투사체 반사
- 공격/가드 텔레그래프
- 타격 이펙트
- 피격 반응
- 보스 대상 넉백 보정

관련 파일:

- [PlayerCombatPivot.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerCombatPivot.cs)
- [PlayerAttackTelegraph.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAttackTelegraph.cs)
- [PlayerEffects.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerEffects.cs)

### 3. 주인공 비주얼

- 아드님 디자인 기반 reference 아트 적용
- idle 애니메이션 적용
- run 애니메이션 적용
- run 프레임은 현재 추천 루프 기반 8프레임으로 축소 적용
  - `1 -> 2 -> 4 -> 5 -> 7 -> 8 -> 10 -> 12`
- reference 아트 시작 크기 랜덤 이슈 수정
- 바닥선 위치 조정

관련 파일:

- [PlayerVisuals.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerVisuals.cs)
- [Idle 폴더](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Idle)
- [Run 폴더](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Resources/PlayerReference/Run)

### 4. 적과 보스

- 기본 적:
  - `Crumb Crow`
  - `Licorice Wolf`
  - `Sugar Thread Watcher`
- 보스:
  - `Cage Keeper`
  - `Oven Matron`
- 보스 경고 배너, 체력바, 보스 전용 밸런스 일부 반영
- 다만 `Cage Keeper` 숲 보스방은 아직 추가 정리 필요

관련 파일:

- [EnemyWalker.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyWalker.cs)
- [EnemyCharger.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyCharger.cs)
- [EnemyShooter.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/EnemyShooter.cs)
- [CageKeeperBoss.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/CageKeeperBoss.cs)
- [OvenMatronBoss.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Enemy/OvenMatronBoss.cs)

### 5. 스테이지와 진행

- `ForestIntro` 구현
- `Crooked Cottage Interior` 구현
- `Ritual Cellar` 씬 생성 및 연결 완료
- 목표 지점, 전투 게이트, 스토리 비트, 체크포인트, 씬 전환 구조 존재

관련 파일:

- [PrototypeSceneRuntime.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/PrototypeSceneRuntime.cs)
- [ArenaEncounterTrigger.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ArenaEncounterTrigger.cs)
- [StageGoalTrigger.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StageGoalTrigger.cs)
- [StoryBeatTrigger.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/StoryBeatTrigger.cs)

### 6. 분위기와 월드 연출

- 다크 동화 숲 연출
- 사탕집 실루엣
- 뒤틀린 표지판
- 새장, 제물 식탁, 유혹 조명
- cottage 내부 장식
- ritual cellar 전용 연출 기반

관련 파일:

- [ForestSceneStyler.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/ForestSceneStyler.cs)
- [CottageInteriorStyler.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/CottageInteriorStyler.cs)
- [RitualCellarStyler.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Prototype/RitualCellarStyler.cs)

### 7. 입력과 UX

- 게임패드 지원
- `ESC` 컨트롤러 설정 메뉴
- 점프/대시/공격/패링/차징/화살 바인딩 관리
- HUD에 현재 능력과 상태 표시

관련 파일:

- [InputBindingManager.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/InputBindingManager.cs)
- [ControllerSettingsMenu.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Input/ControllerSettingsMenu.cs)
- [PlayerHudOverlay.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerHudOverlay.cs)

### 8. 오디오

- 플레이어 움직임/전투 효과음 추가
  - 발소리
  - 점프
  - 착지
  - 대시
  - 포크 타격
  - 차징
  - 화살
  - 패링
- 프로시저럴 BGM 시스템은 구현되어 있지만, 현재는 사용자가 원해 일시적으로 배경 음악을 비활성화한 상태

관련 파일:

- [PlayerAudioFeedback.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Player/PlayerAudioFeedback.cs)
- [DarkFairyTaleMusic.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Audio/DarkFairyTaleMusic.cs)

### 9. 맵 에디터/생성 도구

- 맵 에디터 윈도우 추가
- Forest / Cottage / Ritual 씬 생성 메뉴 존재
- 런타임 보정 기반으로 씬 구성 자동 정리 가능

관련 파일:

- [RogueMapEditorWindow.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/RogueMapEditorWindow.cs)
- [RogueMapEditorUtility.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/RogueMapEditorUtility.cs)
- [CreateCombatTestMenu.cs](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scripts/Editor/CreateCombatTestMenu.cs)

## 현재 강점

- 주인공 캐릭터 정체성이 매우 강함
- 숲과 집의 다크 동화 방향이 잘 잡혀 있음
- 실제로 `다음 씬이 있는 게임`처럼 느껴지는 구조가 생김
- 플레이어 전투 옵션이 다양함
  - 포크
  - 차징
  - 화살
  - 패링
- 컨트롤러 플레이 경험이 살아 있음

## 현재 남아 있는 큰 문제

### 1. 숲 보스방 완성도

- `Cage Keeper` 구간은 여전히 레이아웃과 보스 인카운터의 안정성이 부족하다.
- 보스가 끼이거나, 게이트/트리거/보스 위치가 직관적이지 않은 문제가 반복됐다.
- 챕터 1 품질을 위해 가장 먼저 다시 정리해야 하는 보스전이다.

### 2. 주인공 애니메이션 미완성

- idle, run은 들어갔지만 아래는 아직 미완성이다.
  - jump
  - fall
  - attack
  - hurt
  - dash
- reference 아트 기반 상태 전환이 더 들어가야 완성도가 크게 올라간다.

### 3. 스테이지 3은 연결만 완료

- [RitualCellar.unity](/Users/genuinelcy/projectAlpha/RogueAction2D/Assets/Scenes/RitualCellar.unity)는 존재하고 연결도 되지만, 아직 `챕터 1 후반부로서의 실제 콘텐츠`는 충분히 채워지지 않았다.
- 현재는 설계/연출/적/목표/보스 구조를 본격적으로 쌓아야 하는 상태다.

### 4. 전투 연출 2차 폴리시 필요

- 포크 공격이 아직 최종 손맛 수준은 아니다.
- 차징과 화살은 기능적으로 살아 있으나, 시각/사운드/반응 연출을 더 밀 수 있다.
- 패링은 시스템은 되었고, 이제 읽힘과 만족감을 키울 단계다.

## 앞으로 구현할 것

## 트랙 A. 챕터 1 마감

- `ForestIntro` 숲 보스방 재설계
- `Cage Keeper` 보스전 완성
- `Crooked Cottage` 내부 흐름 정리
- `Oven Matron` 전투 연출 강화
- `Hansel` 단서와 챕터 1 엔딩 비트 정리

완료 기준:

- 챕터 1이 시작부터 끝까지 하나의 이야기처럼 플레이된다.

## 트랙 B. 그레텔 애니메이션 완성

- `jump`
- `fall`
- `attack`
- `hurt`
- `dash`
- 필요 시 `charge` 포즈

완료 기준:

- 그레텔이 정지해 있을 때뿐 아니라, 싸우고 이동할 때도 진짜 살아 있는 캐릭터처럼 보인다.

## 트랙 C. 전투 완성도 2차

- 포크 기본 콤보 손맛 재조정
- 차징 공격 완충/오버차지 연출 강화
- 화살의 역할을 더 명확히 정리
- 패링 성공 시 보상 강화
- 보스 투사체와 패링의 관계 정리

완료 기준:

- 전투가 `기능적으로 된다`가 아니라 `직접 치고 싶은 손맛이 있다`로 바뀐다.

## 트랙 D. 스테이지 3 실제 제작

- `Ritual Cellar` 구조 설계
- 의식실 적 배치
- 트랩/기믹 설계
- 챕터 1 후반부 목표 정리
- 필요 시 스테이지 3 미니보스나 퍼즐 추가

완료 기준:

- Stage 3가 연결용 빈 공간이 아니라, 실제로 플레이하는 구간이 된다.

## 트랙 E. 월드/연출 폴리시

- 컷신 배너 정리
- 헨젤 흔적 추가
- 마녀의 존재감 연출
- 조명/안개/먼지/유혹 장치 추가
- 필요 시 슬픈 다크 판타지 BGM을 다시 설계해 재도입

완료 기준:

- `그레텔`만의 얼굴이 더 강하게 느껴진다.

## 트랙 F. 적 라인업 확장

- Stage 3에 맞는 적 추가
- 기존 적 패턴 차별화
- 의식실 전용 적 또는 마녀 하수인 추가

완료 기준:

- 챕터가 진행될수록 적 조합과 전투 리듬이 새롭게 느껴진다.

## 바로 다음 추천 순서

1. 숲 보스방 `Cage Keeper` 재설계
2. `jump / fall / attack` 애니메이션 반영
3. `Ritual Cellar` 실제 플레이 구간 제작
4. 챕터 1 엔딩 연출 정리
5. BGM 재도입 여부 결정

## 참고 문서

- [WORKLOG.md](/Users/genuinelcy/projectAlpha/RogueAction2D/WORKLOG.md)
- [NEXT_TASKS_BY_FILE.md](/Users/genuinelcy/projectAlpha/RogueAction2D/NEXT_TASKS_BY_FILE.md)
- [GAME_DEVELOPMENT_ROADMAP.md](/Users/genuinelcy/projectAlpha/RogueAction2D/GAME_DEVELOPMENT_ROADMAP.md)
- [GRETEL_CONFIRMED_COMBAT_DIRECTION.md](/Users/genuinelcy/projectAlpha/RogueAction2D/GRETEL_CONFIRMED_COMBAT_DIRECTION.md)
- [GRETEL_FIRST_PASS_WORLD_BIBLE.md](/Users/genuinelcy/projectAlpha/RogueAction2D/GRETEL_FIRST_PASS_WORLD_BIBLE.md)
