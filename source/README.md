# Source code

| Folder | What it is |
|---|---|
| `addon` | The add-on that shows the HD art. `ddraw.il` becomes `ddraw.dll`, which the game loads; it hands over to `bof4hd.dll` (`bof4hd.cs`: the HD art, `smooth.cs`: smoother motion and game speed), which passes everything on to GOG's own file, renamed `ddraw_gog.dll`. |
| `installer` | The installer. |
| `packing` | Python scripts that make the download files and the updates. |

## Build

Run `build.bat`. The results are in `source\out`. It needs nothing but Windows with .NET Framework 4.

The HD art itself is in the Part files on the [release page](../../../releases/latest).
