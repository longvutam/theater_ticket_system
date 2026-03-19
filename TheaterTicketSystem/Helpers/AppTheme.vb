Imports System.Drawing
Imports System.Windows.Forms

Namespace Helpers

    ''' <summary>
    ''' Hệ thống màu sắc, font và helper UI dùng chung toàn ứng dụng.
    ''' </summary>
    Public Module AppTheme

        ' ── Bảng màu chính ───────────────────────────────────────
        Public ReadOnly Primary       As Color = Color.FromArgb(26, 82, 118)    ' Navy đậm
        Public ReadOnly PrimaryLight  As Color = Color.FromArgb(52, 120, 168)   ' Navy nhạt
        Public ReadOnly PrimaryDark   As Color = Color.FromArgb(15, 55, 85)     ' Navy tối
        Public ReadOnly Accent        As Color = Color.FromArgb(22, 160, 133)   ' Xanh lá teal
        Public ReadOnly AccentLight   As Color = Color.FromArgb(38, 198, 166)
        Public ReadOnly Danger        As Color = Color.FromArgb(192, 57, 43)    ' Đỏ
        Public ReadOnly DangerLight   As Color = Color.FromArgb(231, 76, 60)
        Public ReadOnly Warning       As Color = Color.FromArgb(211, 84, 0)     ' Cam
        Public ReadOnly Success       As Color = Color.FromArgb(39, 174, 96)    ' Xanh lá
        Public ReadOnly Surface       As Color = Color.FromArgb(245, 247, 250)  ' Nền phụ
        Public ReadOnly SurfaceAlt    As Color = Color.FromArgb(235, 240, 245)  ' Nền alternating
        Public ReadOnly Border        As Color = Color.FromArgb(210, 218, 230)  ' Viền
        Public ReadOnly TextPrimary   As Color = Color.FromArgb(30, 39, 46)     ' Chữ chính
        Public ReadOnly TextSecondary As Color = Color.FromArgb(127, 140, 141)  ' Chữ phụ
        Public ReadOnly White         As Color = Color.White
        Public ReadOnly HeaderBg      As Color = Color.FromArgb(15, 55, 85)     ' Header nền

        ' ── Font ─────────────────────────────────────────────────
        Public ReadOnly FontBase      As New Font("Segoe UI", 9.5F)
        Public ReadOnly FontSmall     As New Font("Segoe UI", 8.5F)
        Public ReadOnly FontMedium    As New Font("Segoe UI", 10.5F)
        Public ReadOnly FontLarge     As New Font("Segoe UI", 14F, FontStyle.Bold)
        Public ReadOnly FontTitle     As New Font("Segoe UI", 18F, FontStyle.Bold)
        Public ReadOnly FontBold      As New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Public ReadOnly FontMediumBold As New Font("Segoe UI", 10.5F, FontStyle.Bold)

        ' ── Tạo nút bấm theo phong cách flat ─────────────────────
        Public Function MakeButton(text As String, backColor As Color,
                                   Optional size As Size = Nothing,
                                   Optional font As Font = Nothing) As Button
            If size = Nothing Then size = New Size(120, 36)
            If font Is Nothing Then font = FontBase
            Dim b As New Button() With {
                .Text = text,
                .Size = size,
                .BackColor = backColor,
                .ForeColor = White,
                .FlatStyle = FlatStyle.Flat,
                .Font = font,
                .Cursor = Cursors.Hand,
                .TextAlign = ContentAlignment.MiddleCenter
            }
            b.FlatAppearance.BorderSize = 0
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.15F)
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.1F)
            Return b
        End Function

        ' ── Tạo TextBox đẹp ──────────────────────────────────────
        Public Function MakeTextBox(Optional placeholder As String = "",
                                    Optional width As Integer = 200) As TextBox
            Dim tb As New TextBox() With {
                .Font = FontBase,
                .Size = New Size(width, 28),
                .BorderStyle = BorderStyle.FixedSingle,
                .BackColor = White
            }
            If placeholder <> "" Then tb.PlaceholderText = placeholder
            Return tb
        End Function

        ' ── Tạo Label tiêu đề section ────────────────────────────
        Public Function MakeSectionLabel(text As String) As Label
            Return New Label() With {
                .Text = text,
                .Font = FontBold,
                .ForeColor = Primary,
                .AutoSize = True
            }
        End Function

        ' ── Tạo Panel Header toàn màn hình ───────────────────────
        Public Function MakeHeaderPanel(title As String,
                                        Optional subtitle As String = "") As Panel
            Dim pnl As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = If(subtitle <> "", 72, 56),
                .BackColor = HeaderBg
            }

            ' Sọc accent bên trái
            Dim stripe As New Panel() With {
                .Dock = DockStyle.Left,
                .Width = 5,
                .BackColor = Accent
            }
            pnl.Controls.Add(stripe)

            Dim lblMain As New Label() With {
                .Text = title,
                .ForeColor = White,
                .Font = FontLarge,
                .AutoSize = False
            }

            If subtitle <> "" Then
                lblMain.Location = New Point(20, 10)
                lblMain.Size = New Size(700, 30)
                pnl.Controls.Add(New Label() With {
                    .Text = subtitle,
                    .ForeColor = Color.FromArgb(180, 210, 230),
                    .Font = FontSmall,
                    .Location = New Point(21, 42),
                    .AutoSize = True
                })
            Else
                lblMain.Location = New Point(20, 0)
                lblMain.Size = New Size(700, 56)
                lblMain.TextAlign = ContentAlignment.MiddleLeft
            End If
            pnl.Controls.Add(lblMain)
            Return pnl
        End Function

        ' ── Tạo panel thanh công cụ ──────────────────────────────
        Public Function MakeToolbar() As Panel
            Return New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 52,
                .BackColor = Surface,
                .Padding = New Padding(10, 8, 10, 0)
            }
        End Function

        ' ── Tạo panel footer nút bấm ─────────────────────────────
        Public Function MakeFooter() As Panel
            Return New Panel() With {
                .Dock = DockStyle.Bottom,
                .Height = 56,
                .BackColor = Surface,
                .Padding = New Padding(12, 10, 12, 0)
            }
        End Function

        ' ── Style DataGridView theo theme ────────────────────────
        Public Sub ApplyGridStyle(dgv As DataGridView,
                                  Optional headerColor As Color = Nothing)
            If headerColor = Nothing Then headerColor = Primary
            dgv.BackgroundColor = White
            dgv.BorderStyle = BorderStyle.None
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            dgv.GridColor = Border
            dgv.RowHeadersVisible = False
            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False
            dgv.ReadOnly = True
            dgv.MultiSelect = False
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgv.Font = FontBase
            dgv.RowTemplate.Height = 30
            dgv.EnableHeadersVisualStyles = False

            ' Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerColor
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = White
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold
            dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(5, 0, 0, 0)
            dgv.ColumnHeadersHeight = 36
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            ' Row style
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryLight
            dgv.DefaultCellStyle.SelectionForeColor = White
            dgv.DefaultCellStyle.Padding = New Padding(4, 0, 0, 0)
            dgv.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt
        End Sub

        ' ── Tạo separator ngang ──────────────────────────────────
        Public Function MakeSeparator(y As Integer, width As Integer) As Panel
            Return New Panel() With {
                .Location = New Point(0, y),
                .Size = New Size(width, 1),
                .BackColor = Border
            }
        End Function

        ' ── Hiển thị thông báo lỗi ───────────────────────────────
        Public Sub ShowError(msg As String, Optional title As String = "Lỗi")
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Public Sub ShowInfo(msg As String, Optional title As String = "Thông báo")
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Public Sub ShowWarning(msg As String, Optional title As String = "Cảnh báo")
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Sub

        Public Function Confirm(msg As String, Optional title As String = "Xác nhận") As Boolean
            Return MessageBox.Show(msg, title, MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) = DialogResult.Yes
        End Function

    End Module

End Namespace
