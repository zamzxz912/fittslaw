Imports System.Drawing.Drawing2D
Imports System.Windows.Forms.DataVisualization.Charting

Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BackButton.FlatAppearance.BorderSize = 0
        BackButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        BackButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler BackButton.MouseEnter, AddressOf IconButtonBack_MouseEnter
        AddHandler BackButton.MouseLeave, AddressOf IconButtonBack_MouseLeave
        AddHandler BackButton.MouseDown, AddressOf IconButtonBack_MouseDown
        AddHandler BackButton.MouseUp, AddressOf IconButtonBack_MouseUp
        AddHandler BackButton.Click, AddressOf BackButton_Click

        If Guna2DataGridView1.Columns.Count = 0 Then
            Guna2DataGridView1.Columns.Add("No", "No")
            Guna2DataGridView1.Columns.Add("Distance", "Jarak")
            Guna2DataGridView1.Columns.Add("Time", "Waktu (detik)")
            Guna2DataGridView1.Columns.Add("Diameter", "Diameter")
        End If

        With Guna2DataGridView1
            .ColumnHeadersDefaultCellStyle.Font = New Font("Century Gothic", 12, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Century Gothic", 11)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        End With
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

    Private Sub Form3_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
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

    Public Sub ReceiveData(data As List(Of Tuple(Of Double, Double, Integer)))
        Chart1.Series.Clear()
        Guna2DataGridView1.Rows.Clear()

        Dim seriesDistance As New Series("Distance") With {
            .ChartType = SeriesChartType.Line,
            .BorderWidth = 2,
            .Color = Color.Blue
        }

        Dim seriesTime As New Series("Time") With {
            .ChartType = SeriesChartType.Line,
            .BorderWidth = 2,
            .Color = Color.Red
        }

        Dim seriesDiameter As New Series("Diameter") With {
            .ChartType = SeriesChartType.Line,
            .BorderWidth = 2,
            .Color = Color.Green
        }

        For i As Integer = 0 To data.Count - 1
            Dim distance As Double = data(i).Item1
            Dim time As Double = data(i).Item2
            Dim diameter As Integer = data(i).Item3

            Guna2DataGridView1.Rows.Add(i + 1, distance, time, diameter)

            seriesDistance.Points.AddXY(i + 1, distance)
            seriesTime.Points.AddXY(i + 1, time)
            seriesDiameter.Points.AddXY(i + 1, diameter)
        Next

        Chart1.Series.Add(seriesDistance)
        Chart1.Series.Add(seriesTime)
        Chart1.Series.Add(seriesDiameter)
        Chart1.ChartAreas(0).AxisX.Title = "Trial"
        Chart1.ChartAreas(0).AxisY.Title = "Values (Distance, Time, Diameter)"
        Chart1.ChartAreas(0).AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot
        Chart1.ChartAreas(0).AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot
        Chart1.Legends(0).Docking = Docking.Top

        For Each row As DataGridViewRow In Guna2DataGridView1.Rows
            For colIndex As Integer = 1 To 3
                If IsNumeric(row.Cells(colIndex).Value) Then
                    row.Cells(colIndex).Value = Format(CDbl(row.Cells(colIndex).Value), "0.00")
                End If
            Next
        Next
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
            If TypeOf form Is Form2 Then
                form.Show()
                Me.Close()
                Return
            End If
        Next

        Dim form2 As New Form2()
        form2.Show()
        Me.Close()
    End Sub

End Class
