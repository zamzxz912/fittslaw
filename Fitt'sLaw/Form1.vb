Imports System.Drawing.Drawing2D
Imports Guna.UI2.WinForms

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartBtn.Cursor = Cursors.Hand
        SpawnPreCircle()

        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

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

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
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

    Private pre_btn As Guna2CircleButton
    Private pre_position As Point
    Private rnd As New Random()

    Private Sub SpawnPreCircle()
        If pre_btn IsNot Nothing Then
            Panel1.Controls.Remove(pre_btn)
            pre_btn.Dispose()
        End If

        Dim size As Integer = rnd.Next(40, 100)
        Dim maxX As Integer = Panel1.Width - size
        Dim maxY As Integer = Panel1.Height - size
        Dim newX As Integer = rnd.Next(0, maxX)
        Dim newY As Integer = rnd.Next(0, maxY)
        pre_position = New Point(newX, newY)

        pre_btn = New Guna2CircleButton()
        With pre_btn
            .Size = New Size(size, size)
            .Location = pre_position
            .FillColor = Color.Cyan
            .ForeColor = Color.White
            .Text = ""
            .Cursor = Cursors.Hand
            .ShadowDecoration.Color = Color.Black
            .ShadowDecoration.Depth = 10
            .ShadowDecoration.Shadow = New Padding(5, 5, 7, 8)
            .ShadowDecoration.Enabled = True
        End With

        AddHandler pre_btn.Click, AddressOf pre_btn_Click
        Panel1.Controls.Add(pre_btn)
    End Sub

    Private Sub pre_btn_Click(sender As Object, e As EventArgs)
        SpawnPreCircle()
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        Dim form2 As New Form2()
        form2.Show()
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
End Class
