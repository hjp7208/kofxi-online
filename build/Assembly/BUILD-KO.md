# KOF XI Online v0.6.0-beta.1 · 현행 조립 및 재결합

2026-12-27 사전 공개용 게시 전 후보. 이 안내와 rights/DELIVERY-KO.md가 VC26 계열의 과거 조립·공급 순서보다 우선한다. 이전 변환기와 이전 selective.json, 이관 전 후보, 개발자 개인 폴더, 게임 이미지가 필요 없다.

1. Windows x64의 새 짧은 로컬 폴더에 자산 SHA256SUMS.txt와 각 ZIP을 대조한다. Source-Launcher.zip을 src, 설치 ZIP을 input, Build-Notices.zip을 build에 각각 전체 해제한다. 같은 위치에 QR-P086.zip을 그대로 둔다. 설치 ZIP 루트의 README-KO.md를 사용한다.
2. Python 3.10 이상, Windows PowerShell, .NET Framework 4.8 x64 컴파일러와 신뢰하는 현행 입력을 사용한다. 아래 명령은 이 폴더에서 실행한다.

    python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md

3. new/Setup.zip이 결과다. 입력 파일은 수정하지 않는다. 컴파일 시각·어셈블리 ID 및 GUI/Setup 핀과 ZIP 해시는 달라질 수 있다. 실제 배포에는 각 빌드별 목록·서명 여부·해시 및 업데이트 대상 검증을 별도로 맞춘다. 임의 로컬 빌드를 기존 설치의 공인 업데이트로 간주하지 않는다.

배포 원형 재조립은 input/Play/payload에서 외부 파일과 네이티브 파일만 참조한다. 개별 해시와 공급처는 COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json을 따른다. Engine/node.exe는 Node.js 26.13.0 Windows x64 원본 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5이며 같은 위치의 NODE-LICENSE.rtf를 유지한다. CRT 5개는 runtime과 CRT-TERMS.txt 참조. 원형 조립에서 입력 ZIP 전체의 무결성과 각 공급 파일의 사용 권한을 먼저 확인한다. Microsoft DLL 권한은 다른 소스의 취득 조건이 아니다.

Source-Core와 Source-Deps는 별도 개발 경로에 함께 풀고 Source-Launcher의 SDK 레시피·rights와 함께 사용한다. REBUILD-KO.md의 기술 이력, BUILD-KO.md, rights/BUILD-RIGHTS-KO.md, rights/VC26L-KO.md의 정적 재결합 및 rights/relink.cmd, dll7.cmd 절차를 유지한다. 수정 코어는 직접 검토한 새 SHA-256과 함께 launcher/BUILD-APP-KO.md의 assemble.cjs 인수로 전달하고 compile.ps1로 해당 핀을 반영한다. 자체 수정판은 이 원형 재조립 스크립트의 고정 핀 검사를 그대로 통과하는 대상이 아니다. 별도 허가로 준비한 런타임 사용 가능. GitHub 자동 Source code만으로는 전체 자료를 대체하지 않는다.

QR-P086은 현재 편집본이 최초 입력이다. 소스의 이전 VC26L·VC26W·RC3 표기와 과거 빌드 명칭은 원문·이력 보존용이다. 기존 최초 이관 도구는 내부 이력에만 남긴다.
