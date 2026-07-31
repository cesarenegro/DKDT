# Known Limitations

## Current State

- The current implementation is functional but not yet fully aligned with every V1 requirement.
- The widget has not been manually validated from this task for click-through, Alt+Tab absence, tray behaviour, sleep/resume, and monitor hot-plug scenarios.
- Mixed-DPI positioning logic needs live validation on a multi-monitor setup.
- WorkerW hosting exists only as a best-effort fallback path and is not enabled as a validated production default.
- The settings window implements the main V1 categories but does not yet expose every format preset and appearance control listed in the specification.
- The installer executable has been generated, but install/uninstall behavior has not been manually validated from this task.
