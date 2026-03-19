Imports System.Windows.Forms
Imports System.Drawing
Imports System.Collections.Generic
Imports TheaterTicketSystem.Helpers

Namespace Forms
    Public Class frmReport
        Inherits Form

        Private WithEvents cboPerformance As ComboBox
        Private WithEvents btnLoad        As Button
        Private WithEvents btnClose       As Button
        Private dgvSummary As DataGridView
        Private dgvDetail  As DataGridView
        Private lblSumCount  As Label
        Private lblDetCount  As Label
        Private _performances As New List(Of PerformanceDto)()

        Public Sub New()
            InitializeComponents()
            LoadPerformancesAsync()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Báo Cáo Doanh Thu"
            Me.Size = New Size(920, 680)
            Me.MinimumSize = New Size(860, 600)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.BackColor = AppTheme.Surface
            Me.Font = AppTheme.FontBase

            Me.Controls.Add(AppTheme.MakeHeaderPanel("Báo Cáo & Thống Kê",
                "Thống kê số lượng ghế và doanh thu theo từng suất diễn"))

            ' Filter bar
            Dim pnlFilter As New Panel() With {
                .Location = New Point(0, 72), .Size = New Size(920, 52),
                .BackColor = Color.FromArgb(235, 245, 240)
            }
            pnlFilter.Controls.Add(New Label() With {
                .Text = "Suất diễn:", .Location = New Point(14, 15),
                .AutoSize = True, .Font = AppTheme.FontBold, .ForeColor = AppTheme.Primary
            })
            cboPerformance = New ComboBox() With {
                .Location = New Point(105, 12), .Size = New Size(460, 28),
                .DropDownStyle = ComboBoxStyle.DropDownList, .Font = AppTheme.FontBase
            }
            btnLoad = AppTheme.MakeButton("📊  Xem Báo Cáo", AppTheme.Accent,
                                          New Size(148, 32), New Font("Segoe UI", 9.5F, FontStyle.Bold))
            btnLoad.Location = New Point(578, 10)
            pnlFilter.Controls.AddRange({cboPerformance, btnLoad})
            Me.Controls.Add(pnlFilter)

            ' ── Section 1: Tổng hợp ──────────────────────────────
            Dim pnlS1 As New Panel() With {
                .Location = New Point(12, 134), .Size = New Size(896, 230),
                .BackColor = Color.White
            }
            AddHandler pnlS1.Paint, Sub(s As Object, e As PaintEventArgs)
                e.Graphics.DrawRectangle(New Pen(AppTheme.Border, 1), 0, 0, pnlS1.Width - 1, pnlS1.Height - 1)
            End Sub

            Dim hdr1 As New Panel() With {
                .Location = New Point(0, 0), .Size = New Size(896, 36),
                .BackColor = AppTheme.Accent
            }
            hdr1.Controls.Add(New Label() With {
                .Text = "  THỐNG KÊ TỔNG HỢP", .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 10, FontStyle.Bold),
                .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleLeft
            })
            lblSumCount = New Label() With {
                .Text = "", .Dock = DockStyle.Right,
                .Width = 100, .Font = AppTheme.FontSmall,
                .ForeColor = Color.FromArgb(200, 255, 255, 255),
                .TextAlign = ContentAlignment.MiddleRight,
                .Padding = New Padding(0, 0, 10, 0)
            }
            hdr1.Controls.Add(lblSumCount)
            pnlS1.Controls.Add(hdr1)

            dgvSummary = New DataGridView() With {
                .Location = New Point(0, 36), .Size = New Size(896, 194)
            }
            AppTheme.ApplyGridStyle(dgvSummary, AppTheme.Accent)
            pnlS1.Controls.Add(dgvSummary)
            Me.Controls.Add(pnlS1)

            ' ── Section 2: Chi tiết ──────────────────────────────
            Dim pnlS2 As New Panel() With {
                .Location = New Point(12, 376), .Size = New Size(896, 248),
                .BackColor = Color.White
            }
            AddHandler pnlS2.Paint, Sub(s As Object, e As PaintEventArgs)
                e.Graphics.DrawRectangle(New Pen(AppTheme.Border, 1), 0, 0, pnlS2.Width - 1, pnlS2.Height - 1)
            End Sub

            Dim hdr2 As New Panel() With {
                .Location = New Point(0, 0), .Size = New Size(896, 36),
                .BackColor = AppTheme.Primary
            }
            hdr2.Controls.Add(New Label() With {
                .Text = "  CHI TIẾT BOOKING", .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 10, FontStyle.Bold),
                .ForeColor = Color.White, .TextAlign = ContentAlignment.MiddleLeft
            })
            lblDetCount = New Label() With {
                .Text = "", .Dock = DockStyle.Right,
                .Width = 100, .Font = AppTheme.FontSmall,
                .ForeColor = Color.FromArgb(200, 255, 255, 255),
                .TextAlign = ContentAlignment.MiddleRight,
                .Padding = New Padding(0, 0, 10, 0)
            }
            hdr2.Controls.Add(lblDetCount)
            pnlS2.Controls.Add(hdr2)

            dgvDetail = New DataGridView() With {
                .Location = New Point(0, 36), .Size = New Size(896, 212)
            }
            AppTheme.ApplyGridStyle(dgvDetail)
            dgvDetail.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
            pnlS2.Controls.Add(dgvDetail)
            Me.Controls.Add(pnlS2)

            ' Footer
            btnClose = AppTheme.MakeButton("Đóng", AppTheme.PrimaryDark, New Size(96, 34))
            btnClose.Location = New Point(812, 636)
            Me.Controls.Add(btnClose)
        End Sub

        Private Async Sub LoadPerformancesAsync()
            Try
                _performances = Await ApiClient.GetAsync(Of List(Of PerformanceDto))("performances?Name=")
                cboPerformance.Items.Clear()
                cboPerformance.Items.Add(New KeyValuePair(Of Integer, String)(-1, "— Tất cả suất diễn —"))
                For Each p In _performances
                    cboPerformance.Items.Add(New KeyValuePair(Of Integer, String)(
                        p.Id, $"{p.PlayName}  —  {p.StartTime:dd/MM/yyyy HH:mm}"))
                Next
                cboPerformance.DisplayMember = "Value" : cboPerformance.ValueMember = "Key"
                If cboPerformance.Items.Count > 0 Then cboPerformance.SelectedIndex = 0
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải dữ liệu: {ex.Message}")
            End Try
        End Sub

        Private Async Sub btnLoad_Click(s As Object, e As EventArgs) Handles btnLoad.Click
            If cboPerformance.SelectedItem Is Nothing Then Return
            Dim kv = CType(cboPerformance.SelectedItem, KeyValuePair(Of Integer, String))
            Dim qs = If(kv.Key = -1, "", $"?performanceId={kv.Key}")
            Try
                ' Tổng hợp
                Dim sumList = Await ApiClient.GetAsync(Of List(Of ReportRowDto))($"seatassignments/report{qs}")
                dgvSummary.Rows.Clear() : dgvSummary.Columns.Clear()
                For Each h In {"Suất diễn", "Giờ diễn", "Loại ghế", "Vé đã đặt", "Ghế đã gán", "Doanh thu (₫)"}
                    dgvSummary.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = h})
                Next
                dgvSummary.Columns(3).Width = 80 : dgvSummary.Columns(3).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgvSummary.Columns(4).Width = 90 : dgvSummary.Columns(4).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgvSummary.Columns(5).Width = 130 : dgvSummary.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.None

                Dim totalRevenue = 0D
                For Each r In sumList
                    dgvSummary.Rows.Add(r.PlayName, r.StartTime, r.SeatTypeName,
                                        r.TotalBooked, r.TotalAssigned, $"{r.Revenue:N0} ₫")
                    totalRevenue += r.Revenue
                Next
                lblSumCount.Text = $"{sumList.Count} dòng"

                ' Chi tiết
                Dim detList = Await ApiClient.GetAsync(Of List(Of BookingDetailRowDto))($"seatassignments/report/details{qs}")
                dgvDetail.Rows.Clear() : dgvDetail.Columns.Clear()
                For Each h In {"ID", "Suất diễn", "Khách hàng", "Điện thoại", "Loại ghế", "SL", "Tổng tiền", "Trạng thái", "Ghế đã gán"}
                    dgvDetail.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = h})
                Next
                dgvDetail.Columns(0).Width = 42 : dgvDetail.Columns(0).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                dgvDetail.Columns(5).Width = 36 : dgvDetail.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.None

                For Each r In detList
                    Dim rowIdx = dgvDetail.Rows.Add(
                        r.BookingId, r.PlayName, r.CustomerName, r.CustomerPhone,
                        r.SeatTypeName, r.Quantity, $"{r.TotalAmount:N0} ₫",
                        r.Status, r.AssignedSeats)
                    ' Màu trạng thái
                    If r.Status = "confirmed" Then
                        dgvDetail.Rows(rowIdx).Cells(7).Style.ForeColor = AppTheme.Success
                    ElseIf r.Status = "cancelled" Then
                        dgvDetail.Rows(rowIdx).DefaultCellStyle.ForeColor = AppTheme.TextSecondary
                    End If
                Next
                lblDetCount.Text = $"{detList.Count} booking"

            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải báo cáo: {ex.Message}")
            End Try
        End Sub

        Private Sub btnClose_Click(s As Object, e As EventArgs) Handles btnClose.Click
            Me.Close()
        End Sub
    End Class
End Namespace
