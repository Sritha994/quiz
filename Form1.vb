Imports System.IO
Imports System.Runtime.Remoting.Channels
Public Class Form1
    Dim questions As New List(Of String)
    Dim optionsA As New List(Of String)
    Dim optionsB As New List(Of String)
    Dim optionsC As New List(Of String)
    Dim answers As New List(Of String)
    Dim order As New List(Of String)
    Dim currentIndex As Integer = 0
    Dim score As Integer = 0
    Dim timerCount As Integer = 10
    Dim rand As New Random()
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Hide quiz parts intially
        lb1Question.Visible = False
        optA.Visible = False
        optB.Visible = False
        optC.Visible = False
        btnNext.Visible = False
        lb1Timer.Visible = False
        lb1Score.Visible = False
    End Sub
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        If txtPlayer.Text.Trim() = "" Then
            MessageBox.Show("Enter your Name")
            Exit Sub
        End If
        'Load questions
        LoadQuestions()
        'Randomize order
        For i As Integer = 0 To questions.Count - 1
            order.Add(i)

        Next
        order = order.OrderBy(Function(x) rand.Next()).ToList()
        'show quiz
        lb1Player.Visible = False
        txtPlayer.Visible = False
        btnStart.Visible = False
        lb1Question.Visible = True
        optA.Visible = True
        optB.Visible = True
        optC.Visible = True
        btnNext.Visible = True
        lb1Score.Visible = True
        lb1Timer.Visible = True
        ShowQuestions()
        Timer1.Start()
    End Sub

    Private Sub ShowQuestions()
        If currentIndex < order.Count Then
            Dim qIndex As Integer = order(currentIndex)
            lb1Question.Text = questions(qIndex)
            optA.Text = optionsA(qIndex)
            optB.Text = optionsB(qIndex)
            optC.Text = optionsC(qIndex)
            optA.Checked = False
            optB.Checked = False
            optC.Checked = False
            timerCount = 10
            lb1Timer.Text = "Time left:" & timerCount
        Else
            EndQuiz()
        End If
    End Sub

    Private Sub LoadQuestions()
        questions.Add("What is the Formula of Water?")
        optionsA.Add("SO2") : optionsB.Add("H2O") : optionsC.Add("HO") : answers.Add("B")
        questions.Add("What is symbol of Iron?")
        optionsA.Add("Fe") : optionsB.Add("Ir") : optionsC.Add("In") : answers.Add("A")
        questions.Add("What is the Formula of TableSalt?")
        optionsA.Add("KCl") : optionsB.Add("HCl") : optionsC.Add("NaCl") : answers.Add("C")
        questions.Add("Which metal symbol is Cu?")
        optionsA.Add("Copper") : optionsB.Add("Carbon") : optionsC.Add("Calcium") : answers.Add("A")
        questions.Add("What is the Symbol of Gold?")
        optionsA.Add("Go") : optionsB.Add("Au") : optionsC.Add("Ag") : answers.Add("B")
    End Sub

    Private Sub lb1Player_Click(sender As Object, e As EventArgs) Handles lb1Player.Click

    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        CheckAnswer()
        NextQuestion()
    End Sub
    Private Sub CheckAnswer()
        Dim qIndex As Integer = order(currentIndex)
        Dim userIns As String = ""
        If optA.Checked Then userIns = "A"
        If optB.Checked Then userIns = "B"
        If optC.Checked Then userIns = "C"
        If userIns = answers(qIndex) Then
            score += 1
            lb1Score.Text = "Score:" & score

        End If
    End Sub
    Private Sub NextQuestion()
        currentIndex += 1
        If currentIndex < order.Count Then
            ShowQuestions()
        Else
            EndQuiz()
        End If
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        timerCount -= 1
        lb1Timer.Text = "Time Left:" & timerCount
        If timerCount = 0 Then
            Timer1.Stop()
            MessageBox.Show("Time's up")
            NextQuestion()
            Timer1.Start()
        End If
    End Sub
    Private Sub EndQuiz()
        Timer1.Stop()
        MessageBox.Show("Quiz Finished" & vbCrLf & "Score:" & score & "/" & questions.Count)
        SaveResult()
        Me.Close()
    End Sub
    Private Sub SaveResult()
        Dim filePath As String = "quiz_results.txt"
        Dim line As String = txtPlayer.Text & "-Score:" & score & "?" & questions.Count & "(" & DateTime.Now & ")"
        File.AppendAllText(filePath, line & Environment.NewLine)

    End Sub





End Class
