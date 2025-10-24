<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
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
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Label9 = New System.Windows.Forms.Label()
        Me.MaxzButton = New FontAwesome.Sharp.IconButton()
        Me.CloseButton = New FontAwesome.Sharp.IconButton()
        Me.MinzButton = New FontAwesome.Sharp.IconButton()
        Me.CircleButtonPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.ReadyLbl = New System.Windows.Forms.Label()
        Me.SkorLbl = New System.Windows.Forms.Label()
        Me.TimeLbl = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.StartBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.BackButton = New FontAwesome.Sharp.IconButton()
        Me.HslBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.SuspendLayout()
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.AnimateWindow = True
        Me.Guna2BorderlessForm1.AnimationInterval = 200
        Me.Guna2BorderlessForm1.BorderRadius = 20
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Transparent
        Me.Label9.Location = New System.Drawing.Point(48, 10)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(291, 16)
        Me.Label9.TabIndex = 117
        Me.Label9.Text = "Fitts's Law | Zamiel A.D. Mahoro (230840031)"
        '
        'MaxzButton
        '
        Me.MaxzButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MaxzButton.BackColor = System.Drawing.Color.Transparent
        Me.MaxzButton.FlatAppearance.BorderSize = 0
        Me.MaxzButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MaxzButton.ForeColor = System.Drawing.Color.Transparent
        Me.MaxzButton.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize
        Me.MaxzButton.IconColor = System.Drawing.Color.White
        Me.MaxzButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.MaxzButton.IconSize = 15
        Me.MaxzButton.Location = New System.Drawing.Point(1333, 6)
        Me.MaxzButton.Name = "MaxzButton"
        Me.MaxzButton.Size = New System.Drawing.Size(35, 22)
        Me.MaxzButton.TabIndex = 116
        Me.MaxzButton.UseVisualStyleBackColor = False
        '
        'CloseButton
        '
        Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton.BackColor = System.Drawing.Color.Transparent
        Me.CloseButton.FlatAppearance.BorderSize = 0
        Me.CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CloseButton.ForeColor = System.Drawing.Color.Transparent
        Me.CloseButton.IconChar = FontAwesome.Sharp.IconChar.Remove
        Me.CloseButton.IconColor = System.Drawing.Color.White
        Me.CloseButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.CloseButton.IconSize = 20
        Me.CloseButton.Location = New System.Drawing.Point(1371, 7)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(35, 22)
        Me.CloseButton.TabIndex = 115
        Me.CloseButton.UseVisualStyleBackColor = False
        '
        'MinzButton
        '
        Me.MinzButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MinzButton.BackColor = System.Drawing.Color.Transparent
        Me.MinzButton.FlatAppearance.BorderSize = 0
        Me.MinzButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MinzButton.ForeColor = System.Drawing.Color.Transparent
        Me.MinzButton.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize
        Me.MinzButton.IconColor = System.Drawing.Color.White
        Me.MinzButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.MinzButton.IconSize = 15
        Me.MinzButton.Location = New System.Drawing.Point(1296, 2)
        Me.MinzButton.Name = "MinzButton"
        Me.MinzButton.Size = New System.Drawing.Size(35, 22)
        Me.MinzButton.TabIndex = 114
        Me.MinzButton.UseVisualStyleBackColor = False
        '
        'CircleButtonPanel
        '
        Me.CircleButtonPanel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CircleButtonPanel.BackColor = System.Drawing.Color.Transparent
        Me.CircleButtonPanel.BorderRadius = 20
        Me.CircleButtonPanel.FillColor = System.Drawing.Color.Transparent
        Me.CircleButtonPanel.FillColor2 = System.Drawing.Color.Transparent
        Me.CircleButtonPanel.Location = New System.Drawing.Point(9, 134)
        Me.CircleButtonPanel.Name = "CircleButtonPanel"
        Me.CircleButtonPanel.ShadowDecoration.BorderRadius = 20
        Me.CircleButtonPanel.ShadowDecoration.Depth = 10
        Me.CircleButtonPanel.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(5, 5, 6, 8)
        Me.CircleButtonPanel.Size = New System.Drawing.Size(1396, 680)
        Me.CircleButtonPanel.TabIndex = 118
        '
        'ReadyLbl
        '
        Me.ReadyLbl.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.ReadyLbl.BackColor = System.Drawing.Color.Transparent
        Me.ReadyLbl.Font = New System.Drawing.Font("Century Gothic", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReadyLbl.ForeColor = System.Drawing.Color.Transparent
        Me.ReadyLbl.Location = New System.Drawing.Point(247, 82)
        Me.ReadyLbl.Name = "ReadyLbl"
        Me.ReadyLbl.Size = New System.Drawing.Size(920, 32)
        Me.ReadyLbl.TabIndex = 120
        Me.ReadyLbl.Text = "Klik tombol Mulai untuk memulai!"
        Me.ReadyLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SkorLbl
        '
        Me.SkorLbl.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.SkorLbl.BackColor = System.Drawing.Color.Transparent
        Me.SkorLbl.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SkorLbl.ForeColor = System.Drawing.Color.White
        Me.SkorLbl.Location = New System.Drawing.Point(290, 849)
        Me.SkorLbl.Name = "SkorLbl"
        Me.SkorLbl.Size = New System.Drawing.Size(89, 28)
        Me.SkorLbl.TabIndex = 121
        Me.SkorLbl.Text = "0"
        Me.SkorLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TimeLbl
        '
        Me.TimeLbl.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.TimeLbl.BackColor = System.Drawing.Color.Black
        Me.TimeLbl.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TimeLbl.ForeColor = System.Drawing.Color.White
        Me.TimeLbl.Location = New System.Drawing.Point(1007, 845)
        Me.TimeLbl.Name = "TimeLbl"
        Me.TimeLbl.Padding = New System.Windows.Forms.Padding(2)
        Me.TimeLbl.Size = New System.Drawing.Size(129, 39)
        Me.TimeLbl.TabIndex = 122
        Me.TimeLbl.Text = "00:00.00"
        Me.TimeLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'StartBtn
        '
        Me.StartBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.StartBtn.Animated = True
        Me.StartBtn.BackColor = System.Drawing.Color.Transparent
        Me.StartBtn.BorderRadius = 20
        Me.StartBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.StartBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.StartBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.StartBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.StartBtn.FillColor = System.Drawing.Color.DarkCyan
        Me.StartBtn.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.StartBtn.ForeColor = System.Drawing.Color.White
        Me.StartBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.StartBtn.Location = New System.Drawing.Point(653, 842)
        Me.StartBtn.Name = "StartBtn"
        Me.StartBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.StartBtn.ShadowDecoration.BorderRadius = 20
        Me.StartBtn.ShadowDecoration.Depth = 10
        Me.StartBtn.ShadowDecoration.Enabled = True
        Me.StartBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.StartBtn.Size = New System.Drawing.Size(109, 42)
        Me.StartBtn.TabIndex = 123
        Me.StartBtn.Text = "Mulai"
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Transparent
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.ForeColor = System.Drawing.Color.Transparent
        Me.BackButton.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft
        Me.BackButton.IconColor = System.Drawing.Color.White
        Me.BackButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.BackButton.IconSize = 15
        Me.BackButton.Location = New System.Drawing.Point(11, 8)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(35, 22)
        Me.BackButton.TabIndex = 124
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'HslBtn
        '
        Me.HslBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.HslBtn.Animated = True
        Me.HslBtn.BackColor = System.Drawing.Color.Transparent
        Me.HslBtn.BorderRadius = 20
        Me.HslBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.HslBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.HslBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.HslBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.HslBtn.FillColor = System.Drawing.Color.DarkCyan
        Me.HslBtn.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.HslBtn.ForeColor = System.Drawing.Color.White
        Me.HslBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.HslBtn.Location = New System.Drawing.Point(636, 439)
        Me.HslBtn.Name = "HslBtn"
        Me.HslBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.HslBtn.ShadowDecoration.BorderRadius = 20
        Me.HslBtn.ShadowDecoration.Depth = 10
        Me.HslBtn.ShadowDecoration.Enabled = True
        Me.HslBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.HslBtn.Size = New System.Drawing.Size(142, 42)
        Me.HslBtn.TabIndex = 125
        Me.HslBtn.Text = "Lihat Hasil"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1415, 921)
        Me.Controls.Add(Me.HslBtn)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.StartBtn)
        Me.Controls.Add(Me.TimeLbl)
        Me.Controls.Add(Me.SkorLbl)
        Me.Controls.Add(Me.ReadyLbl)
        Me.Controls.Add(Me.CircleButtonPanel)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.MaxzButton)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.MinzButton)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(6)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Label9 As Label
    Friend WithEvents MaxzButton As FontAwesome.Sharp.IconButton
    Friend WithEvents CloseButton As FontAwesome.Sharp.IconButton
    Friend WithEvents MinzButton As FontAwesome.Sharp.IconButton
    Friend WithEvents CircleButtonPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents ReadyLbl As Label
    Friend WithEvents SkorLbl As Label
    Friend WithEvents TimeLbl As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents StartBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents BackButton As FontAwesome.Sharp.IconButton
    Friend WithEvents HslBtn As Guna.UI2.WinForms.Guna2Button
End Class
