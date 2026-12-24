# MyOwnCalculator

A Windows Forms Scientific Calculator built with VB.NET on **.NET 10** (`net10.0-windows`).

## Features

- **Standard Arithmetic:** `+`, `−`, `×`, `÷`, decimals, parentheses (auto-closes missing closing brackets on `=`), percentage (`%`), and factorial (`n!`).
- **Scientific Functions:** `sin`, `cos`, `tan` (plus **`2nd`** toggle for `asin`, `acos`, `atan`), `sqrt`, `x²`, `x³`, `x^y`, `1/x`, `e^x`, `log` (base 10), and `ln` (natural log), with constants `π` and `e`.
- **Angle Mode:** Toggle between **Degrees (`DEG`)** and **Radians (`RAD`)** with visual mode indicator (persisted across restarts).
- **Recursive-Descent Expression Evaluator:** `ScientificExpressionEvaluator` supports standard operator precedence (including unary minus lower than exponentiation, e.g. `-2^2 = -4`, right-associative `^`, scientific notation like `1e-5` / `2.5E+3`, and inverse trig `asin`, `acos`, `atan`).
- **Memory Registers:** `MC`, `MR`, `M+`, `M-` with active memory indicator.
- **Calculation History:** Collapsible owner-drawn history drawer persisted in `%AppData%\MyOwnCalculator\state.json`; click any past entry to re-insert its result.
- **Error Handling:** Clear inline messages for division by zero, negative square roots, non-positive logarithms, undefined `tan(90°)`, complex fractional powers of negative bases, mismatched parentheses, and invalid factorials.

## Keyboard Shortcuts

| Key | Action |
| --- | --- |
| `0`–`9`, `.`, `,` | Digits and decimal separator |
| `+`, `-`, `*` / `x`, `/` | Basic operators |
| `(` `)` `%` `^` `!` | Parentheses, percent, power, factorial |
| `s` / `c` / `t` | `sin(` / `cos(` / `tan(` |
| `l` / `n` / `r` | `log(` / `ln(` / `sqrt(` |
| `p` / `e` | Constants `π` / `e` |
| `Enter` / `=` | Evaluate |
| `Backspace` | Delete last character or function token |
| `Esc` / `Delete` | Clear (`AC`) |
| `Ctrl+C` / `Ctrl+V` | Copy result / Paste expression (handles US thousands commas & decimal commas) |
| `Ctrl+D` | Toggle `DEG` / `RAD` |
| `Ctrl+I` | Toggle `2nd` (inverse trig: `asin`, `acos`, `atan`) |
| `Ctrl+H` | Toggle History drawer |

## Project Structure

```text
MyOwnCalculatorSolution1.slnx
├── .github/workflows/ci.yml               # GitHub Actions CI (Windows, .NET 10)
├── MyOwnCalculator/                       # WinForms VB.NET application
│   ├── Form1.vb                           # Main UI logic, keyboard shortcuts, history, memory
│   ├── Form1.Designer.vb                  # WinForms layout and controls
│   ├── CalculatorState.vb                 # JSON persistence for angle mode & history
│   └── ScientificExpressionEvaluator.vb   # Recursive-descent expression parser & evaluator
└── MyOwnCalculator.Tests/                 # MSTest VB.NET unit test suite
    └── ScientificExpressionEvaluatorTests.vb
```

## Build & Test

Requires the **.NET 10 SDK** on Windows (or Visual Studio with .NET desktop development).

```powershell
# Build the solution
dotnet build MyOwnCalculatorSolution1.slnx

# Run unit tests
dotnet test MyOwnCalculatorSolution1.slnx
```
