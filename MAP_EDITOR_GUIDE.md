# Rogue Map Editor

메뉴 위치:
- `Tools > RogueAction2D > Map Editor`

기능:
- 현재 씬에서 `Player`, `Camera`, `Checkpoint`, `Ability Shrine` 배치
- `Crumb Crow`, `Licorice Wolf`, `Sugar Watcher` 배치
- `Platform`, `Wall`, `Gate` 생성
- `Stage Goal`, `Story Beat Trigger`, `Encounter Trigger` 생성
- `Forest Backdrop`, `Forest Interactives`, `Forest Terrain` 적용
- 현재 씬 저장
- `CombatSandbox`, `ForestIntro` 씬 빠른 생성

기본 사용 순서:
1. `Use SceneView Pivot` 또는 `Use Selection Position`으로 배치 위치를 잡습니다.
2. 필요한 오브젝트를 생성합니다.
3. 숲 씬이라면 `Apply Forest Terrain To Selection`으로 지형 스타일을 적용합니다.
4. 적과 게이트를 선택한 뒤 `Create Encounter Trigger From Selection`으로 전투 구간을 연결합니다.
5. `Save Current Scene`으로 저장합니다.

추천 작업 흐름:
1. `Ensure Bootstrap`
2. `Player`, `Camera`
3. `Platform` / `Wall`
4. `Checkpoint` / `Ability Shrine`
5. 적 배치
6. `Gate`
7. `Encounter Trigger`
8. `Stage Goal` / `Story Beat`
9. 숲 스타일 적용

메모:
- `Encounter Trigger`는 현재 선택한 적(`Health` 컴포넌트 보유)과 게이트(`SimpleStageGate`)를 자동 수집합니다.
- `Stage Goal`과 `Story Beat`는 바로 저장/배너 연출 구조에 연결됩니다.
- 현재 맵 에디터는 프로토타입 제작 속도를 높이는 목적입니다. 이후 프리팹 기반 맵 파이프라인으로 확장할 수 있습니다.
