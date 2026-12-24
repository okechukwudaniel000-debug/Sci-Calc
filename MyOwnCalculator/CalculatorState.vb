Imports System.IO
Imports System.Text.Json

''' <summary>
''' Persists calculator state (angle mode and recent calculation history) in %AppData%\MyOwnCalculator\state.json.
''' </summary>
Public Class CalculatorState

    Private Const MaxHistoryItems As Integer = 100

    Public Property AngleMode As String = "Degrees"
    Public Property History As List(Of HistoryEntry) = New List(Of HistoryEntry)()

    Public Class HistoryEntry
        Public Property Expression As String = String.Empty
        Public Property Result As String = String.Empty
    End Class

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions() With {
        .WriteIndented = True
    }

    Private Shared Function GetStateFilePath() As String
        Dim appDataDir As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        Return Path.Combine(appDataDir, "MyOwnCalculator", "state.json")
    End Function

    ''' <summary>
    ''' Loads persisted state from disk, returning defaults if the file is missing or unreadable.
    ''' </summary>
    Public Shared Function Load() As CalculatorState
        Try
            Dim filePath As String = GetStateFilePath()
            If Not File.Exists(filePath) Then
                Return New CalculatorState()
            End If

            Dim json As String = File.ReadAllText(filePath)
            Dim state As CalculatorState = JsonSerializer.Deserialize(Of CalculatorState)(json)
            If state Is Nothing Then
                Return New CalculatorState()
            End If
            If state.History Is Nothing Then
                state.History = New List(Of HistoryEntry)()
            End If
            Return state
        Catch
            Return New CalculatorState()
        End Try
    End Function

    ''' <summary>
    ''' Saves calculator state to disk, silently ignoring I/O errors so closing never fails.
    ''' </summary>
    Public Shared Sub Save(mode As AngleMode, historyItems As IEnumerable(Of HistoryEntry))
        Try
            Dim filePath As String = GetStateFilePath()
            Dim dir As String = Path.GetDirectoryName(filePath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            Dim state As New CalculatorState() With {
                .AngleMode = mode.ToString(),
                .History = If(historyItems, Enumerable.Empty(Of HistoryEntry)()).Take(MaxHistoryItems).ToList()
            }

            Dim json As String = JsonSerializer.Serialize(state, JsonOptions)
            File.WriteAllText(filePath, json)
        Catch
            ' Ignore persistence errors to keep shutdown smooth
        End Try
    End Sub

End Class
