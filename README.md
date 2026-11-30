# [프로젝트 이름]

> 이 저장소의 주제를 한 문장으로 쓰세요.
> 예: C# 기초부터 매일 쌓는 학습·개발 기록

이 저장소는 **매일 업데이트하는 개발 기록**입니다. 하루에 한 번, 작업을 PR로 올리고 그날의 문서를 남깁니다.

## 개발 기록 (매일 추가)

가장 최근 날짜가 맨 위입니다. 상세 내용은 [개발 일지](./docs/개발일지.md)에서 날짜로 확인하세요.

| 날짜 | 한 일 | 작성 문서 | PR |
|---|---|---|---|
| 2026-11-17 | 깃을 통한 프로젝트 관리 | [TIL](./docs/TodayILearn/261117TIL.md) |
| 2026-11-18 | 변수 | [TIL](./docs/TodayILearn/20261118프로그래밍언어란무엇인가TIL.md) |
| 2026-11-19 | 프로그래밍 용어 정리 | [TIL](./docs/TodayILearn/20261119내가모르는프로그래밍용어TIL.md)
| 2026-11-20 | 업그레이드 게임 만들어보기 | [TIL](./src/Day4/UpgradeLoop.cs) |
| 2026-11-23 | Class 학습 및 AI로 콘솔게임 만들어보기 | [TIL](./docs/TodayILearn/20261123TIL.md) |
| 2026-11-24 | 값타입과 참조타입, ref 복습 및 실습 | [TIL](./docs/TodayILearn/20261124TIL.md) |
| 2026-11-24 | Pullrequest 실습 | [FpsGame실습](./docs/게임개발개념라이브러리/게임루프&아키텍처/게임루프/FpsGame/FpsGame_Project.md) |
| 2026-11-25 | 내가 모르는 프로그래밍 용어 | [TIL](./docs/TodayILearn/20261125내가모르는프로그래밍용어TIL.md) |
| 2026-11-25 | 배열과 foreach문 학습 | [TIL](./docs/TodayILearn/20261125TIL.md) |
| 2026-11-26 | 메서드와 범위에 대한 학습 | [TIL](./docs/TodayILearn/20261126내가모르는프로그래밍용어TIL.md) |
| 2026-11-30 | 테트리스 게임 분석 | [게임 분석](./참조용/template/game-analysis.md) |
| 2026-11-30 | 게임 엔진 개발 0.3.1 | [게임 엔진](MyGameEngine/ConsoleEngine/standard/docs/ChangeLog.md) |

## 바로가기
![flow Chart](<assets/svg AI로 만들어본것.svg>)
| 문서 | 무엇이 있나요 |
|---|---|
| [개발 일지](./docs/개발일지.md) | **날짜별 작업 기록 — 이 저장소의 중심** |
| [문서 작성 규격](./docs/규격/README.md) | 어떤 문서를 어떻게 쓰는지 · 오늘 뭘 쓸지 고르기 |
| [소스 코드](./src) | 실제 구현 |
| [PR 작업 내역](./docs/pr-log.md) | 브랜치·PR·셀프 코멘트 기록 |
| [셀프 코멘트](./docs/self-comment.md) | PR에 남긴 셀프 리뷰 모음 |

## 매일 하는 일 (리듬)

1. 작업 브랜치를 만들고 코드·문서를 작성합니다.
2. [개발 일지](./docs/개발일지.md)에 오늘 한 덩어리를 추가하고, **어떤 문서를 썼는지** 고릅니다([규격](./docs/규격/README.md) 참고).
3. `add → commit → push → PR` 로 올리고 내 diff에 셀프 코멘트를 남깁니다.
4. 위 **개발 기록** 표에 오늘 한 줄을 추가합니다.

## 실행

```bash
cd src
dotnet run -c Release
```

---

폴더 구조와 브랜치·PR 작업 방식은 [구조-안내.md](./구조-안내.md)를 보세요.
