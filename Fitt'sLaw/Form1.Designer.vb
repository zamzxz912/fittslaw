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
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Label9 = New System.Windows.Forms.Label()
        Me.MaxzButton = New FontAwesome.Sharp.IconButton()
        Me.CloseButton = New FontAwesome.Sharp.IconButton()
        Me.MinzButton = New FontAwesome.Sharp.IconButton()
        Me.StartBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Label2 = New System.Windows.Forms.Label()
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
        Me.Label9.Location = New System.Drawing.Point(13, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(291, 16)
        Me.Label9.TabIndex = 113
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
        Me.MaxzButton.Location = New System.Drawing.Point(1275, 6)
        Me.MaxzButton.Name = "MaxzButton"
        Me.MaxzButton.Size = New System.Drawing.Size(35, 22)
        Me.MaxzButton.TabIndex = 112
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
        Me.CloseButton.Location = New System.Drawing.Point(1313, 7)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(35, 22)
        Me.CloseButton.TabIndex = 111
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
        Me.MinzButton.Location = New System.Drawing.Point(1238, 2)
        Me.MinzButton.Name = "MinzButton"
        Me.MinzButton.Size = New System.Drawing.Size(35, 22)
        Me.MinzButton.TabIndex = 110
        Me.MinzButton.UseVisualStyleBackColor = False
        '
        'StartBtn
        '
        Me.StartBtn.Anchor = System.Windows.Forms.AnchorStyles.None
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
        Me.StartBtn.Location = New System.Drawing.Point(611, 584)
        Me.StartBtn.Name = "StartBtn"
        Me.StartBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.StartBtn.ShadowDecoration.BorderRadius = 20
        Me.StartBtn.ShadowDecoration.Depth = 10
        Me.StartBtn.ShadowDecoration.Enabled = True
        Me.StartBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.StartBtn.Size = New System.Drawing.Size(133, 42)
        Me.StartBtn.TabIndex = 124
        Me.StartBtn.Text = "Mainkan"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(210, 201)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(244, 56)
        Me.Label1.TabIndex = 125
        Me.Label1.Text = "Fitts's Law"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(86, 273)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(493, 126)
        Me.Label10.TabIndex = 126
        Me.Label10.Text = "Siap adu cepat dan tepat?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Game ini bakal ngetes reflek kamu dengan target yang" &
    " terus berubah ukuran dan jarak." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Gak cuma cepat, tapi harus akurat juga, bro!"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BorderRadius = 20
        Me.Panel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.Panel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.Panel1.Location = New System.Drawing.Point(614, 186)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.ShadowDecoration.BorderRadius = 20
        Me.Panel1.ShadowDecoration.Depth = 10
        Me.Panel1.ShadowDecoration.Enabled = True
        Me.Panel1.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(3, 3, 6, 8)
        Me.Panel1.Size = New System.Drawing.Size(655, 340)
        Me.Panel1.TabIndex = 127
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(157, 430)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(347, 34)
        Me.Label2.TabIndex = 128
        Me.Label2.Text = "Pemanasan terlebih dahulu 😎  >>"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(75, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ClientSize = New System.Drawing.Size(1355, 699)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StartBtn)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.MaxzButton)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.MinzButton)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(6)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Label9 As Label
    Friend WithEvents MaxzButton As FontAwesome.Sharp.IconButton
    Friend WithEvents CloseButton As FontAwesome.Sharp.IconButton
    Friend WithEvents MinzButton As FontAwesome.Sharp.IconButton
    Friend WithEvents StartBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Panel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Label2 As Label
End Class
