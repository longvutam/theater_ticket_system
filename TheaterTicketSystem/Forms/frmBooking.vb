Imports System.Windows.Forms
Imports System.Drawing
Imports System.Collections.Generic
Imports TheaterTicketSystem.Helpers

Namespace Forms
    Public Class frmBooking
        Inherits Form

        Private WithEvents cboPerformance As ComboBox
        Private WithEvents cboSeatType As ComboBox
        Private WithEvents txtCustomerName As TextBox
        Private WithEvents txtCustomerPhone As TextBox
        Private WithEvents nudQuantity As NumericUpDown
        Private WithEvents lblTotalAmount As Label
        Private WithEvents btnBook As Button
        Private WithEvents btnClearForm As Button
        Private WithEvents btnClose As Button
        Private WithEvents btnSearchPerf As Button
        Private WithEvents txtSearchPerf As TextBox
        Private WithEvents btnDeleteBooking As Button
        Private dgvBookings As DataGridView
        Private lblBookingCount As Label

        Private _seatTypes As New List(Of SeatTypeDto)()
        Private _performances As New List(Of PerformanceDto)()
        Private _bookings As New List(Of BookingDto)()

        Public Sub New()
            InitializeComponents()
            LoadAllAsync()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Đặt Vé"
            Me.Size = New Size(1020, 680)
            Me.MinimumSize = New Size(960, 620)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.BackColor = AppTheme.Surface
            Me.Font = AppTheme.FontBase

            ' Header
            Me.Controls.Add(AppTheme.MakeHeaderPanel("Đặt Vé", "Đặt vé cho khách hàng và quản lý danh sách đã đặt"))

            ' ═══ LEFT PANEL — Form đặt vé ════════════════════════
            Dim pnlLeft As New Panel() With {
                .Location = New Point(0, 72),
                .Size = New Size(380, 578),
                .BackColor = Color.White
            }

            ' Viền phải nhẹ
            AddHandler pnlLeft.Paint, Sub(s As Object, e As PaintEventArgs)
                                          e.Graphics.DrawLine(New Pen(AppTheme.Border, 1),
                    pnlLeft.Width - 1, 0, pnlLeft.Width - 1, pnlLeft.Height)
                                      End Sub

            Dim y = 20 : Dim lx = 20 : Dim cx = 152 : Dim cw = 206

            pnlLeft.Controls.Add(New Label() With {
                .Text = "THÔNG TIN ĐẶT VÉ",
                .Location = New Point(lx, y), .AutoSize = True,
                .Font = New Font("Segoe UI", 10, FontStyle.Bold),
                .ForeColor = AppTheme.Primary
            }) : y += 34

            ' Tìm suất diễn
            pnlLeft.Controls.Add(Lbl("Tìm suất diễn:", lx, y + 5))
            txtSearchPerf = AppTheme.MakeTextBox("Tên vở diễn...", 140)
            txtSearchPerf.Location = New Point(cx, y)
            btnSearchPerf = AppTheme.MakeButton("Tìm", AppTheme.PrimaryLight, New Size(56, 28), New Font("Segoe UI", 8.5F))
            btnSearchPerf.Location = New Point(cx + 147, y)
            pnlLeft.Controls.AddRange({txtSearchPerf, btnSearchPerf}) : y += 40

            ' Suất diễn
            pnlLeft.Controls.Add(Lbl("Suất diễn *:", lx, y + 5))
            cboPerformance = New ComboBox() With {
                .Location = New Point(cx, y), .Size = New Size(cw, 28),
                .DropDownStyle = ComboBoxStyle.DropDownList, .Font = AppTheme.FontBase
            }
            pnlLeft.Controls.Add(cboPerformance) : y += 40

            ' Khách hàng
            pnlLeft.Controls.Add(Lbl("Tên khách hàng *:", lx, y + 5))
            txtCustomerName = AppTheme.MakeTextBox("Họ và tên...", cw)
            txtCustomerName.Location = New Point(cx, y)
            pnlLeft.Controls.Add(txtCustomerName) : y += 40

            ' SĐT
            pnlLeft.Controls.Add(Lbl("Số điện thoại:", lx, y + 5))
            txtCustomerPhone = AppTheme.MakeTextBox("0xxxxxxxxx", cw)
            txtCustomerPhone.Location = New Point(cx, y)
            pnlLeft.Controls.Add(txtCustomerPhone) : y += 40

            ' Loại ghế
            pnlLeft.Controls.Add(Lbl("Loại ghế *:", lx, y + 5))
            cboSeatType = New ComboBox() With {
                .Location = New Point(cx, y), .Size = New Size(cw, 28),
                .DropDownStyle = ComboBoxStyle.DropDownList, .Font = AppTheme.FontBase
            }
            pnlLeft.Controls.Add(cboSeatType) : y += 40

            ' Số lượng
            pnlLeft.Controls.Add(Lbl("Số lượng vé *:", lx, y + 5))
            nudQuantity = New NumericUpDown() With {
                .Location = New Point(cx, y), .Size = New Size(90, 28),
                .Minimum = 1, .Maximum = 50, .Value = 1, .Font = AppTheme.FontBase
            }
            pnlLeft.Controls.Add(New Label() With {
                .Text = "vé", .Location = New Point(cx + 98, y + 6),
                .AutoSize = True, .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextSecondary
            })
            pnlLeft.Controls.Add(nudQuantity) : y += 50

            ' Tổng tiền box
            Dim pnlTotal As New Panel() With {
                .Location = New Point(lx, y), .Size = New Size(340, 56),
                .BackColor = AppTheme.Surface
            }
            AddHandler pnlTotal.Paint, Sub(s As Object, e As PaintEventArgs)
                                           e.Graphics.DrawRectangle(New Pen(AppTheme.Accent, 2), 0, 0, pnlTotal.Width - 1, pnlTotal.Height - 1)
                                       End Sub
            pnlTotal.Controls.Add(New Label() With {
                .Text = "TỔNG TIỀN:", .Location = New Point(14, 16),
                .AutoSize = True, .Font = AppTheme.FontBold, .ForeColor = AppTheme.TextPrimary
            })
            lblTotalAmount = New Label() With {
                .Text = "0 ₫", .Location = New Point(118, 12),
                .AutoSize = True,
                .Font = New Font("Segoe UI", 15, FontStyle.Bold),
                .ForeColor = AppTheme.Danger
            }
            pnlTotal.Controls.Add(lblTotalAmount)
            pnlLeft.Controls.Add(pnlTotal) : y += 70

            ' Nút đặt vé
            btnBook = AppTheme.MakeButton("🎫  ĐẶT VÉ NGAY", AppTheme.Accent,
                                          New Size(180, 42), New Font("Segoe UI", 11, FontStyle.Bold))
            btnBook.Location = New Point(lx, y)
            btnClearForm = AppTheme.MakeButton("Xóa form", AppTheme.TextSecondary,
                                               New Size(110, 42), New Font("Segoe UI", 9))
            btnClearForm.Location = New Point(lx + 190, y)
            pnlLeft.Controls.AddRange({btnBook, btnClearForm})

            ' ═══ RIGHT PANEL — Danh sách ════════════════════════
            Dim pnlRight As New Panel() With {
                .Location = New Point(380, 72),
                .Size = New Size(640, 578),
                .BackColor = Color.White
            }

            Dim pnlRHeader As New Panel() With {
                .Dock = DockStyle.Top, .Height = 44,
                .BackColor = AppTheme.Surface
            }
            AddHandler pnlRHeader.Paint, Sub(s As Object, e As PaintEventArgs)
                                             e.Graphics.DrawLine(New Pen(AppTheme.Border, 1), 0, pnlRHeader.Height - 1, pnlRHeader.Width, pnlRHeader.Height - 1)
                                         End Sub
            pnlRHeader.Controls.Add(New Label() With {
                .Text = "DANH SÁCH VÉ ĐÃ ĐẶT",
                .Location = New Point(14, 12), .AutoSize = True,
                .Font = New Font("Segoe UI", 10, FontStyle.Bold), .ForeColor = AppTheme.Primary
            })
            lblBookingCount = New Label() With {
                .Text = "0 vé", .Location = New Point(245, 14),
                .AutoSize = True, .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextSecondary
            }
            pnlRHeader.Controls.Add(lblBookingCount)

            dgvBookings = New DataGridView() With {
                .Location = New Point(0, 44),
                .Size = New Size(640, 490),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            }
            AppTheme.ApplyGridStyle(dgvBookings, AppTheme.PrimaryLight)

            Dim pnlRFooter As New Panel() With {
                .Location = New Point(0, 534),
                .Size = New Size(640, 44),
                .BackColor = AppTheme.Surface
            }
            btnDeleteBooking = AppTheme.MakeButton("🗑  Hủy vé đã chọn", AppTheme.Danger,
                                                   New Size(160, 32), New Font("Segoe UI", 9))
            btnDeleteBooking.Location = New Point(12, 6)
            btnClose = AppTheme.MakeButton("Đóng", AppTheme.PrimaryDark,
                                           New Size(88, 32), New Font("Segoe UI", 9))
            btnClose.Location = New Point(540, 6)
            pnlRFooter.Controls.AddRange({btnDeleteBooking, btnClose})

            pnlRight.Controls.AddRange({pnlRHeader, dgvBookings, pnlRFooter})
            Me.Controls.AddRange({pnlLeft, pnlRight})
        End Sub

        Private Function Lbl(text As String, x As Integer, y As Integer) As Label
            Return New Label() With {
                .Text = text, .Location = New Point(x, y),
                .AutoSize = True, .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextPrimary
            }
        End Function

        ' ── Dữ liệu ─────────────────────────────────────────────
        Private Async Sub LoadAllAsync()
            Try
                _seatTypes = Await ApiClient.GetAsync(Of List(Of SeatTypeDto))("seattypes")
                _performances = Await ApiClient.GetAsync(Of List(Of PerformanceDto))("performances?Name=")
                BindSeatTypes()
                BindPerformances()
                Await LoadBookingsAsync()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải dữ liệu: {ex.Message}")
            End Try
        End Sub

        Private Sub BindSeatTypes()
            cboSeatType.Items.Clear()
            For Each st In _seatTypes
                cboSeatType.Items.Add(New KeyValuePair(Of Integer, String)(
                    st.Id, $"{st.Name}  —  {st.Price:N0} ₫"))
            Next
            cboSeatType.DisplayMember = "Value" : cboSeatType.ValueMember = "Key"
            If cboSeatType.Items.Count > 0 Then cboSeatType.SelectedIndex = 0
        End Sub

        Private Sub BindPerformances(Optional filter As String = "")
            cboPerformance.Items.Clear()
            For Each p In _performances
                If filter = "" OrElse p.PlayName.ToLower().Contains(filter.ToLower()) Then
                    cboPerformance.Items.Add(New KeyValuePair(Of Integer, String)(
                        p.Id, $"{p.PlayName}  —  {p.StartTime:dd/MM/yyyy HH:mm}"))
                End If
            Next
            cboPerformance.DisplayMember = "Value" : cboPerformance.ValueMember = "Key"
            If cboPerformance.Items.Count > 0 Then cboPerformance.SelectedIndex = 0
        End Sub

        Private Async Function LoadBookingsAsync() As Task
            _bookings = Await ApiClient.GetAsync(Of List(Of BookingDto))("bookings")
            dgvBookings.Rows.Clear() : dgvBookings.Columns.Clear()
            For Each h In {"ID", "Suất diễn", "Giờ diễn", "Khách hàng", "ĐT", "Loại ghế", "SL", "Tổng tiền", "Trạng thái", "Ghế đã gán"}
                dgvBookings.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = h})
            Next
            dgvBookings.Columns(0).Width = 42 : dgvBookings.Columns(0).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            dgvBookings.Columns(6).Width = 36 : dgvBookings.Columns(6).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            For Each b In _bookings
                Dim rowIdx = dgvBookings.Rows.Add(
                    b.Id, b.PlayName, b.StartTimeFormatted,
                    b.CustomerName, b.CustomerPhone, b.SeatTypeName,
                    b.Quantity, $"{b.TotalAmount:N0} ₫", b.Status, b.AssignedSeats)
                ' Màu theo trạng thái
                Dim row = dgvBookings.Rows(rowIdx)
                If b.Status = "confirmed" Then
                    row.DefaultCellStyle.ForeColor = AppTheme.Success
                ElseIf b.Status = "cancelled" Then
                    row.DefaultCellStyle.ForeColor = AppTheme.TextSecondary
                End If
            Next
            lblBookingCount.Text = $"{_bookings.Count} vé"
        End Function

        Private Sub UpdateTotal()
            If cboSeatType.SelectedItem Is Nothing Then Return
            Dim kv = CType(cboSeatType.SelectedItem, KeyValuePair(Of Integer, String))
            Dim st = _seatTypes.Find(Function(x) x.Id = kv.Key)
            If st IsNot Nothing Then
                lblTotalAmount.Text = $"{st.Price * CInt(nudQuantity.Value):N0} ₫"
            End If
        End Sub

        ' ── Events ──────────────────────────────────────────────
        Private Sub cboSeatType_SelectedIndexChanged(s As Object, e As EventArgs) Handles cboSeatType.SelectedIndexChanged
            UpdateTotal()
        End Sub
        Private Sub nudQuantity_ValueChanged(s As Object, e As EventArgs) Handles nudQuantity.ValueChanged
            UpdateTotal()
        End Sub
        Private Sub btnSearchPerf_Click(s As Object, e As EventArgs) Handles btnSearchPerf.Click
            BindPerformances(txtSearchPerf.Text.Trim())
        End Sub
        Private Sub txtSearchPerf_KeyDown(s As Object, e As KeyEventArgs) Handles txtSearchPerf.KeyDown
            If e.KeyCode = Keys.Enter Then btnSearchPerf_Click(Nothing, Nothing)
        End Sub

        Private Sub btnClearForm_Click(s As Object, e As EventArgs) Handles btnClearForm.Click
            txtCustomerName.Text = "" : txtCustomerPhone.Text = "" : nudQuantity.Value = 1
            If cboSeatType.Items.Count > 0 Then cboSeatType.SelectedIndex = 0
        End Sub

        Private Async Sub btnBook_Click(s As Object, e As EventArgs) Handles btnBook.Click
            If cboPerformance.SelectedItem Is Nothing Then
                AppTheme.ShowWarning("Vui lòng chọn suất diễn.", "Thiếu thông tin") : Return
            End If
            If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
                AppTheme.ShowWarning("Vui lòng nhập tên khách hàng.", "Thiếu thông tin")
                txtCustomerName.Focus() : Return
            End If
            If cboSeatType.SelectedItem Is Nothing Then
                AppTheme.ShowWarning("Vui lòng chọn loại ghế.", "Thiếu thông tin") : Return
            End If

            Dim perfKv = CType(cboPerformance.SelectedItem, KeyValuePair(Of Integer, String))
            Dim seatKv = CType(cboSeatType.SelectedItem, KeyValuePair(Of Integer, String))
            Dim st = _seatTypes.Find(Function(x) x.Id = seatKv.Key)
            Dim total = If(st IsNot Nothing, st.Price * CInt(nudQuantity.Value), 0D)

            If Not AppTheme.Confirm(
                $"Xác nhận đặt vé:{vbCrLf}" &
                $"  • Suất diễn: {perfKv.Value}{vbCrLf}" &
                $"  • Khách hàng: {txtCustomerName.Text.Trim()}{vbCrLf}" &
                $"  • Loại ghế: {seatKv.Value}{vbCrLf}" &
                $"  • Số lượng: {CInt(nudQuantity.Value)} vé{vbCrLf}" &
                $"  • Tổng tiền: {total:N0} ₫",
                "Xác nhận đặt vé") Then Return

            Try
                Await ApiClient.PostAsync(Of CreateBookingRequest, BookingDto)("bookings",
                    New CreateBookingRequest() With {
                        .PerformanceId = perfKv.Key,
                        .CustomerName = txtCustomerName.Text.Trim(),
                        .CustomerPhone = If(String.IsNullOrWhiteSpace(txtCustomerPhone.Text), Nothing,
                                            txtCustomerPhone.Text.Trim()),
                        .SeatTypeId = seatKv.Key,
                        .Quantity = CInt(nudQuantity.Value)
                    })
                AppTheme.ShowInfo(
                    "Đặt vé thành công!" & vbCrLf &
                    "Vui lòng vào mục ""Gán Ghế"" để chọn vị trí ghế.",
                    "Đặt vé thành công")
                btnClearForm_Click(Nothing, Nothing)
                Await LoadBookingsAsync()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi khi đặt vé: {ex.Message}")
            End Try
        End Sub

        Private Async Sub btnDeleteBooking_Click(s As Object, e As EventArgs) Handles btnDeleteBooking.Click
            If dgvBookings.SelectedRows.Count = 0 Then
                AppTheme.ShowInfo("Vui lòng chọn một vé để hủy.") : Return
            End If
            Dim id = CInt(dgvBookings.SelectedRows(0).Cells(0).Value)
            Dim name = dgvBookings.SelectedRows(0).Cells(3).Value?.ToString()
            If Not AppTheme.Confirm($"Hủy vé #{id} của khách ""{name}""?", "Xác nhận hủy vé") Then Return
            Try
                Await ApiClient.DeleteAsync($"bookings/{id}")
                AppTheme.ShowInfo("Đã hủy vé thành công.", "Hủy thành công")
                Await LoadBookingsAsync()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi khi hủy vé: {ex.Message}")
            End Try
        End Sub

        Private Sub btnClose_Click(s As Object, e As EventArgs) Handles btnClose.Click
            Me.Close()
        End Sub
    End Class
End Namespace
