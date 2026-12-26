> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

# VC26L · 2026-12-26 · 로컬 검증 후보

이 문서가 종전 p9vc·VC26·VC26W 재현 기록의 판본과 패키지명 안내보다 우선한다. 공개 보류. 원래 권리와 예외는 그대로다.

## 정적 결합과 제공 자료

SoundTouch 2.3.3의 2.1 이상 허가 및 GCC 13.2.0 libiberty 일부의 GNU Library GPL 2 이상 허가에서 이번 제공에 LGPL 3을 선택했다. 원문 제13조 및 후속 판본 관계를 적용한다. 일반 GPL 전환이나 LGPL 3 전용 재허가가 아니다. rights/inputs-v3.tsv에서 core/recipe.json의 소스·객체·정적 라이브러리와 core/inputs.json의 해시를 대조할 수 있다. 헤더는 CMake 또는 include 관계다. 최종 기계어 잔존량을 표시하지 않는다. 별도 링크 허가와 저작권은 원문대로 적용한다. 빌드 밖 argv.c 등은 선택 대상에 넣지 않았다.

GPL 3 제6조 및 LGPL 3 제4조 (d)(0)에 따라 실행물과 함께 아래 세 ZIP을 같은 접근 조건으로 제공한다. 공개한다면 다운로드 시 같은 장소에서 무상으로 함께 받을 수 있도록 안내한다. 전체 소스 제공 방식이며 개인 수정과 수정 디버깅을 위한 역공학, 재결합을 허용한다. 설치본 KXI-NOTICES.txt 앞부분과 본문에 사용 고지·저작권·GPL 3 및 LGPL 3 전문이 있다. Setup의 View all notices에서도 볼 수 있다.

- Source-Core.zip의 core/v05-av-test-core/3rdparty/soundtouch와 demangler 및 해당 라이브러리 기반 수정 부분을 포함한 최소 대응 소스, 나머지 코어 전체와 빌드 자료를 사용한다. 정적 라이브러리는 소스로 제공한다.
- Source-Deps.zip의 deps-sources와 Source-Launcher.zip의 SDK 레시피, rights, launcher의 소스 및 조립 도구가 코어와 함께 재결합 가능한 대응 응용 코드와 의존 자료를 이룬다. 세 ZIP을 별도 깨끗한 작업 위치에 함께 푼다. 원 배포의 Play/payload를 외부 공급 입력으로 사용한다. 외부 구성품은 각자 허가를 따른다. Microsoft 개발 도구 및 Windows SDK는 별도 설치한다.
- 먼저 BUILD-KO.md와 REBUILD-KO.md에 따라 원본을 확인한다. 동일 ABI의 SoundTouch 구현만 수정할 때 별도 작업본에서 rights\relink.cmd core b123 relink01 을 실행한다. b123은 실제 원본 빌드 폴더로, relink01은 미존재 폴더로 지정한다. 이 도구는 libiberty에 적용하지 않는다.
- libiberty 또는 ABI 변경 시 원본과 분리한 개인 소스 사본에서 수정한 입력을 검토한다. core/inputs.json의 해당 경로 SHA-256만 새 값으로 기록하고 새 파일·옵션 변경 시 core/recipe.json과 의존 코드도 맞춘다. 원본 검증 자료는 별도 보존한다. core\build.cmd로 새 b숫자 폴더에 전체 코어를 빌드한다. 원본과의 일치 판정은 개인 변경물에 사용하지 않는다.
- 결과 pcsx2-qt.exe를 검토하고 SHA-256을 구한다. launcher 폴더에서 BUILD-APP-KO.md의 assemble.cjs → verify-input.cjs → compile.ps1 순서로 NEW_CORE 및 REVIEWED_SHA256을 지정한다. INPUT_PAYLOAD는 KXI-VC26L-Setup.zip의 Play/payload다. NEW_OUTPUT은 미존재 폴더로 지정한다. 원 배포의 검증을 해제하거나 설치 폴더에 임의 교체하지 않는다. 새 Play에서 개인용 새 설치를 사용한다. 이 과정에 배포자 개인 키는 필요하지 않으며 다른 빌드와의 온라인 호환은 보장하지 않는다.

## Microsoft 원본 5개만 적용

Visual Studio Community 2022 제4조와 REDIST 목록을 참조한다. x64 VC143 14.44.35211.0 핀은 launcher/crt.json과 COMPONENTS.tsv에 있다. 기존 공급·로드 대조를 재사용한다.

|파일|역할과 관측 근거|
|---|---|
|msvcp140.dll|C++ 표준 라이브러리, 코어 참조|
|msvcp140_1.dll|표준 라이브러리 ABI 확장, Qt6Gui 참조|
|msvcp140_2.dll|표준 라이브러리 ABI 확장, Qt6Gui 참조|
|vcruntime140.dll|컴파일러 런타임과 형식·예외 지원, 코어 참조|
|vcruntime140_1.dll|x64 예외 처리 확장, 코어 참조|

각 DLL을 MSVC와 통상 공급되며 컴파일러 자체와 구별되는 실행 지원으로 보는 GPL 3 제1조 System Libraries 경로를 검토했다. 앱 동봉만으로 탈락시키거나 전용 ABI를 무조건 표준이라고 가정하지 않는다. 각 파일의 통상 패키징·전용 기능 및 보호 문구의 충분성은 공개 전 판단 대상이다. 구판 FAQ만으로 결론 내리지 않는다.

KXI-NOTICES.txt 첫 부분은 배포자 제안 조건이다. 별도 권한 없는 DLL 단독 재배포를 허용하지 않는다. 설치·변경 적용 전에 Setup이 검증된 문구를 보여주고 명시적 동의를 받는다. 창 닫기와 거절은 중단한다. 사용자 식별·영수증 저장이나 매 실행 재동의는 없다. 재실행 시 설치 상태를 유지하며 무변경 정비는 생략한다. 조건이 바뀌면 고지 해시와 GUI·설치기 핀을 갱신하고 다음 변경 작업에서 새 문구에 동의받는다. 기존 설치나 다른 사람의 동의를 추정하지 않는다.

아래 문단은 이전 배포안이다. 현재 개발자 제공 정책은 CRT 1.2 및 DELIVERY-KO.md를 따른다.

> ZIP을 열면 이미 DLL에 접근 가능하다. 따라서 실제 배포 전에는 공급자가 재배포 자격 및 주된 실질 기능·보호·제한 요건을 확인하고 재배포자와 외부 사용자에게 전달 전에 같은 문안에 명시적 동의를 받는 경로를 마련한다. 재배포자에게도 같은 의무를 전달한다. 설치 동의는 선전달이나 재배포 자격을 증명하지 않는다. DLL 조건 없이 자유 소프트웨어의 소스·수정·재배포 권리를 보장한다. 문안이 부족하면 해당 조건만 보완하거나 별도 공식 런타임 공급을 검토한다. 독립 QR 패치는 별도다.

- https://visualstudio.microsoft.com/license-terms/vs2022-ga-community/
- https://learn.microsoft.com/en-us/visualstudio/releases/2022/redistribution
- https://www.gnu.org/licenses/gpl-3.0.html
- https://www.gnu.org/licenses/lgpl-3.0.html
