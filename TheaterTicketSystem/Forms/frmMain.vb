Imports System.Windows.Forms
Imports System.Drawing
Imports TheaterTicketSystem.Helpers

Public Class frmMain
    Inherits Form

    Private Shared _instance As frmMain
    Public Shared ReadOnly Property Instance As frmMain
        Get
            If _instance Is Nothing OrElse _instance.IsDisposed Then _instance = New frmMain()
            Return _instance
        End Get
    End Property

    Private WithEvents btnPerformances   As Button
    Private WithEvents btnBooking        As Button
    Private WithEvents btnSeatAssignment As Button
    Private WithEvents btnReport         As Button
    Private WithEvents btnExit           As Button
    Private lblStatusText                As Label

    Public Sub New()
        InitializeComponents()
        'CheckApiConnectionAsync()
    End Sub

    Private Sub InitializeComponents()
        Me.Text = "Hệ Thống Bán Vé Nhà Hát"
        Me.Size = New Size(780, 590)
        Me.MinimumSize = New Size(780, 590)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = AppTheme.Surface
        Me.Font = AppTheme.FontBase

        ' ── Header ──────────────────────────────────────────────
        Dim pnlHeader As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 96,
            .BackColor = AppTheme.HeaderBg
        }
        pnlHeader.Controls.Add(New Panel() With {
            .Dock = DockStyle.Left, .Width = 5, .BackColor = AppTheme.Accent
        })
        pnlHeader.Controls.Add(New Label() With {
            .Text = "NHÀ HÁT THÀNH PHỐ",
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(24, 16),
            .AutoSize = True
        })
        pnlHeader.Controls.Add(New Label() With {
            .Text = "Hệ Thống Quản Lý Bán Vé  —  Theater Ticket Management System",
            .Font = New Font("Segoe UI", 9),
            .ForeColor = Color.FromArgb(155, 195, 225),
            .Location = New Point(26, 54),
            .AutoSize = True
        })

        ' ── Status bar ──────────────────────────────────────────
        Dim pnlStatus As New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 30,
            .BackColor = AppTheme.PrimaryDark
        }
        'lblStatusText = New Label() With {
        '    .Dock = DockStyle.Fill,
        '    .Text = "  Đang kiểm tra kết nối API...",
        '    .Font = New Font("Segoe UI", 8.5F),
        '    .ForeColor = Color.FromArgb(170, 205, 230),
        '    .TextAlign = ContentAlignment.MiddleLeft,
        '    .Padding = New Padding(8, 0, 0, 0)
        '}
        pnlStatus.Controls.Add(lblStatusText)

        ' ── Cards ───────────────────────────────────────────────
        Dim pnlCards As New Panel() With {
            .Location = New Point(0, 96),
            .Size = New Size(780, 434),
            .BackColor = AppTheme.Surface
        }

        pnlCards.Controls.Add(New Label() With {
            .Text = "Chọn chức năng",
            .Font = New Font("Segoe UI", 10),
            .ForeColor = AppTheme.TextSecondary,
            .Location = New Point(32, 20),
            .AutoSize = True
        })

        ' Row 1 — 3 thẻ chính
        btnPerformances   = MakeCard("Quản lý Suất Diễn",
            "Thêm, sửa, xóa và tìm kiếm các suất diễn",
            AppTheme.Primary,     New Point(32, 52),  large:=True)
        btnBooking         = MakeCard("Đặt Vé",
            "Đặt vé cho khách hàng theo loại ghế",
            AppTheme.PrimaryLight, New Point(262, 52), large:=True)
        btnSeatAssignment  = MakeCard("Gán Ghế",
            "Chọn vị trí ghế trên sơ đồ nhà hát",
            AppTheme.Accent,      New Point(492, 52), large:=True)

        ' Row 2 — 2 thẻ nhỏ
        btnReport = MakeCard("Báo Cáo Doanh Thu",
            "Thống kê số ghế và doanh thu theo suất diễn",
            AppTheme.Warning, New Point(32, 280), large:=False)
        btnExit   = MakeCard("Thoát",
            "Đóng ứng dụng",
            AppTheme.Danger,  New Point(262, 280), large:=False)

        pnlCards.Controls.AddRange({btnPerformances, btnBooking, btnSeatAssignment,
                                     btnReport, btnExit})

        Me.Controls.Add(pnlCards)
        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlStatus)
    End Sub

    ''' <summary>Tạo thẻ menu dạng card có tiêu đề và mô tả.</summary>
    Private Function MakeCard(title As String, desc As String,
                               color As Color, location As Point,
                               large As Boolean) As Button
        Dim sz = If(large, New Size(212, 210), New Size(212, 96))
        Dim btn As New Button() With {
            .Size = sz,
            .Location = location,
            .BackColor = color,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.14F)
        btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.08F)

        ' Custom paint
        AddHandler btn.Paint, Sub(s As Object, e As PaintEventArgs)
            Dim b = CType(s, Button)
            Dim hover = b.ClientRectangle.Contains(b.PointToClient(Cursor.Position))
            e.Graphics.Clear(If(hover, ControlPaint.Light(color, 0.14F), color))
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Dim g = e.Graphics
            Dim w = btn.Width
            Dim h = btn.Height

            If large Then
                ' Top accent bar
                g.FillRectangle(New SolidBrush(Color.FromArgb(50, 255, 255, 255)), 0, 0, w, 6)
                ' Title
                Dim tfont As New Font("Segoe UI", 13, FontStyle.Bold)
                g.DrawString(title, tfont, Brushes.White, New RectangleF(16, 24, w - 32, 40))
                ' Divider
                g.DrawLine(New Pen(Color.FromArgb(55, 255, 255, 255), 1), 16, 72, w - 16, 72)
                ' Desc
                Dim dfont As New Font("Segoe UI", 8.5F)
                g.DrawString(desc, dfont,
                    New SolidBrush(Color.FromArgb(210, 255, 255, 255)),
                    New RectangleF(16, 82, w - 32, 100))
                ' Arrow
                g.DrawString("›", New Font("Segoe UI", 20, FontStyle.Bold),
                    New SolidBrush(Color.FromArgb(100, 255, 255, 255)),
                    New PointF(w - 28, h - 36))
            Else
                ' Small card
                g.FillRectangle(New SolidBrush(Color.FromArgb(50, 255, 255, 255)), 0, 0, 4, h)
                Dim tfont As New Font("Segoe UI", 11, FontStyle.Bold)
                g.DrawString(title, tfont, Brushes.White, New RectangleF(16, 14, w - 50, 32))
                Dim dfont As New Font("Segoe UI", 8.5F)
                g.DrawString(desc, dfont,
                    New SolidBrush(Color.FromArgb(200, 255, 255, 255)),
                    New RectangleF(16, 48, w - 50, 35))
                g.DrawString("›", New Font("Segoe UI", 20, FontStyle.Bold),
                    New SolidBrush(Color.FromArgb(100, 255, 255, 255)),
                    New PointF(w - 28, h / 2 - 16))
            End If
        End Sub

        Return btn
    End Function

    Private Async Sub CheckApiConnectionAsync()
        Try
            Dim ok = Await ApiClient.TestConnectionAsync()
            lblStatusText.Text = If(ok,
                "  ✔  API kết nối thành công  |  http://localhost:5000",
                "  ✖  Không kết nối được API. Hãy khởi động TheaterTicketSystem.API trước.")
            lblStatusText.ForeColor = If(ok,
                Color.FromArgb(100, 220, 160),
                Color.FromArgb(255, 130, 110))
        Catch ex As Exception
            lblStatusText.Text = $"  ✖  Lỗi: {ex.Message}"
            lblStatusText.ForeColor = Color.FromArgb(255, 130, 110)
        End Try
    End Sub

    Private Sub btnPerformances_Click(s As Object, e As EventArgs) Handles btnPerformances.Click
        Call New Forms.frmPerformanceMaster().ShowDialog(Me)
    End Sub
    Private Sub btnBooking_Click(s As Object, e As EventArgs) Handles btnBooking.Click
        Call New Forms.frmBooking().ShowDialog(Me)
    End Sub
    Private Sub btnSeatAssignment_Click(s As Object, e As EventArgs) Handles btnSeatAssignment.Click
        Call New Forms.frmSeatAssignment().ShowDialog(Me)
    End Sub
    Private Sub btnReport_Click(s As Object, e As EventArgs) Handles btnReport.Click
        Call New Forms.frmReport().ShowDialog(Me)
    End Sub
    Private Sub btnExit_Click(s As Object, e As EventArgs) Handles btnExit.Click
        If AppTheme.Confirm("Bạn có chắc muốn thoát không?", "Xác nhận thoát") Then
            Application.Exit()
        End If
    End Sub
End Class
