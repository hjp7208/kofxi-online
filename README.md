# KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · Pre-release

[v0.6.0-beta.1 Pre-release](https://github.com/hjp7208/kofxi-online/releases/tag/v0.6.0-beta.1) · [배포 파일 해시](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

kofxi-online · GitHub Pre-release · QR 게임 패치 v0.3.3 · 비공식 도구. 기존 고지의 RC3 등은 과거 이력입니다. 이 사전판 자체의 두 PC 실전과 실물 패드 호환성은 미확인입니다.

개인 개발자가 완전 무료로 운영하며 광고·프로젝트 연계 후원·유료 혜택은 없습니다. Microsoft, ATG, SNK의 공식 제품·보증·제휴를 뜻하지 않습니다.

Microsoft Visual C++ x64 14.44.35211.0의 msvcp140.dll, msvcp140_1.dll, msvcp140_2.dll, vcruntime140.dll, vcruntime140_1.dll만 [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) 1.2 적용 대상입니다. 조건 SHA-256 4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420.
다운로드 및 GitHub 이용은 동의가 아닙니다. ZIP 제공 전 별도 동의 절차는 없습니다. 설치·업데이트·복구에서 파일을 쓰기 전에 Setup이 명시적으로 동의를 요청합니다. Decline 또는 닫기로 취소할 수 있고 고지는 동의 없이 볼 수 있습니다. 변경 없는 정비 및 게임 실행 때는 다시 묻지 않습니다. 수락만으로 제삼자 재유통 권한이 생기지 않습니다.

**[설치 ZIP 다운로드](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip)** · SHA-256 'c65726c82736f69c7889aa4d0b65df1ed31f5b87995b371545107a89da44020c'

## 새 설치

1. Windows x64에서 설치 ZIP 전체를 새 짧은 로컬 경로에 풉니다. Play 폴더의 Setup.exe를 실행하세요. payload 파일은 직접 실행하지 않습니다. Windows PowerShell, .NET Framework 4.8과 그래픽 지원이 필요합니다. 설치와 실행에 별도 Node.js, PCSX2나 패치 다운로드는 필요 없습니다.
2. Message Language를 선택하고 New install을 누르세요. 이전 설정이 없으면 설정 파일을 고를지 묻는 질문에 No를 누릅니다. 게임 자료 연결은 Yes를 누르고 보유한 일본판 SLPS-25660 VER1.03 원본 ISO와 지원 BIOS를 선택하세요. 파일과 설정을 자동 인식한 경우 해당 질문을 건너뜁니다.
3. Microsoft DLL 5개에만 해당하는 CRT-TERMS.txt 1.2를 읽고 동의하는 경우 I agree를 누릅니다. 기존 정상 QR 이미지를 찾으면 재사용합니다. 없으면 새 사본의 경로를 확인하고 Continue를 한 번 누르세요. 원본과 별도로 약 2.54 GB와 설치 공간이 필요합니다. 검증이 끝날 때까지 창을 닫지 마세요.
4. 새 QR은 설치 폴더와 같은 상위 경로의 KXI-QR/KOFXI-JP-v0.3.3-qr.iso입니다. 완료창에 표시되는 KOF XI Direct Menu.exe를 실행하세요. 새 설정의 오프라인 기본값은 원본과 내장 코어입니다. 온라인은 검증된 QR과 Normal 로딩을 사용합니다. 언어는 SETTINGS → Message Language에서 바꿀 수 있습니다.
5. 자료가 없으면 설정만 설치할 수 있습니다. 자동 생성은 위의 새 설치에서 자료를 연결할 때 사용합니다. 설치 후 연결은 기존 QR을 준비해 ISO SETTINGS에서 지정하세요. 기존 설치 변경은 백업 후 Update installation, 복구는 Repair files를 사용합니다.

QR-JP·BIOS·VERIFY 오류는 파일 판본, KIT는 전체 압축 해제와 도구 무결성, SPACE는 공간, COLLISION은 기존 출력 경로를 확인하세요. 다른 빈 경로를 사용하고 기존 파일은 보존하세요. QR-TIMEOUT은 15분 제한을 넘긴 경우입니다. 자식 종료 대기가 더 걸릴 수 있습니다. APPLY·RECEIPT·OUTPUT 오류나 시간 초과 시 미완성 파일은 사용하지 마세요. 이후 설치 실패 시 검증된 사본은 남을 수 있습니다.

## 제공 자료

게임·완성 ISO·BIOS는 제외됩니다. Play/QR-P086은 독립 패치이며 별도 QR-P086.zip과 같습니다. ATG 개작 범위에 CC BY-NC-SA 4.0을 유지합니다. BUNDLE-NOTICE.md 및 engine/NOTICE.md의 출처와 변경 이력, 적용 원문을 보존하세요. 개발자의 무료 운영 방침과 CRT 조건은 GPL·LGPL·MIT 코드의 상업 이용·수정·재배포·재결합 권리를 제한하지 않습니다.

Source-Launcher.zip, Source-Core.zip, Source-Deps.zip, QR-P086.zip, Build-Notices.zip과 고지는 CRT 수락이나 별도 계정·개인정보 제출 없이 받을 수 있도록 구성했습니다. 일반 설치에는 KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip 하나만 필요합니다. 재조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 참고하세요.

기존 시작 전 경로 검사 수정 유지. 146자 부팅 확인, 259·260자는 미확인입니다. Sandbox 26100 Auto Vulkan 호환성 문제와 별도 D3D11 프로필 부팅 이력이 있습니다.


설치 ZIP과 소스에 보존된 ‘게시 전 후보’와 HOLD.md 표기는 동결 당시의 제작 이력입니다. 이 사전판은 그 검증본을 그대로 제공합니다. 프로젝트의 게시 결정이 제삼자 권리자의 승인이나 추가 허가를 의미하지 않습니다.

[Build-Notices.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Build-Notices.zip) · [COMPONENTS.tsv](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/COMPONENTS.tsv) · [INSTALL-FILES.sha256](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/INSTALL-FILES.sha256) · [QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [RELEASE-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/RELEASE-KO.md) · [Source-Core.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Core.zip) · [Source-Deps.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Deps.zip) · [Source-Launcher.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Launcher.zip)
