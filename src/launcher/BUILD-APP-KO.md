> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

# p9vc 일반판 로컬 검증용 조립
Source-Core.zip과 RC2에서 내용이 그대로 유지된 Source-Deps.zip을 같은 위치에 풀고 BUILD-KO.md를 따른다. Source-Launcher.zip은 launcher와 sdk-recipe 폴더를 제공한다. 외부 SDK·Windows 개발 도구·.NET Framework·Node.js가 필요하다. 배포 승인 전 내부 대조용이다.

외부 의존 파일은 KOFXI-v0.6-min-Setup.zip의 Play/payload 구조를 입력으로 사용한다. base.json의 external 및 code를 검사한다. GameIndex는 app에서 생성하며 hold는 비어 있다. 사용자 설치본이나 개인 설정은 입력하지 않는다. 새 코어의 SHA-256을 검토한 후 launcher에서 실행한다.

    node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
    node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
    powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT

재빌드로 해시가 달라지면 원인을 검토해야 하며 기존 핀을 무단 갱신하면 안 된다. 결과는 NEW_OUTPUT/Play의 Setup.exe와 payload 전체다. 외부 아카이브, 정적 라이브러리와 재빌드 조건은 코어 자료 및 sdk-recipe를 참조한다.

QR 개작 이미지와 게임, BIOS는 포함하지 않는다. 사용자 보유 호환 이미지의 해시와 명령을 검사한 다음 메모리에서 프로브를 만든다. 로컬 생성만으로 개작 자료의 권리 문제가 해결되지는 않는다. 세부 조건은 LICENSE.md 및 app/KXI-NOTICES.txt에 있다.

전용 Node.js와 동봉 고지는 배포용 설치 사본의 Engine 폴더 입력으로 검증한다. 개발용 Node는 최종 사용자 설치 요건에 포함되지 않는다.
