# Changelog

All notable changes to XboxFastz are documented here.

## XboxFastz v1.2.1 — Bug Fixes, Faster Discovery & Account Migration

### Fixed

- Fixed `SpeedTestViewModel` cache expiry checking `LastAccessTimeUtc` instead of `LastWriteTimeUtc` for `IP.*.txt` and `Translation.json`.
- Fixed an invalid-IP early `return` in `SpeedTestViewModel`'s no-URL fallback loop that left `IsSpeedTest` stuck on and UI buttons disabled (now uses `continue`).
- Fixed operator precedence bug in `SpeedTestViewModel` location translation (`isAkamai && App.Settings.Culture != "zh-Hans"`).
- Fixed `SpeedTestService.TestDownloadSpeedAsync` passing the outer cancellation token instead of the timeout-linked `cts.Token`, and reused the already-parsed `IPAddress`.
- Fixed `PingFastest10Async` and `EndpointSelectorService.PingFilterAsync` returning whichever IPs replied first instead of sorting reachable candidates by lowest RTT.
- Fixed `EndpointSelectorService.HttpLatencyFilterAsync` stage timeout starving the second probe (`HttpLatencyTimeout * HttpLatencyProbes`).
- Removed redundant `tcp.Dispose()` in `HttpClientHelper.MeasureHttpLatencyAsync` HTTPS failure handling.
- Removed automatic `UploadPreferredAkamaiIpsIfInChinaAsync()` calls that posted speed-test results to upstream `xbox.skydevil.xyz/Akamai/Better`.
- Removed `pxy1.skydevil.xyz` and `pxy2.skydevil.xyz` from `UpdateService.Proxies2` so updates resolve directly against GitHub.
- Updated repository, release, and documentation references from `DreamOpenS` to `qwaniot`.

### Performance

- Cached `DnsClient.LookupClient` instances in `DnsHelper` per resolver IP instead of allocating a new client on every DNS query.
- Upgraded `EndpointSelectorService.DiscoverCandidatesAsync` to query system/DoH DNS alongside public DNS resolvers (`1.1.1.1`, `8.8.8.8`, `9.9.9.9`) in parallel for broader independent candidate discovery without `IP.*.txt`.
- Changed `EndpointSelectorService.SpeedTestRankAsync` to test finalists sequentially with a 3-second read cap per probe so candidates do not compete for bandwidth.

### Release Audit Notes (`v1.1.1` & `v1.2.0`)

- Local `Release/v1.1.1/XboxFastz-windows-x64.zip` (46.15 MB) and `Release/v1.2.0/XboxFastz-windows-x64.zip` (46.16 MB) are valid ZIP archives matching the updater's expected `XboxFastz-<os>-<arch>.zip` filename and nested folder layout.
- Both `v1.1.1` and `v1.2.0` executables were built from commit `aa214d17` and predate the `v1.2.1` fixes and `qwaniot` account rename; rebuild `v1.2.1` to publish updated binaries.
- Only `windows-x64` packages are present locally; ARM64, macOS, and Linux builds listed in the README are not included in this checkout.

### Known Remaining Upstream Dependencies

- `UpdateService.Website` (`https://xbox.skydevil.xyz`) is still used by `FetchAppDownloadUrlAsync` and linked from `StoreViewModel`.
- `DnsHelper.DohProxyHost` / `DohProxyIp` (`dh1.skydevil.xyz` / `104.21.45.47`) remain referenced by `DohServerDialogViewModel` and `ResolveDomainDialogViewModel`.

## XboxFastz v1.2.0 — Smart Endpoint Discovery

### Added

- Added `EndpointSelectorService` for automatic, low-bandwidth endpoint discovery and selection that does NOT rely on the upstream-maintained `IP.*.txt` files.
- Candidates are discovered independently by DNS-resolving the bounded, hardcoded catalog of real Xbox/CDN download domains in `DnsMappingGenerator.HostRules` (e.g. `assets1.xboxlive.com`, `xvcf1.xboxlive.com`, `gst.prod.dl.playstation.net`, …). Discovered IPs are capped at 60 candidates.
- Selection uses a cheap-to-expensive funnel: ICMP reachability/latency → small HTTP latency probes (packet-loss estimation) → small 4 MB ranged speed test on the top 5 finalists → rank by measured throughput (latency as tie-breaker) → automatic selection.
- Wired the DNS-based selector into the existing "Fastest Akamai IP" auto-feature. The legacy IP-file race-based selector is no longer used as the automatic selector.

### Performance

- Cheap connectivity/latency checks run before any speed test; the speed-test stage downloads at most 4 MB per finalist instead of the 30/50 MB used by the Speed Test tab.
- Concurrent ICMP stage with a hard 3-second cap and early stop, minimizing wasted probing.
- Bandwidth is bounded (≤ ~20 MB worst case) and cancellation is preserved throughout.

### Preserved

- Existing Speed Test tab workflow and per-IP full speed test are unchanged and still use the IP files.
- The legacy `IP.*.txt` files, loaders, and related services are retained for backward compatibility; they are not deleted.
- On discovery failure the currently working endpoint is preserved and a clear failure result is returned (no silent fallback to IP-file candidates).
- Network Diagnostics from v1.1.0, XboxFastz branding, and original author attribution/donation information are preserved.

## XboxFastz v1.1.1 — Maintenance Update

### Fixed

- Verified the in-app update checker points to the XboxFastZ releases (`https://github.com/qwaniot/XboxFastZ`) instead of the original XboxDownload repository.
- Version/release checking now resolves the latest tag from XboxFastZ releases.
- The Help → Download menu and the About dialog project link continue to point to XboxFastZ.

### Preserved

- Network Diagnostics introduced in v1.1.0.
- Improved English README and XboxFastz branding/rebranding.
- Original author attribution and crypto donation information.

## XboxFastz v1.1.0 — 2026-08-21

### Development Task

Added network/download diagnostics and safe performance improvements while preserving the existing UI and networking architecture.

### Added

- Added network diagnostics for a selected download endpoint.
- Added DNS resolution, selected-IP reachability, latency, packet-loss, duration, and success/failure reporting.
- Added cancellation, clipboard copy, and text export for diagnostic results.

### Performance

- Reused one DNS resolution and one selected address for each diagnostic run.
- Reused the existing HTTP latency path and disposed each response after measurement.
- Canceled the three-attempt diagnostic operation through a linked cancellation token.

## [Unreleased]

### Added

- Added validation for downloaded IP lists before they replace local data.
- Added JSON validation for `Translation.json` updates.

### Changed

- IP updates continue to use the existing XboxFastz upstream source, proxy endpoints, and jsDelivr fallback.
- Valid update files are written through a temporary file before replacing the cached file.

### Fixed

- Fixed malformed or empty update responses replacing valid local IP data.
- Failed IP updates now retain the existing cached data and write a diagnostic message containing the affected filename.

### Documentation

- Rebranded user-facing documentation as XboxFastz while preserving XboxDownload attribution.
- Added consolidated English and Chinese documentation.
- Added contribution guidance and documented upstream attribution and license status.

## [3.0.0.65]

- Preserved the upstream XboxDownload release as the foundation for XboxFastz.
