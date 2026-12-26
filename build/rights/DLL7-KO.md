> VC26 로컬 빌드는 최상위 REBUILD-KO.md가 우선합니다. 아래 p9vc와 과거 해시 설명은 이력입니다. 현재 dll7.json과 TSV는 재빌드 기준입니다.

﻿# SDK 이후 DLL 7개 재링크 · 2026-12-26

이 절차는 PCSX2 코어와 SoundTouch를 다시 링크하는 절차와 독립적이다. 기존 설치본이나 원본 SDK의 DLL을 바꾸지 않는다. 세 소스 ZIP을 한 작업 폴더에 풀고 그 폴더에서 실행한다. 자체 추가한 스크립트는 GPL-3.0-or-later이며 외부 자료 조건은 그대로 유지한다.

## 입력과 사용

- 신뢰할 수 있는 sdk-recipe/BuildDeps.ps1의 해당 구성요소 빌드 결과(deps-inputs와 이웃한 deps)가 필요하다. 기존 빌드가 있으면 다시 빌드하지 않는다. 설치용 DLL이나 소스 압축 파일만으로는 부족하다. 기존 빌드의 Ninja 파일, 생성 헤더·PCH, OBJ·RES, 라이브러리와 호환되는 MSVC x64 환경을 유지한다. 이동해서 절대 참조가 끊긴 빌드 트리는 지원하지 않는다.
- Windows x64, Node 26, Ninja(compdb -x 지원), VS 2022 Build Tools 14.44 및 Windows SDK를 쓴다. 아래 예제의 마지막 인수는 선택 사항이며 생략하면 PATH에서 ninja.exe를 찾는다. 출력은 짧은 영문 경로의 미존재 폴더로 지정한다. 입력 경로는 빌드 도구의 문자 인코딩과 길이 제약을 따른다. 별도 드라이브 매핑은 필요 없다.
- 기존 소스와 SDK 명령을 신뢰할 수 있을 때만 실행한다. 빌드 파일 검토와 SDK 해시 확인을 선행한다. 계획 단계는 Ninja 조회와 로컬 명령 파일 작성만 수행한다. 빌드는 동일 규칙으로 명령을 새로 만들며 계획 폴더를 입력으로 실행하지 않는다.

~~~cmd
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

## 구성과 검사

1. dll7.json은 기존 SDK와 p9vc의 파일별 SHA-256 및 소스 10개의 상대 경로와 해시를 지정한다. dll7.tsv에 원 빌드와 작업 단위를 연결한다. 새 SDK의 출력 해시 일치 수는 참고 정보이며, 7개 미만이면 원 빌드와 구분한다. 소스 10개 중 하나라도 해시가 다르면 명령을 만들지 않는다.
2. Qt 6.9.0 Widgets 2개, TIFF 1개, SDL 3.2.14 7개를 원래 Ninja 옵션에서 상대 소스 경로와 /d1trimfile을 적용해 새로 컴파일한다. 과거 TIFF 임시 드라이브의 포함 경로 3개는 현재 빌드 경로로 대응한다. Qt Core·Gui·Network·Svg는 기존 객체만으로 링크한다. 각 DLL에 /MANIFEST:EMBED와 파일명 전용 /PDBALTPATH를 적용한다.
3. 새 폴더에서 DLL 7개와 빌드 중간 파일이 생성된다. DLL별 원 SDK와 export 순번·이름 및 참조 DLL을 대조하고 사용자 프로필 및 빌드 경로 노출을 검사한다. plan.json과 result.json은 생성 기록이며 .rsp, 로그, PDB, 객체 등은 로컬 전용이다. 결과 폴더를 배포하지 않는다.
4. verify-dll7.cjs는 릴리스 참조 DLL 7개의 전체 해시를 먼저 강제한다. 비교본의 전체 해시 일치 여부(exact)는 별도 표시한다. 메모리 사본에서 PE/내보내기/디버그 시각과 RSDS GUID·Age만 제외한 비교 및 .text 검사를 수행한다. 이외의 차이는 실패다. 다른 개발 환경 결과가 다르면 별도 검토가 필요하다. 이 검사는 설치 무결성 검사를 대신하지 않는다. 기존 배포 핀을 변경하거나 사본을 설치본에 덮어쓰지 않는다.
5. 2026-12-22 경로 정리 작업의 명령 17개와 최종 출력 7개를 대조했다. 기존 빌드 트리의 재링크 결과는 전체 해시 0/7, 제한된 메타데이터 제외 비교와 .text는 7/7 일치했다. 새 컴퓨터에서 SDK 전체를 재구축한 검증은 아니다.
