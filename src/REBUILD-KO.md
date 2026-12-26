> 이 사전판에는 과거 분석 결과 proof-vc26 및 시험용 fixture2.ps1을 포함하지 않는다. 아래 과거 판본의 구성 기록은 이력이다.

> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

VC26W · 2026-12-26 · 내부 검증 후보 · 공개 보류 · p9vc 유지

VC26 대비 시작 전 검사 VCRuntimeChecker.cpp 단일 수정. 파일 이름 문자 수와 할당 바이트 수를 분리했다. 실패와 길이 상한에서 버퍼를 해제한다. 게임 및 롤백 코드와 SDK DLL은 그대로다.

KXI-VC26W-Setup.zip · Source-Core.zip · Source-Launcher.zip · Source-Deps.zip. 새 코어 SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa. 직전 VC26 빌드 입력에서 813개 오브젝트와 24개 정적 라이브러리 및 리소스 1개를 해시 확인 후 재사용했다. 404.obj만 컴파일하고 같은 링크 옵션으로 재링크했다. MSVC 14.44.35207, SDK 10.0.26100.0. 아래 VC26 재현 절차는 새 Source-Core.zip과 이 해시를 사용한다. proof-vc26은 종전 빌드 자료다. 현행 차이는 delta-vc26w.json에 있다. SoundTouch LGPL 유지. 권리 판단 및 공개는 보류한다.

## 종전 VC26 기록

# VC26 · 2026-12-26 · 내부 검증용 · 공개 보류

검증 기준판 p9vc의 원본을 보존했다. 실행 리소스와 소스 조립의 출발점은 기존 일본판 전용 GameIndex 및 고지 정비판이다. p9vc에서 달라졌던 GameIndex.yaml, KXI-NOTICES.txt, manifest.json, order-pin.json 중 앞 두 파일을 해당 정비판 그대로 유지했다. 제품 기능과 게임 코드는 동결했다. 기존 README와 BUILD 문서의 과거 검증 및 고지 내용과 다른 경우에는 이 기록을 우선한다. 일반판 설치에는 Play 전체가 필요하다. 독립 QR 패치 및 개인 자료는 동봉하지 않는다.

## 실행물과 대응 소스

- KXI-VC26-Setup.zip은 실험용이다. 현재 릴리스 대상 48개 PE와 SHA-256은 COMPONENTS.tsv를 따른다. 재빌드 코어 de66e1d1716ea95c016d0b4d61c3b0214052221e29db038612dc6ec17b06ba25와 신규 네이티브 DLL 38개, 해시 연동용 C# GUI 및 Setup 2개, 유지한 외부 Node.js·SDL2·Microsoft CRT 5개다.
- Source-Core.zip과 Source-Deps.zip은 직전 정비판과 바이트가 같다. Source-Launcher.zip에 launcher, sdk-recipe, rights, 새 도구 및 proof-vc26 결과가 있다. 기존 DLL7 문서의 p9vc 표기는 이전 기준이며 이 패키지에서 dll7.json·dll7.tsv·qt.tsv는 새 산출물 기준이다. 설치기에는 이전 판본의 파일 해시와 새 해시를 연결했다. 제품 내 기존 판본별 검사를 먼저 수행한다. 최종 배포 허가와 과거 사용권은 이 기록만으로 확정하지 않는다.
- SoundTouch 2.3.3은 LGPL-2.1-or-later 유지. GPL 전환 없음. 원문, 14개 입력, 변경용 rights/relink.cmd 및 relink.cjs는 기존 절차를 유지한다. 재링크 시 ABI와 원본 입력을 확인한다.

## 재생성 순서

새 짧은 Windows x64 작업 경로에 세 소스 ZIP을 함께 푼다. 개발용 Node 26, Build Tools 2022 x64 MSVC 14.44.35207 및 SDK 10.0.26100.0, Git for Windows patch, tar, 그리고 ninja/ninja.exe, cmake/bin/cmake.exe, python/python.exe를 포함한 로컬 도구 묶음이 필요하다. 모든 작업은 순차로 수행한다. 아래의 ROOT는 미사용 드라이브 루트 하위 짧은 영숫자 폴더, TOOLS는 공백 없는 도구 묶음 절대 경로, PAYLOAD는 이번 설치 ZIP의 Play/payload를 뜻한다.

1. PowerShell에서 ./sdk.ps1 -NewRoot ROOT -Tools TOOLS 로 고정 아카이브 21개와 패치 4개를 사용해 19단계로 빌드한다. 도구 경로는 프로세스 안에서만 지정한다. 이번 작업은 dep-11의 Ninja 중단 후 같은 새 트리에서 resume11.cmd ROOT TOOLS로 잔여 작업을 완료하고 sdk.ps1의 -First 12로 계속했다. 재개가 불필요하면 추가 명령을 실행하지 않는다.
2. node rights/restore-sdk.cjs core ROOT/deps-inputs --restore 후 node proof.cjs, fresh-core.cmd, node proof.cjs b생성번호를 실행한다. 실제 빌드 순서는 기존 SDK 임포트 라이브러리 14개를 먼저 해시 확인 후 사용하고 새 SDK로 --check 전량 일치시켰다. 이전 OBJ·PCH·RES·정적 라이브러리 산출물은 재사용하지 않았다. 813개 컴파일 단위와 1개 어셈블리, 리소스 1개, 내부 라이브러리 24개를 새로 만들었다. 코어의 이미 생성된 소스 및 헤더는 봉인된 소스 ZIP에서 읽는다.
3. seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe 로 새 SDK 빌드에서 7개를 재링크한다. 7개 링크의 명시적 OBJ 참조 1045건 중 10개는 경로 정리용 재컴파일, 나머지는 이번 SDK에서 새로 만든 입력이다. 미들웨어 DLL은 ROOT/deps/bin 및 ROOT/deps/plugins에서 COMPONENTS.tsv의 대상만 고른다. 7개는 seven 결과를 우선한다. blend.cmd LLVM_MINGW_CLANG_EXE 로 MenuBlend.c를 빌드한다. 이번 LLVM-MinGW는 23.1.1이다.
4. launcher/BUILD-APP-KO.md의 순서대로 이번 PAYLOAD를 입력으로 launcher/assemble.cjs와 verify-input.cjs, compile.ps1을 실행한다. MenuBlend와 SDK DLL은 launcher/base.json에 이번 해시로 고정했다. 코어는 별도 검토된 SHA-256을 인수로 쓴다. 새 빌드에서 달라진 DLL을 사용하려면 해당 입력의 출처·기능·ABI를 다시 확인한 뒤 별도 소스 사본에서 external과 files 및 배포 목록을 갱신한다. 과거 핀을 현재 해시로 일괄 치환하지 않는다. 재생성 시 완성 파일의 비트 동일성을 보장하지 않는다.

## 증거와 한계

Build Tools 제품 등록은 코어와 dep-01~11 시작 시 17.14.45, 중간에 별도 설치 이력이 생겨 Qt 재개 시점부터 17.14.47이었다. 주체와 중단 인과는 미확정이다. BuildTools 경로를 고정하고 컴파일러와 SDK를 명시했다. 최초 26개 항목 기준 중 Community 설치 관리자 변경 외에는 주요 파일 해시·존재 상태가 유지됐다. 사용권 소급 판정이나 전체 환경 불변을 의미하지 않는다.

네이티브 39개 모두 기존 PE의 imports·exports·delay·아키텍처·서브시스템·DLL 특성·PDB 이름이 일치했다. 37개는 .text 동일. 빌드 메타데이터만 제외하면 31개 일치. Qt 4개와 shaderc는 익명 네임스페이스 식별자가 달라질 수 있다. p9vc의 DLL7 엄격 비교는 3개만 통과하며 Qt 4개는 메타데이터와 해당 RTTI 식별자를 함께 제외한 진단에서만 일치한다. JPEG는 빌드 날짜 차이가 있다. 코어는 공개 코드 심볼 16722개 주소가 같고 선형 디스어셈블 결과의 참조 주소 차이를 조사했다. text3.json에서 분리한 두 줄은 데이터 직후 0x14037dd60 및 0x140518dd0에서 재판독해 둘 다 RIP 상대 주소 차이를 확인했다. shaderc는 셰이더 3개 생성 결과와 오류 1개가 일치했다. 전체 의미 동일성을 증명하지 않는다.

격리 Setup의 실제 Install/Maintain 메서드로 신규 설치·p9vc 사본 업데이트·누락 DLL 복구 및 합성 설정 보존, 연결된 별도 사본의 QR 검사와 내장 코어 -portable -testconfig를 확인했다. 게임·실전·클린 Windows 재검증·기타 보류 시험은 하지 않았다. 릴리스나 실전 기준판으로 승격하지 않는다.