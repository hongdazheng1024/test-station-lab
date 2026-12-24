# Mini Test Station (LabVIEW)

A small LabVIEW test station built as a personal learning project. It takes **N** measurements, checks each one against low/high limits with `LimitCheck.vi`, and shuts down cleanly when done. It uses simulated values. No real hardware is involved.

**Status:** Session 1 of the Weeks 4–5 milestone, the state machine skeleton, is complete. DAQmx input, INI config limits, CSV logging and error handling are next (see [Roadmap](#roadmap)).

## Environment

| | |
|---|---|
| LabVIEW | 2026 Q3 Community Edition (64-bit), Windows 11 |
| Drivers | NI-DAQmx, NI-VISA, NI MAX (simulated DAQ device) |
| Earlier VIs | `LimitCheck.vi` was built on macOS (LabVIEW Community) and opens unchanged on Windows |

## Files

| File | Purpose |
|---|---|
| `MiniStation.lvproj` | LabVIEW project |
| `MiniStation.vi` | Top-level VI: the state machine |
| `StationState.ctl` | Type-def enum of the station states |
| `LimitCheck.vi` | SubVI: Pass / Invalid Limits for a value against low/high limits, with error in/out |

## How it works

`MiniStation.vi` is a **state machine**: a While loop with a Case structure driven by the `StationState` enum.

```
Init → Measure → Evaluate → Log ─┬─ count < N → Measure
                                 └─ count ≥ N → Shutdown → stop
Error → Shutdown
```

| State | What it does | Next state |
|---|---|---|
| **Init** | Starts the run (count = 0) | Measure |
| **Measure** | Generates a simulated value: `Random (0–1) × 10` | Evaluate |
| **Evaluate** | Calls `LimitCheck.vi` with limits 5–10 | Log |
| **Log** | Increments the sample count | `count ≥ N` ? Shutdown : Measure |
| **Shutdown** | Stops the loop. Cleanup goes here later | (loop stops) |
| **Error** | Placeholder for error handling | Shutdown |

### Design choices

- **Type-def enum for the states.** Every state constant is linked to `StationState.ctl`, so adding a state updates every copy.
- **No Default case.** Every enum value has its own case, so if a state is added and its case is forgotten, the VI won't run until it's handled.
- **Three shift registers** carry data between iterations, because each iteration runs only one state:
  - **State:** each case wires the next state, so each state decides where the machine goes next.
  - **Sample count:** incremented only in Log, once per sample.
  - **Measured value:** written in Measure, read in Evaluate on the next iteration, passed through unchanged everywhere else.
- **One exit path.** Only Shutdown stops the loop, so cleanup (closing instruments and files) will always run, whether the run ends normally or from Error.
- **Next state uses Select in Log**, like a ternary: `count + 1 ≥ N ? Shutdown : Measure`.

## Test run

Run with `Samples (N) = 3` and Highlight Execution on. One sample takes three iterations (Measure, Evaluate, Log), so the full run is:

| Iteration | 0 | 1–3 | 4–6 | 7–9 | 10 |
|---|---|---|---|---|---|
| State | Init | Measure → Evaluate → Log | Measure → Evaluate → Log | Measure → Evaluate → Log | Shutdown |
| Sample count after | 0 | 1 | 2 | 3 | 3 (stop) |

### Mid-run: Evaluate

The measured value **8.30** is between 5 and 10, so **Pass** is on. The probe values on the wires show the value passing from the shift register into `LimitCheck.vi`.

![Block diagram paused in the Evaluate state](images/run-evaluate-diagram.png)

![Front panel during Evaluate: value 8.30, Pass on](images/run-evaluate-panel.png)

### End of run: Shutdown

The run ends in **Shutdown** with **Sample Count = 3**. The last value, **2.28**, is below the low limit of 5, so **Pass** is off for that sample.

![Block diagram in the Shutdown state, stop wired True](images/run-shutdown-diagram.png)

![Front panel after the run: Sample Count 3, State Shutdown](images/run-shutdown-panel.png)

### Case details

**Evaluate:** `LimitCheck.vi` with limits 5 (low) and 10 (high); the measured value passes through to the shift register.

![Evaluate case](images/case-evaluate.png)

**Log:** count + 1, `≥ N` comparison, and Select choosing Shutdown or Measure.

![Log case](images/case-log.png)

## Roadmap

- [x] **Session 1:** state machine skeleton
- [ ] **Session 2:** replace the random value with a voltage read from a simulated DAQmx device
- [ ] **Session 3:** read limits from an INI config file
- [ ] **Session 4:** log each sample (value, pass/fail, timestamp) to CSV, using a `SampleResult` type-def cluster
- [ ] **Session 5:** route errors to the Error state and show a clear message on timeout
- [ ] **Session 6:** VISA instrument control against a simulated SCPI instrument
- [ ] **Session 7:** milestone review and final screenshots
