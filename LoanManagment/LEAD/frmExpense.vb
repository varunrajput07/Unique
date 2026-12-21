Public Class frmExpense

    '==================== COMMON VARIABLES ====================
    Private selectedLeadID As Integer = 0
    Private selectedLoginMisID As Integer = 0
    Private selectedExpenseID As Integer = 0
    Private loanAmount As Decimal = 0

    Private Sub frmExpense_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPaidByCombos()
        LoadModeCombos()
        LoadFiRcuPdCombo()
        LoadStatusCombos()

        dtpPFDate.Value = DateTime.Today
        dtpRMDate.Value = DateTime.Today
        dtpFiDate.Value = DateTime.Today
        dtpStaffDate.Value = DateTime.Today
        dtpBuilderDate.Value = DateTime.Today

        ClearAllTabs()
    End Sub

    '========================================================
    ' LOAD MASTERS
    '========================================================
    Private Sub LoadPaidByCombos()
        ssql = "SELECT ExpPaidByID, ExpPaidByName FROM ExpPaidByMst WHERE IsActive = 'Y' ORDER BY ExpPaidByName"
        dt = GetData(ssql)
        FillComboWithID(cmbPFPaidBy, dt, "ExpPaidByName", "ExpPaidByID")
        FillComboWithID(cmbRMPaidBy, dt, "ExpPaidByName", "ExpPaidByID")
        FillComboWithID(cmbFiPaidBy, dt, "ExpPaidByName", "ExpPaidByID")
        FillComboWithID(cmbStaffPaidBy, dt, "ExpPaidByName", "ExpPaidByID")
        FillComboWithID(cmbBuilderPaidBy, dt, "ExpPaidByName", "ExpPaidByID")
    End Sub

    Private Sub LoadModeCombos()
        ssql = "SELECT ExpModeID, ExpMode FROM ExpModeMst WHERE IsActive = 'Y' ORDER BY ExpMode"
        dt = GetData(ssql)
        FillComboWithID(cmbPFMode, dt, "ExpMode", "ExpModeID")
        FillComboWithID(cmbRMMode, dt, "ExpMode", "ExpModeID")
        FillComboWithID(cmbFiMode, dt, "ExpMode", "ExpModeID")
        FillComboWithID(cmbStaffMode, dt, "ExpMode", "ExpModeID")
        FillComboWithID(cmbBuilderMode, dt, "ExpMode", "ExpModeID")
    End Sub

    Private Sub LoadFiRcuPdCombo()
        ssql = "SELECT FiRcuPdID, FiRcuPd FROM FiRcuPdMst WHERE IsActive = 'Y' ORDER BY FiRcuPd"
        dt = GetData(ssql)
        FillComboWithID(cmbFiType, dt, "FiRcuPd", "FiRcuPdID")
    End Sub

    Private Sub LoadStatusCombos()
        Dim statusList As String() = {"PENDING", "PAID"}
        cmbStaffStatus.Items.Clear()
        cmbStaffStatus.Items.AddRange(statusList)
        cmbBuilderStatus.Items.Clear()
        cmbBuilderStatus.Items.AddRange(statusList)
    End Sub

    Private Sub FillComboWithID(cbo As ComboBox, data As DataTable, displayCol As String, valueCol As String)
        cbo.DataSource = Nothing
        cbo.DisplayMember = displayCol
        cbo.ValueMember = valueCol
        cbo.DataSource = data.Copy()
        cbo.SelectedIndex = -1
    End Sub

    '========================================================
    ' COMMON SEARCH SQL
    '========================================================
    Private Function GetSearchSQL(keyword As String) As String
        Return "SELECT " &
               "ld.LeadMisID, lgn.LoginMisID, " &
               "ld.CustName, ld.MobileNo, lgn.LoanAmount, ld.Product, " &
               "lgn.ApplicationNo, lgn.LoanNo, lgn.Stage AS LoginStage " &
               "FROM LeadMis ld WITH (NOLOCK) " &
               "INNER JOIN LoginMIS lgn WITH (NOLOCK) ON ld.LeadMisID = lgn.LeadID " &
               "WHERE ISNULL(ld.IsDelete,'N') <> 'Y' " &
               "AND (ld.CustName LIKE '%" & keyword & "%' " &
               "OR ld.MobileNo LIKE '%" & keyword & "%' " &
               "OR CAST(ld.LeadMisID AS VARCHAR) = '" & keyword & "' " &
               "OR CAST(lgn.LoginMisID AS VARCHAR) = '" & keyword & "' " &
               "OR ISNULL(lgn.ApplicationNo,'') LIKE '%" & keyword & "%' " &
               "OR ISNULL(lgn.LoanNo,'') LIKE '%" & keyword & "%') " &
               "ORDER BY lgn.LoginDate DESC, ld.LeadMisID DESC"
    End Function

    Private Sub SetGridHeaders(dgv As DataGridView)
        If dgv.Columns.Contains("LeadMisID") Then dgv.Columns("LeadMisID").Visible = False
        If dgv.Columns.Contains("LoginMisID") Then dgv.Columns("LoginMisID").Visible = False
        If dgv.Columns.Contains("CustName") Then dgv.Columns("CustName").HeaderText = "Customer Name"
        If dgv.Columns.Contains("MobileNo") Then dgv.Columns("MobileNo").HeaderText = "Mobile"
        If dgv.Columns.Contains("LoanAmount") Then dgv.Columns("LoanAmount").HeaderText = "Loan Amount"
        If dgv.Columns.Contains("Product") Then dgv.Columns("Product").HeaderText = "Product"
        If dgv.Columns.Contains("ApplicationNo") Then dgv.Columns("ApplicationNo").HeaderText = "App No"
        If dgv.Columns.Contains("LoanNo") Then dgv.Columns("LoanNo").HeaderText = "Loan No"
        If dgv.Columns.Contains("LoginStage") Then dgv.Columns("LoginStage").HeaderText = "Stage"
    End Sub

    '========================================================
    '                     PF TAB
    '========================================================
    Private Sub btnSearchPF_Click(sender As Object, e As EventArgs) Handles btnSearchPF.Click
        Try
            selectedLeadID = 0
            selectedLoginMisID = 0
            selectedExpenseID = 0
            loanAmount = 0
            ClearPFForm()

            Dim keyword As String = txtSearchPF.Text.Trim().Replace("'", "''")
            dt = GetData(GetSearchSQL(keyword))
            dgvPF.DataSource = dt
            SetGridHeaders(dgvPF)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No Login customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearchPF_Click(sender As Object, e As EventArgs) Handles btnClearSearchPF.Click
        txtSearchPF.Clear()
        btnSearchPF.PerformClick()
    End Sub

    Private Sub dgvPF_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPF.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvPF.Rows(e.RowIndex)
            selectedLeadID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            txtPFName.Text = row.Cells("CustName").Value.ToString()
            txtPFMobile.Text = row.Cells("MobileNo").Value.ToString()
            Decimal.TryParse(row.Cells("LoanAmount").Value.ToString(), loanAmount)
            txtPFLoan.Text = loanAmount.ToString("N2")
            txtPFProduct.Text = If(IsDBNull(row.Cells("Product").Value), "", row.Cells("Product").Value.ToString())
            txtPFAppNo.Text = If(IsDBNull(row.Cells("ApplicationNo").Value), "", row.Cells("ApplicationNo").Value.ToString())
            txtPFLoanNo.Text = If(IsDBNull(row.Cells("LoanNo").Value), "", row.Cells("LoanNo").Value.ToString())

            LoadPFExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadPFExpenseData()
        Try
            ssql = "SELECT ExpenseID, PFAmount, PFDate, PFPaidByID, PFModeID " &
                   "FROM Expense WITH (NOLOCK) " &
                   "WHERE LeadMisID = " & selectedLeadID & " AND LoginMisID = " & selectedLoginMisID & " AND ISNULL(IsDelete,'N') <> 'Y'"
            dt = GetData(ssql)

            If dt.Rows.Count = 0 Then
                selectedExpenseID = 0
                txtPFAmount.Clear()
                dtpPFDate.Value = DateTime.Today
                cmbPFPaidBy.SelectedIndex = -1
                cmbPFMode.SelectedIndex = -1
            Else
                Dim r As DataRow = dt.Rows(0)
                selectedExpenseID = Convert.ToInt32(r("ExpenseID"))
                txtPFAmount.Text = IfNullDec(r("PFAmount"))
                If Not IsDBNull(r("PFDate")) Then dtpPFDate.Value = Convert.ToDateTime(r("PFDate"))
                SetComboByID(cmbPFPaidBy, r("PFPaidByID"))
                SetComboByID(cmbPFMode, r("PFModeID"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSavePF_Click(sender As Object, e As EventArgs) Handles btnSavePF.Click
        Try
            If selectedLeadID = 0 Then
                MessageBox.Show("Please select a customer first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim pfPaidBy As Object = GetComboID(cmbPFPaidBy)
            Dim pfMode As Object = GetComboID(cmbPFMode)

            If selectedExpenseID = 0 Then
                ' Insert new record
                ssql = "INSERT INTO Expense (LeadMisID, LoginMisID, " &
                       "PFAmount, PFDate, PFPaidByID, PFModeID, " &
                       "EntBy, EntDt, IsDelete) VALUES (" &
                       selectedLeadID & ", " & selectedLoginMisID & ", " &
                       NumOrNull(txtPFAmount.Text) & ", " & DateOrNull(dtpPFDate) & ", " &
                       ObjOrNull(pfPaidBy) & ", " & ObjOrNull(pfMode) & ", " &
                       Convert.ToInt32(SessionEmpId) & ", GETDATE(), 'N')"
                ExecuteQuery(ssql)
                MessageBox.Show("PF Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' Update only PF fields
                ssql = "UPDATE Expense SET " &
                       "PFAmount = " & NumOrNull(txtPFAmount.Text) & ", " &
                       "PFDate = " & DateOrNull(dtpPFDate) & ", " &
                       "PFPaidByID = " & ObjOrNull(pfPaidBy) & ", " &
                       "PFModeID = " & ObjOrNull(pfMode) & ", " &
                       "ModBy = " & Convert.ToInt32(SessionEmpId) & ", " &
                       "ModDt = GETDATE() " &
                       "WHERE ExpenseID = " & selectedExpenseID
                ExecuteQuery(ssql)
                MessageBox.Show("PF Expense updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadPFExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearPF_Click(sender As Object, e As EventArgs) Handles btnClearPF.Click
        ClearPFForm()
    End Sub

    Private Sub ClearPFForm()
        selectedLeadID = 0
        selectedLoginMisID = 0
        selectedExpenseID = 0
        loanAmount = 0

        txtPFName.Clear()
        txtPFMobile.Clear()
        txtPFLoan.Clear()
        txtPFProduct.Clear()
        txtPFAppNo.Clear()
        txtPFLoanNo.Clear()

        txtPFAmount.Clear()
        dtpPFDate.Value = DateTime.Today
        cmbPFPaidBy.SelectedIndex = -1
        cmbPFMode.SelectedIndex = -1
    End Sub

    '========================================================
    '                     RM TAB
    '========================================================
    Private Sub btnSearchRM_Click(sender As Object, e As EventArgs) Handles btnSearchRM.Click
        Try
            selectedLeadID = 0
            selectedLoginMisID = 0
            selectedExpenseID = 0
            loanAmount = 0
            ClearRMForm()

            Dim keyword As String = txtSearchRM.Text.Trim().Replace("'", "''")
            dt = GetData(GetSearchSQL(keyword))
            dgvRM.DataSource = dt
            SetGridHeaders(dgvRM)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No Login customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearchRM_Click(sender As Object, e As EventArgs) Handles btnClearSearchRM.Click
        txtSearchRM.Clear()
        btnSearchRM.PerformClick()
    End Sub

    Private Sub dgvRM_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRM.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvRM.Rows(e.RowIndex)
            selectedLeadID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            txtRMName.Text = row.Cells("CustName").Value.ToString()
            txtRMMobile.Text = row.Cells("MobileNo").Value.ToString()
            Decimal.TryParse(row.Cells("LoanAmount").Value.ToString(), loanAmount)
            txtRMLoan.Text = loanAmount.ToString("N2")
            txtRMProduct.Text = If(IsDBNull(row.Cells("Product").Value), "", row.Cells("Product").Value.ToString())
            txtRMAppNo.Text = If(IsDBNull(row.Cells("ApplicationNo").Value), "", row.Cells("ApplicationNo").Value.ToString())
            txtRMLoanNo.Text = If(IsDBNull(row.Cells("LoanNo").Value), "", row.Cells("LoanNo").Value.ToString())

            LoadRMExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadRMExpenseData()
        Try
            ssql = "SELECT ExpenseID, RMAmount, RMDate, RMPaidByID, RMModeID " &
                   "FROM Expense WITH (NOLOCK) " &
                   "WHERE LeadMisID = " & selectedLeadID & " AND LoginMisID = " & selectedLoginMisID & " AND ISNULL(IsDelete,'N') <> 'Y'"
            dt = GetData(ssql)

            If dt.Rows.Count = 0 Then
                selectedExpenseID = 0
                txtRMAmount.Clear()
                dtpRMDate.Value = DateTime.Today
                cmbRMPaidBy.SelectedIndex = -1
                cmbRMMode.SelectedIndex = -1
            Else
                Dim r As DataRow = dt.Rows(0)
                selectedExpenseID = Convert.ToInt32(r("ExpenseID"))
                txtRMAmount.Text = IfNullDec(r("RMAmount"))
                If Not IsDBNull(r("RMDate")) Then dtpRMDate.Value = Convert.ToDateTime(r("RMDate"))
                SetComboByID(cmbRMPaidBy, r("RMPaidByID"))
                SetComboByID(cmbRMMode, r("RMModeID"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSaveRM_Click(sender As Object, e As EventArgs) Handles btnSaveRM.Click
        Try
            If selectedLeadID = 0 Then
                MessageBox.Show("Please select a customer first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim rmPaidBy As Object = GetComboID(cmbRMPaidBy)
            Dim rmMode As Object = GetComboID(cmbRMMode)

            If selectedExpenseID = 0 Then
                ssql = "INSERT INTO Expense (LeadMisID, LoginMisID, " &
                       "RMAmount, RMDate, RMPaidByID, RMModeID, " &
                       "EntBy, EntDt, IsDelete) VALUES (" &
                       selectedLeadID & ", " & selectedLoginMisID & ", " &
                       NumOrNull(txtRMAmount.Text) & ", " & DateOrNull(dtpRMDate) & ", " &
                       ObjOrNull(rmPaidBy) & ", " & ObjOrNull(rmMode) & ", " &
                       Convert.ToInt32(SessionEmpId) & ", GETDATE(), 'N')"
                ExecuteQuery(ssql)
                MessageBox.Show("RM Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ssql = "UPDATE Expense SET " &
                       "RMAmount = " & NumOrNull(txtRMAmount.Text) & ", " &
                       "RMDate = " & DateOrNull(dtpRMDate) & ", " &
                       "RMPaidByID = " & ObjOrNull(rmPaidBy) & ", " &
                       "RMModeID = " & ObjOrNull(rmMode) & ", " &
                       "ModBy = " & Convert.ToInt32(SessionEmpId) & ", " &
                       "ModDt = GETDATE() " &
                       "WHERE ExpenseID = " & selectedExpenseID
                ExecuteQuery(ssql)
                MessageBox.Show("RM Expense updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadRMExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearRM_Click(sender As Object, e As EventArgs) Handles btnClearRM.Click
        ClearRMForm()
    End Sub

    Private Sub ClearRMForm()
        selectedLeadID = 0
        selectedLoginMisID = 0
        selectedExpenseID = 0
        loanAmount = 0

        txtRMName.Clear()
        txtRMMobile.Clear()
        txtRMLoan.Clear()
        txtRMProduct.Clear()
        txtRMAppNo.Clear()
        txtRMLoanNo.Clear()

        txtRMAmount.Clear()
        dtpRMDate.Value = DateTime.Today
        cmbRMPaidBy.SelectedIndex = -1
        cmbRMMode.SelectedIndex = -1
    End Sub

    '========================================================
    '                     FI / RCU / PD TAB
    '========================================================
    Private Sub btnSearchFi_Click(sender As Object, e As EventArgs) Handles btnSearchFi.Click
        Try
            selectedLeadID = 0
            selectedLoginMisID = 0
            selectedExpenseID = 0
            loanAmount = 0
            ClearFiForm()

            Dim keyword As String = txtSearchFi.Text.Trim().Replace("'", "''")
            dt = GetData(GetSearchSQL(keyword))
            dgvFi.DataSource = dt
            SetGridHeaders(dgvFi)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No Login customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearchFi_Click(sender As Object, e As EventArgs) Handles btnClearSearchFi.Click
        txtSearchFi.Clear()
        btnSearchFi.PerformClick()
    End Sub

    Private Sub dgvFi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFi.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvFi.Rows(e.RowIndex)
            selectedLeadID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            txtFiName.Text = row.Cells("CustName").Value.ToString()
            txtFiMobile.Text = row.Cells("MobileNo").Value.ToString()
            Decimal.TryParse(row.Cells("LoanAmount").Value.ToString(), loanAmount)
            txtFiLoan.Text = loanAmount.ToString("N2")
            txtFiProduct.Text = If(IsDBNull(row.Cells("Product").Value), "", row.Cells("Product").Value.ToString())
            txtFiAppNo.Text = If(IsDBNull(row.Cells("ApplicationNo").Value), "", row.Cells("ApplicationNo").Value.ToString())
            txtFiLoanNo.Text = If(IsDBNull(row.Cells("LoanNo").Value), "", row.Cells("LoanNo").Value.ToString())

            LoadFiExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadFiExpenseData()
        Try
            ssql = "SELECT ExpenseID, FiRcuPdID, FiRcuPdAmount, FiRcuPdDate, FiRcuPdPaidByID, FiRcuPdModeID " &
                   "FROM Expense WITH (NOLOCK) " &
                   "WHERE LeadMisID = " & selectedLeadID & " AND LoginMisID = " & selectedLoginMisID & " AND ISNULL(IsDelete,'N') <> 'Y'"
            dt = GetData(ssql)

            If dt.Rows.Count = 0 Then
                selectedExpenseID = 0
                cmbFiType.SelectedIndex = -1
                txtFiAmount.Clear()
                dtpFiDate.Value = DateTime.Today
                cmbFiPaidBy.SelectedIndex = -1
                cmbFiMode.SelectedIndex = -1
            Else
                Dim r As DataRow = dt.Rows(0)
                selectedExpenseID = Convert.ToInt32(r("ExpenseID"))
                SetComboByID(cmbFiType, r("FiRcuPdID"))
                txtFiAmount.Text = IfNullDec(r("FiRcuPdAmount"))
                If Not IsDBNull(r("FiRcuPdDate")) Then dtpFiDate.Value = Convert.ToDateTime(r("FiRcuPdDate"))
                SetComboByID(cmbFiPaidBy, r("FiRcuPdPaidByID"))
                SetComboByID(cmbFiMode, r("FiRcuPdModeID"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSaveFi_Click(sender As Object, e As EventArgs) Handles btnSaveFi.Click
        Try
            If selectedLeadID = 0 Then
                MessageBox.Show("Please select a customer first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fiType As Object = GetComboID(cmbFiType)
            Dim fiPaidBy As Object = GetComboID(cmbFiPaidBy)
            Dim fiMode As Object = GetComboID(cmbFiMode)

            If selectedExpenseID = 0 Then
                ssql = "INSERT INTO Expense (LeadMisID, LoginMisID, " &
                       "FiRcuPdID, FiRcuPdAmount, FiRcuPdDate, FiRcuPdPaidByID, FiRcuPdModeID, " &
                       "EntBy, EntDt, IsDelete) VALUES (" &
                       selectedLeadID & ", " & selectedLoginMisID & ", " &
                       ObjOrNull(fiType) & ", " & NumOrNull(txtFiAmount.Text) & ", " & DateOrNull(dtpFiDate) & ", " &
                       ObjOrNull(fiPaidBy) & ", " & ObjOrNull(fiMode) & ", " &
                       Convert.ToInt32(SessionEmpId) & ", GETDATE(), 'N')"
                ExecuteQuery(ssql)
                MessageBox.Show("FI / RCU / PD Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ssql = "UPDATE Expense SET " &
                       "FiRcuPdID = " & ObjOrNull(fiType) & ", " &
                       "FiRcuPdAmount = " & NumOrNull(txtFiAmount.Text) & ", " &
                       "FiRcuPdDate = " & DateOrNull(dtpFiDate) & ", " &
                       "FiRcuPdPaidByID = " & ObjOrNull(fiPaidBy) & ", " &
                       "FiRcuPdModeID = " & ObjOrNull(fiMode) & ", " &
                       "ModBy = " & Convert.ToInt32(SessionEmpId) & ", " &
                       "ModDt = GETDATE() " &
                       "WHERE ExpenseID = " & selectedExpenseID
                ExecuteQuery(ssql)
                MessageBox.Show("FI / RCU / PD Expense updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadFiExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearFi_Click(sender As Object, e As EventArgs) Handles btnClearFi.Click
        ClearFiForm()
    End Sub

    Private Sub ClearFiForm()
        selectedLeadID = 0
        selectedLoginMisID = 0
        selectedExpenseID = 0
        loanAmount = 0

        txtFiName.Clear()
        txtFiMobile.Clear()
        txtFiLoan.Clear()
        txtFiProduct.Clear()
        txtFiAppNo.Clear()
        txtFiLoanNo.Clear()

        cmbFiType.SelectedIndex = -1
        txtFiAmount.Clear()
        dtpFiDate.Value = DateTime.Today
        cmbFiPaidBy.SelectedIndex = -1
        cmbFiMode.SelectedIndex = -1
    End Sub

    '========================================================
    '                     STAFF TAB
    '========================================================
    Private Sub btnSearchStaff_Click(sender As Object, e As EventArgs) Handles btnSearchStaff.Click
        Try
            selectedLeadID = 0
            selectedLoginMisID = 0
            selectedExpenseID = 0
            loanAmount = 0
            ClearStaffForm()

            Dim keyword As String = txtSearchStaff.Text.Trim().Replace("'", "''")
            dt = GetData(GetSearchSQL(keyword))
            dgvStaff.DataSource = dt
            SetGridHeaders(dgvStaff)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No Login customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearchStaff_Click(sender As Object, e As EventArgs) Handles btnClearSearchStaff.Click
        txtSearchStaff.Clear()
        btnSearchStaff.PerformClick()
    End Sub

    Private Sub dgvStaff_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaff.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvStaff.Rows(e.RowIndex)
            selectedLeadID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            txtStaffName.Text = row.Cells("CustName").Value.ToString()
            txtStaffMobile.Text = row.Cells("MobileNo").Value.ToString()
            Decimal.TryParse(row.Cells("LoanAmount").Value.ToString(), loanAmount)
            txtStaffLoan.Text = loanAmount.ToString("N2")
            txtStaffProduct.Text = If(IsDBNull(row.Cells("Product").Value), "", row.Cells("Product").Value.ToString())
            txtStaffAppNo.Text = If(IsDBNull(row.Cells("ApplicationNo").Value), "", row.Cells("ApplicationNo").Value.ToString())
            txtStaffLoanNo.Text = If(IsDBNull(row.Cells("LoanNo").Value), "", row.Cells("LoanNo").Value.ToString())

            LoadStaffExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadStaffExpenseData()
        Try
            ssql = "SELECT ExpenseID, StaffAmount, StaffDate, StaffStatus, StaffPaidByID, StaffModeID " &
                   "FROM Expense WITH (NOLOCK) " &
                   "WHERE LeadMisID = " & selectedLeadID & " AND LoginMisID = " & selectedLoginMisID & " AND ISNULL(IsDelete,'N') <> 'Y'"
            dt = GetData(ssql)

            If dt.Rows.Count = 0 Then
                selectedExpenseID = 0
                ' Auto 0.1% of loan
                Dim autoAmt As Decimal = Math.Round(loanAmount * 0.001D, 2)
                txtStaffAmount.Text = autoAmt.ToString("0.00")
                dtpStaffDate.Value = DateTime.Today
                cmbStaffStatus.SelectedIndex = -1
                cmbStaffPaidBy.SelectedIndex = -1
                cmbStaffMode.SelectedIndex = -1
            Else
                Dim r As DataRow = dt.Rows(0)
                selectedExpenseID = Convert.ToInt32(r("ExpenseID"))
                txtStaffAmount.Text = IfNullDec(r("StaffAmount"))
                If Not IsDBNull(r("StaffDate")) Then dtpStaffDate.Value = Convert.ToDateTime(r("StaffDate"))
                cmbStaffStatus.Text = IfNullStr(r("StaffStatus"))
                SetComboByID(cmbStaffPaidBy, r("StaffPaidByID"))
                SetComboByID(cmbStaffMode, r("StaffModeID"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSaveStaff_Click(sender As Object, e As EventArgs) Handles btnSaveStaff.Click
        Try
            If selectedLeadID = 0 Then
                MessageBox.Show("Please select a customer first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim staffPaidBy As Object = GetComboID(cmbStaffPaidBy)
            Dim staffMode As Object = GetComboID(cmbStaffMode)

            If selectedExpenseID = 0 Then
                ssql = "INSERT INTO Expense (LeadMisID, LoginMisID, " &
                       "StaffAmount, StaffDate, StaffStatus, StaffPaidByID, StaffModeID, " &
                       "EntBy, EntDt, IsDelete) VALUES (" &
                       selectedLeadID & ", " & selectedLoginMisID & ", " &
                       NumOrNull(txtStaffAmount.Text) & ", " & DateOrNull(dtpStaffDate) & ", " &
                       StrOrNull(cmbStaffStatus.Text) & ", " & ObjOrNull(staffPaidBy) & ", " & ObjOrNull(staffMode) & ", " &
                       Convert.ToInt32(SessionEmpId) & ", GETDATE(), 'N')"
                ExecuteQuery(ssql)
                MessageBox.Show("Staff Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ssql = "UPDATE Expense SET " &
                       "StaffAmount = " & NumOrNull(txtStaffAmount.Text) & ", " &
                       "StaffDate = " & DateOrNull(dtpStaffDate) & ", " &
                       "StaffStatus = " & StrOrNull(cmbStaffStatus.Text) & ", " &
                       "StaffPaidByID = " & ObjOrNull(staffPaidBy) & ", " &
                       "StaffModeID = " & ObjOrNull(staffMode) & ", " &
                       "ModBy = " & Convert.ToInt32(SessionEmpId) & ", " &
                       "ModDt = GETDATE() " &
                       "WHERE ExpenseID = " & selectedExpenseID
                ExecuteQuery(ssql)
                MessageBox.Show("Staff Expense updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadStaffExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearStaff_Click(sender As Object, e As EventArgs) Handles btnClearStaff.Click
        ClearStaffForm()
    End Sub

    Private Sub ClearStaffForm()
        selectedLeadID = 0
        selectedLoginMisID = 0
        selectedExpenseID = 0
        loanAmount = 0

        txtStaffName.Clear()
        txtStaffMobile.Clear()
        txtStaffLoan.Clear()
        txtStaffProduct.Clear()
        txtStaffAppNo.Clear()
        txtStaffLoanNo.Clear()

        txtStaffAmount.Clear()
        dtpStaffDate.Value = DateTime.Today
        cmbStaffStatus.SelectedIndex = -1
        cmbStaffPaidBy.SelectedIndex = -1
        cmbStaffMode.SelectedIndex = -1
    End Sub

    '========================================================
    '                     BUILDER TAB
    '========================================================
    Private Sub btnSearchBuilder_Click(sender As Object, e As EventArgs) Handles btnSearchBuilder.Click
        Try
            selectedLeadID = 0
            selectedLoginMisID = 0
            selectedExpenseID = 0
            loanAmount = 0
            ClearBuilderForm()

            Dim keyword As String = txtSearchBuilder.Text.Trim().Replace("'", "''")
            dt = GetData(GetSearchSQL(keyword))
            dgvBuilder.DataSource = dt
            SetGridHeaders(dgvBuilder)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No Login customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearchBuilder_Click(sender As Object, e As EventArgs) Handles btnClearSearchBuilder.Click
        txtSearchBuilder.Clear()
        btnSearchBuilder.PerformClick()
    End Sub

    Private Sub dgvBuilder_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBuilder.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvBuilder.Rows(e.RowIndex)
            selectedLeadID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            txtBuilderName.Text = row.Cells("CustName").Value.ToString()
            txtBuilderMobile.Text = row.Cells("MobileNo").Value.ToString()
            Decimal.TryParse(row.Cells("LoanAmount").Value.ToString(), loanAmount)
            txtBuilderLoan.Text = loanAmount.ToString("N2")
            txtBuilderProduct.Text = If(IsDBNull(row.Cells("Product").Value), "", row.Cells("Product").Value.ToString())
            txtBuilderAppNo.Text = If(IsDBNull(row.Cells("ApplicationNo").Value), "", row.Cells("ApplicationNo").Value.ToString())
            txtBuilderLoanNo.Text = If(IsDBNull(row.Cells("LoanNo").Value), "", row.Cells("LoanNo").Value.ToString())

            LoadBuilderExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadBuilderExpenseData()
        Try
            ssql = "SELECT ExpenseID, BuilderAmount, BuilderDate, BuilderStatus, BuilderPaidByID, BuilderModeID " &
                   "FROM Expense WITH (NOLOCK) " &
                   "WHERE LeadMisID = " & selectedLeadID & " AND LoginMisID = " & selectedLoginMisID & " AND ISNULL(IsDelete,'N') <> 'Y'"
            dt = GetData(ssql)

            If dt.Rows.Count = 0 Then
                selectedExpenseID = 0
                ' Auto 0.1% of loan
                Dim autoAmt As Decimal = Math.Round(loanAmount * 0.001D, 2)
                txtBuilderAmount.Text = autoAmt.ToString("0.00")
                dtpBuilderDate.Value = DateTime.Today
                cmbBuilderStatus.SelectedIndex = -1
                cmbBuilderPaidBy.SelectedIndex = -1
                cmbBuilderMode.SelectedIndex = -1
            Else
                Dim r As DataRow = dt.Rows(0)
                selectedExpenseID = Convert.ToInt32(r("ExpenseID"))
                txtBuilderAmount.Text = IfNullDec(r("BuilderAmount"))
                If Not IsDBNull(r("BuilderDate")) Then dtpBuilderDate.Value = Convert.ToDateTime(r("BuilderDate"))
                cmbBuilderStatus.Text = IfNullStr(r("BuilderStatus"))
                SetComboByID(cmbBuilderPaidBy, r("BuilderPaidByID"))
                SetComboByID(cmbBuilderMode, r("BuilderModeID"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnSaveBuilder_Click(sender As Object, e As EventArgs) Handles btnSaveBuilder.Click
        Try
            If selectedLeadID = 0 Then
                MessageBox.Show("Please select a customer first.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim builderPaidBy As Object = GetComboID(cmbBuilderPaidBy)
            Dim builderMode As Object = GetComboID(cmbBuilderMode)

            If selectedExpenseID = 0 Then
                ssql = "INSERT INTO Expense (LeadMisID, LoginMisID, " &
                       "BuilderAmount, BuilderDate, BuilderStatus, BuilderPaidByID, BuilderModeID, " &
                       "EntBy, EntDt, IsDelete) VALUES (" &
                       selectedLeadID & ", " & selectedLoginMisID & ", " &
                       NumOrNull(txtBuilderAmount.Text) & ", " & DateOrNull(dtpBuilderDate) & ", " &
                       StrOrNull(cmbBuilderStatus.Text) & ", " & ObjOrNull(builderPaidBy) & ", " & ObjOrNull(builderMode) & ", " &
                       Convert.ToInt32(SessionEmpId) & ", GETDATE(), 'N')"
                ExecuteQuery(ssql)
                MessageBox.Show("Builder Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ssql = "UPDATE Expense SET " &
                       "BuilderAmount = " & NumOrNull(txtBuilderAmount.Text) & ", " &
                       "BuilderDate = " & DateOrNull(dtpBuilderDate) & ", " &
                       "BuilderStatus = " & StrOrNull(cmbBuilderStatus.Text) & ", " &
                       "BuilderPaidByID = " & ObjOrNull(builderPaidBy) & ", " &
                       "BuilderModeID = " & ObjOrNull(builderMode) & ", " &
                       "ModBy = " & Convert.ToInt32(SessionEmpId) & ", " &
                       "ModDt = GETDATE() " &
                       "WHERE ExpenseID = " & selectedExpenseID
                ExecuteQuery(ssql)
                MessageBox.Show("Builder Expense updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            LoadBuilderExpenseData()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearBuilder_Click(sender As Object, e As EventArgs) Handles btnClearBuilder.Click
        ClearBuilderForm()
    End Sub

    Private Sub ClearBuilderForm()
        selectedLeadID = 0
        selectedLoginMisID = 0
        selectedExpenseID = 0
        loanAmount = 0

        txtBuilderName.Clear()
        txtBuilderMobile.Clear()
        txtBuilderLoan.Clear()
        txtBuilderProduct.Clear()
        txtBuilderAppNo.Clear()
        txtBuilderLoanNo.Clear()

        txtBuilderAmount.Clear()
        dtpBuilderDate.Value = DateTime.Today
        cmbBuilderStatus.SelectedIndex = -1
        cmbBuilderPaidBy.SelectedIndex = -1
        cmbBuilderMode.SelectedIndex = -1
    End Sub

    '========================================================
    ' HELPERS
    '========================================================
    Private Function IfNullDec(val As Object) As String
        If IsDBNull(val) Then Return ""
        Return Convert.ToDecimal(val).ToString("0.00")
    End Function

    Private Function IfNullStr(val As Object) As String
        If IsDBNull(val) Then Return ""
        Return val.ToString()
    End Function

    Private Sub SetComboByID(cbo As ComboBox, idValue As Object)
        If IsDBNull(idValue) OrElse idValue Is Nothing Then
            cbo.SelectedIndex = -1
            Exit Sub
        End If
        Try
            cbo.SelectedValue = Convert.ToInt32(idValue)
        Catch
            cbo.SelectedIndex = -1
        End Try
    End Sub

    Private Function GetComboID(cbo As ComboBox) As Object
        If cbo.SelectedValue Is Nothing OrElse cbo.SelectedIndex < 0 Then
            Return DBNull.Value
        End If
        Return cbo.SelectedValue
    End Function

    Private Function NumOrNull(val As String) As String
        If String.IsNullOrWhiteSpace(val) Then Return "NULL"
        Dim d As Decimal
        If Decimal.TryParse(val, d) Then
            Return d.ToString(Globalization.CultureInfo.InvariantCulture)
        End If
        Return "NULL"
    End Function

    Private Function DateOrNull(dtp As DateTimePicker) As String
        Return "'" & dtp.Value.ToString("yyyy-MM-dd") & "'"
    End Function

    Private Function StrOrNull(val As String) As String
        If String.IsNullOrWhiteSpace(val) Then Return "NULL"
        Return "'" & val.Replace("'", "''") & "'"
    End Function

    Private Function ObjOrNull(val As Object) As String
        If val Is Nothing OrElse IsDBNull(val) Then Return "NULL"
        Return Convert.ToInt32(val).ToString()
    End Function

    Private Sub ClearAllTabs()
        ClearPFForm()
        ClearRMForm()
        ClearFiForm()
        ClearStaffForm()
        ClearBuilderForm()
    End Sub

End Class