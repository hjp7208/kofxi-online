# Character changes · 일본판 캐릭터 수정 19건

KOF XI Online / hjp7208. Japanese implementation of the PS2Native/R7 ARCADE fixes. Modifications for the Japanese SLPS_256.60 layout, shared first/second swing list and local EX Kyo relocation. The US reference disc and the tools used for development are not distributed here.

Reference project ps2-native-recomp, MIT. Copyright (c) 2026 Samir Nuri and Copyright (c) 2026 exoteric33. See [the original license](LICENSE-PS2NATIVE-MIT.txt). The project-level notice is preserved for attribution. This does not establish who authored every local KOF XI change.

북미판 기준은 R6의 18개 항목과 R7의 1타 보완이다. P2-05a는 공동 목록의 1타를 별도 추적하기 위한 문서 식별자다. 일본판용 변경은 프로젝트의 단계별 생성기 5개와 보존된 일본판 이력에 대조했다. 원작의 캐릭터명은 동작 식별용이다.

Reference snapshot scripts/kofxi/patch_arcade.py · SHA-256 1d89bd4b9a75383cf3d629c4e7c2b5b21af1e7efdeda12133eb3087ac6c51576

| ID | 캐릭터 | 동작 | 수정 의도 | PLA2 파일 | 기준 스크립트 행 | 직접 B |
|---|---|---|---|---|---|---:|
| P1-01 | 호타루 | 3C | 동작 185의 전용 목록에서 점프 준비 규칙 제거 | 002D.UNI | 17,18,19,20 | 4 |
| P2-01 | 텅푸루 | 원거리 D | 공격 분류의 조기 변경 비트 제거 | 002E.UNI | 51 | 1 |
| P2-02 | 기스 | 원거리 D | 공격 분류의 조기 변경 비트 제거 | 002C.UNI | 52 | 1 |
| P2-03 | 로버트 | 5E | 공격 분류의 조기 변경 비트 제거 | 002A.UNI | 53 | 1 |
| P2-04 | 로버트 | j.E | 두 슬롯의 공격 분류 조기 변경 비트 제거 | 002A.UNI | 54 | 2 |
| P2-05 | 미스터 빅 | 원거리 C 2타 | 전용 목록에서 2타 공격 분류 재선택 | 002B.UNI | 64,65,66,67 | 6 |
| P2-05a | 미스터 빅 | 원거리 C 1타 | 전용 목록에서 1타의 공격 분류 35 유지 | 002B.UNI | 70 | 1 |
| P3-01 | EX 쿄 | j.2C | 시프트 차단 비트의 원천인 활성 레코드 01→00 | 002F.UNI | 74 | 1 |
| P4-01 | 텅푸루 | 백스텝 | 하단 상자의 Y와 높이 수정 | 002E.UNI | 31,32 | 2 |
| P4-02 | 기스 | 2B | 회복 마지막 프레임에 마스크 복원 | 002C.UNI | 29 | 1 |
| P4-03 | 기스 | 퀵 시프트 | 진입 루프에서 누락된 피격 마스크 복원 | 002C.UNI | 30 | 1 |
| P4-04 | 로버트 | 전진 걷기 | 두 구간에서 누락된 피격 마스크 복원 | 002A.UNI | 27,28 | 2 |
| P4-05 | 로버트 | 전방 낙법 | 자체 기존 상자의 피격 마스크 복원 | 002A.UNI | 38 | 3 |
| P4-06 | EX 쿄 | 전방 낙법 | 슬롯 54에 일반 쿄와 같은 몸통 상자 적용 | 002F.UNI | 77-118 | 4 |
| P4-07 | 호타루 | 2A | 2A 활성 두 구간의 타격 마스크 0F→07 | 002D.UNI | 22,23 | 2 |
| P5-01 | 텅푸루 | 가드캔슬 공격 | 활성 구간의 피격 마스크 수정 | 002E.UNI | 39 | 1 |
| P5-02 | 로버트 | 가드캔슬 공격 | 발생 전·활성 구간의 상자 마스크 수정 | 002A.UNI | 40,41 | 5 |
| P5-03 | 마이 | 가드캔슬 공격 | 발생 전·활성 구간의 피격 마스크 수정 | 0029.UNI | 42,43 | 8 |
| P5-04 | EX 쿄 | j.E의 추격 허용 | j.E 두 슬롯의 타격 마스크 03→07로 추격 불가 피격 상자 0C 제외 | 002F.UNI | 25,26 | 2 |

19개 항목의 직접 변경 48B와 P4-06의 로컬 재배치에서 발생하는 추가 차이 104B를 구분한다. 7개 UNI에서 실제 달라지는 위치는 모두 152개다. P4-06은 원본 모션과 상자 자료를 로컬에서 읽고 중복 슬롯을 확인한 뒤 재배치한다. ATG의 Arcade Yuri는 이 19건과 별도다.

This index records historical technical attribution only. The integrated modification retains its separate terms. No rights to SNK assets, names or branding are granted.
