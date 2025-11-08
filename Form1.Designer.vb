<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lb1Player = New System.Windows.Forms.Label()
        Me.txtPlayer = New System.Windows.Forms.TextBox()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.lb1Question = New System.Windows.Forms.Label()
        Me.optA = New System.Windows.Forms.RadioButton()
        Me.optB = New System.Windows.Forms.RadioButton()
        Me.optC = New System.Windows.Forms.RadioButton()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.lb1Timer = New System.Windows.Forms.Label()
        Me.lb1Score = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'lb1Player
        '
        Me.lb1Player.AutoSize = True
        Me.lb1Player.Location = New System.Drawing.Point(180, 85)
        Me.lb1Player.Name = "lb1Player"
        Me.lb1Player.Size = New System.Drawing.Size(173, 25)
        Me.lb1Player.TabIndex = 0
        Me.lb1Player.Text = "Enter your Name"
        '
        'txtPlayer
        '
        Me.txtPlayer.Location = New System.Drawing.Point(424, 82)
        Me.txtPlayer.Name = "txtPlayer"
        Me.txtPlayer.Size = New System.Drawing.Size(100, 31)
        Me.txtPlayer.TabIndex = 1
        '
        'btnStart
        '
        Me.btnStart.Location = New System.Drawing.Point(649, 28)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(139, 49)
        Me.btnStart.TabIndex = 2
        Me.btnStart.Text = "Start"
        Me.btnStart.UseVisualStyleBackColor = True
        '
        'lb1Question
        '
        Me.lb1Question.AutoSize = True
        Me.lb1Question.Location = New System.Drawing.Point(318, 203)
        Me.lb1Question.Name = "lb1Question"
        Me.lb1Question.Size = New System.Drawing.Size(0, 25)
        Me.lb1Question.TabIndex = 3
        '
        'optA
        '
        Me.optA.AutoSize = True
        Me.optA.Location = New System.Drawing.Point(347, 287)
        Me.optA.Name = "optA"
        Me.optA.Size = New System.Drawing.Size(27, 26)
        Me.optA.TabIndex = 4
        Me.optA.TabStop = True
        Me.optA.UseVisualStyleBackColor = True
        '
        'optB
        '
        Me.optB.AutoSize = True
        Me.optB.Location = New System.Drawing.Point(342, 355)
        Me.optB.Name = "optB"
        Me.optB.Size = New System.Drawing.Size(27, 26)
        Me.optB.TabIndex = 5
        Me.optB.TabStop = True
        Me.optB.UseVisualStyleBackColor = True
        '
        'optC
        '
        Me.optC.AutoSize = True
        Me.optC.Location = New System.Drawing.Point(339, 423)
        Me.optC.Name = "optC"
        Me.optC.Size = New System.Drawing.Size(27, 26)
        Me.optC.TabIndex = 6
        Me.optC.TabStop = True
        Me.optC.UseVisualStyleBackColor = True
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(804, 482)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(172, 66)
        Me.btnNext.TabIndex = 7
        Me.btnNext.Text = "Next"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'lb1Timer
        '
        Me.lb1Timer.AutoSize = True
        Me.lb1Timer.Location = New System.Drawing.Point(46, 162)
        Me.lb1Timer.Name = "lb1Timer"
        Me.lb1Timer.Size = New System.Drawing.Size(131, 25)
        Me.lb1Timer.TabIndex = 8
        Me.lb1Timer.Text = "Time Left:10"
        '
        'lb1Score
        '
        Me.lb1Score.AutoSize = True
        Me.lb1Score.Location = New System.Drawing.Point(274, 515)
        Me.lb1Score.Name = "lb1Score"
        Me.lb1Score.Size = New System.Drawing.Size(86, 25)
        Me.lb1Score.TabIndex = 9
        Me.lb1Score.Text = "Score:0"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1025, 615)
        Me.Controls.Add(Me.lb1Score)
        Me.Controls.Add(Me.lb1Timer)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.optC)
        Me.Controls.Add(Me.optB)
        Me.Controls.Add(Me.optA)
        Me.Controls.Add(Me.lb1Question)
        Me.Controls.Add(Me.btnStart)
        Me.Controls.Add(Me.txtPlayer)
        Me.Controls.Add(Me.lb1Player)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lb1Player As Label
    Friend WithEvents txtPlayer As TextBox
    Friend WithEvents btnStart As Button
    Friend WithEvents lb1Question As Label
    Friend WithEvents optA As RadioButton
    Friend WithEvents optB As RadioButton
    Friend WithEvents optC As RadioButton
    Friend WithEvents btnNext As Button
    Friend WithEvents lb1Timer As Label
    Friend WithEvents lb1Score As Label
    Friend WithEvents Timer1 As Timer
End Class
