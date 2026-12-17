# AnnesDay-2D

'빨간 머리 앤'의 하루를 컨셉으로 만든 2D 스토리 게임입니다.
컴퓨터 그래픽스 수업(2025-1) 기말 프로젝트로, 기획, 디자인, 개발, 플레이 영상 편집까지 혼자 진행했습니다.

▶️ [플레이 영상 보기](https://drive.google.com/file/d/1oAtzkT37LDXvUteYgRvIgp58nHfd54ms/view?usp=sharing)

## 게임 구성

| 씬 | 내용 |
| --- | --- |
| 00. Start | 시작 화면, 새 게임과 이어하기, 스테이지 선택 |
| 01. Opening | 오프닝 대사와 플레이어 이동 |
| 02. Stage1 | 같은 오브젝트끼리 드래그해 선으로 잇는 점 잇기 퍼즐 |
| 03. Stage2 | 조각을 맞추는 직소 퍼즐 |
| 04. Stage3 | 떨어지는 오브젝트를 받아 점수를 모으는 미니게임 (오브젝트 풀 사용) |
| 05. Stage4 | 달리기와 점프로 진행하는 플랫포머 |
| 06. Ending | 엔딩 |

## 구현한 것

- 스테이지별 클리어 상태를 JSON으로 저장하고 불러오는 세이브 시스템 (`DataController`, `GameData`)
- 싱글톤 기반 게임 매니저와 씬 전환, 페이드 연출 (`GameManager`, `SceneChange`, `FadeManager`)
- 스테이지마다 대사가 재생되는 동안 입력을 막는 대화 시스템 (`StartDialogue`, `Stage4Dialogue`)
- 스테이지 1: `LineRenderer`로 오브젝트 사이를 마우스 드래그로 연결하는 로직 (`LineManager`, `Horse`)
- 스테이지 2: 퍼즐 조각 배치와 완성 판정 (`PuzzleManager`, `JigsawPuzzle`, `PuzzlePiece`)
- 스테이지 3: 오브젝트 풀로 낙하 오브젝트를 재사용하는 스포너와 점수 관리 (`ObjectPool`, `ObjectSpawner`, `FlowerManager`)
- 스테이지 4: `Rigidbody2D` 기반 이동, 달리기, 점프와 카메라 추적 (`PlayerJumpController`, `CameraController`)

## 개발 환경

- Unity 6 (6000.0.39f1), C#
- Input System, TextMesh Pro

## 참고

- 배경 타일과 폰트 등 외부 에셋(2D Platformer GrassLand, 온글잎 박다현체)은 라이선스 때문에 저장소에 포함하지 않았습니다. 그대로 열면 일부 리소스가 비어 보일 수 있습니다.
