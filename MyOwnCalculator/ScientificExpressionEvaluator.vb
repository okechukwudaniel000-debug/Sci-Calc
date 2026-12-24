Imports System.Globalization

''' <summary>
''' Specifies the angle mode for trigonometric functions.
''' </summary>
Public Enum AngleMode
    Degrees
    Radians
End Enum

''' <summary>
''' High-precision, recursive-descent scientific mathematical expression evaluator.
''' Supports standard arithmetic, parentheses, exponentiation (^), unary operators,
''' functions (sin, cos, tan, asin, acos, atan, sqrt, log10, ln), and constants (pi, e).
''' Also supports selectable AngleMode (Degrees or Radians).
''' </summary>
Public Class ScientificExpressionEvaluator

    Private ReadOnly _expression As String
    Private _pos As Integer = 0
    Private _currentChar As Char = ControlChars.NullChar
    Private ReadOnly _angleMode As AngleMode

    Public Sub New(expression As String, Optional mode As AngleMode = AngleMode.Degrees)
        If String.IsNullOrWhiteSpace(expression) Then
            Throw New ArgumentException("Expression cannot be empty.")
        End If
        _angleMode = mode
        ' Remove whitespace and standardize decimal separator
        _expression = expression.Replace(" ", "").Replace(ControlChars.Tab, "").Replace("×", "*").Replace("÷", "/").Replace("−", "-")
        If _expression.Length > 0 Then
            _currentChar = _expression(0)
        End If
    End Sub

    Public Shared Function Evaluate(expression As String, Optional mode As AngleMode = AngleMode.Degrees) As Double
        Dim evaluator As New ScientificExpressionEvaluator(expression, mode)
        Dim result As Double = evaluator.ParseExpression()
        If evaluator._pos < evaluator._expression.Length Then
            Throw New InvalidOperationException($"Unexpected character: '{evaluator._currentChar}' at position {evaluator._pos}")
        End If
        Return result
    End Function

    Private Sub Advance()
        _pos += 1
        If _pos < _expression.Length Then
            _currentChar = _expression(_pos)
        Else
            _currentChar = ControlChars.NullChar
        End If
    End Sub

    ''' <summary>
    ''' Handles addition and subtraction: + and -
    ''' </summary>
    Private Function ParseExpression() As Double
        Dim result As Double = ParseTerm()

        While _currentChar = "+"c OrElse _currentChar = "-"c
            Dim op As Char = _currentChar
            Advance()
            Dim term As Double = ParseTerm()
            If op = "+"c Then
                result += term
            Else
                result -= term
            End If
        End While

        Return result
    End Function

    ''' <summary>
    ''' Handles multiplication and division: * and /
    ''' </summary>
    Private Function ParseTerm() As Double
        Dim result As Double = ParseUnary()

        While _currentChar = "*"c OrElse _currentChar = "/"c
            Dim op As Char = _currentChar
            Advance()
            Dim factor As Double = ParseUnary()
            If op = "*"c Then
                result *= factor
            Else
                If Math.Abs(factor) < 1E-15 Then
                    Throw New DivideByZeroException("Cannot divide by zero")
                End If
                result /= factor
            End If
        End While

        Return result
    End Function

    ''' <summary>
    ''' Handles unary plus and minus: +x, -x (lower precedence than exponentiation, e.g., -2^2 = -4)
    ''' </summary>
    Private Function ParseUnary() As Double
        If _currentChar = "+"c Then
            Advance()
            Return ParseUnary()
        ElseIf _currentChar = "-"c Then
            Advance()
            Return -ParseUnary()
        End If

        Return ParseFactor()
    End Function

    ''' <summary>
    ''' Handles exponentiation (right-associative): ^
    ''' </summary>
    Private Function ParseFactor() As Double
        Dim result As Double = ParsePostfix()

        If _currentChar = "^"c Then
            Advance()
            Dim exponent As Double = ParseUnary() ' Right-associative; allows negative exponents like 2^-3

            ' Catch division by zero through negative powers (e.g., 0^(-1))
            If result = 0.0 AndAlso exponent < 0 Then
                Throw New DivideByZeroException("Cannot divide by zero")
            End If

            ' Catch non-real roots (e.g., negative base raised to fractional exponent)
            If result < 0 AndAlso Math.Floor(exponent) <> exponent Then
                Throw New InvalidOperationException("Invalid operation: Complex result")
            End If

            result = Math.Pow(result, exponent)
            If Double.IsNaN(result) OrElse Double.IsInfinity(result) Then
                Throw New InvalidOperationException("Invalid power operation")
            End If
        End If

        Return result
    End Function

    ''' <summary>
    ''' Handles postfix operators like factorial (!) and percentage (%)
    ''' </summary>
    Private Function ParsePostfix() As Double
        Dim result As Double = ParsePrimary()

        While _currentChar = "!"c OrElse _currentChar = "%"c
            If _currentChar = "!"c Then
                Advance()
                ' Factorial
                If result < 0 OrElse Math.Floor(result) <> result OrElse result > 170 Then
                    Throw New InvalidOperationException("Invalid factorial value.")
                End If
                result = Factorial(CInt(result))
            ElseIf _currentChar = "%"c Then
                Advance()
                result = result / 100.0
            End If
        End While

        Return result
    End Function

    Private Shared Function Factorial(n As Integer) As Double
        If n <= 1 Then Return 1.0
        Dim fact As Double = 1.0
        For i As Integer = 2 To n
            fact *= i
        Next
        Return fact
    End Function

    ''' <summary>
    ''' Handles numbers, parentheses, functions (sin, cos, tan, sqrt, log10, ln), and constants (pi, e).
    ''' </summary>
    Private Function ParsePrimary() As Double
        ' Parentheses
        If _currentChar = "("c Then
            Advance()
            Dim result As Double = ParseExpression()
            If _currentChar <> ")"c Then
                Throw New InvalidOperationException("Missing closing parenthesis.")
            End If
            Advance()
            Return result
        End If

        ' Numbers
        If Char.IsDigit(_currentChar) OrElse _currentChar = "."c Then
            Return ParseNumber()
        End If

        ' Identifiers (Functions or Constants)
        If Char.IsLetter(_currentChar) Then
            Dim identifier As String = ParseIdentifier().ToLowerInvariant()

            ' Check Constants
            If identifier = "pi" OrElse identifier = "π" Then
                Return Math.PI
            ElseIf identifier = "e" Then
                Return Math.E
            End If

            ' Functions must be followed by (
            If _currentChar <> "("c Then
                Throw New InvalidOperationException($"Function '{identifier}' must be followed by '('.")
            End If
            Advance() ' Skip '('

            Dim argument As Double = ParseExpression()

            If _currentChar <> ")"c Then
                Throw New InvalidOperationException($"Missing closing parenthesis for function '{identifier}'.")
            End If
            Advance() ' Skip ')'

            Select Case identifier
                Case "sin"
                    Dim radAngle As Double = ToRadians(argument)
                    ' Clean known zero points in degrees (sin(180) = 0)
                    If _angleMode = AngleMode.Degrees AndAlso (argument Mod 180 = 0) Then
                        Return 0.0
                    End If
                    Return Math.Sin(radAngle)

                Case "cos"
                    Dim radAngle As Double = ToRadians(argument)
                    ' Clean known zero points in degrees (cos(90) = 0, cos(270) = 0)
                    If _angleMode = AngleMode.Degrees AndAlso (Math.Abs(argument Mod 180) = 90) Then
                        Return 0.0
                    End If
                    Return Math.Cos(radAngle)

                Case "tan"
                    ' Tan undefined at 90 + k*180 in degrees or pi/2 + k*pi in radians
                    If _angleMode = AngleMode.Degrees Then
                        Dim normDeg As Double = Math.Abs(argument) Mod 180.0
                        If Math.Abs(normDeg - 90.0) < 1E-10 Then
                            Throw New InvalidOperationException("Undefined: tan(90°)")
                        End If
                        If normDeg < 1E-10 OrElse Math.Abs(normDeg - 180.0) < 1E-10 Then
                            Return 0.0
                        End If
                        Return Math.Tan(ToRadians(argument))
                    Else
                        Dim cosVal As Double = Math.Cos(argument)
                        If Math.Abs(cosVal) < 1E-15 Then
                            Throw New InvalidOperationException("Undefined: tan is undefined")
                        End If
                        Return Math.Tan(argument)
                    End If

                Case "asin"
                    If argument < -1.0 OrElse argument > 1.0 Then
                        Throw New InvalidOperationException("Domain error: asin argument must be between -1 and 1")
                    End If
                    Dim radResult As Double = Math.Asin(argument)
                    Return FromRadians(radResult)

                Case "acos"
                    If argument < -1.0 OrElse argument > 1.0 Then
                        Throw New InvalidOperationException("Domain error: acos argument must be between -1 and 1")
                    End If
                    Dim radResult As Double = Math.Acos(argument)
                    Return FromRadians(radResult)

                Case "atan"
                    Dim radResult As Double = Math.Atan(argument)
                    Return FromRadians(radResult)

                Case "sqrt"
                    If argument < 0 Then
                        Throw New InvalidOperationException("Cannot calculate square root of a negative number")
                    End If
                    Return Math.Sqrt(argument)

                Case "log10", "log"
                    If argument <= 0 Then
                        Throw New InvalidOperationException("Cannot calculate log of non-positive number")
                    End If
                    Return Math.Log10(argument)

                Case "ln"
                    If argument <= 0 Then
                        Throw New InvalidOperationException("Cannot calculate ln of non-positive number")
                    End If
                    Return Math.Log(argument)

                Case Else
                    Throw New InvalidOperationException($"Unknown function: {identifier}")
            End Select
        End If

        Throw New InvalidOperationException($"Unexpected character: '{_currentChar}'")
    End Function

    Private Function ToRadians(angle As Double) As Double
        If _angleMode = AngleMode.Degrees Then
            Return angle * (Math.PI / 180.0)
        End If
        Return angle
    End Function

    Private Function FromRadians(radians As Double) As Double
        If _angleMode = AngleMode.Degrees Then
            Return radians * (180.0 / Math.PI)
        End If
        Return radians
    End Function

    Private Function ParseNumber() As Double
        Dim startPos As Integer = _pos
        Dim hasDecimal As Boolean = False

        While _pos < _expression.Length AndAlso (Char.IsDigit(_currentChar) OrElse (_currentChar = "."c AndAlso Not hasDecimal))
            If _currentChar = "."c Then
                hasDecimal = True
            End If
            Advance()
        End While

        ' Handle scientific notation in numbers (e.g., 1e-5 or 2.5E+3) if produced by previous calculation
        If (_currentChar = "e"c OrElse _currentChar = "E"c) AndAlso _pos + 1 < _expression.Length Then
            Dim nextChar As Char = _expression(_pos + 1)
            If Char.IsDigit(nextChar) OrElse nextChar = "+"c OrElse nextChar = "-"c Then
                Advance() ' skip 'e'
                If _currentChar = "+"c OrElse _currentChar = "-"c Then
                    Advance()
                End If
                While _pos < _expression.Length AndAlso Char.IsDigit(_currentChar)
                    Advance()
                End While
            End If
        End If

        Dim numStr As String = _expression.Substring(startPos, _pos - startPos)
        Dim val As Double
        If Double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, val) Then
            Return val
        End If

        Throw New InvalidOperationException($"Invalid number format: '{numStr}'")
    End Function

    Private Function ParseIdentifier() As String
        Dim startPos As Integer = _pos
        While _pos < _expression.Length AndAlso (Char.IsLetterOrDigit(_currentChar) OrElse _currentChar = "π"c)
            Advance()
        End While
        Return _expression.Substring(startPos, _pos - startPos)
    End Function

End Class
