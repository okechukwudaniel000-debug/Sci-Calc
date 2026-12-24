Imports Microsoft.VisualStudio.TestTools.UnitTesting

Namespace MyOwnCalculator.Tests

    <TestClass>
    Public Class ScientificExpressionEvaluatorTests

#Region "Order of Operations (BODMAS / PEMDAS)"

        <TestMethod>
        Public Sub OrderOfOperations_AdditionAndMultiplication_EvaluatesCorrectly()
            ' Multiplication before addition: 2 + 3 * 4 = 14
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("2 + 3 * 4")
            Assert.AreEqual(14.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub OrderOfOperations_SubstractionAndDivision_EvaluatesCorrectly()
            ' Division before subtraction: 20 - 10 / 2 = 15
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("20 - 10 / 2")
            Assert.AreEqual(15.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub OrderOfOperations_ComplexArithmeticMix_EvaluatesCorrectly()
            ' 10 + 20 * 3 - 50 / 2 = 10 + 60 - 25 = 45
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("10 + 20 * 3 - 50 / 2")
            Assert.AreEqual(45.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub OrderOfOperations_ParenthesesOverride_EvaluatesCorrectly()
            ' (2 + 3) * 4 = 20
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("(2 + 3) * 4")
            Assert.AreEqual(20.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub OrderOfOperations_PercentageAndFactorial_EvaluatesCorrectly()
            ' 50% = 0.5, 4! = 24 -> 4! + 50% = 24.5
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("4! + 50%")
            Assert.AreEqual(24.5, result, 0.000001)
        End Sub

#End Region

#Region "DEG vs RAD Trigonometric Calculations"

        <TestMethod>
        Public Sub Trig_Sin30_InDegrees_ReturnsHalf()
            ' sin(30°) = 0.5
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("sin(30)", AngleMode.Degrees)
            Assert.AreEqual(0.5, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Trig_CosPi_InRadians_ReturnsMinusOne()
            ' cos(π) = -1
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("cos(π)", AngleMode.Radians)
            Assert.AreEqual(-1.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Trig_Cos90_InDegrees_ReturnsZero()
            ' cos(90°) = 0
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("cos(90)", AngleMode.Degrees)
            Assert.AreEqual(0.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Trig_SinPiOver2_InRadians_ReturnsOne()
            ' sin(π / 2) = 1
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("sin(π / 2)", AngleMode.Radians)
            Assert.AreEqual(1.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Trig_Tan45_InDegrees_ReturnsOne()
            ' tan(45°) = 1
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("tan(45)", AngleMode.Degrees)
            Assert.AreEqual(1.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Trig_Tan90_InDegrees_ThrowsException()
            ' tan(90°) is undefined
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("tan(90)", AngleMode.Degrees)
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for tan(90) in degrees.")
        End Sub

#End Region

#Region "Power and Nested Parentheses Combinations"

        <TestMethod>
        Public Sub Power_RightAssociativity_Evaluates2Pow3Pow2()
            ' 2^3^2 = 2^(3^2) = 2^9 = 512
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("2^3^2")
            Assert.AreEqual(512.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub NestedParentheses_MultiplicationOfSums_EvaluatesCorrectly()
            ' (2 + 3) * (4 - 1) = 5 * 3 = 15
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("(2 + 3) * (4 - 1)")
            Assert.AreEqual(15.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub NestedParentheses_DeepNesting_EvaluatesCorrectly()
            ' ((2 + 3) * (4 - 1)) / (5 - 2) = 15 / 3 = 5
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("((2 + 3) * (4 - 1)) / (5 - 2)")
            Assert.AreEqual(5.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Power_WithParentheses_EvaluatesCorrectly()
            ' (2^3)^2 = 8^2 = 64
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("(2^3)^2")
            Assert.AreEqual(64.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub ScientificFunctions_CombinedWithPowersAndBrackets_EvaluatesCorrectly()
            ' sqrt((3^2) + (4^2)) = sqrt(9 + 16) = sqrt(25) = 5
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("sqrt((3^2) + (4^2))")
            Assert.AreEqual(5.0, result, 0.000001)
        End Sub

#End Region

#Region "Boundary and Error Checks"

        <TestMethod>
        Public Sub DivisionByZero_ThrowsDivideByZeroException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("10 / 0")
            Catch ex As DivideByZeroException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected DivideByZeroException for division by 0.")
        End Sub

        <TestMethod>
        Public Sub NegativeSquareRoot_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("sqrt(-4)")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for sqrt(-4).")
        End Sub

        <TestMethod>
        Public Sub NonPositiveLogarithm_LogZero_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("log(0)")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for log(0).")
        End Sub

        <TestMethod>
        Public Sub NonPositiveLogarithm_LnNegative_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("ln(-1)")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for ln(-1).")
        End Sub

        <TestMethod>
        Public Sub NegativeBaseFractionalExponent_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("(-4)^0.5")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for (-4)^0.5.")
        End Sub

        <TestMethod>
        Public Sub ZeroToNegativePower_ThrowsDivideByZeroException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("0^(-1)")
            Catch ex As DivideByZeroException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected DivideByZeroException for 0^(-1).")
        End Sub

        <TestMethod>
        Public Sub Factorial_Negative_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("(-4)!")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for (-4)!.")
        End Sub

        <TestMethod>
        Public Sub Factorial_NonInteger_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("2.5!")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for 2.5!.")
        End Sub

        <TestMethod>
        Public Sub Factorial_Overflow_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("171!")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for 171!.")
        End Sub

        <TestMethod>
        Public Sub EmptyExpression_ThrowsArgumentException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("   ")
            Catch ex As ArgumentException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected ArgumentException for empty/whitespace expression.")
        End Sub

        <TestMethod>
        Public Sub UnclosedParenthesis_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("(2 + 3")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for unclosed parenthesis.")
        End Sub

        <TestMethod>
        Public Sub TrailingOperator_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("2 +")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for trailing operator.")
        End Sub

        <TestMethod>
        Public Sub UnknownFunction_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("foo(5)")
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for unknown function.")
        End Sub

#End Region

#Region "Unary Minus & Exponentiation Precedence"

        <TestMethod>
        Public Sub UnaryMinus_LowerPrecedenceThanPower_ReturnsNegativeFour()
            ' -2^2 = -(2^2) = -4
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("-2^2")
            Assert.AreEqual(-4.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub UnaryMinus_ParenthesizedBaseWithPower_ReturnsPositiveFour()
            ' (-2)^2 = 4
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("(-2)^2")
            Assert.AreEqual(4.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub UnaryMinus_WithFractionalExponent_ReturnsNegativeTwo()
            ' -4^0.5 = -(4^0.5) = -2
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("-4^0.5")
            Assert.AreEqual(-2.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Power_WithNegativeExponent_EvaluatesCorrectly()
            ' 2^-3 = 0.125
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("2^-3")
            Assert.AreEqual(0.125, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub UnaryMinus_WithRightAssociativePowers_EvaluatesCorrectly()
            ' -2^3^2 = -(2^(3^2)) = -512
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("-2^3^2")
            Assert.AreEqual(-512.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Power_WithFactorialExponent_EvaluatesCorrectly()
            ' 2^3! = 2^(3!) = 2^6 = 64
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("2^3!")
            Assert.AreEqual(64.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub UnaryMinus_WithFactorial_EvaluatesCorrectly()
            ' -4! = -(4!) = -24
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("-4!")
            Assert.AreEqual(-24.0, result, 0.000001)
        End Sub

#End Region

#Region "Inverse Trigonometric Functions"

        <TestMethod>
        Public Sub InverseTrig_AsinHalf_InDegrees_Returns30()
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("asin(0.5)", AngleMode.Degrees)
            Assert.AreEqual(30.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub InverseTrig_AcosHalf_InDegrees_Returns60()
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("acos(0.5)", AngleMode.Degrees)
            Assert.AreEqual(60.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub InverseTrig_AtanOne_InDegrees_Returns45()
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("atan(1)", AngleMode.Degrees)
            Assert.AreEqual(45.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub InverseTrig_AsinOne_InRadians_ReturnsPiOver2()
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("asin(1)", AngleMode.Radians)
            Assert.AreEqual(Math.PI / 2.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub InverseTrig_AsinOutOfDomain_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("asin(2)", AngleMode.Degrees)
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for asin(2).")
        End Sub

        <TestMethod>
        Public Sub InverseTrig_AcosOutOfDomain_ThrowsInvalidOperationException()
            Dim thrown As Boolean = False
            Try
                ScientificExpressionEvaluator.Evaluate("acos(-2)", AngleMode.Degrees)
            Catch ex As InvalidOperationException
                thrown = True
            End Try
            Assert.IsTrue(thrown, "Expected InvalidOperationException for acos(-2).")
        End Sub

#End Region

#Region "Factorial, Percentage, and Scientific Notation"

        <TestMethod>
        Public Sub Factorial_Zero_ReturnsOne()
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("0!")
            Assert.AreEqual(1.0, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub Percentage_Chained_EvaluatesCorrectly()
            ' 50%% = 0.005
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("50%%")
            Assert.AreEqual(0.005, result, 0.000001)
        End Sub

        <TestMethod>
        Public Sub ScientificNotation_LowercaseNegativeExponent_EvaluatesCorrectly()
            ' 1e-5 * 2 = 0.00002
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("1e-5 * 2")
            Assert.AreEqual(0.00002, result, 0.00000001)
        End Sub

        <TestMethod>
        Public Sub ScientificNotation_UppercasePositiveExponent_EvaluatesCorrectly()
            ' 2.5E+3 = 2500
            Dim result As Double = ScientificExpressionEvaluator.Evaluate("2.5E+3")
            Assert.AreEqual(2500.0, result, 0.000001)
        End Sub

#End Region

    End Class

End Namespace
