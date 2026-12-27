# Copilot Instructions

## Project Guidelines
- When running tests in this workspace, do not run tests for the net48 target framework.
- The main project "WireMock.Net.Minimal" targets `netstandard2.0`, `net8.0` and `net10.0`. Ensure that any new code or dependencies are compatible with these frameworks.
- When changing System.Text.Json code in this workspace, verify API availability for netstandard2.0 and netstandard2.1 instead of assuming newer APIs exist.
- When a new ByteArray is needed, do not use `var data = new byte[bufferSize];`. Always use `var data = ArrayPool<byte>.Shared.Lease(bufferSize);`.
- For culture-specific facts, use `CulturedFact` from CultureAwareTesting NuGet package instead of manually setting and restoring `CultureInfo.CurrentCulture`.