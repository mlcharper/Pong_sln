<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ball = New System.Windows.Forms.PictureBox()
        Me.playerPaddle = New System.Windows.Forms.PictureBox()
        Me.lblPlayerScore = New System.Windows.Forms.Label()
        Me.lblComputerScore = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.computerPaddle = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        CType(Me.ball, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.playerPaddle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.computerPaddle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ball
        '
        Me.ball.Image = CType(resources.GetObject("ball.Image"), System.Drawing.Image)
        Me.ball.Location = New System.Drawing.Point(299, 218)
        Me.ball.Name = "ball"
        Me.ball.Size = New System.Drawing.Size(41, 45)
        Me.ball.TabIndex = 0
        Me.ball.TabStop = False
        '
        'playerPaddle
        '
        Me.playerPaddle.Image = CType(resources.GetObject("playerPaddle.Image"), System.Drawing.Image)
        Me.playerPaddle.Location = New System.Drawing.Point(27, 178)
        Me.playerPaddle.Name = "playerPaddle"
        Me.playerPaddle.Size = New System.Drawing.Size(27, 116)
        Me.playerPaddle.TabIndex = 2
        Me.playerPaddle.TabStop = False
        '
        'lblPlayerScore
        '
        Me.lblPlayerScore.AutoSize = True
        Me.lblPlayerScore.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPlayerScore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.lblPlayerScore.Location = New System.Drawing.Point(115, 13)
        Me.lblPlayerScore.Name = "lblPlayerScore"
        Me.lblPlayerScore.Size = New System.Drawing.Size(47, 52)
        Me.lblPlayerScore.TabIndex = 3
        Me.lblPlayerScore.Text = "0"
        '
        'lblComputerScore
        '
        Me.lblComputerScore.AutoSize = True
        Me.lblComputerScore.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblComputerScore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.lblComputerScore.Location = New System.Drawing.Point(456, 13)
        Me.lblComputerScore.Name = "lblComputerScore"
        Me.lblComputerScore.Size = New System.Drawing.Size(47, 52)
        Me.lblComputerScore.TabIndex = 4
        Me.lblComputerScore.Text = "0"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 50
        '
        'computerPaddle
        '
        Me.computerPaddle.Image = CType(resources.GetObject("computerPaddle.Image"), System.Drawing.Image)
        Me.computerPaddle.Location = New System.Drawing.Point(569, 178)
        Me.computerPaddle.Name = "computerPaddle"
        Me.computerPaddle.Size = New System.Drawing.Size(27, 116)
        Me.computerPaddle.TabIndex = 5
        Me.computerPaddle.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightCyan
        Me.ClientSize = New System.Drawing.Size(628, 466)
        Me.Controls.Add(Me.computerPaddle)
        Me.Controls.Add(Me.lblComputerScore)
        Me.Controls.Add(Me.lblPlayerScore)
        Me.Controls.Add(Me.playerPaddle)
        Me.Controls.Add(Me.ball)
        Me.KeyPreview = True
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.ball, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.playerPaddle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.computerPaddle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ball As PictureBox
    Friend WithEvents playerPaddle As PictureBox
    Friend WithEvents lblPlayerScore As Label
    Friend WithEvents lblComputerScore As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents computerPaddle As PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class
