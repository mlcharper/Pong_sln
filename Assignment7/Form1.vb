Namespace MyPongGame
    Module Globals
        Public ballXSpeed As Single
        Public ballYSpeed As Single
        Public playerSpeed As Single = 10
        Public playerScore As Integer = 0
        Public computerScore As Integer = 0
        Public maxScore As Integer = 5
        Public ballInPlay As Boolean = False
    End Module
End Namespace

Public Class Form1
    ' Variable to track the paddle's Y position
    Private playerPaddleDirection As Integer = 0 ' 0 = no movement, -1 = up, 1 = down
    Private ballOnComputerPaddle As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MyPongGame.Globals.ballXSpeed = -8
        MyPongGame.Globals.ballYSpeed = 8
        ResetGame()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Not MyPongGame.Globals.ballInPlay Then
            Exit Sub
        End If

        ' Ball movement
        ball.Location = New Point(ball.Location.X + Math.Round(MyPongGame.Globals.ballXSpeed), ball.Location.Y + Math.Round(MyPongGame.Globals.ballYSpeed))

        ' Ball bounce check for top and bottom edges
        If ball.Location.Y < 0 Or ball.Location.Y + ball.Height > Me.ClientSize.Height Then
            MyPongGame.Globals.ballYSpeed = -MyPongGame.Globals.ballYSpeed
        End If

        ' Ball collision with player paddle
        If ball.Bounds.IntersectsWith(playerPaddle.Bounds) Then
            ReflectBall(Direction.Paddle, playerPaddle)
        End If

        ' Ball collision with computer paddle
        If ball.Bounds.IntersectsWith(computerPaddle.Bounds) Then
            ReflectBall(Direction.Paddle, computerPaddle)
        End If

        ' Ball scoring logic
        If ball.Location.X < 0 Then
            MyPongGame.Globals.computerScore += 1
            UpdateScore()
            CheckGameEnd()
            WaitOnPaddle(playerPaddle)
        ElseIf ball.Location.X + ball.Width > Me.ClientSize.Width Then
            MyPongGame.Globals.playerScore += 1
            UpdateScore()
            CheckGameEnd()
            WaitOnPaddle(computerPaddle)
        End If

        ' Move computer paddle to follow the ball
        MoveComputerPaddle()

        ' Move player paddle based on input
        If playerPaddleDirection = -1 AndAlso playerPaddle.Top > 0 Then
            playerPaddle.Top -= MyPongGame.Globals.playerSpeed
        ElseIf playerPaddleDirection = 1 AndAlso playerPaddle.Bottom < Me.ClientSize.Height Then
            playerPaddle.Top += MyPongGame.Globals.playerSpeed
        End If
    End Sub

    ' Reflect the ball with varying angles
    Private Sub ReflectBall(hitDirection As Direction, paddle As Control)
        MyPongGame.Globals.ballXSpeed = -MyPongGame.Globals.ballXSpeed
        Dim paddleCenter As Single = paddle.Top + (paddle.Height / 2)
        Dim ballCenter As Single = ball.Top + (ball.Height / 2)
        Dim offset As Single = (ballCenter - paddleCenter) / (paddle.Height / 2)
        MyPongGame.Globals.ballYSpeed += offset * 2 ' Adjust angle sensitivity
    End Sub

    ' Move computer paddle
    Private Sub MoveComputerPaddle()
        Dim computerSpeed As Single = 5
        If computerPaddle.Top + (computerPaddle.Height / 2) < ball.Top + (ball.Height / 2) AndAlso computerPaddle.Bottom < Me.ClientSize.Height Then
            computerPaddle.Top += computerSpeed
        ElseIf computerPaddle.Top + (computerPaddle.Height / 2) > ball.Top + (ball.Height / 2) AndAlso computerPaddle.Top > 0 Then
            computerPaddle.Top -= computerSpeed
        End If
    End Sub

    ' Update score labels
    Private Sub UpdateScore()
        lblPlayerScore.Text = MyPongGame.Globals.playerScore.ToString()
        lblComputerScore.Text = MyPongGame.Globals.computerScore.ToString()
    End Sub

    ' Check if the game ends
    Private Sub CheckGameEnd()
        If MyPongGame.Globals.playerScore = MyPongGame.Globals.maxScore Or MyPongGame.Globals.computerScore = MyPongGame.Globals.maxScore Then
            Dim winner As String = If(MyPongGame.Globals.playerScore = MyPongGame.Globals.maxScore, "Player", "Computer")
            Dim result = MessageBox.Show($"{winner} wins! Play again?", "Game Over", MessageBoxButtons.YesNo)
            If result = DialogResult.Yes Then
                ResetGame()
            Else
                Application.Exit()
            End If
        End If
    End Sub

    ' Reset the ball to the center
    Private Sub ResetBall()
        MyPongGame.Globals.ballInPlay = False
        ball.Location = New Point((Me.ClientSize.Width - ball.Width) / 2, (Me.ClientSize.Height - ball.Height) / 2)
        MyPongGame.Globals.ballXSpeed = -5
        MyPongGame.Globals.ballYSpeed = 5
    End Sub

    ' Reset the game
    Private Sub ResetGame()
        MyPongGame.Globals.playerScore = 0
        MyPongGame.Globals.computerScore = 0
        UpdateScore()
        ResetBall()
    End Sub

    ' Wait for ball release on the paddle
    Private Sub WaitOnPaddle(paddle As Control)
        MyPongGame.Globals.ballInPlay = False

        If paddle Is computerPaddle Then
            ' Position the ball on the left side of the computer paddle
            ball.Location = New Point(paddle.Left - ball.Width - 5, paddle.Top + (paddle.Height - ball.Height) / 2)
        ElseIf paddle Is playerPaddle Then
            ' Position the ball on the right side of the player paddle
            ball.Location = New Point(paddle.Left + paddle.Width + 5, paddle.Top + (paddle.Height - ball.Height) / 2)
        End If

        If paddle Is computerPaddle Then
            ' Automatically launch the ball after 1 second for computer
            Dim waitTimer As New Timer() With {.Interval = 1000}
            AddHandler waitTimer.Tick, Sub()
                                           waitTimer.Stop()
                                           waitTimer.Dispose()
                                           LaunchBall()
                                       End Sub
            waitTimer.Start()
        End If
    End Sub

    ' Launch the ball when spacebar is pressed
    Private Sub LaunchBall()
        MyPongGame.Globals.ballInPlay = True
    End Sub

    ' Handle keyboard input
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Up Then
            playerPaddleDirection = -1
        ElseIf e.KeyCode = Keys.Down Then
            playerPaddleDirection = 1
        ElseIf e.KeyCode = Keys.Space AndAlso Not MyPongGame.Globals.ballInPlay Then
            LaunchBall()
        End If
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        MyBase.OnKeyUp(e)
        If e.KeyCode = Keys.Up OrElse e.KeyCode = Keys.Down Then
            playerPaddleDirection = 0
        End If
    End Sub

    Public Enum Direction
        Paddle
    End Enum
End Class
