Imports System.Windows.Forms
Imports System.Drawing
Imports System.Collections.Generic
Imports TheaterTicketSystem.Helpers

Namespace Forms

    Public Class frmPerformanceMaster
        Inherits Form

        Private WithEvents dgv          As DataGridView
        Private WithEvents btnAdd       As Button
        Private WithEvents btnEdit      As Button
        Private WithEvents btnDelete    As Button
        Private WithEvents btnRefresh   As Button
        Private WithEvents btnClose     As Button
        Private WithEvents btnSearch    As Button
        Private WithEvents txtSearch    As TextBox
        Private WithEvents dtpFrom      As DateTimePicker
        Private WithEvents dtpTo        As DateTimePicker
        Private WithEvents chkDate      As CheckBox
        Private lblCount                As Label
        Private _data As New List(Of PerformanceDto)()

        Public Sub New()
            InitializeComponents()
            LoadAsync()
        End Sub

        Private Sub InitializeComponents()
            Me.Text = "Quản Lý Suất Diễn"
            Me.Size = New Size(980, 640)
            Me.MinimumSize = New Size(860, 560)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.BackColor = AppTheme.Surface
            Me.Font = AppTheme.FontBase

            ' Header
            Dim header = AppTheme.MakeHeaderPanel("Quản Lý Suất Diễn",
                "Thêm mới, chỉnh sửa và tìm kiếm các suất diễn")
            Me.Controls.Add(header)

            ' Toolbar
            Dim toolbar As New Panel() With {
                .Location = New Point(0, 72), .Size = New Size(980, 56),
                .BackColor = AppTheme.Surface,
                .Padding = New Padding(10, 10, 10, 0)
            }

            txtSearch = AppTheme.MakeTextBox("Tìm theo tên vở diễn...", 210)
            txtSearch.Location = New Point(12, 13)

            btnSearch = AppTheme.MakeButton("Tìm kiếm", AppTheme.Primary, New Size(100, 30), New Font("Segoe UI", 9))
            btnSearch.Location = New Point(228, 12)

            chkDate = New CheckBox() With {
                .Text = "Lọc theo ngày:",
                .Location = New Point(345, 15), .AutoSize = True,
                .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextPrimary
            }
            dtpFrom = New DateTimePicker() With {
                .Location = New Point(465, 12), .Size = New Size(138, 28),
                .Format = DateTimePickerFormat.Short, .Enabled = False
            }
            Dim lblArrow As New Label() With {
                .Text = "→", .Location = New Point(608, 14), .AutoSize = True, .Font = AppTheme.FontBase
            }
            dtpTo = New DateTimePicker() With {
                .Location = New Point(626, 12), .Size = New Size(138, 28),
                .Format = DateTimePickerFormat.Short,
                .Value = DateTime.Today.AddMonths(2), .Enabled = False
            }
            toolbar.Controls.AddRange({txtSearch, btnSearch, chkDate, dtpFrom, lblArrow, dtpTo})
            Me.Controls.Add(toolbar)

            ' Separator
            Me.Controls.Add(AppTheme.MakeSeparator(128, 980))

            ' Grid
            dgv = New DataGridView() With {
                .Location = New Point(12, 136),
                .Size = New Size(956, 418),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            }
            AppTheme.ApplyGridStyle(dgv)
            Me.Controls.Add(dgv)

            ' Footer
            Dim footer = AppTheme.MakeFooter()
            lblCount = New Label() With {
                .Text = "0 suất diễn",
                .Location = New Point(12, 16), .AutoSize = True,
                .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextSecondary
            }
            btnAdd     = AppTheme.MakeButton("➕  Thêm mới",  AppTheme.Success,      New Size(126, 36))
            btnEdit    = AppTheme.MakeButton("✏  Chỉnh sửa", AppTheme.Primary,      New Size(120, 36))
            btnDelete  = AppTheme.MakeButton("🗑  Xóa",       AppTheme.Danger,       New Size(100, 36))
            btnRefresh = AppTheme.MakeButton("↻  Làm mới",   AppTheme.TextSecondary, New Size(110, 36))
            btnClose   = AppTheme.MakeButton("Đóng",          AppTheme.PrimaryDark,  New Size(88, 36))

            Dim bx = 956
            btnClose.Location   = New Point(bx - 88,  10) : bx -= 100
            btnRefresh.Location = New Point(bx - 110, 10) : bx -= 122
            btnDelete.Location  = New Point(bx - 100, 10) : bx -= 112
            btnEdit.Location    = New Point(bx - 120, 10) : bx -= 132
            btnAdd.Location     = New Point(bx - 126, 10)

            footer.Controls.AddRange({lblCount, btnAdd, btnEdit, btnDelete, btnRefresh, btnClose})
            Me.Controls.Add(footer)
        End Sub

        Private Sub AddCol(header As String, Optional width As Integer = 0)
            Dim c As New DataGridViewTextBoxColumn() With {.HeaderText = header}
            If width > 0 Then
                c.Width = width : c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End If
            dgv.Columns.Add(c)
        End Sub

        Private Async Sub LoadAsync(Optional name As String = "",
                                     Optional fd As DateTime? = Nothing,
                                     Optional td As DateTime? = Nothing)
            Try
                Dim qs = $"?Name={Uri.EscapeDataString(name)}"
                If fd.HasValue Then qs &= $"&FromDate={fd.Value:yyyy-MM-dd}"
                If td.HasValue Then qs &= $"&ToDate={td.Value:yyyy-MM-dd}"
                _data = Await ApiClient.GetAsync(Of List(Of PerformanceDto))($"performances{qs}")

                dgv.Rows.Clear() : dgv.Columns.Clear()
                AddCol("ID", 50)
                AddCol("Tên vở diễn")
                AddCol("Thời gian bắt đầu", 158)
                AddCol("Thời lượng", 110)
                AddCol("Địa điểm")
                AddCol("Tổng ghế", 82)

                For Each p In _data
                    dgv.Rows.Add(p.Id, p.PlayName,
                                 p.StartTime.ToString("dd/MM/yyyy  HH:mm"),
                                 $"{p.DurationMinutes} phút",
                                 p.Venue, p.TotalSeats)
                Next
                lblCount.Text = $"{_data.Count} suất diễn"
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi tải dữ liệu: {ex.Message}")
            End Try
        End Sub

        Private Function SelectedItem() As PerformanceDto
            If dgv.SelectedRows.Count = 0 Then Return Nothing
            Return _data.Find(Function(x) x.Id = CInt(dgv.SelectedRows(0).Cells(0).Value))
        End Function

        Private Sub chkDate_CheckedChanged(s As Object, e As EventArgs) Handles chkDate.CheckedChanged
            dtpFrom.Enabled = chkDate.Checked : dtpTo.Enabled = chkDate.Checked
        End Sub

        Private Sub btnSearch_Click(s As Object, e As EventArgs) Handles btnSearch.Click
            LoadAsync(txtSearch.Text.Trim(),
                      If(chkDate.Checked, CType(dtpFrom.Value.Date, DateTime?), Nothing),
                      If(chkDate.Checked, CType(dtpTo.Value.Date, DateTime?), Nothing))
        End Sub

        Private Sub txtSearch_KeyDown(s As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
            If e.KeyCode = Keys.Enter Then btnSearch_Click(Nothing, Nothing)
        End Sub

        Private Sub btnAdd_Click(s As Object, e As EventArgs) Handles btnAdd.Click
            If New frmPerformanceDetail(Nothing).ShowDialog(Me) = DialogResult.OK Then LoadAsync()
        End Sub

        Private Sub btnEdit_Click(s As Object, e As EventArgs) Handles btnEdit.Click
            Dim p = SelectedItem()
            If p Is Nothing Then
                AppTheme.ShowInfo("Vui lòng chọn một suất diễn để chỉnh sửa.") : Return
            End If
            If New frmPerformanceDetail(p).ShowDialog(Me) = DialogResult.OK Then LoadAsync()
        End Sub

        Private Async Sub btnDelete_Click(s As Object, e As EventArgs) Handles btnDelete.Click
            Dim p = SelectedItem()
            If p Is Nothing Then
                AppTheme.ShowInfo("Vui lòng chọn một suất diễn để xóa.") : Return
            End If
            If Not AppTheme.Confirm(
                    $"Bạn có chắc muốn xóa suất diễn ""{p.PlayName}""?" & vbCrLf &
                    "Toàn bộ vé đã đặt và ghế đã gán liên quan cũng sẽ bị xóa!",
                    "Xác nhận xóa") Then Return
            Try
                Await ApiClient.DeleteAsync($"performances/{p.Id}")
                AppTheme.ShowInfo("Đã xóa suất diễn thành công.", "Xóa thành công")
                LoadAsync()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi khi xóa: {ex.Message}")
            End Try
        End Sub

        Private Sub btnRefresh_Click(s As Object, e As EventArgs) Handles btnRefresh.Click
            txtSearch.Text = "" : chkDate.Checked = False : LoadAsync()
        End Sub

        Private Sub btnClose_Click(s As Object, e As EventArgs) Handles btnClose.Click
            Me.Close()
        End Sub

        Private Sub dgv_CellDoubleClick(s As Object, e As DataGridViewCellEventArgs) Handles dgv.CellDoubleClick
            If e.RowIndex >= 0 Then btnEdit_Click(Nothing, Nothing)
        End Sub
    End Class

    ' ══════════════════════════════════════════════════════════════
    ' frmPerformanceDetail
    ' ══════════════════════════════════════════════════════════════
    Public Class frmPerformanceDetail
        Inherits Form

        Private _existing As PerformanceDto
        Private WithEvents btnSave   As Button
        Private WithEvents btnCancel As Button
        Private txtPlayName    As TextBox
        Private dtpStartTime   As DateTimePicker
        Private nudDuration    As NumericUpDown
        Private txtVenue       As TextBox
        Private txtDescription As TextBox
        Private nudTotalSeats  As NumericUpDown

        Public Sub New(existing As PerformanceDto)
            _existing = existing
            InitializeComponents()
            If existing IsNot Nothing Then FillForm()
        End Sub

        Private Sub InitializeComponents()
            Dim isEdit = (_existing IsNot Nothing)
            Me.Text = If(isEdit, "Chỉnh Sửa Suất Diễn", "Thêm Suất Diễn Mới")
            Me.Size = New Size(510, 460)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False : Me.MinimizeBox = False
            Me.BackColor = AppTheme.Surface

            ' Header nhỏ
            Dim pnlHead As New Panel() With {
                .Dock = DockStyle.Top, .Height = 50,
                .BackColor = If(isEdit, AppTheme.Primary, AppTheme.Accent)
            }
            pnlHead.Controls.Add(New Panel() With {.Dock = DockStyle.Left, .Width = 4, .BackColor = Color.FromArgb(80, 255, 255, 255)})
            pnlHead.Controls.Add(New Label() With {
                .Text = If(isEdit, "Chỉnh sửa thông tin suất diễn", "Thêm suất diễn mới"),
                .ForeColor = Color.White, .Font = New Font("Segoe UI", 11, FontStyle.Bold),
                .Location = New Point(16, 14), .AutoSize = True
            })

            ' Vùng nhập liệu trắng
            Dim pnlBody As New Panel() With {
                .Location = New Point(0, 50), .Size = New Size(510, 348),
                .BackColor = Color.White
            }

            Dim y = 18 : Dim lx = 20 : Dim cx = 170 : Dim cw = 300

            F(pnlBody, "Tên vở diễn *", lx, y)
            txtPlayName = AppTheme.MakeTextBox("Nhập tên vở diễn...", cw)
            txtPlayName.Location = New Point(cx, y) : pnlBody.Controls.Add(txtPlayName) : y += 44

            F(pnlBody, "Thời gian bắt đầu *", lx, y)
            dtpStartTime = New DateTimePicker() With {
                .Location = New Point(cx, y), .Size = New Size(210, 28),
                .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd/MM/yyyy  HH:mm",
                .Value = DateTime.Today.AddDays(7).AddHours(19).AddMinutes(30)
            }
            pnlBody.Controls.Add(dtpStartTime) : y += 44

            F(pnlBody, "Thời lượng (phút) *", lx, y)
            nudDuration = New NumericUpDown() With {
                .Location = New Point(cx, y), .Size = New Size(110, 28),
                .Minimum = 1, .Maximum = 999, .Value = 120, .Font = AppTheme.FontBase
            }
            pnlBody.Controls.Add(New Label() With {.Text = "phút", .Location = New Point(cx + 118, y + 5), .AutoSize = True, .Font = AppTheme.FontBase})
            pnlBody.Controls.Add(nudDuration) : y += 44

            F(pnlBody, "Địa điểm *", lx, y)
            txtVenue = AppTheme.MakeTextBox("Nhà hát...", cw)
            txtVenue.Location = New Point(cx, y) : pnlBody.Controls.Add(txtVenue) : y += 44

            F(pnlBody, "Tổng số ghế", lx, y)
            nudTotalSeats = New NumericUpDown() With {
                .Location = New Point(cx, y), .Size = New Size(110, 28),
                .Minimum = 1, .Maximum = 100, .Value = 100, .Font = AppTheme.FontBase
            }
            pnlBody.Controls.Add(New Label() With {.Text = "ghế (tối đa 100)", .Location = New Point(cx + 118, y + 5), .AutoSize = True, .ForeColor = AppTheme.TextSecondary, .Font = AppTheme.FontSmall})
            pnlBody.Controls.Add(nudTotalSeats) : y += 44

            F(pnlBody, "Mô tả", lx, y)
            txtDescription = New TextBox() With {
                .Location = New Point(cx, y), .Size = New Size(cw, 64),
                .Multiline = True, .ScrollBars = ScrollBars.Vertical,
                .Font = AppTheme.FontBase, .BorderStyle = BorderStyle.FixedSingle
            }
            pnlBody.Controls.Add(txtDescription)

            ' Footer
            Dim footer As New Panel() With {
                .Location = New Point(0, 398), .Size = New Size(510, 56),
                .BackColor = AppTheme.Surface
            }
            pnlBody.Controls.Add(AppTheme.MakeSeparator(340, 510))

            btnSave = AppTheme.MakeButton(
                If(isEdit, "💾  Lưu thay đổi", "➕  Thêm suất diễn"),
                If(isEdit, AppTheme.Primary, AppTheme.Accent),
                New Size(160, 36))
            btnSave.Location = New Point(170, 10)
            btnCancel = AppTheme.MakeButton("Hủy", AppTheme.TextSecondary, New Size(88, 36))
            btnCancel.Location = New Point(340, 10)
            btnCancel.DialogResult = DialogResult.Cancel

            footer.Controls.AddRange({btnSave, btnCancel})
            Me.Controls.AddRange({pnlHead, pnlBody, footer})
            Me.AcceptButton = btnSave : Me.CancelButton = btnCancel
        End Sub

        Private Sub F(p As Panel, text As String, x As Integer, y As Integer)
            p.Controls.Add(New Label() With {
                .Text = text, .Location = New Point(x, y + 5),
                .AutoSize = True, .Font = AppTheme.FontBase, .ForeColor = AppTheme.TextPrimary
            })
        End Sub

        Private Sub FillForm()
            txtPlayName.Text = _existing.PlayName
            dtpStartTime.Value = _existing.StartTime
            nudDuration.Value = _existing.DurationMinutes
            txtVenue.Text = _existing.Venue
            txtDescription.Text = _existing.Description
            nudTotalSeats.Value = _existing.TotalSeats
        End Sub

        Private Async Sub btnSave_Click(s As Object, e As EventArgs) Handles btnSave.Click
            If String.IsNullOrWhiteSpace(txtPlayName.Text) Then
                AppTheme.ShowWarning("Vui lòng nhập tên vở diễn.", "Thiếu thông tin")
                txtPlayName.Focus() : Return
            End If
            If String.IsNullOrWhiteSpace(txtVenue.Text) Then
                AppTheme.ShowWarning("Vui lòng nhập địa điểm.", "Thiếu thông tin")
                txtVenue.Focus() : Return
            End If
            Dim body As New CreatePerformanceRequest() With {
                .PlayName = txtPlayName.Text.Trim(), .StartTime = dtpStartTime.Value,
                .DurationMinutes = CInt(nudDuration.Value), .Venue = txtVenue.Text.Trim(),
                .Description = txtDescription.Text.Trim(), .TotalSeats = CInt(nudTotalSeats.Value)
            }
            Try
                If _existing Is Nothing Then
                    Await ApiClient.PostAsync(Of CreatePerformanceRequest, PerformanceDto)("performances", body)
                    AppTheme.ShowInfo("Đã thêm suất diễn thành công!", "Thêm thành công")
                Else
                    Await ApiClient.PutAsync(Of CreatePerformanceRequest, PerformanceDto)($"performances/{_existing.Id}", body)
                    AppTheme.ShowInfo("Đã cập nhật suất diễn thành công!", "Cập nhật thành công")
                End If
                Me.DialogResult = DialogResult.OK : Me.Close()
            Catch ex As Exception
                AppTheme.ShowError($"Lỗi khi lưu: {ex.Message}")
            End Try
        End Sub
    End Class

End Namespace
