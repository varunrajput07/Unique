Public Class frmLoginMIS

    Private selectedLoginMisID As Integer = 0
    Private selectedLeadMisID As Integer = 0

    Private Sub frmLoginMIS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDasatavgeDate.Value = DateTime.Today
        dtpRMDate.Value = DateTime.Today
        dtpHODate.Value = DateTime.Today
        dtpLeadDate.Value = DateTime.Today

        ' ========== ALL FIELDS EDITABLE ==========
        txtCustName.ReadOnly = False
        txtMobileNo.ReadOnly = False
        txtLoanAmnt.ReadOnly = False
        txtExpOfferToCm.ReadOnly = False
        txtPropertyNo.ReadOnly = False
        txtPropertyAdd.ReadOnly = False
        txtOtherPropAdd.ReadOnly = False

        txtCustName.BackColor = Color.White
        txtMobileNo.BackColor = Color.White
        txtLoanAmnt.BackColor = Color.White
        txtExpOfferToCm.BackColor = Color.White
        txtPropertyNo.BackColor = Color.White
        txtPropertyAdd.BackColor = Color.White
        txtOtherPropAdd.BackColor = Color.White

        ssql = "SELECT StageType FROM StageMst WHERE IsActive='Y'"
        FillCombo(txtStage, GetData(ssql), "StageType")

        ssql = "SELECT BankName FROM BankMst WHERE IsActive='Y'"
        FillCombo(txtBank, GetData(ssql), "BankName")

        ssql = "SELECT CodeName FROM CodeMst WHERE IsActive='Y'"
        FillCombo(CboCode, GetData(ssql), "CodeName")

        ssql = "SELECT ExpOfferType FROM ExpOfferMst WHERE IsActive='Y'"
        FillCombo(txtExpOfr, GetData(ssql), "ExpOfferType")

        ssql = "SELECT CPAName FROM CPAMst WHERE IsActive='Y'"
        FillCombo(CboCPA, GetData(ssql), "CPAName")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Try
            selectedLoginMisID = 0
            selectedLeadMisID = 0
            txtGrossTotal.Text = "0.00"
            dgvExpense.DataSource = Nothing

            Dim custName As String = txtSearchCustName.Text.Trim().Replace("'", "''")
            Dim mobileNo As String = txtSearchMobile.Text.Trim().Replace("'", "''")

            ssql = "SELECT lgn.LoginMisID, lgn.LoginDate, lgn.ApplicationNo, lgn.LoanNo, " &
                   "ISNULL(lgn.CustName, ld.CustName) AS CustName, " &
                   "ISNULL(lgn.MobileNo, ld.MobileNo) AS MobileNo, " &
                   "lgn.Stage, ISNULL(lgn.BANK, ld.BANK) AS BANK, lgn.LLPSNo, " &
                   "lgn.BranchSoleID, lgn.Code, lgn.DastavageDate, lgn.RMDate, lgn.HODate, " &
                   "ISNULL(lgn.OriginalLoanAmount, ld.LoanAmount) AS OriginalLoanAmount, " &
                   "lgn.LoanAmount AS ApprovedAmount, " &
                   "ISNULL(lgn.CPA, ld.CPA) AS CPA, " &
                   "ISNULL(lgn.PropertyNo, ld.PropertyNo) AS PropertyNo, " &
                   "ISNULL(lgn.PropertyAddress, ld.PropertyAddress) AS PropertyAddress, " &
                   "ISNULL(lgn.OtherPropertyAddress, ld.OtherPropertyAddress) AS OtherPropertyAddress, " &
                   "ISNULL(lgn.ExpOffer, ld.ExpOfferToCm) AS ExpOfferToCm, " &
                   "ld.LeadMisID, " &
                   "ISNULL((SELECT SUM(CAST(ExpOfrValue AS DECIMAL(18,2))) " &
                   "        FROM ExpOfferTypeValue WITH (NOLOCK) " &
                   "        WHERE ExpOfrLeadID = ld.LeadMisID), 0) AS GrossTotal " &
                   "FROM LeadMIS ld WITH (NOLOCK) " &
                   "JOIN LoginMIS lgn WITH (NOLOCK) ON ld.LeadMisID = lgn.LeadID AND ISNULL(lgn.IsActive,'Y') = 'Y' " &
                   "WHERE 1=1"

            If custName <> "" Then
                ssql &= " AND (ld.CustName LIKE '%" & custName & "%' OR lgn.CustName LIKE '%" & custName & "%')"
            End If
            If mobileNo <> "" Then
                ssql &= " AND (ld.MobileNo LIKE '%" & mobileNo & "%' OR lgn.MobileNo LIKE '%" & mobileNo & "%')"
            End If

            ssql &= " ORDER BY lgn.LoginDate DESC, ld.LeadMisID DESC"

            dt = GetData(ssql)
            dgv.DataSource = dt

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No records found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnClearSearch_Click(sender As Object, e As EventArgs) Handles btnClearSearch.Click
        txtSearchCustName.Clear()
        txtSearchMobile.Clear()
        btnRefresh.PerformClick()
    End Sub

    Private Sub dgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim row As DataGridViewRow = dgv.Rows(e.RowIndex)

            ' Reset first
            selectedLoginMisID = 0
            selectedLeadMisID = 0

            If row.Cells("LoginMisID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("LoginMisID").Value) Then
                selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)
            End If

            If row.Cells("LeadMisID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("LeadMisID").Value) Then
                selectedLeadMisID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            End If

            If row.Cells("LoginDate").Value IsNot Nothing AndAlso IsDate(row.Cells("LoginDate").Value) Then
                dtpLeadDate.Value = Convert.ToDateTime(row.Cells("LoginDate").Value)
            Else
                dtpLeadDate.Value = DateTime.Today
            End If

            txtCustName.Text = GetCellValue(row, "CustName")
            txtMobileNo.Text = GetCellValue(row, "MobileNo")
            txtAppNo.Text = GetCellValue(row, "ApplicationNo")
            txtLoanNo.Text = GetCellValue(row, "LoanNo")
            txtStage.Text = GetCellValue(row, "Stage")
            txtBank.Text = GetCellValue(row, "BANK")
            txtLLPs.Text = GetCellValue(row, "LLPSNo")
            txtBranchSole.Text = GetCellValue(row, "BranchSoleID")
            CboCPA.Text = GetCellValue(row, "CPA")
            CboCode.Text = GetCellValue(row, "Code")
            txtPropertyNo.Text = GetCellValue(row, "PropertyNo")
            txtPropertyAdd.Text = GetCellValue(row, "PropertyAddress")
            txtOtherPropAdd.Text = GetCellValue(row, "OtherPropertyAddress")
            txtExpOfferToCm.Text = GetCellValue(row, "ExpOfferToCm")
            txtGrossTotal.Text = GetCellValue(row, "GrossTotal")

            txtLoanAmnt.Text = GetCellValue(row, "OriginalLoanAmount")
            txtApprovedAmount.Text = GetCellValue(row, "ApprovedAmount")

            If row.Cells("DastavageDate").Value IsNot Nothing AndAlso IsDate(row.Cells("DastavageDate").Value) Then
                dtpDasatavgeDate.Value = Convert.ToDateTime(row.Cells("DastavageDate").Value)
                chkDastavage.Checked = True
            Else
                dtpDasatavgeDate.Value = DateTime.Today
                chkDastavage.Checked = False
            End If

            If row.Cells("RMDate").Value IsNot Nothing AndAlso IsDate(row.Cells("RMDate").Value) Then
                dtpRMDate.Value = Convert.ToDateTime(row.Cells("RMDate").Value)
                chkRMDate.Checked = True
            Else
                dtpRMDate.Value = DateTime.Today
                chkRMDate.Checked = False
            End If

            If row.Cells("HODate").Value IsNot Nothing AndAlso IsDate(row.Cells("HODate").Value) Then
                dtpHODate.Value = Convert.ToDateTime(row.Cells("HODate").Value)
                chkHODate.Checked = True
            Else
                dtpHODate.Value = DateTime.Today
                chkHODate.Checked = False
            End If

            LoadExpenses(selectedLeadMisID)
            ShowTotalApproved(selectedLeadMisID)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub LoadExpenses(leadId As Integer)
        Try
            If leadId = 0 Then
                dgvExpense.DataSource = Nothing
                Return
            End If

            ssql = "SELECT ExpOfrID, ExpOfrType AS [Expense Type], " &
                   "ExpOfrValue AS [Amount], EntDt AS [Entry Date], EntBy AS [Entered By] " &
                   "FROM ExpOfferTypeValue WITH (NOLOCK) " &
                   "WHERE ExpOfrLeadID = " & leadId & " " &
                   "ORDER BY EntDt DESC"

            dgvExpense.DataSource = GetData(ssql)

            If dgvExpense.Columns.Contains("ExpOfrID") Then
                dgvExpense.Columns("ExpOfrID").Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ShowTotalApproved(leadId As Integer)
        Try
            If leadId = 0 Then
                txtTotalApproved.Text = "0.00"
                Return
            End If

            ssql = "SELECT ISNULL(SUM(CAST(LoanAmount AS DECIMAL(18,2))), 0) AS TotalApproved " &
                   "FROM LoginMIS WITH (NOLOCK) " &
                   "WHERE LeadID = " & leadId &
                   " AND UPPER(LTRIM(RTRIM(Stage))) = 'HO-PART' " &
                   " AND ISNULL(IsActive,'Y') = 'Y'"

            Dim dtTot As DataTable = GetData(ssql)
            Dim totalApproved As Decimal = 0

            If dtTot.Rows.Count > 0 AndAlso Not IsDBNull(dtTot.Rows(0)("TotalApproved")) Then
                totalApproved = Convert.ToDecimal(dtTot.Rows(0)("TotalApproved"))
            End If

            txtTotalApproved.Text = totalApproved.ToString("N2")
        Catch
            txtTotalApproved.Text = "0.00"
        End Try
    End Sub

    Private Function GetOptionalDateSql(chk As CheckBox, dtp As DateTimePicker) As String
        If chk.Checked Then
            Return "'" & Format(dtp.Value, "yyyy-MM-dd") & "'"
        Else
            Return "NULL"
        End If
    End Function

    '==============================================================
    ' SAVE
    '==============================================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If Not Required() Then Return

            ' If user has selected an existing Login record → force them to use Update
            If selectedLoginMisID > 0 Then
                MessageBox.Show("This record already exists in Login MIS." & vbCrLf &
                            "Please use UPDATE button.", "Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If selectedLeadMisID = 0 Then
                ssql = "SELECT LeadMisID FROM LeadMIS " &
                   "WHERE CustName='" & txtCustName.Text.Trim().Replace("'", "''") & "' " &
                   "AND PropertyNo='" & txtPropertyNo.Text.Trim().Replace("'", "''") & "' " &
                   "AND PropertyAddress='" & txtPropertyAdd.Text.Trim().Replace("'", "''") & "'"
                dt = GetData(ssql)

                If dt.Rows.Count = 0 Then
                    MessageBox.Show("Customer + Property not found in Lead MIS.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                selectedLeadMisID = Convert.ToInt32(dt.Rows(0)("LeadMisID"))
            End If

            Dim isHOPart As Boolean = (txtStage.Text.Trim().ToUpper() = "HO-PART")

            If Not isHOPart Then
                ssql = "SELECT LoginMisID FROM LoginMIS WHERE LeadID=" & selectedLeadMisID & " AND ISNULL(IsActive,'Y') = 'Y'"
                dt = GetData(ssql)
                If dt.Rows.Count > 0 Then
                    MessageBox.Show("Login record already exists. Please use UPDATE." & vbCrLf &
                                "For partial approval select Stage = HO-PART.", "Already Exists",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ssql = "INSERT INTO LoginMIS (" &
               "LeadID, LoginDate, ApplicationNo, LoanNo, CustName, MobileNo, Stage, BANK, " &
               "LLPSNo, OriginalLoanAmount, LoanAmount, ExpOffer, CPA, BranchSoleID, Code, " &
               "PropertyNo, PropertyAddress, OtherPropertyAddress, " &
               "DastavageDate, RMDate, HODate, EntBy, EntDt, IsActive) VALUES (" &
               selectedLeadMisID & "," &
               "'" & Format(dtpLeadDate.Value, "yyyy-MM-dd") & "'," &
               "'" & txtAppNo.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtLoanNo.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtCustName.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtMobileNo.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtStage.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtBank.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtLLPs.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtLoanAmnt.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtApprovedAmount.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtExpOfferToCm.Text.Trim().Replace("'", "''") & "'," &
               "'" & CboCPA.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtBranchSole.Text.Trim().Replace("'", "''") & "'," &
               "'" & CboCode.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtPropertyNo.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtPropertyAdd.Text.Trim().Replace("'", "''") & "'," &
               "'" & txtOtherPropAdd.Text.Trim().Replace("'", "''") & "'," &
               GetOptionalDateSql(chkDastavage, dtpDasatavgeDate) & "," &
               GetOptionalDateSql(chkRMDate, dtpRMDate) & "," &
               GetOptionalDateSql(chkHODate, dtpHODate) & "," &
               "'" & SessionEmpId & "', GETDATE(), 'Y')"

            ExecuteQuery(ssql)

            If isHOPart Then
                MessageBox.Show("HO-PART saved successfully." & vbCrLf &
                            "Approved Amount: " & txtApprovedAmount.Text, "Save",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Login record saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            btnClear.PerformClick()
            btnRefresh.PerformClick()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '==============================================================
    ' UPDATE  (Fixed)
    '==============================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            ' ========== Always take from currently selected row ==========
            If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.Index < 0 Then
                MessageBox.Show("Please select a record from the grid first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row As DataGridViewRow = dgv.CurrentRow

            If row.Cells("LoginMisID").Value Is Nothing OrElse IsDBNull(row.Cells("LoginMisID").Value) Then
                MessageBox.Show("This record is not yet saved in Login MIS." & vbCrLf &
                            "Please use SAVE button to create new record.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)

            If row.Cells("LeadMisID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("LeadMisID").Value) Then
                selectedLeadMisID = Convert.ToInt32(row.Cells("LeadMisID").Value)
            End If

            If Not Required() Then Return

            ssql = "UPDATE LoginMIS SET " &
               "LoginDate='" & Format(dtpLeadDate.Value, "yyyy-MM-dd") & "'," &
               "ApplicationNo='" & txtAppNo.Text.Trim().Replace("'", "''") & "'," &
               "LoanNo='" & txtLoanNo.Text.Trim().Replace("'", "''") & "'," &
               "CustName='" & txtCustName.Text.Trim().Replace("'", "''") & "'," &
               "MobileNo='" & txtMobileNo.Text.Trim().Replace("'", "''") & "'," &
               "Stage='" & txtStage.Text.Trim().Replace("'", "''") & "'," &
               "BANK='" & txtBank.Text.Trim().Replace("'", "''") & "'," &
               "LLPSNo='" & txtLLPs.Text.Trim().Replace("'", "''") & "'," &
               "OriginalLoanAmount='" & txtLoanAmnt.Text.Trim().Replace("'", "''") & "'," &
               "LoanAmount='" & txtApprovedAmount.Text.Trim().Replace("'", "''") & "'," &
               "ExpOffer='" & txtExpOfferToCm.Text.Trim().Replace("'", "''") & "'," &
               "CPA='" & CboCPA.Text.Trim().Replace("'", "''") & "'," &
               "BranchSoleID='" & txtBranchSole.Text.Trim().Replace("'", "''") & "'," &
               "Code='" & CboCode.Text.Trim().Replace("'", "''") & "'," &
               "PropertyNo='" & txtPropertyNo.Text.Trim().Replace("'", "''") & "'," &
               "PropertyAddress='" & txtPropertyAdd.Text.Trim().Replace("'", "''") & "'," &
               "OtherPropertyAddress='" & txtOtherPropAdd.Text.Trim().Replace("'", "''") & "'," &
               "DastavageDate=" & GetOptionalDateSql(chkDastavage, dtpDasatavgeDate) & "," &
               "RMDate=" & GetOptionalDateSql(chkRMDate, dtpRMDate) & "," &
               "HODate=" & GetOptionalDateSql(chkHODate, dtpHODate) & "," &
               "ModBy='" & SessionEmpId & "', ModDt=GETDATE() " &
               "WHERE LoginMisID=" & selectedLoginMisID & " AND ISNULL(IsActive,'Y') = 'Y'"

            ExecuteQuery(ssql)

            MessageBox.Show("Record updated successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information)

            btnClear.PerformClick()
            btnRefresh.PerformClick()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    '==============================================================
    ' SOFT DELETE
    '==============================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            ' Robust selection
            If selectedLoginMisID = 0 Then
                If dgv.CurrentRow IsNot Nothing AndAlso dgv.CurrentRow.Index >= 0 Then
                    Dim row = dgv.CurrentRow
                    If row.Cells("LoginMisID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("LoginMisID").Value) Then
                        selectedLoginMisID = Convert.ToInt32(row.Cells("LoginMisID").Value)
                    End If
                End If
            End If

            If selectedLoginMisID = 0 Then
                MessageBox.Show("Please select a record from the grid first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

            ' Soft Delete
            ssql = "UPDATE LoginMIS SET IsActive = 'N', ModBy = '" & SessionEmpId & "', ModDt = GETDATE() " &
                   "WHERE LoginMisID = " & selectedLoginMisID

            ExecuteQuery(ssql)

            MessageBox.Show("Record deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information)

            btnClear.PerformClick()
            btnRefresh.PerformClick()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExpOfr_Click(sender As Object, e As EventArgs) Handles btnExpOfr.Click
        Try
            If selectedLeadMisID = 0 Then
                MessageBox.Show("Please select a record from the grid first.", "Expense", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrWhiteSpace(txtExpOfr.Text) Then
                MessageBox.Show("Please select Expense Type.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If String.IsNullOrWhiteSpace(txtExpOfrValue.Text) Then
                MessageBox.Show("Please enter Expense Value.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim expValue As Decimal
            If Not Decimal.TryParse(txtExpOfrValue.Text.Trim(), expValue) Then
                MessageBox.Show("Expense Value must be a valid number.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ssql = "INSERT INTO ExpOfferTypeValue (ExpOfrType, ExpOfrValue, ExpOfrLeadID, EntBy, EntDt) VALUES (" &
                   "'" & txtExpOfr.Text.Trim().Replace("'", "''") & "'," &
                   "'" & expValue & "'," & selectedLeadMisID & "," &
                   "'" & SessionEmpId & "', GETDATE())"

            ExecuteQuery(ssql)

            MessageBox.Show("Expense added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txtExpOfr.SelectedIndex = -1
            txtExpOfrValue.Clear()

            LoadExpenses(selectedLeadMisID)
            btnRefresh.PerformClick()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub txtBank_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtBank.SelectedIndexChanged
        Dim isBOB As Boolean = (txtBank.Text.Trim().ToUpper() = "BOB")
        txtLLPs.Visible = isBOB
        txtBranchSole.Visible = isBOB
        lblLLPs.Visible = isBOB
        lblBranchSole.Visible = isBOB
    End Sub

    Private Sub txtStage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtStage.SelectedIndexChanged
        If txtStage.Text.Trim().ToUpper() = "HO-PART" Then
            txtApprovedAmount.BackColor = Color.LightYellow
            If String.IsNullOrWhiteSpace(txtApprovedAmount.Text) Then
                txtApprovedAmount.Clear()
            End If
        Else
            txtApprovedAmount.BackColor = Color.White
            If Not String.IsNullOrWhiteSpace(txtLoanAmnt.Text) AndAlso String.IsNullOrWhiteSpace(txtApprovedAmount.Text) Then
                txtApprovedAmount.Text = txtLoanAmnt.Text
            End If
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        selectedLoginMisID = 0
        selectedLeadMisID = 0

        txtCustName.Clear()
        txtMobileNo.Clear()
        txtAppNo.Clear()
        txtLoanNo.Clear()
        txtLoanAmnt.Clear()
        txtApprovedAmount.Clear()
        txtPropertyNo.Clear()
        txtPropertyAdd.Clear()
        txtOtherPropAdd.Clear()
        txtLLPs.Clear()
        txtBranchSole.Clear()
        txtExpOfferToCm.Clear()
        txtGrossTotal.Text = "0.00"
        txtTotalApproved.Text = "0.00"

        txtStage.SelectedIndex = -1
        txtBank.SelectedIndex = -1
        CboCode.SelectedIndex = -1
        CboCPA.SelectedIndex = -1
        txtExpOfr.SelectedIndex = -1
        txtExpOfrValue.Clear()

        dtpLeadDate.Value = DateTime.Today
        dtpDasatavgeDate.Value = DateTime.Today
        dtpRMDate.Value = DateTime.Today
        dtpHODate.Value = DateTime.Today

        chkDastavage.Checked = False
        chkRMDate.Checked = False
        chkHODate.Checked = False

        dgvExpense.DataSource = Nothing
    End Sub

    Private Function Required() As Boolean
        If Not RequiredField(dtpLeadDate, "Login Date") Then Return False
        If Not RequiredField(txtCustName, "Customer Name") Then Return False
        If Not RequiredField(txtMobileNo, "Mobile No") Then Return False
        If Not RequiredField(txtApprovedAmount, "Approved Amount") Then Return False
        If Not RequiredField(txtAppNo, "Application No") Then Return False
        If Not RequiredField(txtLoanNo, "Loan No") Then Return False
        If Not RequiredField(txtStage, "Stage") Then Return False
        If Not RequiredField(CboCode, "Code") Then Return False
        If Not RequiredField(CboCPA, "CPA") Then Return False
        If Not RequiredField(txtBank, "Bank") Then Return False

        If txtBank.Text.Trim().ToUpper() = "BOB" Then
            If Not RequiredField(txtLLPs, "LLPS No") Then Return False
            If Not RequiredField(txtBranchSole, "Branch Sole") Then Return False
        End If

        If txtStage.Text.Trim().ToUpper() = "HO-PART" Then
            Dim approved As Decimal
            If Not Decimal.TryParse(txtApprovedAmount.Text.Trim(), approved) OrElse approved <= 0 Then
                MessageBox.Show("Please enter valid Approved Amount for HO-PART.", "Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApprovedAmount.Focus()
                Return False
            End If
        End If

        Return True
    End Function

    Private Function GetCellValue(row As DataGridViewRow, columnName As String) As String
        If row.Cells(columnName) Is Nothing OrElse row.Cells(columnName).Value Is Nothing OrElse IsDBNull(row.Cells(columnName).Value) Then
            Return ""
        End If
        Return row.Cells(columnName).Value.ToString()
    End Function

End Class