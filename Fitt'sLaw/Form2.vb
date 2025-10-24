Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Guna.UI2.WinForms

Public Class Form2
    Dim timer As Timer
    Dim time_elapse As Double
    Dim score As Integer
    Dim level As Integer = 1
    Dim click_count As Integer = 0
    Dim click_max As Integer = 20
    Dim btn_size As Integer = 100
    Dim btn_position As Point
    Dim circle_btn As Guna2CircleButton
    Dim StartHslTimer As Timer
    Private buttonData As New List(Of Tuple(Of Double, Double, Integer))()
    Private lastPosition As Point = New Point(0, 0)
    Dim distances As New List(Of Double)
    Dim time_records As New List(Of String)
    Dim diameters As New List(Of Integer)

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartHslTimer = New Timer()
        StartHslTimer.Interval = 1000
        AddHandler StartHslTimer.Tick, AddressOf StartHslTimer_Tick

        timer = New Timer()
        timer.Interval = 100
        AddHandler timer.Tick, AddressOf Timer_Tick
        btn_position = New Point(500, 300)
        circle_btn = CreateCircleBtn()
        circle_btn.Visible = False
        CircleButtonPanel.Controls.Add(circle_btn)
        StartBtn.Cursor = Cursors.Hand
        HslBtn.Cursor = Cursors.Hand
        circle_btn.Cursor = Cursors.Hand
        HslBtn.Visible = False

        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        BackButton.FlatAppearance.BorderSize = 0
        BackButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        BackButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler MinzButton.MouseEnter, AddressOf IconButtonMinimize_MouseEnter
        AddHandler MinzButton.MouseLeave, AddressOf IconButtonMinimize_MouseLeave
        AddHandler MinzButton.MouseDown, AddressOf IconButtonMinimize_MouseDown
        AddHandler MinzButton.MouseUp, AddressOf IconButtonMinimize_MouseUp
        AddHandler CloseButton.MouseEnter, AddressOf IconButtonClose_MouseEnter
        AddHandler CloseButton.MouseLeave, AddressOf IconButtonClose_MouseLeave
        AddHandler CloseButton.MouseDown, AddressOf IconButtonClose_MouseDown
        AddHandler CloseButton.MouseUp, AddressOf IconButtonClose_MouseUp
        AddHandler MinzButton.Click, AddressOf IconButtonMinimize_Click
        AddHandler CloseButton.Click, AddressOf IconButtonClose_Click
        AddHandler MaxzButton.MouseEnter, AddressOf IconButtonMaximize_MouseEnter
        AddHandler MaxzButton.MouseLeave, AddressOf IconButtonMaximize_MouseLeave
        AddHandler MaxzButton.MouseDown, AddressOf IconButtonMaximize_MouseDown
        AddHandler MaxzButton.MouseUp, AddressOf IconButtonMaximize_MouseUp
        AddHandler MaxzButton.Click, AddressOf IconButtonMaximize_Click
        AddHandler BackButton.MouseEnter, AddressOf IconButtonBack_MouseEnter
        AddHandler BackButton.MouseLeave, AddressOf IconButtonBack_MouseLeave
        AddHandler BackButton.MouseDown, AddressOf IconButtonBack_MouseDown
        AddHandler BackButton.MouseUp, AddressOf IconButtonBack_MouseUp
        AddHandler BackButton.Click, AddressOf BackButton_Click
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Me.Opacity = 0
        Dim fade_timer As New Timer With {.Interval = 1}
        AddHandler fade_timer.Tick,
            Sub()
                If Me.Opacity < 1 Then
                    Me.Opacity += 0.08
                Else
                    fade_timer.Stop()
                End If
            End Sub
        fade_timer.Start()
    End Sub

    Private Sub Form2_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim rect As New Rectangle(0, 0, Me.Width, Me.Height * 2)
        Dim blend As New ColorBlend()
        blend.Colors = {
            Color.FromArgb(40, 40, 40),
            Color.FromArgb(60, 70, 90),
            Color.FromArgb(30, 60, 110),
            Color.FromArgb(20, 50, 100),
            Color.FromArgb(10, 40, 80)
        }
        blend.Positions = {0.0F, 0.35F, 0.65F, 0.85F, 1.0F}
        Dim brush As New LinearGradientBrush(rect, Color.Gray, Color.LightGray, LinearGradientMode.Vertical)
        brush.InterpolationColors = blend
        e.Graphics.FillRectangle(brush, New Rectangle(0, 0, Me.Width, Me.Height))
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        ReadyLbl.Text = "Klik tombol lingkaran secepat mungkin!"
        score = 0
        click_count = 0
        SkorLbl.Text = score.ToString()
        time_elapse = 0
        TimeLbl.Text = "00:00.0"
        HslBtn.Visible = False

        btn_size = 100
        btn_position = New Point(500, 300)

        CircleButtonPanel.Controls.Clear()

        StartBtn.Visible = False

        circle_btn = CreateCircleBtn()
        circle_btn.Visible = True
        CircleButtonPanel.Controls.Add(circle_btn)

        StartTimer()
    End Sub

    Private Sub StartTimer()
        timer.Start()
    End Sub

    Private Sub StartHslTimer_Tick(sender As Object, e As EventArgs)
        StartBtn.Visible = True
        HslBtn.Visible = True
        StartHslTimer.Stop()
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        time_elapse += 0.1
        Dim minutes As Integer = Math.Floor(time_elapse / 60)
        Dim seconds As Integer = Math.Floor(time_elapse) Mod 60
        Dim tenth_ofsecond As Integer = Math.Floor(time_elapse * 10) Mod 10
        TimeLbl.Text = $"{minutes:D2}:{seconds:D2}.{tenth_ofsecond}"

        If click_count >= click_max Then
            timer.Stop()
            ReadyLbl.Text = "Game Selesai! Klik Mulai untuk bermain lagi."
            StartBtn.Visible = False
            StartHslTimer.Start()
        End If
    End Sub

    Private Function CreateCircleBtn() As Guna2CircleButton
        Dim btn As New Guna2CircleButton()
        With btn
            .Size = New Size(btn_size, btn_size)
            .Location = btn_position
            .FillColor = Color.Cyan
            .ForeColor = Color.White
            .ImageAlign = ContentAlignment.MiddleCenter
            .Cursor = Cursors.Hand
            .Text = ""
            .ShadowDecoration.Color = Color.Black
            .ShadowDecoration.Depth = 10
            .ShadowDecoration.Enabled = True
            .ShadowDecoration.Shadow = New Padding(5, 5, 7, 8)
            AddHandler .Click, AddressOf CircleButton_Click
        End With
        Return btn
    End Function

    Private Sub CircleButton_Click(sender As Object, e As EventArgs)
        If click_count < click_max Then
            score += 1
            SkorLbl.Text = score.ToString()
            click_count += 1

            Dim rnd As New Random()
            btn_size = rnd.Next(30, 121)
            Dim newX, newY As Integer
            Dim distance As Double

            Do
                newX = rnd.Next(50, CircleButtonPanel.Width - btn_size - 50)
                newY = rnd.Next(50, CircleButtonPanel.Height - btn_size - 50)
                distance = Math.Sqrt(Math.Pow(newX - btn_position.X, 2) + Math.Pow(newY - btn_position.Y, 2))
            Loop While distance < 50

            distances.Add(If(click_count = 1, 0, distance))
            time_records.Add(TimeLbl.Text)
            diameters.Add(btn_size)

            btn_position = New Point(newX, newY)
            CircleButtonPanel.Controls.Clear()
            circle_btn = CreateCircleBtn()
            CircleButtonPanel.Controls.Add(circle_btn)
        Else
            circle_btn.Visible = False
        End If

        If click_count >= click_max Then
            circle_btn.Visible = False
            ReadyLbl.Text = "Game Selesai! Klik Mulai untuk bermain lagi."
            StartHslTimer.Start()
        End If
    End Sub

    Private Sub HslBtn_Click(sender As Object, e As EventArgs) Handles HslBtn.Click
        Dim form3 As New Form3()

        If form3.Guna2DataGridView1.Columns.Count = 0 Then
            form3.Guna2DataGridView1.Columns.Add("No", "No")
            form3.Guna2DataGridView1.Columns.Add("Distance", "Jarak")
            form3.Guna2DataGridView1.Columns.Add("Time", "Waktu (detik)")
            form3.Guna2DataGridView1.Columns.Add("Diameter", "Diameter")
        End If

        If click_count = 0 Then
            MessageBox.Show("No data", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim dataList As New List(Of Tuple(Of Double, Double, Integer))

        For i As Integer = 0 To click_count - 1
            Dim distance As Double = distances(i)
            Dim timeString As String = time_records(i)
            Dim diameter As Integer = diameters(i)
            Dim time_parts() As String = timeString.Split(":"c)
            Dim total_sec As Double

            If time_parts.Length = 2 Then
                Dim minutes As Integer = Convert.ToInt32(time_parts(0))
                Dim seconds As Double = Convert.ToDouble(time_parts(1))
                total_sec = (minutes * 60) + seconds
            Else
                MessageBox.Show("Invalid: " & timeString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            form3.Guna2DataGridView1.Rows.Add(i + 1, distance, total_sec, diameter)
            dataList.Add(New Tuple(Of Double, Double, Integer)(distance, total_sec, diameter))
        Next

        form3.ReceiveData(dataList)
        form3.Show()
        Me.Hide()
    End Sub

    Private Sub IconButtonMinimize_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub IconButtonClose_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub IconButtonMinimize_MouseEnter(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.LightGreen
    End Sub

    Private Sub IconButtonMinimize_MouseLeave(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMinimize_MouseDown(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.DarkGreen
    End Sub

    Private Sub IconButtonMinimize_MouseUp(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.Green
    End Sub

    Private Sub IconButtonClose_MouseEnter(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonClose_MouseLeave(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonClose_MouseDown(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.DarkRed
    End Sub

    Private Sub IconButtonClose_MouseUp(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonMaximize_MouseEnter(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.LightBlue
    End Sub

    Private Sub IconButtonMaximize_MouseLeave(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMaximize_MouseDown(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.DarkBlue
    End Sub

    Private Sub IconButtonMaximize_MouseUp(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.Blue
    End Sub

    Private Sub IconButtonMaximize_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
            MaxzButton.IconColor = Color.DarkBlue
        Else
            Me.WindowState = FormWindowState.Normal
            MaxzButton.IconColor = Color.Blue
        End If
    End Sub

    Private Sub IconButtonBack_MouseEnter(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.Cyan
    End Sub

    Private Sub IconButtonBack_MouseLeave(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonBack_MouseDown(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.DarkCyan
    End Sub

    Private Sub IconButtonBack_MouseUp(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.LightCyan

    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs)
        For Each form As Form In Application.OpenForms
            If TypeOf form Is Form1 Then
                form.Show()
                Me.Close()
                Return
            End If
        Next

        Dim form1 As New Form1()
        form1.Show()
        Me.Close()
    End Sub

End Class
