> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

> VC26 로컬 빌드는 최상위 REBUILD-KO.md가 우선합니다. 아래 p9vc와 과거 해시 설명은 이력입니다. 현재 dll7.json과 TSV는 재빌드 기준입니다.

﻿# v0.6 KOF XI 전용 후보 · 소스 복원과 재링크

2026-12-26. 로컬 검증 전용. p9vc 원본을 변경하지 않는다. 이 문서가 이전 빌드 일지보다 우선한다. 공개 승인은 별도다.

## 준비

세 Source ZIP을 새 짧은 경로에 함께 푼다. 공식 설치 ZIP의 Play/payload는 읽기 전용 입력이다. 사용자 설치본을 복사하지 않는다. Windows x64, Node 26, VS 2022 Build Tools 기본 설치의 MSVC 14.44.35207 x64, Windows SDK 10.0.26100.0, Git for Windows와 patch, tar, CMake, Ninja, Python 3, NASM 등 각 상류 빌드 도구가 필요하다. SDK를 처음부터 만들 때만 새 드라이브 루트 경로가 필요하다. 공백 없는 짧은 이름을 쓴다. 경로를 이미 사용하면 다른 새 경로를 고른다. 절차는 로컬 개발용이다. 실제 제품 설치에는 개발 도구가 필요하지 않다.

## SDK와 Qt

1. sdk-recipe/BuildDeps.ps1 -Sources .\deps-sources -InspectOnly 로 21개 아카이브와 패치 4개, 순차 명령 파일 19개를 확인한다. archives.json에 URL과 SHA-256이 있다. SDL과 zlib의 별칭은 파일명만 다르다.
2. 개발자가 직접 재생성할 때 같은 스크립트에 -InspectOnly 대신 -NewRoot C:\KxiDeps 를 지정한다. 기존 SDK의 사전 빌드 .lib는 이 소스 ZIP에서 제외했다. dep-01~10은 zlib, PNG, JPEG, LZ4, FreeType, HarfBuzz, FreeType 재구성, zstd, WebP, SDL3 순이다. 11은 qtbase 6.9.0에 PCRE2 JIT 비활성화와 아이콘 확대 수정 패치를 적용한다. 12~15는 SVG, imageformats, tools, translations다. 16~19는 KDDockWidgets, PlutoVG, PlutoSVG, shaderc와 하위 3개 소스다. KDDockWidgets 및 shaderc에도 각 1개 패치를 적용한다. 설정은 각 cmd가 기준이다.
3. node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore 로 sdk.tsv의 14개 임포트 라이브러리 전부를 대조한 뒤 새 빈 위치에 복사한다. 다음에는 --check 만 쓴다. 14개에 Windows SDK 시스템 라이브러리는 포함하지 않는다. 크기나 DLL 이름만 맞춰서 교체하지 않는다. 해시가 다르면 여기서 멈추고 빌드 옵션, 컴파일러, exports와 import records를 별도 대조한다.
4. node proof.cjs 와 core\build.cmd 를 순서대로 실행한다. 새 b숫자 폴더와 각 .proof를 보존한다. node proof.cjs b숫자 로 확인한다. core/LINKS.json, inputs.json, recipe.json에 814개 입력과 24개 내부 라이브러리가 대응한다. Qt 진입점은 core/qt-entry의 BSD-3-Clause 선택 가능 소스에서 빌드한다.
5. rights/qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime 으로 실제 Qt 5 DLL 및 플러그인 16개와 대표 소스 SPDX를 확인하고 qt.tsv와 비교한다. GPL-3.0-only 선택은 해당 선택지가 있는 Qt 코드에 한한다. 외부 코덱의 독립 조건은 유지한다. QtBase의 GIF·ICO·JPEG, QtSvg의 SVG·SVG 아이콘, QtImageFormats의 ICNS·TGA·TIFF·WBMP·WebP를 구분한다. JPEG는 libjpeg-turbo, TIFF는 libtiff, WebP는 libwebp 및 PATENTS, 글꼴·압축·텍스트 처리는 FreeType, HarfBuzz, PNG, zlib 및 내장 제삼자 고지를 함께 본다. KXI-NOTICES.txt에 선택 구성요소도 포함되므로 수록 자체가 실제 연결 증거는 아니다. https://doc.qt.io/archives/qt-6.9/licensing.html

## SoundTouch 2.3.3

현재 LGPL-2.1-or-later 유지. GPL로 전환하지 않는다. 원문은 core/v05-av-test-core/3rdparty/soundtouch/COPYING.TXT 및 KXI-NOTICES.txt에 있다. 개인 사용을 위한 수정과 수정 디버깅을 위한 역공학을 허용한다. LGPL 2.1 제6조 (a) 방식으로 라이브러리와 연결 대상의 전체 소스, 빌드 및 재링크 수단을 함께 제공하는 구성이다. https://opensource.org/license/lgpl-2-1

- 위 절차로 먼저 원본을 빌드한다. 새 복사본의 SoundTouch 구현만 수정하고 동일 공개 헤더와 ABI를 유지한다. 예를 들어 별도 작업 트리의 core와 원본 빌드 b123을 나란히 둔다. 그 상위에서 rights\relink.cmd core b123 relink01 을 실행한다. 지정하는 출력 폴더는 없어야 한다. 원본 구성의 인증서명이나 해시를 수정하지 않는다.
- relink.cjs는 SoundTouch 외 해시와 원본 객체 증명을 확인하고 407개 직접 링크 입력과 23개 라이브러리를 새 폴더로 복사한다. 470~483번 14개를 원래 옵션으로 다시 컴파일해 pcsx2-soundtouch.lib를 만든 뒤 동일한 MSVC 직렬 LTCG 링크를 수행한다. inputs-st.json은 기존 핀 대상의 변경을, relink.log는 명령과 결과를 기록한다. 새 파일 편입이나 ABI 변경 시에는 의존 코드까지 포함한 별도 전체 빌드가 필요하다.
- 결과는 relink01/pcsx2-qt.exe다. 자신의 재빌드 결과를 검토한 뒤 launcher/BUILD-APP-KO.md의 NEW_CORE와 REVIEWED_SHA256으로 지정한다. 새 폴더로만 조립한다. v0.6 기존 배포판의 검증을 비활성화하거나 기존 설치 폴더의 EXE만 교체하지 않는다. 새 개인 빌드는 원본과의 온라인 호환성을 보장하지 않는다.

## 경로 정리 후속 빌드

SDK 생성 후 실행 DLL 7개에 적용한 별도 절차는 Source-Launcher.zip의 rights/DLL7-KO.md와 rights/dll7.tsv에 있다. 2026-12-22 재링크 산출물 7개의 SHA-256이 p9vc와 일치한다. SDK 최초 출력과 재링크 결과를 구분한다. 기존 작업의 소스와 명령 대응은 확인했으며 신규 환경에서 SDK 전체 재생성은 미검증이다. Microsoft CRT 재배포 자격과 GPL 결합 검토, QR 관련 권리와 공개 승인은 여전히 별도다.
