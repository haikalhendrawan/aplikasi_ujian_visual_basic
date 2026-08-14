
Public Class Form1

    Private Class Question

        Public Property Text As String
        Public Property A As String
        Public Property B As String
        Public Property C As String
        Public Property D As String
        Public Property CorrectAnswer As String

        Public Sub New(
            text As String,
            a As String,
            b As String,
            c As String,
            d As String,
            correctAnswer As String
        )

            Me.Text = text
            Me.A = a
            Me.B = b
            Me.C = c
            Me.D = d
            Me.CorrectAnswer = correctAnswer

        End Sub

    End Class

    Private Questions() As Question = {
        New Question(
            "Apa ibu kota Indonesia?",
            "Bandung",
            "Jakarta",
            "Surabaya",
            "Medan",
            "B"
        ),
        New Question(
            "Berapakah hasil dari 12 × 5?",
            "50",
            "55",
            "60",
            "65",
            "C"
        ),
        New Question(
            "Planet manakah yang dikenal sebagai Planet Merah?",
            "Mars",
            "Venus",
            "Jupiter",
            "Saturnus",
            "A"
        ),
        New Question(
            "Manakah yang merupakan bahasa pemrograman?",
            "HTML",
            "CSS",
            "Photoshop",
            "Python",
            "D"
        ),
        New Question(
            "Berapakah hasil dari 100 ÷ 4?",
            "20",
            "25",
            "30",
            "40",
            "B"
        )
    }

    'variabel utama
    Private ReadOnly TOTAL_QUESTIONS As Integer = Questions.Length
    Private currentQuestion As Integer = 0
    Private answeredQuestions(TOTAL_QUESTIONS - 1) As Boolean ' {true, true, false, false, true}
    Private userAnswers(TOTAL_QUESTIONS - 1) As String '{"A", "B", "D", "C", "C"}

    'variabel timer
    Private remainingSeconds As Integer = 20 * 60
    Private examFinished As Boolean = False
    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        remainingSeconds = 20 * 60
        Timer1.Interval = 1000
        Timer1.Start()

        UpdateTimer()
        LabelTotalSoal.Text =
            "Total Soal: " & TOTAL_QUESTIONS

        UpdateQuestionCounter()
        ShowQuestion()

    End Sub

    Private Sub ShowQuestion()
        ResetAnswerButtons()
        Dim question As Question =
            Questions(currentQuestion)
        LabelSoal.Text =
             currentQuestion + 1 & ". " & question.Text

        LabelA.Text =
            question.A

        LabelB.Text =
            question.B

        LabelC.Text =
            question.C

        LabelD.Text =
            question.D

        If answeredQuestions(currentQuestion) Then

            Select Case userAnswers(currentQuestion)

                Case "A"
                    ButtonA.BackColor = Color.Green

                Case "B"
                    ButtonB.BackColor = Color.Green

                Case "C"
                    ButtonC.BackColor = Color.Green

                Case "D"
                    ButtonD.BackColor = Color.Green

            End Select

        End If

        UpdateNavigationButtons()

    End Sub
    Private Sub ButtonA_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonA.Click

        SelectAnswer("A")

    End Sub
    Private Sub ButtonB_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonB.Click

        SelectAnswer("B")

    End Sub

    Private Sub ButtonC_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonC.Click

        SelectAnswer("C")

    End Sub
    Private Sub ButtonD_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonD.Click

        SelectAnswer("D")

    End Sub
    Private Sub SelectAnswer(answer As String)

        If examFinished Then
            Return
        End If

        userAnswers(currentQuestion) = answer
        answeredQuestions(currentQuestion) = True
        ResetAnswerButtons()
        Select Case answer

            Case "A"
                ButtonA.BackColor = Color.Green

            Case "B"
                ButtonB.BackColor = Color.Green

            Case "C"
                ButtonC.BackColor = Color.Green

            Case "D"
                ButtonD.BackColor = Color.Green

        End Select
        UpdateQuestionCounter()

    End Sub
    Private Sub ResetAnswerButtons()

        ButtonA.BackColor =
            SystemColors.Control

        ButtonB.BackColor =
            SystemColors.Control

        ButtonC.BackColor =
            SystemColors.Control

        ButtonD.BackColor =
            SystemColors.Control

    End Sub
    Private Sub UpdateQuestionCounter()

        Dim answeredCount As Integer = 0


        For Each answered As Boolean In answeredQuestions

            If answered Then
                answeredCount += 1
            End If

        Next


        Dim unansweredCount As Integer =
            TOTAL_QUESTIONS - answeredCount


        LabelSoalDikerjakan.Text =
            "Soal dikerjakan: " & answeredCount

        LabelBlmDikerjakan.Text =
            "Soal belum dikerjakan: " & unansweredCount

        LabelTotalSoal.Text =
            "Total Soal: " & TOTAL_QUESTIONS

    End Sub
    Private Sub Timer1_Tick(
        sender As Object,
        e As EventArgs
    ) Handles Timer1.Tick

        If examFinished Then
            Return
        End If


        If remainingSeconds > 0 Then

            remainingSeconds -= 1

            UpdateTimer()

        Else

            Timer1.Stop()

            LabelTimer.Text = "00:00"


            MessageBox.Show(
                "Waktu ujian telah habis.",
                "Waktu Habis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )


            SubmitExam()

        End If

    End Sub
    Private Sub UpdateTimer()

        Dim minutes As Integer =
            remainingSeconds \ 60

        Dim seconds As Integer =
            remainingSeconds Mod 60


        LabelTimer.Text =
            String.Format(
                "{0:00}:{1:00}",
                minutes,
                seconds
            )

    End Sub
    Private Sub ButtonNext_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonNext.Click

        If examFinished Then
            Return
        End If


        If currentQuestion <
           TOTAL_QUESTIONS - 1 Then

            currentQuestion += 1

            ShowQuestion()

        End If

    End Sub
    Private Sub ButtonPrevious_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonPrevious.Click

        If examFinished Then
            Return
        End If


        If currentQuestion > 0 Then

            currentQuestion -= 1

            ShowQuestion()

        End If

    End Sub
    Private Sub UpdateNavigationButtons()
        If currentQuestion = 0 Then
            ButtonPrevious.Enabled = False
        Else
            ButtonPrevious.Enabled = True

        End If

        If currentQuestion =
           TOTAL_QUESTIONS - 1 Then
            ButtonNext.Enabled = False
        Else
            ButtonNext.Enabled = True
        End If

    End Sub
    Private Sub ButtonSubmit_Click(
        sender As Object,
        e As EventArgs
    ) Handles ButtonSubmit.Click

        If examFinished Then
            Return
        End If


        Dim result As DialogResult


        result = MessageBox.Show(
            "Apakah Anda yakin ingin mengakhiri ujian?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )


        If result = DialogResult.Yes Then

            SubmitExam()

        End If

    End Sub
    Private Sub SubmitExam()

        If examFinished Then
            Return
        End If
        examFinished = True
        Timer1.Stop()
        Dim correctCount As Integer = 0


        For i As Integer = 0 To TOTAL_QUESTIONS - 1

            If userAnswers(i) =
               Questions(i).CorrectAnswer Then

                correctCount += 1

            End If

        Next

        Dim wrongCount As Integer =
            TOTAL_QUESTIONS - correctCount

        Dim score As Integer =
            CInt(
                (correctCount /
                TOTAL_QUESTIONS) * 100
            )

        LabelNilai.Text =
            score.ToString()

        ButtonA.Enabled = False
        ButtonB.Enabled = False
        ButtonC.Enabled = False
        ButtonD.Enabled = False

        ButtonNext.Enabled = False
        ButtonPrevious.Enabled = False
        ButtonSubmit.Enabled = False

        MessageBox.Show(
            "Ujian selesai!" & vbCrLf & vbCrLf &
            "Total soal: " & TOTAL_QUESTIONS & vbCrLf &
            "Jawaban benar: " & correctCount & vbCrLf &
            "Jawaban salah: " & wrongCount & vbCrLf &
            "Nilai: " & score,
            "Hasil Ujian",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

End Class
