Imports System.Windows.Forms
Imports System.Drawing
Imports System.Collections.Generic
Imports TheaterTicketSystem.Helpers

Namespace Forms
    Public Class frmSeatAssignment
        Inherits Form

        Private Const ROWS As Integer = 10
        Private Const COLS As Integer = 10
        Private ReadOnly ROW_LABELS As String() = {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J"}

        ' Bảng màu trạng thái ghế
        Private ReadOnly CLR_EMPTY As Color = Color.White
        Private ReadOnly CLR_SELECTED As Color = Color.FromArgb(41, 128, 185)   ' Xanh dương — đang chọn
        Private ReadOnly CLR_TAKEN As Color = Color.FromArgb(192, 57, 43)    ' Đỏ — người khác
        Private ReadOnly CLR_MINE As Color = Color.FromArgb(39, 174, 96)    ' Xanh lá — booking này

        Private _currentMap As SeatMapResponse = Nothing
        Private _selectedSeats As New HashSet(Of String)()

        Private WithEvents cboBooking As ComboBox
        Private WithEvents btnSave As Button
        Private WithEvents btnClear As Button
        Private WithEvents btnClose As Button
        Private pnlMap As Panel
        Private lblInfo As Label
        Private lblCount As Label
        Private dgvSeats As DataGridView
        Private _btns(ROWS - 1, COLS - 1) As Button

        Public Sub New()
            InitializeComponents()
            LoadBookingsAsync()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Gán Ghế"
            Me.Size = New Size(1150, 740)
            Me.MinimumSize = New Size(1050, 680)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.BackColor = AppTheme.Surface
            Me.Font = AppTheme.FontBase

            ' Header
            Me.Controls.Add(AppTheme.MakeHeaderPanel("Gán Ghế — Sơ Đồ Nhà Hát",
                "Chọn booking để tự động tải sơ đồ ghế"))

            ' ── Booking selector bar ─────────────────────────────
            Dim pnlSel As New Panel() With {
                .Location = New Point(0, 72), .Size = New Size(1150, 52),
                .BackColor = Color.FromArgb(235, 241, 248)
            }
            pnlSel.Controls.Add(New Label() With {
                .Text = "Chọn Booking:", .Location = New Point(14, 15),
                .AutoSize = True, .Font = AppTheme.FontMediumBold, .ForeColor = AppTheme.Primary
            })
            cboBooking = New ComboBox() With {
                .Location = New Point(140, 12), .Size = New Size(680, 28),
                .DropDownStyle = ComboBoxStyle.DropDownList, .Font = AppTheme.FontBase
            }
            pnlSel.Controls.Add(cboBooking)
            Me.Controls.Add(pnlSel)

            ' ── Left: Sơ đồ ─────────────────────────────────────
            Dim pnlLeft As New Panel() With {
                .Location = New Point(0, 124),
                .Size = New Size(730, 576),
                .BackColor = Color.White
            }

            ' Legend
            Dim pnlLeg As New Panel() With {
                .Location = New Point(12, 10), .Size = New Size(706, 36),
                .BackColor = AppTheme.Surface
            }
            AddHandler pnlLeg.Paint, Sub(s As Object, e As PaintEventArgs)
                                         e.Graphics.DrawRectangle(New Pen(AppTheme.Border, 1), 0, 0, pnlLeg.Width - 1, pnlLeg.Height - 1)
                                     End Sub
            Dim legendItems = New List(Of (Color, String)) From {
                (CLR_EMPTY, "Trống"),
                (CLR_SELECTED, "Đang chọn"),
                (CLR_MINE, "Đã gán (booking này)"),
                (CLR_TAKEN, "Đã gán (người khác)")
            }
            Dim lx2 = 12
            For Each item In legendItems
                pnlLeg.Controls.Add(New Panel() With {
                    .Location = New Point(lx2, 10), .Size = New Size(14, 14),
                    .BackColor = item.Item1,
                    .BorderStyle = If(item.Item1 = CLR_EMPTY, BorderStyle.FixedSingle, BorderStyle.None)
                })
                pnlLeg.Controls.Add(New Label() With {
                    .Text = item.Item2, .Location = New Point(lx2 + 18, 11),
                    .AutoSize = True, .Font = AppTheme.FontSmall, .ForeColor = AppTheme.TextPrimary
                })
                lx2 += 160
            Next
            pnlLeft.Controls.Add(pnlLeg)

            ' Stage label
            Dim pnlStage As New Panel() With {
                .Location = New Point(80, 52), .Size = New Size(430, 24),
                .BackColor = AppTheme.PrimaryDark
            }
            pnlStage.Controls.Add(New Label() With {
                .Text = "━━━━━━━━━━  SÂN KHẤU  ━━━━━━━━━━",
                .ForeColor = Color.White, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
                .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter
            })
            pnlLeft.Controls.Add(pnlStage)

            ' Column headers
            Dim btnW = 56, btnH = 38
            Dim startX = 74, mapY = 84
            For c = 0 To COLS - 1
                pnlLeft.Controls.Add(New Label() With {
                    .Text = CStr(c + 1),
                    .Location = New Point(startX + c * (btnW + 2), mapY - 18),
                    .Size = New Size(btnW, 16),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Font = New Font("Segoe UI", 8, FontStyle.Bold),
                    .ForeColor = AppTheme.TextSecondary
                })
            Next

            ' Seat buttons panel
            pnlMap = New Panel() With {
                .Location = New Point(10, 80),
                .Size = New Size(710, 480),
                .BackColor = Color.White
            }
            For r = 0 To ROWS - 1
                ' Row label
                pnlMap.Controls.Add(New Label() With {
                    .Text = ROW_LABELS(r),
                    .Location = New Point(4, r * (btnH + 3) + 10),
                    .Size = New Size(22, btnH),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
                    .ForeColor = AppTheme.Primary
                })
                For c = 0 To COLS - 1
                    Dim btn As New Button() With {
                        .Text = $"{ROW_LABELS(r)}{c + 1}",
                        .Location = New Point(startX - 10 + c * (btnW + 2), r * (btnH + 3)),
                        .Size = New Size(btnW, btnH),
                        .BackColor = CLR_EMPTY,
                        .FlatStyle = FlatStyle.Flat,
                        .Font = New Font("Segoe UI", 7.5F),
                        .Cursor = Cursors.Hand,
                        .Tag = $"{ROW_LABELS(r)}{c + 1}",
                        .Enabled = False
                    }
                    btn.FlatAppearance.BorderColor = AppTheme.Border
                    btn.FlatAppearance.BorderSize = 1
                    AddHandler btn.Click, AddressOf OnSeatClick
                    _btns(r, c) = btn
                    pnlMap.Controls.Add(btn)
                Next
            Next
            pnlLeft.Controls.Add(pnlMap)
            Me.Controls.Add(pnlLeft)

            ' ── Right: Thông tin + danh sách ────────────────────
            Dim pnlRight As New Panel() With {
                .Location = New Point(730, 124),
                .Size = New Size(420, 576),
                .BackColor = Color.White,
                .Padding = New Padding(12)
            }
            AddHandler pnlRight.Paint, Sub(s As Object, e As PaintEventArgs)
                                           e.Graphics.DrawLine(New Pen(AppTheme.Border, 1), 0, 0, 0, pnlRight.Height)
                                       End Sub

            lblInfo = New Label() With {
                .Text = "Chưa chọn booking",
                .Location = New Point(12, 12), .Size = New Size(396, 116),
                .BackColor = AppTheme.Surface,
                .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextPrimary,
                .Padding = New Padding(10)
            }
            AddHandler lblInfo.Paint, Sub(s As Object, e As PaintEventArgs)
                                          e.Graphics.DrawRectangle(New Pen(AppTheme.Border, 1), 0, 0, lblInfo.Width - 1, lblInfo.Height - 1)
                                          e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(230, 241, 255)), 0, 0, 4, lblInfo.Height)
                                      End Sub

            lblCount = New Label() With {
                .Text = "Đã chọn: 0 / 0 ghế",
                .Location = New Point(12, 136), .Size = New Size(396, 32),
                .Font = AppTheme.FontMediumBold, .ForeColor = AppTheme.Primary
            }

            pnlRight.Controls.Add(New Label() With {
                .Text = "DANH SÁCH GHẾ ĐÃ GÁN:",
                .Location = New Point(12, 175), .AutoSize = True,
                .Font = AppTheme.FontBold, .ForeColor = AppTheme.TextPrimary
            })

            dgvSeats = New DataGridView() With {
                .Location = New Point(12, 198), .Size = New Size(396, 270)
            }
            AppTheme.ApplyGridStyle(dgvSeats, AppTheme.Accent)

            btnSave = AppTheme.MakeButton("💾  Lưu Ghế", AppTheme.Success,
                                           New Size(180, 44), New Font("Segoe UI", 11, FontStyle.Bold))
            btnSave.Location = New Point(12, 480)
            btnSave.Enabled = False
            btnClear = AppTheme.MakeButton("Xóa chọn", AppTheme.Warning, New Size(100, 44))
            btnClear.Location = New Point(204, 480)
            btnClear.Enabled = False
            btnClose = AppTheme.MakeButton("Đóng", AppTheme.PrimaryDark, New Size(88, 44))
            btnClose.Location = New Point(320, 480)

            pnlRight.Controls.AddRange({lblInfo, lblCount, dgvSeats, btnSave, btnClear, btnClose})
            Me.Controls.Add(pnlRight)
        End Sub

        ' ── Dữ liệu ─────────────────────────────────────────────
        Private Async Sub LoadBookingsAsync()
            Try
                Dim list = Await ApiClient.GetAsync(Of List(Of BookingDto))("bookings")
                cboBooking.Items.Clear()
                For Each b In list
                    If b.Status <> "cancelled" Then
                        cboBooking.Items.Add(New KeyValuePair(Of Integer, String)(b.Id,
                            $"#{b.Id}  {b.CustomerName}  —  {b.PlayName}  ({b.StartTimeFormatted})  |  {b.Quantity} vé  |  Đã gán: {b.AssignedSeats}"))
                    End If
                Next
                cboBooking.DisplayMember = "Value" : cboBooking.ValueMember = "Key"
                If cboBooking.Items.Count > 0 Then cboBooking.SelectedIndex = 0
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải danh sách booking: {ex.Message}")
            End Try
        End Sub

        Private Async Sub LoadSeatMapAsync()
            If cboBooking.SelectedItem Is Nothing Then Return
            Dim kv = CType(cboBooking.SelectedItem, KeyValuePair(Of Integer, String))
            Try
                _currentMap = Await ApiClient.GetAsync(Of SeatMapResponse)($"seatassignments/seatmap/{kv.Key}")
                _selectedSeats.Clear()
                For Each s In _currentMap.AssignedSeats
                    _selectedSeats.Add(s)
                Next

                lblInfo.Text =
                    $"Booking #{_currentMap.BookingId}" & vbCrLf &
                    $"Khách: {_currentMap.CustomerName}" & vbCrLf &
                    $"Suất diễn: {_currentMap.PlayName}" & vbCrLf &
                    $"Giờ: {_currentMap.StartTime}" & vbCrLf &
                    $"Loại ghế: {_currentMap.SeatTypeName}" & vbCrLf &
                    $"Số vé: {_currentMap.Quantity}"

                RefreshMap()
                UpdateCount()
                Await LoadAssignedGridAsync()

                btnSave.Enabled = True : btnClear.Enabled = True
                For r = 0 To ROWS - 1
                    For c = 0 To COLS - 1
                        _btns(r, c).Enabled = True
                    Next
                Next
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải sơ đồ ghế: {ex.Message}")
            End Try
        End Sub

        Private Sub RefreshMap()
            For r = 0 To ROWS - 1
                For c = 0 To COLS - 1
                    Dim btn = _btns(r, c)
                    Dim key = $"{ROW_LABELS(r)}{c + 1}"
                    Dim clr As Color
                    If _currentMap IsNot Nothing AndAlso _currentMap.TakenSeats.Contains(key) Then
                        clr = CLR_TAKEN : btn.Enabled = False : btn.Cursor = Cursors.No
                    ElseIf _currentMap IsNot Nothing AndAlso
                           _currentMap.AssignedSeats.Contains(key) AndAlso
                           _selectedSeats.Contains(key) Then
                        clr = CLR_MINE : btn.Enabled = True : btn.Cursor = Cursors.Hand
                    ElseIf _selectedSeats.Contains(key) Then
                        clr = CLR_SELECTED : btn.Enabled = True : btn.Cursor = Cursors.Hand
                    Else
                        clr = CLR_EMPTY
                        btn.Enabled = (_currentMap IsNot Nothing)
                        btn.Cursor = If(_currentMap IsNot Nothing, Cursors.Hand, Cursors.Default)
                    End If
                    btn.BackColor = clr
                    btn.ForeColor = If(clr = CLR_EMPTY, AppTheme.TextPrimary, Color.White)
                    btn.FlatAppearance.BorderColor = If(clr = CLR_EMPTY, AppTheme.Border, ControlPaint.Dark(clr, 0.15F))
                Next
            Next
        End Sub

        Private Sub UpdateCount()
            If _currentMap Is Nothing Then lblCount.Text = "Đã chọn: 0 / 0 ghế" : Return
            Dim chosen = _selectedSeats.Count
            Dim total = _currentMap.Quantity
            lblCount.Text = $"Đã chọn: {chosen} / {total} ghế"
            lblCount.ForeColor = If(chosen = total, AppTheme.Success,
                                 If(chosen > total, AppTheme.Danger, AppTheme.Primary))
        End Sub

        Private Async Function LoadAssignedGridAsync() As Task
            Try
                Dim list = Await ApiClient.GetAsync(Of List(Of SeatAssignmentDto))(
                    $"seatassignments/booking/{_currentMap.BookingId}")
                dgvSeats.Rows.Clear() : dgvSeats.Columns.Clear()
                dgvSeats.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Vị trí ghế"})
                dgvSeats.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Thời gian gán"})
                For Each a In list
                    dgvSeats.Rows.Add(a.SeatLabel, a.AssignedAt.ToString("dd/MM/yyyy HH:mm"))
                Next
            Catch
            End Try
        End Function

        ' ── Seat click ──────────────────────────────────────────
        Private Sub OnSeatClick(sender As Object, e As EventArgs)
            If _currentMap Is Nothing Then Return
            Dim key = CType(sender, Button).Tag.ToString()
            If _currentMap.TakenSeats.Contains(key) Then Return
            If _selectedSeats.Contains(key) Then
                _selectedSeats.Remove(key)
            Else
                If _selectedSeats.Count >= _currentMap.Quantity Then
                    AppTheme.ShowWarning(
                        $"Bạn đã chọn đủ {_currentMap.Quantity} ghế theo số vé đã đặt." & vbCrLf &
                        "Hãy bỏ chọn một ghế trước khi chọn thêm.",
                        "Vượt quá số lượng")
                    Return
                End If
                _selectedSeats.Add(key)
            End If
            RefreshMap()
            UpdateCount()
        End Sub

        ' ── Combobox: tự động load khi chọn ─────────────────────
        Private Sub cboBooking_SelectedIndexChanged(s As Object, e As EventArgs) Handles cboBooking.SelectedIndexChanged
            LoadSeatMapAsync()
        End Sub

        Private Async Sub btnSave_Click(s As Object, e As EventArgs) Handles btnSave.Click
            If _currentMap Is Nothing Then Return
            Dim diff = _currentMap.Quantity - _selectedSeats.Count
            If diff <> 0 Then
                AppTheme.ShowWarning(
                    If(diff > 0,
                       $"Còn thiếu {diff} ghế so với số vé ({_currentMap.Quantity}).",
                       $"Đã chọn dư {-diff} ghế so với số vé ({_currentMap.Quantity})."),
                    "Số ghế chưa khớp")
                Return
            End If

            Dim seatList = String.Join(", ", _selectedSeats)
            If Not AppTheme.Confirm(
                $"Xác nhận lưu {_selectedSeats.Count} ghế cho Booking #{_currentMap.BookingId}:{vbCrLf}{seatList}",
                "Xác nhận lưu ghế") Then Return

            Try
                Await ApiClient.PostNoResultAsync(Of SaveSeatsRequest)("seatassignments",
                    New SaveSeatsRequest() With {
                        .BookingId = _currentMap.BookingId,
                        .Seats = New List(Of String)(_selectedSeats)
                    })
                AppTheme.ShowInfo(
                    $"Đã lưu thành công {_selectedSeats.Count} ghế cho Booking #{_currentMap.BookingId}!",
                    "Lưu thành công")
                LoadSeatMapAsync()
                LoadBookingsAsync()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi khi lưu ghế: {ex.Message}")
            End Try
        End Sub

        Private Sub btnClear_Click(s As Object, e As EventArgs) Handles btnClear.Click
            _selectedSeats.Clear() : RefreshMap() : UpdateCount()
        End Sub

        Private Sub btnClose_Click(s As Object, e As EventArgs) Handles btnClose.Click
            Me.Close()
        End Sub
    End Class
End Namespace
