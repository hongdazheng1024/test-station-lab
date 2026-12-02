# test-station-lab

A hands-on lab for learning test engineering with LabVIEW, C# and TestStand. The end result is a small automated test station: it measures a voltage, checks it against limits, logs the result and generates a report.

This is a personal learning project. All hardware is simulated; no physical instruments are used.

**Dates:** Dec 2, 2026 – Jan 31, 2027
**Status:** Week 0 (setup). Nothing below has been built yet.

## Deliverables

| Deliverable | Built in | Shows | Status |
| --- | --- | --- | --- |
| `LimitCheck.vi` | Weeks 1–2 | LabVIEW basics, error handling | Not started |
| C# `Measurement` class library + unit tests | Week 3 | C#, .NET, testing | Not started |
| Mini Test Station VI | Weeks 4–5 | State machine, instrument I/O, logging | Not started |
| TestStand sequence + report | Week 6 | TestStand with LabVIEW and .NET code modules | Not started |

### `LimitCheck.vi`

Takes a measured value plus low and high limits, returns Pass/Fail, and passes errors through correctly.

### C# `Measurement` library

A class library (`.dll`) with a `Measurement` class and a `CheckLimits(value, low, high)` method, unit tested with xUnit or MSTest. TestStand calls the same `.dll` in Week 6.

### Mini Test Station VI

A state machine (Init → Measure → Evaluate → Log → Shutdown) that:

- reads limits from a config file
- measures a simulated voltage
- runs `LimitCheck.vi`
- logs Pass/Fail with a timestamp to CSV
- shows a clear message when the device times out

Screenshots will be added here when it works.

### TestStand sequence

Calls `LimitCheck.vi` and the C# `CheckLimits` method as Numeric Limit steps, runs one simulated UUT (unit under test), and generates an HTML or XML report. The `.seq` file and a report screenshot will be committed.

## Roadmap

| Phase | Dates | Focus | Milestone |
| --- | --- | --- | --- |
| Week 0 | Dec 2–6 | Setup | Tools installed, repo created |
| Weeks 1–2 | Dec 7–20 | LabVIEW fundamentals | `LimitCheck.vi` |
| Week 3 (holiday, light) | Dec 21–Jan 3 | C# fundamentals | Class library and unit tests |
| Weeks 4–5 | Jan 4–17 | LabVIEW for test stations | Mini Test Station VI, by Jan 14 |
| Week 6 | Jan 18–24 | TestStand | Sequence and report |
| Week 7 | Jan 25–31 | Troubleshooting and avionics test context | Troubleshooting drills and a one-page "station down" checklist |

## Setup

### Installed versions

| Tool | macOS | Windows |
| --- | --- | --- |
| Operating system | macOS 26.6.2 (arm64) | TBD |
| LabVIEW Community Edition | 2026, 64-bit (26.3.1) | TBD; same or newer year than the Mac |
| .NET SDK | 10.0.404 | TBD |
| VS Code | 1.147.0 | – |
| C# Dev Kit extension | 3.40.215 | – |
| NI MAX, NI-VISA, NI-DAQmx | Not used on macOS | TBD |
| TestStand | Windows only | TBD |

### macOS (Weeks 1–3)

- [x] Install LabVIEW Community Edition
- [x] Install the .NET SDK and VS Code with the C# Dev Kit extension
- [ ] Create the `test-station-lab` GitHub repo
- [x] Record installed versions in this README

### Windows (by Jan 3, for Week 4 onward)

NI MAX, DAQmx simulated devices and TestStand need Windows.

- [ ] Get access to a Windows PC
- [ ] Install LabVIEW Community Edition, NI MAX, NI-VISA and NI-DAQmx
- [ ] Create a simulated DAQ device in NI MAX
- [ ] Optional: install Visual Studio Community 2022 (".NET desktop development")
- [ ] Clone this repo and confirm the Mac VIs open in Windows LabVIEW
- [ ] Start the TestStand trial in Week 6, not earlier (NI trials typically run 7 days and can be extended by 45)

## Resources

- [LabVIEW Community Edition](https://www.ni.com/en/shop/labview/select-edition/labview-community-edition.html): free for non-commercial use
- [NI TestStand free trial](https://www.ni.com/en/shop/electronic-test-instrumentation/application-software-for-electronic-test-and-instrumentation-category/what-is-teststand/free-trial.html): full Development System
- [NI TestStand resources](https://www.ni.com/en/shop/electronic-test-instrumentation/application-software-for-electronic-test-and-instrumentation-category/what-is-teststand/resources.html): first steps and tutorials
- [C# documentation on Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/): free tutorials and the C# learning path
- LabVIEW Example Finder (Help → Find Examples): working VIs to take apart
