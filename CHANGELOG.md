# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project follows
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v2.0.2...v2.0.3) (2026-12-30)


### Bug Fixes

* emit a block-scoped namespace so the proxy compiles below C# 10 ([#337](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/337)) ([d0ad878](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/d0ad878ca31023b3322b58acade9c98553ca5172))


### Performance Improvements

* share entry options per method and skip telemetry when unobserved ([#329](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/329)) ([5b97e75](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5b97e75742ae41a32934361dc03d36778564d15e))

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v2.0.1...v2.0.2) (2026-12-12)


### Bug Fixes

* **deps:** split runtime packages per target framework ([63e66e6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/63e66e6dd0f0ebfe80218ada11e3090777b8f05a))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v2.0.0...v2.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#310](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/310)) ([76fe0da](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/76fe0da8abfe5e6f870b537669d113f2b4593fe1))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.5...v2.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* net8.0 and net9.0 assets are no longer shipped; ZC0006, ZC0007 and ZC0008 are now errors. See the Behaviour change section of the pull request for migration steps.

### Features

* target net10.0 and net11.0, drop net8.0 and net9.0 ([2b5f2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b5f2cfa52c86bff6f05d3501593e4d018afb2c8))


### Bug Fixes

* drop the net9.0 target advice from the ZC0003 message ([2b5f2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b5f2cfa52c86bff6f05d3501593e4d018afb2c8))
* report ZC0006 as an error when a containing type of the interface is not partial ([2b5f2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b5f2cfa52c86bff6f05d3501593e4d018afb2c8))
* report ZC0007 as an error when the interface is generic or nested in a generic type ([2b5f2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b5f2cfa52c86bff6f05d3501593e4d018afb2c8))
* report ZC0008 as an error when the interface is private or protected, or nested in such a type ([2b5f2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b5f2cfa52c86bff6f05d3501593e4d018afb2c8))

## [1.3.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.4...v1.3.5) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#297](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/297)) ([1e5f6f6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1e5f6f6d1019a21684118bcba9a4f00bf70bd3c4))

## [1.3.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.3...v1.3.4) (2026-11-16)


### Chores

* **deps:** update dependency dotnet-sdk to v11 ([#294](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/294)) ([d0540f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/d0540f040817560ff93c86b0e1d2898a6c4d5067))
* **deps:** update microsoft.extensions to 10.0.15 ([#293](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/293)) ([3af4cec](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3af4cecd8a9a5d8c7fc0cfcd5fc45cbbfd7c1a3c))

## [1.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.2...v1.3.3) (2026-11-14)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.12.0 ([#290](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/290)) ([09fe359](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/09fe35968107f83f983ba80f0b3efdd2681661c3))

## [1.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.1...v1.3.2) (2026-11-13)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.322 ([#288](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/288)) ([82ead6e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/82ead6edd556e59c637c9d7c64f0f0570186c97a))

## [1.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.3.0...v1.3.1) (2026-11-12)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.13.0 ([#286](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/286)) ([2b890cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2b890cfc8486cef349496a67ca51ec3faa374d75))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.18...v1.3.0) (2026-11-11)


### Features

* add net11.0 target ([#283](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/283)) ([5d80af0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5d80af08277e4926bf5b41cc1b8efcdcb8aaa52e))


### Documentation

* add context7.json to claim the library on Context7 ([#285](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/285)) ([f04501e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f04501e2642b047c619c4fcc2158bedf5d1902c4))

## [1.2.18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.17...v1.2.18) (2026-11-10)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.321 ([#281](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/281)) ([f39ba90](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f39ba908412b88955e7ebde845a63e16417bb223))

## [1.2.17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.16...v1.2.17) (2026-11-08)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.320 ([#279](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/279)) ([75d3c27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/75d3c27efbacbf917d262244cee594d23771b013))

## [1.2.16](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.15...v1.2.16) (2026-11-06)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.10.0 ([#277](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/277)) ([35b514b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/35b514b550e663cb973f36ceca74eec07c3b371d))

## [1.2.15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.14...v1.2.15) (2026-11-04)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.318 ([#271](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/271)) ([3fe70cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3fe70cb2f761907fd2ffdf59f0dd3caf3992a0e4))

## [1.2.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.13...v1.2.14) (2026-10-30)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.9.0 ([#269](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/269)) ([f4e4985](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f4e49858e025574896747da32ee6b4387b0f6a16))

## [1.2.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.12...v1.2.13) (2026-10-30)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.403 ([#264](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/264)) ([72a5643](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/72a5643cfff69027a0775eacb7824b72ea67fb66))
* **deps:** update dependency meziantou.analyzer to 3.0.317 ([#266](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/266)) ([b73c4f9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b73c4f9590c294c8ba8a5fd64f91b7ebc856080e))
* **deps:** update dependency zeroalloc.analyzers to 1.12.0 ([#265](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/265)) ([22f80d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/22f80d590051ef8578946379013bd433e597860e))
* **deps:** update microsoft.extensions to 10.0.14 ([#267](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/267)) ([9772fe4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9772fe463f7b92d401a6dc2428bc8f1c6a9146e6))

## [1.2.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.11...v1.2.12) (2026-10-26)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.316 ([#262](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/262)) ([d26f518](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/d26f518f8406d2ccd41a6b5595ba81484aa21109))

## [1.2.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.10...v1.2.11) (2026-10-25)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.11.3 ([#260](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/260)) ([a7d7a96](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a7d7a9645af5300f4285c848f18272d5d3d2b870))

## [1.2.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.9...v1.2.10) (2026-10-24)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.315 ([#258](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/258)) ([eb7bc78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/eb7bc789064696d5a49a5f158173d0fc1e7a72f0))

## [1.2.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.8...v1.2.9) (2026-10-22)


### Chores

* **deps:** update codecov/codecov-action action to v7 ([#256](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/256)) ([18c4763](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/18c476342c3c0e5da010f1d1f8a8d5afc3fb5c39))

## [1.2.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.7...v1.2.8) (2026-10-20)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.11.2 ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/253)) ([176d1b3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/176d1b3a944a84f8b327a5fce161471b739bfaa0))
* **deps:** update microsoft.extensions ([#254](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/254)) ([309ea7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/309ea7f8ddfe8c60326ab6bb882a8897b277a09a))

## [1.2.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.6...v1.2.7) (2026-10-19)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.402 ([#250](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/250)) ([192eee5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/192eee5cb390983ca5dcaf119785bf19ff2a82dd))
* **deps:** update dependency meziantou.analyzer to 3.0.303 ([#251](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/251)) ([9938dd2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9938dd202c6dcd01bafc68c16085ddf015341399))

## [1.2.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.5...v1.2.6) (2026-10-18)


### Documentation

* re-run the benchmarks pinned, with three launches ([#249](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/249)) ([612f979](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/612f9790cda47216dbc9f9a57b948aaa46678e29))


### Tests

* drop the hit-allocation retry loop and require testhelpers 1.8.0 ([#247](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/247)) ([0bc2e65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0bc2e65cc39a1b9a059dfafc80878f5830c65f62))
* require testhelpers 1.7.3 and correct the hit-allocation gate comment ([#245](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/245)) ([5b8765c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5b8765ceb2febc90fef8d472943adca779ea41a8))


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.11.0 ([#243](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/243)) ([fdcdd14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/fdcdd149aa50dd9eee8055aa0880809bda0ab365))

## [1.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.4...v1.2.5) (2026-10-16)


### Documentation

* rewrite the readme as a product page ([#238](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/238)) ([a8b3930](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a8b3930be81dab1474950642e9da38eb2e95f4f8))

## [1.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.3...v1.2.4) (2026-10-15)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.299 ([#232](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/232)) ([8f6045b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/8f6045bc6a2ba65a424330fe4d9bded0b0e81c1b))
* **deps:** update dependency xunit.runner.visualstudio to 4.0.1 ([#231](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/231)) ([f68c87f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f68c87f4ec7db2bd2ad163957377cd5ab132ec3d))

## [1.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.2...v1.2.3) (2026-10-15)


### Documentation

* remove the false 2.0 breaking-change note ([#234](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/234)) ([4f86bb2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4f86bb29ad43d6dc4cf85c4a3154a4461bf1f51c))


### Tests

* gate cache-hit allocations with AllocationGate ([#236](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/236)) ([5b0f7b0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5b0f7b091c184af95c04277ad914ebebc74d1236)), closes [#233](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/233)

## [1.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.1...v1.2.2) (2026-10-12)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.7.* ([#229](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/229)) ([b8c5066](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b8c5066825674289e2ad8e8622dbef6eb194ad5c))

## [1.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.2.0...v1.2.1) (2026-10-12)


### Code Refactoring

* remove NetFabric.Hyperlinq.Analyzer and its suppressions ([#227](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/227)) ([dc01bfa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/dc01bfa00bcf5abe0e96474b9db708eaf026af66))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.62...v1.2.0) (2026-10-11)


### Features

* report ZC0011 when a HybridCache value type has no AOT-safe serializer ([f74f7dd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f74f7dd07da4205e4adc3095529353cee4b1ecbf))


### Bug Fixes

* compile a HybridCache method that takes no parameters ([f74f7dd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f74f7dd07da4205e4adc3095529353cee4b1ecbf))


### Tests

* run the HybridCache proxy in the AOT smoke with a source-generated serializer ([f74f7dd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f74f7dd07da4205e4adc3095529353cee4b1ecbf))

## [1.1.62](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.61...v1.1.62) (2026-10-11)


### Documentation

* record the .NET 11 plan for the value-type cache hit path ([#221](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/221)) ([1529e8f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1529e8f1925d41299c9ee24fd1da4f4c850c63e0)), closes [#182](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/182)

## [1.1.61](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.60...v1.1.61) (2026-10-10)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.11.0 ([#218](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/218)) ([7e28d2d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7e28d2d317cde564aa248c97fa8facc10fb5667e))
* **deps:** update dependency zeroalloc.testhelpers to 1.6.* ([#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/219)) ([5052b0e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5052b0e5f6f775a63c9d3dd0382edb07b4cd0e5f))

## [1.1.60](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.59...v1.1.60) (2026-10-09)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.8.0 ([#215](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/215)) ([121fe84](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/121fe84b40c58fbc6e7ab7049a23acc4ee393848))
* **deps:** update dependency zeroalloc.analyzers to 1.9.0 ([#217](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/217)) ([ba88932](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ba889325c9a2f84b2f5a59fbc807a67ebf1c1c99))

## [1.1.59](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.58...v1.1.59) (2026-10-09)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.7.0 ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/213)) ([26c7ed0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/26c7ed04eb1e61c376541f4bef0ea3ec41055fc2))

## [1.1.58](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.57...v1.1.58) (2026-10-09)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.6.0 ([#211](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/211)) ([7df673d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7df673d4c37572188bd3e39137f00cb7f1c1e6b9))

## [1.1.57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.56...v1.1.57) (2026-10-09)


### Chores

* **deps:** update dependency roslynator.analyzers to 5.0.1 ([#209](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/209)) ([08aadd0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/08aadd0d06373bc902cdba70eb1b15f66be705d7))

## [1.1.56](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.55...v1.1.56) (2026-10-08)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.294 ([#207](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/207)) ([5ae631f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5ae631f58b9bc0c73c345ffcc2ca0ee4e5bff99f))

## [1.1.55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.54...v1.1.55) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.5.* ([#205](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/205)) ([3c0e363](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3c0e363418a78f9f7f794c1ce9e6f9120c0848c8))

## [1.1.54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.53...v1.1.54) (2026-10-01)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.4.* ([#203](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/203)) ([b87edde](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b87edde85702f1aef6970686992a7f19a4ffd18f))

## [1.1.53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.52...v1.1.53) (2026-09-30)


### Bug Fixes

* generate a partial interface with attributes in several parts once instead of stopping the generator ([220366a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/220366a4eebb48b3ea1034c19e38c5594dd2754f))
* generate nested [Cache] interfaces inside their containing types, and report the ones that cannot be generated ([220366a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/220366a4eebb48b3ea1034c19e38c5594dd2754f))
* leave the accessibility off an internal interface's extension class part, so public and internal interfaces can share a namespace ([4f0df08](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4f0df08af1eb12fe40ec16a32412d2a677276349))
* name generated files after the interface's namespace and containing types ([#195](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/195)) ([9ea4585](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9ea4585d1558210e8c104088074e82d12c3f001c)), closes [#193](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/193)
* qualify cache keys and Add...Cache names only where two interfaces share them ([4f0df08](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4f0df08af1eb12fe40ec16a32412d2a677276349))
* report interfaces whose names differ only in case instead of stopping the generator ([220366a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/220366a4eebb48b3ea1034c19e38c5594dd2754f))

## [1.1.52](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.51...v1.1.52) (2026-09-30)


### Performance

* look cache-hit keys up as a span so a hit allocates nothing ([#191](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/191)) ([66c3af2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/66c3af2b8041cd345213726712ee5561f3ebcc4f)), closes [#185](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/185)

## [1.1.51](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.50...v1.1.51) (2026-09-29)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.290 ([#188](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/188)) ([6285c14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/6285c1470135b08292b5ebe9c7717e56ab59a64f))
* **deps:** update dependency zeroalloc.analyzers to 1.5.4 ([#189](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/189)) ([3de1075](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3de10750afc43c3ab0f6320c4d865358a5dcec9c))

## [1.1.50](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.49...v1.1.50) (2026-09-28)


### Bug Fixes

* allow MaxEntries methods and non-hybrid MaxEntries = 0 methods on the same interface ([3d5b60b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3d5b60bc27b2def2b17b7d41b504b020b6c45d30))
* keep nullable reference annotations in generated proxy signatures ([e55d214](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/e55d2143b6344585065e1e8679b8a4aea6130aec))
* mark released analyzer rules and public api as shipped and automate the move ([#178](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/178)) ([5cb2c7c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5cb2c7cc087d3bc64e0f9a9cbd286ec71fc5ba3e))
* point ZC diagnostics at the code they are about and compare them by value ([#187](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/187)) ([3873671](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/38736711b7bfdd69dcdc20679e26161306248e26))
* report ZC0003 when Microsoft.Extensions.Caching.Hybrid is not referenced instead of CS1061 ([195d0c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/195d0c2a49e0c43957f13fcaaeb07d94bdd95f5f))
* say in the ZC0004 message that only bounded methods share the size-limited cache ([a641c75](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a641c7506eab8a1033da7963ec987e739ea4da32))
* share the MaxEntries bounded cache per container instead of resetting it on every injection ([3d5b60b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3d5b60bc27b2def2b17b7d41b504b020b6c45d30))
* size the MaxEntries cache from non-hybrid bounded methods only ([a641c75](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a641c7506eab8a1033da7963ec987e739ea4da32))
* stop value-type cache hits hanging under NativeAOT ([e55d214](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/e55d2143b6344585065e1e8679b8a4aea6130aec))
* treat only Task&lt;T&gt; and ValueTask&lt;T&gt; as cacheable so [Cache] on other generic returns reports ZC0005 ([195d0c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/195d0c2a49e0c43957f13fcaaeb07d94bdd95f5f))


### Documentation

* add ZC0003, ZC0004 and ZC0005 diagnostic pages and list all five rules ([195d0c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/195d0c2a49e0c43957f13fcaaeb07d94bdd95f5f))


### Build System

* pack the source generator from GetTargetPath instead of a bin path ([#176](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/176)) ([ec8c36c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ec8c36c797c5eb182ee65569aac61b6ce001b50c))

## [1.1.49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.48...v1.1.49) (2026-09-27)


### Build System

* fail pack when no release version is supplied ([#175](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/175)) ([98fb48d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/98fb48d25f09b0513442ee0758dcca8ce76e304b))


### Chores

* remove ErrorProne.NET, enforce readonly structs with IDE0250/IDE0251 ([#173](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/173)) ([4f32572](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4f32572a8226fc31701fd0be1e1d9c0cff7c5b59))

## [1.1.48](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.47...v1.1.48) (2026-09-26)


### Chores

* **deps:** update dependency ziggycreatures.fusioncache to 2.9.0 ([#170](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/170)) ([004441d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/004441d4587b097550d7e4d880ba7f30594a9dc2))

## [1.1.47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.46...v1.1.47) (2026-09-25)


### Chores

* **deps:** update actions/upload-artifact action to v7 ([#168](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/168)) ([5dfddc6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5dfddc6dcdfeb31b9c406f9beda2183e59e82732))

## [1.1.46](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.45...v1.1.46) (2026-09-23)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.10.1 ([#165](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/165)) ([1d43b97](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1d43b97f237a742af8d1611fafde6ecccd930786))
* **deps:** update dependency zeroalloc.analyzers to 1.5.3 ([#166](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/166)) ([741ded8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/741ded8b4684b3f6f418b05e0cdf0bb754c21ccb))

## [1.1.45](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.44...v1.1.45) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#159](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/159)) ([2326c01](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2326c018507dc3f0c6738cdb1889a13c140911b0))


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.401 ([#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/161)) ([cdcd748](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/cdcd7485da0cdab0953798ca190abf7d94a9e1b1))
* **deps:** update dependency zeroalloc.testhelpers to 1.3.* ([#158](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/158)) ([d494bc9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/d494bc9815abc761ed4a8cb9ae260e244597e6de))
* stop cutting a release for CI-only commits ([#156](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/156)) ([1771e95](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1771e95d439855aeba2375bcfeb9b25991e76e8a))

## [1.1.44](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.43...v1.1.44) (2026-09-19)


### Chores

* replace Verify with ZeroAlloc.TestHelpers.GeneratorSnapshot ([#152](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/152)) ([cec12b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/cec12b89199800f4a6f2ed303cbd33a8c5d9071c))

## [1.1.43](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.42...v1.1.43) (2026-09-19)


### Bug Fixes

* cache value-type returns, honour interface accessibility, stop silently ignoring [Cache] ([#150](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/150)) ([f11a640](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f11a640aea1338de2642be559ffaa070aca3822a))

## [1.1.42](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.41...v1.1.42) (2026-09-19)


### Bug Fixes

* **ci:** stamp the assembly version when publishing from a manifest ([#148](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/148)) ([3e3f428](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3e3f428021bb2b3b96c1f9e85a243e4314405af9))

## [1.1.41](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.40...v1.1.41) (2026-09-18)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.257 ([#146](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/146)) ([c599718](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c5997181029c7cb09748edcf1d1c45fea8a47b63))

## [1.1.40](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.39...v1.1.40) (2026-09-16)


### Chores

* **deps:** update dependency ziggycreatures.fusioncache to 2.8.0 ([#144](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/144)) ([88fe5d3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/88fe5d3fd25bdb5c69a2b595af43b544538c11c9))

## [1.1.39](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.38...v1.1.39) (2026-09-13)


### Chores

* **deps:** update microsoft.extensions ([#142](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/142)) ([c085dfd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c085dfdf60c70085f1e5956217360e87596c82a0))

## [1.1.38](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.37...v1.1.38) (2026-09-12)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.401 ([#139](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/139)) ([b80e04c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b80e04cd089e36482ba0a0c82c369b16d2f482b3))
* **deps:** update dependency microsoft.net.test.sdk to 18.10.0 ([#140](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/140)) ([0b57ba4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0b57ba439c0ac246e4fd056cceaf27d4dc3fe14a))

## [1.1.37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.36...v1.1.37) (2026-09-07)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.203 ([#137](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/137)) ([7daafa3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7daafa3fe8f79e8445de5da11d0a5805d680016a))

## [1.1.36](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.35...v1.1.36) (2026-09-05)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.200 ([#135](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/135)) ([187943b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/187943b4ca28553fbdb1d86415c1c12bbf3eabb9))

## [1.1.35](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.34...v1.1.35) (2026-08-31)


### Chores

* **deps:** update dependency ziggycreatures.fusioncache to 2.7.2 ([#133](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/133)) ([9df4317](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9df43175466c7f1b2a51d11384303a670dc9106f))

## [1.1.34](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.33...v1.1.34) (2026-08-27)


### Chores

* **deps:** update microsoft.codeanalysis to 5.9.0 ([#131](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/131)) ([79be625](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/79be62582b1328058ca626ae0273b795bff80bea))

## [1.1.33](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.32...v1.1.33) (2026-08-25)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.177 ([#127](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/127)) ([b6494cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b6494cfa5455ef47e288e98aa798b33e65bfb60f))
* **deps:** update dependency roslynator.analyzers to v5 ([#130](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/130)) ([7d80332](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7d8033290ddbbd380239d2ac491b585a91db60c5))
* **deps:** update dependency ziggycreatures.fusioncache to 2.7.1 ([#128](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/128)) ([c9eeca5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c9eeca5acef5678d511ff1f8a61a6652e1a568f6))

## [1.1.32](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.31...v1.1.32) (2026-08-23)


### Chores

* **deps:** update dependency awesomeassertions to 9.6.0 ([#125](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/125)) ([9d06824](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9d06824c5e3eecfe084bcfc9162c9bc448e473b2))

## [1.1.31](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.30...v1.1.31) (2026-08-22)


### Chores

* **deps:** update dependency ziggycreatures.fusioncache to 2.7.0 ([#123](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/123)) ([5158c5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5158c5ce4588993122311c5b494777a409c7c1d1))

## [1.1.30](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.29...v1.1.30) (2026-08-21)


### Chores

* **deps:** update dependency roslynator.analyzers to 4.16.1 ([#118](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/118)) ([e66b3df](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/e66b3df67ef978ace4a203423daed696e00c36ed))

## [1.1.29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.28...v1.1.29) (2026-08-19)


### Chores

* **deps:** update dependency xunit.runner.visualstudio to v4 ([#116](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/116)) ([2dba516](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2dba5169e0e86683cceba4b3061f69bc9458fce0))

## [1.1.28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.27...v1.1.28) (2026-08-17)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.9.0 ([#114](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/114)) ([3e39fd9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3e39fd92cdabc8e1b1ae9fef693f8ee158b07458))

## [1.1.27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.26...v1.1.27) (2026-08-16)


### Chores

* **deps:** update microsoft.extensions ([#112](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/112)) ([308ef99](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/308ef994182e3be312b6ca2eb39f6c25fa737f55))

## [1.1.26](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.25...v1.1.26) (2026-08-15)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.400 ([#110](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/110)) ([76a90c1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/76a90c17045aa96a14f913d523476b144bda6d2c))

## [1.1.25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.24...v1.1.25) (2026-08-13)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.141 ([#108](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/108)) ([78202b1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/78202b141580e80bee391c5a4118fec4e0cd54a8))

## [1.1.24](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.23...v1.1.24) (2026-08-12)


### Chores

* **deps:** update dependency roslynator.analyzers to 4.16.0 ([#106](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/106)) ([fdb97e8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/fdb97e83d6b102f44f41c9ba5fc17b8fcc8ddc43))

## [1.1.23](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.22...v1.1.23) (2026-08-09)


### Chores

* **deps:** replace FluentAssertions with AwesomeAssertions ([#104](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/104)) ([23528ff](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/23528ff32d65143c68bc53458d023c16465045fc))

## [1.1.22](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.21...v1.1.22) (2026-08-07)


### Bug Fixes

* **ci:** remove the duplicate release workflow ([#102](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/102)) ([a13ec80](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a13ec80a5b6874b4d0225e307c6d1a0085915039))

## [1.1.21](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.20...v1.1.21) (2026-08-07)


### Chores

* **renovate:** adopt the shared preset, drop the weekly window ([#100](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/100)) ([cab5305](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/cab5305e1bb4c29eb2e199c16afd8e5d5094c4f4))

## [1.1.20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.19...v1.1.20) (2026-08-04)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.138 ([#98](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/98)) ([3c94a51](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3c94a51e870443cbbe3c4b59d03ad4032247ea46))

## [1.1.19](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.18...v1.1.19) (2026-07-31)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.137 ([#96](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/96)) ([a7a0bbd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a7a0bbd6e03b1844c347c12cd213c71524deed5f))

## [1.1.18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.17...v1.1.18) (2026-07-25)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.125 ([#94](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/94)) ([bb755da](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/bb755daeb08ffdc9ba66b70ce3b40ddebd83f878))

## [1.1.17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.16...v1.1.17) (2026-07-23)


### Chores

* **deps:** update actions/setup-dotnet action to v6 ([#92](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/92)) ([7d34966](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7d349663b838170156036503f0d57fd099883499))
* **deps:** update microsoft.extensions ([#91](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/91)) ([7ad0007](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7ad00070130e399ca30e4df45af3dd6175339093))

## [1.1.16](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.15...v1.1.16) (2026-07-21)


### Bug Fixes

* **generator:** gate emit on [Cache] and always emit the DI using ([#88](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/88)) ([ad5d433](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ad5d4332f971f65d42f80abbad8fd334fe24ed77)), closes [#87](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/87)

## [1.1.15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.14...v1.1.15) (2026-07-20)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.8.1 ([#85](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/85)) ([1c64fd5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1c64fd52e3d64629a6dd52c17cec5edc04fc9696))

## [1.1.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.13...v1.1.14) (2026-07-14)


### Chores

* **deps:** update dependency gitversion.tool to v6.8.2 ([#83](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/83)) ([86e1322](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/86e13223db5432544de442dd8e0e04822b2b0f44))

## [1.1.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.12...v1.1.13) (2026-07-08)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.122 ([#80](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/80)) ([7c9949c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7c9949c5d9f49b49b411218429ebce27e6e6b4a6))
* **deps:** update microsoft.codeanalysis to 5.6.0 ([#81](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/81)) ([588a339](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/588a3392da5068a2e515df025af73b9a37a5a49d))

## [1.1.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.11...v1.1.12) (2026-07-06)


### Chores

* **deps:** update dependency gitversion.tool to v6.8.1 ([#78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/78)) ([f66896a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f66896a960614f0344d59dafd9ee5dd36cb19446))

## [1.1.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.10...v1.1.11) (2026-06-30)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.117 ([#76](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/76)) ([a366d20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a366d20fc72a75d97135d8403e9752e3e31a6ff0))

## [1.1.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.9...v1.1.10) (2026-06-29)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.7.0 ([#73](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/73)) ([ae76eed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ae76eed85fb82a18441a6480a6f074b6bf54668f))
* **deps:** update dependency zeroalloc.analyzers to 1.5.0 ([#74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/74)) ([f871952](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f871952656d589662830c3a3000c380dcaf01321))

## [1.1.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.8...v1.1.9) (2026-06-26)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.114 ([#71](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/71)) ([cac9bac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/cac9bac1f936975cac099a5d0fed1184ad3cc167))

## [1.1.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.7...v1.1.8) (2026-06-24)


### Chores

* **deps:** update github actions to v7 ([#69](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/69)) ([82f6386](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/82f63860b0b768d017afc5b3e18707e7da186720))

## [1.1.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.6...v1.1.7) (2026-06-18)


### Chores

* **deps:** update microsoft.extensions ([#67](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/67)) ([3f20a1a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3f20a1a01744a396ef48a84c5317eaddb42a67e7))

## [1.1.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.5...v1.1.6) (2026-06-16)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.104 ([#64](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/64)) ([096de79](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/096de79b6a1fd38eb6a845d7a9676eb6c486b622))
* **deps:** update dotnet monorepo to v10.0.301 ([#65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/65)) ([6427715](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/6427715d03f4f6649abda0a2468076f94893e981))

## [1.1.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.4...v1.1.5) (2026-06-02)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.98 ([#62](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/62)) ([ff9e0b2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ff9e0b2bec3ef89010cf88b04e02e805fb29c51b))
* **deps:** update dependency microsoft.net.test.sdk to 18.6.0 ([#61](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/61)) ([b65c975](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b65c9750df7271d3e93b076f014bb4438ad9b39e))

## [1.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.3...v1.1.4) (2026-05-26)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.94 ([#59](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/59)) ([9864bbb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9864bbb4bdeb220a50f895a5a4f0dd441dd3b3a3))

## [1.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.2...v1.1.3) (2026-05-23)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.92 ([#57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/57)) ([8813aaa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/8813aaab09ab0ebf09f617471267236f2c3c35a0))

## [1.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.1...v1.1.2) (2026-05-19)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.300 ([#54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/54)) ([2e71d89](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2e71d8905b027b7ed1a67f63ce5c69bca8a82de2))
* **deps:** update microsoft.extensions ([#55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/55)) ([80f51bf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/80f51bf00c0a4c7cce1441b8b88fc415a9960e66))

## [1.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.1.0...v1.1.1) (2026-05-18)


### Chores

* **deps:** update dependency fluentassertions to 8.10.0 ([#51](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/51)) ([61b02a8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/61b02a85ee62e1a8b5c317107a3730fcf3122761))
* **deps:** update dependency ziggycreatures.fusioncache to 2.6.0 ([#52](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/52)) ([f199bfa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f199bfa485e83ae48a5e57536afc92e4d4976a97))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.5...v1.1.0) (2026-05-13)


### Features

* **benchmarks:** add FusionCache + raw IMemoryCache as L1 competitors ([#49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/49)) ([92e665a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/92e665a587a6071454f38fa1075143fac0d1fa58))

## [1.0.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.4...v1.0.5) (2026-05-12)


### Bug Fixes

* **readme:** absolute GitHub URLs so nuget.org links resolve ([#47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/47)) ([e0b89d2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/e0b89d225455ec34698f604722999327072443cb))

## [1.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.3...v1.0.4) (2026-05-10)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.77 ([#44](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/44)) ([8929533](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/89295333b764a245fc0c5f6737d1d90513d9472e))
* **deps:** update microsoft.extensions to v10 ([#45](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/45)) ([227e1c8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/227e1c83aebb9f2fd2e8d21f81d69097fe5a323c))

## [1.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.2...v1.0.3) (2026-05-08)


### Chores

* **deps:** update github actions ([#41](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/41)) ([4beb6f4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4beb6f46c75f8d314c89445b0a1324b38a180e75))
* **deps:** update microsoft.codeanalysis to v5 ([#42](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/42)) ([96250c1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/96250c11e135675a1b8c96ac15f0a317a8d430e4))

## [1.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.1...v1.0.2) (2026-05-07)


### CI

* add publish-from-manifest rescue workflow ([#39](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/39)) ([2dc7ef4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2dc7ef43c6de47e031c4ba3cf71fcf7393535ae6))

## [1.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v1.0.0...v1.0.1) (2026-05-06)


### CI

* **release-please:** use RELEASE_PLEASE_TOKEN to trigger downstream CI ([#38](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/38)) ([7e7d8d3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7e7d8d303a934b4fe0e0cd2f19c378c53908d48b))


### Chores

* **deps:** update dependency xunit.runner.visualstudio to v3 ([#36](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/36)) ([0c8f777](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0c8f777ca5b01016987e225f369f1d2d082159b8))
* **deps:** update microsoft.extensions ([#35](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/35)) ([c25848d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c25848d1bbf24087cdff1e5c6b0f29116dc66183))

## [1.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/compare/v0.0.1...v1.0.0) (2026-05-04)


### ⚠ BREAKING CHANGES

* **cache:** Meter name renamed from "zeroalloc.cache" to "ZeroAlloc.Cache" for ecosystem consistency with the other ZeroAlloc telemetry packages. Subscribers calling AddMeter("zeroalloc.cache") must update to AddMeter("ZeroAlloc.Cache"); they will silently stop receiving metrics otherwise (no error or warning at runtime).

  ```diff
  -services.AddOpenTelemetry().WithMetrics(m => m.AddMeter("zeroalloc.cache"));
  +services.AddOpenTelemetry().WithMetrics(m => m.AddMeter("ZeroAlloc.Cache"));
  ```

### Features

* add CacheAttribute with TtlMs, Sliding, MaxEntries, UseHybridCache ([32c97ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/32c97ed110ff8593e88b345715c3d398424a30a1))
* add generator scaffold (CacheGenerator, CacheModel, CacheWriter, CacheDiagnostics stubs) ([b54a70a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b54a70a71652d7670718e9d35d618c4c5b782ce0))
* bundle source generator into ZeroAlloc.Cache package ([1496c04](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1496c04e7d5c0cc84399baae0a1505ee59ff14c4))
* bundle source generator into ZeroAlloc.Cache package ([f353660](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f353660754e5d00a21076e4dcfcc47e10c029950))
* **cache:** emit cache.lookup span + lookup_duration_ms + rename Meter to ZeroAlloc.Cache ([#12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/12)) ([#18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/18)) ([fa1356c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/fa1356c9c02c8d1482541f882adba18d3640d836))
* **generator:** emit HybridCache proxy with static options + state tuple factory ([3afc576](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3afc576e7d7ab970dfc1467df2d77728e1951888))
* **generator:** emit IMemoryCache proxy + DI extension; lock first snapshot ([7cb5eae](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7cb5eae33310c77a11b5231d54eba40adb0f4dd4))
* **generator:** implement TryParse — build CacheModel from [Cache] interface ([db9b1a5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/db9b1a5bb497b69d9498cb1f41313ea2942e4724))
* **generator:** MaxEntries — isolated MemoryCache with SizeLimit ([ca6017c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ca6017ccdec88e522bdae703da192bb5071f9048))
* **generator:** sliding expiration + ZC0001 diagnostic for HybridCache + sliding ([fa772d2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/fa772d21bb60962efff814b383cf289e0a95a5ed))
* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/25)) ([5bace21](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5bace21072856e7057eee001388e2f290369650c))


### Bug Fixes

* the generated DI extension for `[Cache(UseHybridCache = true)]` interfaces emits `using Microsoft.Extensions.Caching.Hybrid;`, so `services.AddHybridCache()` resolves in consumers that do not import that namespace
* correct package versions, add Version/Description, suppress RS2008 in generator ([aa12efb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/aa12efbc0fce86ba0e5a479e57339f6614eef76e))
* defensive TtlMs guard, IsolatedCacheMaxEntries comment, sliding+maxentries snapshot ([c267dc4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c267dc4dd16e3a0d37257ebac5009177de14c9b6))
* explicit tuple labels and zero-param HybridCache snapshot (Task 8) ([7a07e28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7a07e28bf9c6977d99132e52d9bff39431060d2d))
* **generator:** add IsAsync to PassthroughMethodModel, ct check, error guard in RegisterSourceOutput ([8bc9dfa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/8bc9dfad2bc52b9b278c12032b7cea33afe5be9a))
* **generator:** always treat non-generic-return methods as passthrough to prevent broken emit ([a640267](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a640267cbd55b7b2ae91749f4ed3b9582291def5))
* **generator:** annotate TImpl with [DynamicallyAccessedMembers] on Add{Service}Cache (closes [#7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/7)) ([#8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/8)) ([7c49b9f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7c49b9f6a41e8e78e70cc57820a02b159afbcdc1))
* **generator:** remove unused IsAsync field from PassthroughMethodModel ([57a7523](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/57a752347d6f9273515dfc9144c786ed46527ae6))
* **generator:** TtlMs=0 config, InterfaceFqn for generics, IsAsync detection, HLQ012 pragma scope, early-exit guard ([2159673](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2159673a31c9672b17ceaf7a377c47d48e3465ed))
* ImmutableArray equality for incremental caching, ZC0003 for HybridCache on net8 ([05f1c58](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/05f1c58b29734255786f351112b3c3d230d20d3b))
* pack generator DLL under analyzers/dotnet/cs ([2a30867](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2a30867c3873fe9d104b7f2ecf255f4d4bbc055a))
* pack generator DLL under analyzers/dotnet/cs ([15e9678](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/15e9678dba7235fe94438da51ccd258de4d67839))
* pure-passthrough DI extension no longer emits spurious HybridCache dependency ([92d346e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/92d346e48e2b0a6c780977d673f9a419d01e269f))
* **release-please:** grant write permissions and use plural output name ([#33](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/33)) ([10776f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/10776f11729f3f601dddbde057487a1d16bd2733))
* **release-please:** repair broken plumbing (config, manifest, workflow) ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/29)) ([56fd67f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/56fd67fb2df99e41a2927714b391eda530179857))
* remove dead NonCtArgumentList, ZC0004 for mixed MaxEntries, fix TrimStart bug, global-ns and pure-passthrough snapshots ([ba6d44a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ba6d44ad5d306a8bb744d6c89e36455cdb69387a))
* remove LINQ from CacheWriter, combine param loops, use CT param name in lambda (Task 8) ([c47d489](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c47d489e0be4b79c778bc417bc2d6bf84fa5da73))
* **tests:** revert Single() to First() — HLQ005 prohibits Single() ([18cd265](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/18cd26533c55ea6323191fa7c171739a4fba0e08))
* **tests:** use Single() instead of First() in AttributeUsage assertion ([9ba7c6f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9ba7c6f13b2b6ec0a0dbd398c6950887af0e81e6))
* update snapshots for new using directives, improve passthrough test assertion ([9977742](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/997774279beca77d5d77c4e0d1e238922aa40062))


### Performance

* add BenchmarkDotNet project with cached-hit vs direct lookup ([#9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/9)) ([d3efddf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/d3efddfb1a4fc57271ad72b207e065372042bfdb))


### Documentation

* add GitHub Sponsors badge to README ([5c8168f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/5c8168f9124dc9ce99b1edb59fffd39f693bacf6))
* add GitHub Sponsors badge to README ([faab6cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/faab6cbc973bfeb7e7b3a38d0efef3096f770afa))
* add performance page covering cache-proxy design and benchmark ([#10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/10)) ([0c5f210](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0c5f210d6f73acb490ce65c66ccc1b81166faee8))
* fix transient vs singleton in getting-started ([0053080](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0053080b5ca20d0ff0deb0518a5f4a73d3dfef2b))
* README, getting-started, attributes, ZC0001/ZC0002 diagnostics ([627269f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/627269fd7e21540a022082559d922e99c3898546))
* **readme:** standardize 5-badge set ([c038c76](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c038c768995dddb4a09335e4b7e26892a6f02b4a))
* **readme:** standardize 5-badge set (NuGet/Build/License/AOT/Sponsors) ([a5ef920](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a5ef9209ef07cd7a6d554ea72615d1a0575d5415))


### Tests

* **generator:** lock passthrough and method-level override snapshots ([352f325](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/352f325ffcd923c1012e33c4ccd20ea7ba15b635))
* **generator:** snapshot for hybrid+isolated MaxEntries combination ([79e5ab4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/79e5ab4f135b88f37f78764f5241ad14f6076c92))
* **generator:** ZC0002 reference type key parameter diagnostic tests ([bf26757](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/bf2675742b03f8c546f02e2c19763c15e7a12b96))
* IMemoryCache proxy runtime behavior — miss, hit, key format, passthrough ([817f909](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/817f9098ae1116a0c74dd7749f27cd8717f9aa3c))


### CI

* add AOT publish smoke test (item 1 of [#5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/5)) ([#6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/6)) ([52da2af](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/52da2af71fe983ef1e15ddb223be8ccb77f4e0a2))
* add CI workflow ([8a39e9f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/8a39e9f852c23cb2c17db4e4e826bf2a0f595005))
* add release workflow ([2ef0397](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/2ef03971f73310f2971fe184e6470337e80be078))
* add release-please workflow ([4e0e0c7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4e0e0c7a9b06d3c47fd48d7964caffdaa052d6af))
* add website trigger workflow ([3cac515](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3cac5154cee6693afa9fbc2e4653a727c7c28daa))
* bump release-please-action to [@v5](https://github.com/v5) ([#30](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/30)) ([a561575](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a5615753821c2d78d75194dbb859354b4b458e21))
* **release-please:** add 'deps' to changelog-sections ([a659c7c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a659c7c04e8b4f9a252ba0f27012038d7cc7ae68))
* **release-please:** add 'deps' to changelog-sections ([de7042e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/de7042e58f6ba1b8c9c71bf18e6ff91e9a096202))
* remove auto-publish to nuget on every main push ([#28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/28)) ([1f2e051](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1f2e051081d3ebbbe733aab6b7d8c59e9ddb0cd3))


### Chores

* add commitlint config ([b9c87a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/b9c87a22671ed577f5bbc7251ec824c565e692bf))
* add GitVersion config ([e3dec62](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/e3dec62dd81f7f4d918cd7f1da9a90239eff4414))
* add gitversion tool manifest ([aaedc6e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/aaedc6ecf22b26363d9f152accd2dceb9a43e534))
* add missing NuGet package icon ([92f8f82](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/92f8f82e755c765e15400af4265c56802fc133cb))
* add MIT LICENSE ([96f7f66](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/96f7f661971d8e33b04e3535bf569e3d8175a5f8))
* add release-please config ([62ad93c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/62ad93c877d253f43001e12cd0796f60eb9a2b33))
* add release-please manifest seeded at 1.0.0 ([7c6ff6a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/7c6ff6a2b7168e387c8c800d6909612606fb69c7))
* Configure Renovate ([004def8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/004def886aac1c42eacddc7a8a78bb4d73cd2ae8))
* **deps:** update dependency benchmarkdotnet to 0.15.8 ([#21](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/21)) ([8ffc0fa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/8ffc0fa92b034e61507b97a74f94a6fcfd1a95f6))
* **deps:** update dependency dotnet-sdk to v10.0.203 ([94d7fb4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/94d7fb451b83a4749115ce0ee453e32c724cc568))
* **deps:** update dependency dotnet-sdk to v10.0.203 ([9435d6a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9435d6ae388cd5989f0fc0c32f16212ce3b13f56))
* **deps:** update dependency fluentassertions to 6.12.2 ([#2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/2)) ([0c31e43](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/0c31e43a4e547e6dac7c5c24e499cd671d2a9fb2))
* **deps:** update dependency fluentassertions to v8 ([bc05d77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/bc05d774a6076946e7b61a080e889e7a94458ca1))
* **deps:** update dependency fluentassertions to v8 ([81ce2db](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/81ce2db9117aa9da07b24c9864d9d01c73ca92f3))
* **deps:** update dependency gitversion.tool to v6.7.0 ([3c731ad](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/3c731add9c352d93027b6cdae111f99cd8c71c43))
* **deps:** update dependency gitversion.tool to v6.7.0 ([9e4744c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/9e4744c226996f82a40d3f7e7e9ba27be68b03ea))
* **deps:** update dependency meziantou.analyzer to 3.0.50 ([#3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/3)) ([95388f7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/95388f7f3626bc6426d5392cb13f867d9902965c))
* **deps:** update dependency microsoft.net.test.sdk to 17.14.1 ([4432295](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/4432295952435e61830cc1c7a14c8fa1d8175411))
* **deps:** update dependency microsoft.net.test.sdk to 17.14.1 ([42b1d3f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/42b1d3fc70e5384cfc9b20c067352c4c7c8ca1ca))
* **deps:** update dependency microsoft.net.test.sdk to v18 ([a430c7a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a430c7aa9fb55f9d50b921b80e6e07b9d85d8e6e))
* **deps:** update dependency microsoft.net.test.sdk to v18 ([ef08f7e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/ef08f7eafa06aa340454eac9f029560c85e146a6))
* **deps:** update dependency verify.xunit to 28.16.0 ([f2cbae5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/f2cbae5955a1f241a02af66154848e343648c2dc))
* **deps:** update dependency verify.xunit to 28.16.0 ([480a807](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/480a807a1e26a210b2e3b7ab72e2e8f79244f455))
* **deps:** update dependency verify.xunit to v31 ([90a39f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/90a39f0aca99255940bcad43629d65e5c0287348))
* **deps:** update dependency verify.xunit to v31 ([c779189](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/c7791893e2565f313c635274777b8aec79592f47))
* **deps:** update dependency zeroalloc.analyzers to 1.3.15 ([#26](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/26)) ([261a3e9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/261a3e96d0e6cbddd6b3e8b733182442d1744c6d))
* **deps:** update microsoft.codeanalysis ([#27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/issues/27)) ([6a07403](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/6a07403e54c915a0f98fd37d3d0197c687221ea7))
* initial ZeroAlloc.Cache project scaffold ([a48b840](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/a48b8403082e32cacca9e5e74243703f21b9163f))
* pin .NET SDK to 10.0.202 ([53ba061](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/53ba06123a777b644393d6ba93be5d7fa190e0f9))
* update renovate config to org standard ([1ab8306](https://github.com/ZeroAlloc-Net/ZeroAlloc.Cache/commit/1ab8306cb23235ecdeed9a4eabd1c47406a0747d))
