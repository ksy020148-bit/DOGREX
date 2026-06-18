# 도그런! (Dog Run!) — 셋업 가이드

기획서(2D Pixel Endless Runner | Unity) 기반 핵심 스크립트와, 실제 보유하신 픽셀 아트
에셋팩(캐릭터 4종 + Cat/Eagle 장애물 + Parallax 배경 + Props)이 `Assets/` 아래에
정리되어 있습니다. 씬(.unity)과 프리팹은 바이너리/YAML 자산이라 코드만으로 안전하게
생성하기 어려워, Unity 에디터에서 아래 순서로 직접 구성해야 합니다.

## 1. 프로젝트 열기

1. Unity Hub에서 `Open` → 이 저장소 폴더 선택 (Unity 2022.3 LTS 권장, `ProjectSettings/ProjectVersion.txt` 참고)
2. 처음 열 때 Library가 새로 생성되며 패키지가 자동 설치됩니다.

## 2. 보유 에셋 현황

업로드해주신 원본 Unity 에셋(.meta, 일부 Animator Controller 포함)을 그대로
옮겨왔습니다.

| 용도 | 경로 | 비고 |
|---|---|---|
| 플레이어 캐릭터 4종 | `Assets/Characters/Dog-1-Golden-Retriever`, `Dog-2-Akita`, `Dog-4-Schnauzer`, `Dog-5-Saint-Bernard` | 각 폴더에 idle/run/walk/bark/itching/licking 등 다수 모션 포함 |
| 지상 장애물 (고양이) | `Assets/Obstacles/Cat-1`, `Cat-2` | idle/run/walk/meow 등 |
| 지상 장애물 (울타리) | `Assets/Props/Fence 1.png`, `Fence 2.png` | |
| 공중 장애물 (새) | `Assets/Obstacles/Eagle` (공격 4프레임 + 컨트롤러), `Eagle Hurt` (피격 5프레임) | |
| 점수 획득 이펙트 | `Assets/Effects/Item-Feedback` | 뼈다귀 자체가 아니라 획득 시 팝업 이펙트 |
| 뼈다귀 수집 아이템 | `Assets/Sprites/Items/Bone_Placeholder.png` | **임시 도형 플레이스홀더** — 실제 뼈다귀 그림 받으면 교체 |
| 배경 (패럴랙스) | `Assets/Backgrounds/Demo 01·02 Parallax Pixel Sky`, `Pixel Skies 1920x1080px (Full HD)` | 레이어별 분리됨, ScrollingBackground 또는 Parallax 스크립트로 사용 |
| 배경 데코 프롭 | `Assets/Props/` | 구름·꽃·잔디·나무·바위·산·집·횃불 등 |

> ⚠️ 원래 가지고 계셨던 던전풍 타일셋(`Tiles.png`)은 원본 텍스처 파일이 업로드되지
> 않아 슬라이스 정의(`Tiles_*.asset`)만 남아있던 상태였습니다. 사용하지 않기로 하고
> 정리했습니다 (제거함). 바닥은 `Assets/Props`의 Grass/Rock 스프라이트를 이어 붙여
> 구성합니다 (아래 5번 참고).

골든리트리버에만 `Golden-Retriever-idle_0.controller`, `Golden-Retriever-run_0.controller`가
있고, 나머지 3종 캐릭터에는 Animator Controller가 없습니다 → 3번에서 동일하게 생성합니다.

## 3. 애니메이터 구성

**Golden Retriever**는 기존 컨트롤러를 그대로 써도 되지만, 점프/사망 트리거가 없으므로
4종 모두 아래 상태/트리거를 갖도록 새 Animator Controller를 만드는 것을 권장합니다.

- `Run` (기본 상태, `Dog-X-...-run.png`로 애니메이션 클립 생성)
- `Jump` (Trigger: `Jump`, 점프용 클립 없으면 idle 프레임 1장으로 대체 가능)
- `Die` (Trigger: `Die`, lying-down 또는 sleeping 프레임 활용 가능)

PlayerController.cs는 `Jump`, `Die` 트리거와 `IsGrounded` bool 파라미터를 사용합니다.

장애물 애니메이터:
- Cat-1/Cat-2: `Run` 기본 상태 (run.png 사용)
- Eagle: 기존 `eagle-attack-1.controller`를 그대로 사용하거나 `Fly` 상태로 단순화

## 4. ScriptableObject 캐릭터 데이터 생성

`Assets/Resources/CharacterData` 폴더에서
우클릭 → `Create > DogRun > Character Data` 로 4개 생성:

- GoldenRetriever → `previewSprite`는 `Golden-Retriever-idle.png`의 첫 프레임
- Akita → `Akita-idle.png`
- Schnauzer → `Schnauzer-idle.png`
- SaintBernard → `Saint-Bernard-idle.png`

각 에셋에 `characterName`, `animatorController`(3번에서 만든 것), `previewSprite`를 채워주세요.

## 5. 바닥(지면) 구성 — 타일셋 대신 Props 사용

타일맵 대신 간단한 반복 스프라이트로 바닥을 구성합니다.

1. `Assets/Props`에서 `Grass 1~4.png` 중 하나(또는 번갈아) 선택
2. 화면 하단에 가로로 이어 붙여 배치 (SpriteRenderer, Order in Layer로 정렬)
3. 그 아래 박스 콜라이더(또는 별도 빈 오브젝트 + BoxCollider2D)를 깔아 `groundLayer`로 지정
4. `Rock 1~5.png`는 장식용으로 배경 쪽에 섞어 배치 가능

추후 정식 타일셋 받으면 Tilemap으로 교체 가능한 구조입니다.

## 6. 씬 구성 (Game.unity)

`Assets/Scenes`에 새 씬을 만들고 다음 구조로 배치합니다.

```
Game
├── Background
│   ├── ParallaxLayer1~3 (Demo 01/02 Parallax Pixel Sky, ScrollingBackground.cs 또는 별도 패럴랙스 스크립트)
│   └── PropsDecoration (Cloud/Mountain/Tree 등 배치)
├── Ground (Grass 스프라이트 반복 배치 + Collider2D, groundLayer 지정)
├── Player
│   ├── SpriteRenderer, Animator(4번에서 만든 캐릭터별 컨트롤러), Rigidbody2D(Gravity Scale 적당히), Collider2D(IsTrigger)
│   ├── GroundCheck (자식 빈 오브젝트, Player 발밑에 배치)
│   └── PlayerController.cs 부착 (groundCheck 연결)
├── Spawners
│   ├── ObstacleSpawner.cs (Cat-1/Cat-2/Fence 프리팹 = 지상, Eagle 프리팹 = 공중)
│   └── BoneSpawner.cs (Bone_Placeholder 프리팹 연결)
├── Managers
│   ├── GameManager.cs
│   ├── ScoreManager.cs
│   └── DifficultyManager.cs
├── Canvas
│   ├── CharacterSelectPanel (4개 캐릭터 버튼 + 시작 버튼, CharacterSelector.cs)
│   ├── GameplayPanel (점수 TextMeshProUGUI)
│   └── GameOverPanel (최종 점수, 최고 점수, 재시작/종료 버튼)
└── UIManager (UIManager.cs, 위 패널/버튼/텍스트 연결)
```

장애물과 뼈다귀 프리팹에는:
- 장애물: `Obstacle` 태그, `Collider2D(IsTrigger)`, `Obstacle.cs`
- 뼈다귀: `Bone` 태그, `Collider2D(IsTrigger)`, `Bone.cs`

Player의 `OnTriggerEnter2D`가 태그로 충돌/획득을 구분하므로 태그 설정이 중요합니다.

## 7. 플레이 테스트

1. Play 모드 진입 → 캐릭터 선택 화면에서 1종 선택 → 시작 버튼
2. 스페이스바로 점프, 지상 장애물(울타리/고양이) 회피, 공중 장애물(새)은 점프 없이 통과
3. 뼈다귀 충돌 시 점수 +1
4. 장애물 충돌 시 게임 오버 패널 → 재시작/종료

## 다음 단계 제안

- 뼈다귀 실제 일러스트 받으면 `Assets/Sprites/Items/Bone_Placeholder.png` 교체
- WebGL 빌드 설정 (File > Build Settings > WebGL)
- 사운드 효과 (점프, 충돌, 점수 획득)
- Item-Feedback 이펙트를 점수 획득 시 팝업으로 연결
- 추가 캐릭터/장애물로 확장 (모듈식 구조라 `CharacterData`, 장애물 프리팹만 추가하면 됨)
