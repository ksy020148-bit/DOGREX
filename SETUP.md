# 도그런! (Dog Run!) — 셋업 가이드

기획서(2D Pixel Endless Runner | Unity) 기반으로 핵심 스크립트를 작성했습니다.
씬(.unity)과 프리팹은 바이너리/YAML 자산이라 코드만으로 안전하게 생성하기 어려워,
Unity 에디터에서 아래 순서로 직접 구성해야 합니다.

## 1. 프로젝트 열기

1. Unity Hub에서 `Open` → 이 저장소 폴더 선택 (Unity 2022.3 LTS 권장, `ProjectSettings/ProjectVersion.txt` 참고)
2. 처음 열 때 Library가 새로 생성되며 패키지가 자동 설치됩니다.

## 2. 스프라이트 임포트

받은 픽셀 아트 파일을 아래 폴더에 넣어주세요 (이미 폴더는 만들어 두었습니다).

- `Assets/Sprites/Characters/GoldenRetriever`
- `Assets/Sprites/Characters/Akita`
- `Assets/Sprites/Characters/Schnauzer`
- `Assets/Sprites/Characters/SaintBernard`
- `Assets/Sprites/Obstacles/Fence` (울타리)
- `Assets/Sprites/Obstacles/Cat` (고양이)
- `Assets/Sprites/Obstacles/Bird` (새)
- `Assets/Sprites/Items` (뼈다귀)
- `Assets/Sprites/Background` (배경 타일)

각 캐릭터/장애물 폴더는 Sprite Sheet라면 Sprite Mode를 `Multiple`로 바꾸고 Sprite Editor로 슬라이스하세요.

## 3. 애니메이터 구성

각 캐릭터마다 Animator Controller를 만들고 최소 다음 상태/트리거를 둡니다.

- `Run` (기본 상태, IsGrounded bool로 제어 가능)
- `Jump` (Trigger: `Jump`)
- `Die` (Trigger: `Die`)

장애물(새)에도 `Fly` 애니메이션을 추가하면 좋습니다.

## 4. ScriptableObject 캐릭터 데이터 생성

`Assets/Resources/CharacterData` 폴더에서
우클릭 → `Create > DogRun > Character Data` 로 4개 생성:

- GoldenRetriever, Akita, Schnauzer, SaintBernard

각 에셋에 `characterName`, `animatorController`, `previewSprite`를 채워주세요.

## 5. 씬 구성 (Game.unity)

`Assets/Scenes`에 새 씬을 만들고 다음 구조로 배치합니다.

```
Game
├── Background (ScrollingBackground.cs 부착, 자식으로 타일 2~3개 배치)
├── Ground (충돌용 콜라이더, groundLayer 지정)
├── Player
│   ├── SpriteRenderer, Animator, Rigidbody2D(Gravity Scale 적당히), Collider2D(IsTrigger)
│   ├── GroundCheck (자식 빈 오브젝트, Player 발밑에 배치)
│   └── PlayerController.cs 부착 (groundCheck 연결)
├── Spawners
│   ├── ObstacleSpawner.cs (지상/공중 장애물 프리팹 연결)
│   └── BoneSpawner.cs (뼈다귀 프리팹 연결)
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

## 6. 플레이 테스트

1. Play 모드 진입 → 캐릭터 선택 화면에서 1종 선택 → 시작 버튼
2. 스페이스바로 점프, 지상 장애물(울타리/고양이) 회피, 공중 장애물(새)은 점프 없이 통과
3. 뼈다귀 충돌 시 점수 +1
4. 장애물 충돌 시 게임 오버 패널 → 재시작/종료

## 다음 단계 제안

- WebGL 빌드 설정 (File > Build Settings > WebGL)
- 사운드 효과 (점프, 충돌, 점수 획득)
- 추가 캐릭터/장애물로 확장 (모듈식 구조라 `CharacterData`, 장애물 프리팹만 추가하면 됨)
