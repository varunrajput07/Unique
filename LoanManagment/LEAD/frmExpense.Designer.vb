<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmExpense
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()

        ' Create controls
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubTitle = New System.Windows.Forms.Label()
        Me.tabMain = New System.Windows.Forms.TabControl()

        ' ========== PF ==========
        Me.tabPF = New System.Windows.Forms.TabPage()
        Me.pnlSearchPF = New System.Windows.Forms.Panel()
        Me.lblSearchPF = New System.Windows.Forms.Label()
        Me.txtSearchPF = New System.Windows.Forms.TextBox()
        Me.btnSearchPF = New System.Windows.Forms.Button()
        Me.btnClearSearchPF = New System.Windows.Forms.Button()
        Me.grpInfoPF = New System.Windows.Forms.GroupBox()
        Me.lblPFName = New System.Windows.Forms.Label()
        Me.txtPFName = New System.Windows.Forms.TextBox()
        Me.lblPFMobile = New System.Windows.Forms.Label()
        Me.txtPFMobile = New System.Windows.Forms.TextBox()
        Me.lblPFLoan = New System.Windows.Forms.Label()
        Me.txtPFLoan = New System.Windows.Forms.TextBox()
        Me.lblPFProduct = New System.Windows.Forms.Label()
        Me.txtPFProduct = New System.Windows.Forms.TextBox()
        Me.lblPFAppNo = New System.Windows.Forms.Label()
        Me.txtPFAppNo = New System.Windows.Forms.TextBox()
        Me.lblPFLoanNo = New System.Windows.Forms.Label()
        Me.txtPFLoanNo = New System.Windows.Forms.TextBox()
        Me.grpEntryPF = New System.Windows.Forms.GroupBox()
        Me.lblPFAmount = New System.Windows.Forms.Label()
        Me.txtPFAmount = New System.Windows.Forms.TextBox()
        Me.lblPFDate = New System.Windows.Forms.Label()
        Me.dtpPFDate = New System.Windows.Forms.DateTimePicker()
        Me.lblPFPaidBy = New System.Windows.Forms.Label()
        Me.cmbPFPaidBy = New System.Windows.Forms.ComboBox()
        Me.lblPFMode = New System.Windows.Forms.Label()
        Me.cmbPFMode = New System.Windows.Forms.ComboBox()
        Me.btnSavePF = New System.Windows.Forms.Button()
        Me.btnClearPF = New System.Windows.Forms.Button()
        Me.dgvPF = New System.Windows.Forms.DataGridView()

        ' ========== RM ==========
        Me.tabRM = New System.Windows.Forms.TabPage()
        Me.pnlSearchRM = New System.Windows.Forms.Panel()
        Me.lblSearchRM = New System.Windows.Forms.Label()
        Me.txtSearchRM = New System.Windows.Forms.TextBox()
        Me.btnSearchRM = New System.Windows.Forms.Button()
        Me.btnClearSearchRM = New System.Windows.Forms.Button()
        Me.grpInfoRM = New System.Windows.Forms.GroupBox()
        Me.lblRMName = New System.Windows.Forms.Label()
        Me.txtRMName = New System.Windows.Forms.TextBox()
        Me.lblRMMobile = New System.Windows.Forms.Label()
        Me.txtRMMobile = New System.Windows.Forms.TextBox()
        Me.lblRMLoan = New System.Windows.Forms.Label()
        Me.txtRMLoan = New System.Windows.Forms.TextBox()
        Me.lblRMProduct = New System.Windows.Forms.Label()
        Me.txtRMProduct = New System.Windows.Forms.TextBox()
        Me.lblRMAppNo = New System.Windows.Forms.Label()
        Me.txtRMAppNo = New System.Windows.Forms.TextBox()
        Me.lblRMLoanNo = New System.Windows.Forms.Label()
        Me.txtRMLoanNo = New System.Windows.Forms.TextBox()
        Me.grpEntryRM = New System.Windows.Forms.GroupBox()
        Me.lblRMAmount = New System.Windows.Forms.Label()
        Me.txtRMAmount = New System.Windows.Forms.TextBox()
        Me.lblRMDate = New System.Windows.Forms.Label()
        Me.dtpRMDate = New System.Windows.Forms.DateTimePicker()
        Me.lblRMPaidBy = New System.Windows.Forms.Label()
        Me.cmbRMPaidBy = New System.Windows.Forms.ComboBox()
        Me.lblRMMode = New System.Windows.Forms.Label()
        Me.cmbRMMode = New System.Windows.Forms.ComboBox()
        Me.btnSaveRM = New System.Windows.Forms.Button()
        Me.btnClearRM = New System.Windows.Forms.Button()
        Me.dgvRM = New System.Windows.Forms.DataGridView()

        ' ========== FI / RCU / PD ==========
        Me.tabFi = New System.Windows.Forms.TabPage()
        Me.pnlSearchFi = New System.Windows.Forms.Panel()
        Me.lblSearchFi = New System.Windows.Forms.Label()
        Me.txtSearchFi = New System.Windows.Forms.TextBox()
        Me.btnSearchFi = New System.Windows.Forms.Button()
        Me.btnClearSearchFi = New System.Windows.Forms.Button()
        Me.grpInfoFi = New System.Windows.Forms.GroupBox()
        Me.lblFiName = New System.Windows.Forms.Label()
        Me.txtFiName = New System.Windows.Forms.TextBox()
        Me.lblFiMobile = New System.Windows.Forms.Label()
        Me.txtFiMobile = New System.Windows.Forms.TextBox()
        Me.lblFiLoan = New System.Windows.Forms.Label()
        Me.txtFiLoan = New System.Windows.Forms.TextBox()
        Me.lblFiProduct = New System.Windows.Forms.Label()
        Me.txtFiProduct = New System.Windows.Forms.TextBox()
        Me.lblFiAppNo = New System.Windows.Forms.Label()
        Me.txtFiAppNo = New System.Windows.Forms.TextBox()
        Me.lblFiLoanNo = New System.Windows.Forms.Label()
        Me.txtFiLoanNo = New System.Windows.Forms.TextBox()
        Me.grpEntryFi = New System.Windows.Forms.GroupBox()
        Me.lblFiType = New System.Windows.Forms.Label()
        Me.cmbFiType = New System.Windows.Forms.ComboBox()
        Me.lblFiAmount = New System.Windows.Forms.Label()
        Me.txtFiAmount = New System.Windows.Forms.TextBox()
        Me.lblFiDate = New System.Windows.Forms.Label()
        Me.dtpFiDate = New System.Windows.Forms.DateTimePicker()
        Me.lblFiPaidBy = New System.Windows.Forms.Label()
        Me.cmbFiPaidBy = New System.Windows.Forms.ComboBox()
        Me.lblFiMode = New System.Windows.Forms.Label()
        Me.cmbFiMode = New System.Windows.Forms.ComboBox()
        Me.btnSaveFi = New System.Windows.Forms.Button()
        Me.btnClearFi = New System.Windows.Forms.Button()
        Me.dgvFi = New System.Windows.Forms.DataGridView()

        ' ========== STAFF ==========
        Me.tabStaff = New System.Windows.Forms.TabPage()
        Me.pnlSearchStaff = New System.Windows.Forms.Panel()
        Me.lblSearchStaff = New System.Windows.Forms.Label()
        Me.txtSearchStaff = New System.Windows.Forms.TextBox()
        Me.btnSearchStaff = New System.Windows.Forms.Button()
        Me.btnClearSearchStaff = New System.Windows.Forms.Button()
        Me.grpInfoStaff = New System.Windows.Forms.GroupBox()
        Me.lblStaffName = New System.Windows.Forms.Label()
        Me.txtStaffName = New System.Windows.Forms.TextBox()
        Me.lblStaffMobile = New System.Windows.Forms.Label()
        Me.txtStaffMobile = New System.Windows.Forms.TextBox()
        Me.lblStaffLoan = New System.Windows.Forms.Label()
        Me.txtStaffLoan = New System.Windows.Forms.TextBox()
        Me.lblStaffProduct = New System.Windows.Forms.Label()
        Me.txtStaffProduct = New System.Windows.Forms.TextBox()
        Me.lblStaffAppNo = New System.Windows.Forms.Label()
        Me.txtStaffAppNo = New System.Windows.Forms.TextBox()
        Me.lblStaffLoanNo = New System.Windows.Forms.Label()
        Me.txtStaffLoanNo = New System.Windows.Forms.TextBox()
        Me.grpEntryStaff = New System.Windows.Forms.GroupBox()
        Me.lblStaffAmount = New System.Windows.Forms.Label()
        Me.txtStaffAmount = New System.Windows.Forms.TextBox()
        Me.lblStaffDate = New System.Windows.Forms.Label()
        Me.dtpStaffDate = New System.Windows.Forms.DateTimePicker()
        Me.lblStaffStatus = New System.Windows.Forms.Label()
        Me.cmbStaffStatus = New System.Windows.Forms.ComboBox()
        Me.lblStaffPaidBy = New System.Windows.Forms.Label()
        Me.cmbStaffPaidBy = New System.Windows.Forms.ComboBox()
        Me.lblStaffMode = New System.Windows.Forms.Label()
        Me.cmbStaffMode = New System.Windows.Forms.ComboBox()
        Me.btnSaveStaff = New System.Windows.Forms.Button()
        Me.btnClearStaff = New System.Windows.Forms.Button()
        Me.dgvStaff = New System.Windows.Forms.DataGridView()

        ' ========== BUILDER ==========
        Me.tabBuilder = New System.Windows.Forms.TabPage()
        Me.pnlSearchBuilder = New System.Windows.Forms.Panel()
        Me.lblSearchBuilder = New System.Windows.Forms.Label()
        Me.txtSearchBuilder = New System.Windows.Forms.TextBox()
        Me.btnSearchBuilder = New System.Windows.Forms.Button()
        Me.btnClearSearchBuilder = New System.Windows.Forms.Button()
        Me.grpInfoBuilder = New System.Windows.Forms.GroupBox()
        Me.lblBuilderName = New System.Windows.Forms.Label()
        Me.txtBuilderName = New System.Windows.Forms.TextBox()
        Me.lblBuilderMobile = New System.Windows.Forms.Label()
        Me.txtBuilderMobile = New System.Windows.Forms.TextBox()
        Me.lblBuilderLoan = New System.Windows.Forms.Label()
        Me.txtBuilderLoan = New System.Windows.Forms.TextBox()
        Me.lblBuilderProduct = New System.Windows.Forms.Label()
        Me.txtBuilderProduct = New System.Windows.Forms.TextBox()
        Me.lblBuilderAppNo = New System.Windows.Forms.Label()
        Me.txtBuilderAppNo = New System.Windows.Forms.TextBox()
        Me.lblBuilderLoanNo = New System.Windows.Forms.Label()
        Me.txtBuilderLoanNo = New System.Windows.Forms.TextBox()
        Me.grpEntryBuilder = New System.Windows.Forms.GroupBox()
        Me.lblBuilderAmount = New System.Windows.Forms.Label()
        Me.txtBuilderAmount = New System.Windows.Forms.TextBox()
        Me.lblBuilderDate = New System.Windows.Forms.Label()
        Me.dtpBuilderDate = New System.Windows.Forms.DateTimePicker()
        Me.lblBuilderStatus = New System.Windows.Forms.Label()
        Me.cmbBuilderStatus = New System.Windows.Forms.ComboBox()
        Me.lblBuilderPaidBy = New System.Windows.Forms.Label()
        Me.cmbBuilderPaidBy = New System.Windows.Forms.ComboBox()
        Me.lblBuilderMode = New System.Windows.Forms.Label()
        Me.cmbBuilderMode = New System.Windows.Forms.ComboBox()
        Me.btnSaveBuilder = New System.Windows.Forms.Button()
        Me.btnClearBuilder = New System.Windows.Forms.Button()
        Me.dgvBuilder = New System.Windows.Forms.DataGridView()

        ' ========== SUSPEND ==========
        Me.pnlTop.SuspendLayout()
        Me.tabMain.SuspendLayout()
        Me.tabPF.SuspendLayout()
        Me.pnlSearchPF.SuspendLayout()
        Me.grpInfoPF.SuspendLayout()
        Me.grpEntryPF.SuspendLayout()
        CType(Me.dgvPF, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabRM.SuspendLayout()
        Me.pnlSearchRM.SuspendLayout()
        Me.grpInfoRM.SuspendLayout()
        Me.grpEntryRM.SuspendLayout()
        CType(Me.dgvRM, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabFi.SuspendLayout()
        Me.pnlSearchFi.SuspendLayout()
        Me.grpInfoFi.SuspendLayout()
        Me.grpEntryFi.SuspendLayout()
        CType(Me.dgvFi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabStaff.SuspendLayout()
        Me.pnlSearchStaff.SuspendLayout()
        Me.grpInfoStaff.SuspendLayout()
        Me.grpEntryStaff.SuspendLayout()
        CType(Me.dgvStaff, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabBuilder.SuspendLayout()
        Me.pnlSearchBuilder.SuspendLayout()
        Me.grpInfoBuilder.SuspendLayout()
        Me.grpEntryBuilder.SuspendLayout()
        CType(Me.dgvBuilder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ========== TOP ==========
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(31, 78, 121)
        Me.pnlTop.Controls.Add(Me.lblTitle)
        Me.pnlTop.Controls.Add(Me.lblSubTitle)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(1400, 55)

        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(18, 5)
        Me.lblTitle.Text = "EXPENSE MANAGEMENT"

        Me.lblSubTitle.AutoSize = True
        Me.lblSubTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSubTitle.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblSubTitle.Location = New System.Drawing.Point(20, 32)
        Me.lblSubTitle.Text = "PF / Agreement  |  RM  |  FI-RCU-PD  |  Staff Sharing  |  Builder / IDC"

        ' ========== TAB CONTROL ==========
        Me.tabMain.Controls.Add(Me.tabPF)
        Me.tabMain.Controls.Add(Me.tabRM)
        Me.tabMain.Controls.Add(Me.tabFi)
        Me.tabMain.Controls.Add(Me.tabStaff)
        Me.tabMain.Controls.Add(Me.tabBuilder)
        Me.tabMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabMain.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.tabMain.ItemSize = New System.Drawing.Size(180, 30)
        Me.tabMain.Location = New System.Drawing.Point(0, 55)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.Size = New System.Drawing.Size(1400, 745)
        Me.tabMain.SizeMode = System.Windows.Forms.TabSizeMode.Fixed

        ' ========== PF TAB ==========
        Me.tabPF.Controls.Add(Me.pnlSearchPF)
        Me.tabPF.Controls.Add(Me.grpInfoPF)
        Me.tabPF.Controls.Add(Me.grpEntryPF)
        Me.tabPF.Controls.Add(Me.dgvPF)
        Me.tabPF.Location = New System.Drawing.Point(4, 34)
        Me.tabPF.Name = "tabPF"
        Me.tabPF.Padding = New System.Windows.Forms.Padding(8)
        Me.tabPF.Size = New System.Drawing.Size(1392, 707)
        Me.tabPF.Text = "  PF / AGREEMENT  "
        Me.tabPF.UseVisualStyleBackColor = True

        Me.pnlSearchPF.BackColor = System.Drawing.Color.White
        Me.pnlSearchPF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearchPF.Controls.Add(Me.lblSearchPF)
        Me.pnlSearchPF.Controls.Add(Me.txtSearchPF)
        Me.pnlSearchPF.Controls.Add(Me.btnSearchPF)
        Me.pnlSearchPF.Controls.Add(Me.btnClearSearchPF)
        Me.pnlSearchPF.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchPF.Location = New System.Drawing.Point(8, 8)
        Me.pnlSearchPF.Name = "pnlSearchPF"
        Me.pnlSearchPF.Size = New System.Drawing.Size(1376, 45)

        Me.lblSearchPF.AutoSize = True
        Me.lblSearchPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSearchPF.Location = New System.Drawing.Point(12, 12)
        Me.lblSearchPF.Text = "Search :"
        Me.txtSearchPF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchPF.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearchPF.Location = New System.Drawing.Point(80, 9)
        Me.txtSearchPF.Size = New System.Drawing.Size(420, 25)
        Me.txtSearchPF.PlaceholderText = "Customer Name / Mobile / Lead ID / Login ID / App No / Loan No"

        Me.btnSearchPF.BackColor = System.Drawing.Color.FromArgb(0, 123, 255)
        Me.btnSearchPF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSearchPF.ForeColor = System.Drawing.Color.White
        Me.btnSearchPF.Location = New System.Drawing.Point(520, 7)
        Me.btnSearchPF.Size = New System.Drawing.Size(95, 30)
        Me.btnSearchPF.Text = "Search"
        Me.btnSearchPF.UseVisualStyleBackColor = False

        Me.btnClearSearchPF.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearSearchPF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchPF.ForeColor = System.Drawing.Color.White
        Me.btnClearSearchPF.Location = New System.Drawing.Point(625, 7)
        Me.btnClearSearchPF.Size = New System.Drawing.Size(90, 30)
        Me.btnClearSearchPF.Text = "Clear"
        Me.btnClearSearchPF.UseVisualStyleBackColor = False

        Me.grpInfoPF.Controls.Add(Me.lblPFName)
        Me.grpInfoPF.Controls.Add(Me.txtPFName)
        Me.grpInfoPF.Controls.Add(Me.lblPFMobile)
        Me.grpInfoPF.Controls.Add(Me.txtPFMobile)
        Me.grpInfoPF.Controls.Add(Me.lblPFLoan)
        Me.grpInfoPF.Controls.Add(Me.txtPFLoan)
        Me.grpInfoPF.Controls.Add(Me.lblPFProduct)
        Me.grpInfoPF.Controls.Add(Me.txtPFProduct)
        Me.grpInfoPF.Controls.Add(Me.lblPFAppNo)
        Me.grpInfoPF.Controls.Add(Me.txtPFAppNo)
        Me.grpInfoPF.Controls.Add(Me.lblPFLoanNo)
        Me.grpInfoPF.Controls.Add(Me.txtPFLoanNo)
        Me.grpInfoPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpInfoPF.Location = New System.Drawing.Point(12, 60)
        Me.grpInfoPF.Name = "grpInfoPF"
        Me.grpInfoPF.Size = New System.Drawing.Size(1360, 95)
        Me.grpInfoPF.TabStop = False
        Me.grpInfoPF.Text = "Selected Customer (Login)"

        Me.lblPFName.AutoSize = True
        Me.lblPFName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFName.Location = New System.Drawing.Point(15, 28)
        Me.lblPFName.Text = "Name"
        Me.txtPFName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFName.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFName.Location = New System.Drawing.Point(70, 25)
        Me.txtPFName.ReadOnly = True
        Me.txtPFName.Size = New System.Drawing.Size(220, 25)

        Me.lblPFMobile.AutoSize = True
        Me.lblPFMobile.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFMobile.Location = New System.Drawing.Point(310, 28)
        Me.lblPFMobile.Text = "Mobile"
        Me.txtPFMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFMobile.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFMobile.Location = New System.Drawing.Point(370, 25)
        Me.txtPFMobile.ReadOnly = True
        Me.txtPFMobile.Size = New System.Drawing.Size(140, 25)

        Me.lblPFLoan.AutoSize = True
        Me.lblPFLoan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFLoan.Location = New System.Drawing.Point(530, 28)
        Me.lblPFLoan.Text = "Loan Amt"
        Me.txtPFLoan.BackColor = System.Drawing.Color.FromArgb(227, 242, 253)
        Me.txtPFLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFLoan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFLoan.Location = New System.Drawing.Point(610, 25)
        Me.txtPFLoan.ReadOnly = True
        Me.txtPFLoan.Size = New System.Drawing.Size(140, 25)
        Me.txtPFLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblPFProduct.AutoSize = True
        Me.lblPFProduct.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFProduct.Location = New System.Drawing.Point(770, 28)
        Me.lblPFProduct.Text = "Product"
        Me.txtPFProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFProduct.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFProduct.Location = New System.Drawing.Point(840, 25)
        Me.txtPFProduct.ReadOnly = True
        Me.txtPFProduct.Size = New System.Drawing.Size(160, 25)

        Me.lblPFAppNo.AutoSize = True
        Me.lblPFAppNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFAppNo.Location = New System.Drawing.Point(15, 60)
        Me.lblPFAppNo.Text = "App No"
        Me.txtPFAppNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFAppNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFAppNo.Location = New System.Drawing.Point(70, 57)
        Me.txtPFAppNo.ReadOnly = True
        Me.txtPFAppNo.Size = New System.Drawing.Size(220, 25)

        Me.lblPFLoanNo.AutoSize = True
        Me.lblPFLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFLoanNo.Location = New System.Drawing.Point(310, 60)
        Me.lblPFLoanNo.Text = "Loan No"
        Me.txtPFLoanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFLoanNo.Location = New System.Drawing.Point(370, 57)
        Me.txtPFLoanNo.ReadOnly = True
        Me.txtPFLoanNo.Size = New System.Drawing.Size(140, 25)

        Me.grpEntryPF.Controls.Add(Me.lblPFAmount)
        Me.grpEntryPF.Controls.Add(Me.txtPFAmount)
        Me.grpEntryPF.Controls.Add(Me.lblPFDate)
        Me.grpEntryPF.Controls.Add(Me.dtpPFDate)
        Me.grpEntryPF.Controls.Add(Me.lblPFPaidBy)
        Me.grpEntryPF.Controls.Add(Me.cmbPFPaidBy)
        Me.grpEntryPF.Controls.Add(Me.lblPFMode)
        Me.grpEntryPF.Controls.Add(Me.cmbPFMode)
        Me.grpEntryPF.Controls.Add(Me.btnSavePF)
        Me.grpEntryPF.Controls.Add(Me.btnClearPF)
        Me.grpEntryPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpEntryPF.Location = New System.Drawing.Point(12, 165)
        Me.grpEntryPF.Name = "grpEntryPF"
        Me.grpEntryPF.Size = New System.Drawing.Size(1360, 130)
        Me.grpEntryPF.TabStop = False
        Me.grpEntryPF.Text = "PF / Agreement / Other Details"

        Me.lblPFAmount.AutoSize = True
        Me.lblPFAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFAmount.Location = New System.Drawing.Point(25, 35)
        Me.lblPFAmount.Text = "Amount"
        Me.txtPFAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPFAmount.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPFAmount.Location = New System.Drawing.Point(110, 32)
        Me.txtPFAmount.Size = New System.Drawing.Size(160, 25)
        Me.txtPFAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblPFDate.AutoSize = True
        Me.lblPFDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFDate.Location = New System.Drawing.Point(300, 35)
        Me.lblPFDate.Text = "Date"
        Me.dtpPFDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpPFDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpPFDate.Location = New System.Drawing.Point(360, 32)
        Me.dtpPFDate.Size = New System.Drawing.Size(140, 25)

        Me.lblPFPaidBy.AutoSize = True
        Me.lblPFPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFPaidBy.Location = New System.Drawing.Point(530, 35)
        Me.lblPFPaidBy.Text = "Paid By"
        Me.cmbPFPaidBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPFPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbPFPaidBy.Location = New System.Drawing.Point(600, 32)
        Me.cmbPFPaidBy.Size = New System.Drawing.Size(180, 25)

        Me.lblPFMode.AutoSize = True
        Me.lblPFMode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPFMode.Location = New System.Drawing.Point(810, 35)
        Me.lblPFMode.Text = "Mode"
        Me.cmbPFMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPFMode.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbPFMode.Location = New System.Drawing.Point(870, 32)
        Me.cmbPFMode.Size = New System.Drawing.Size(150, 25)

        Me.btnSavePF.BackColor = System.Drawing.Color.FromArgb(40, 167, 69)
        Me.btnSavePF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSavePF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSavePF.ForeColor = System.Drawing.Color.White
        Me.btnSavePF.Location = New System.Drawing.Point(110, 80)
        Me.btnSavePF.Size = New System.Drawing.Size(160, 35)
        Me.btnSavePF.Text = "SAVE PF"
        Me.btnSavePF.UseVisualStyleBackColor = False

        Me.btnClearPF.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearPF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearPF.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearPF.ForeColor = System.Drawing.Color.White
        Me.btnClearPF.Location = New System.Drawing.Point(290, 80)
        Me.btnClearPF.Size = New System.Drawing.Size(100, 35)
        Me.btnClearPF.Text = "CLEAR"
        Me.btnClearPF.UseVisualStyleBackColor = False

        Me.dgvPF.AllowUserToAddRows = False
        Me.dgvPF.BackgroundColor = System.Drawing.Color.White
        Me.dgvPF.ColumnHeadersHeight = 30
        Me.dgvPF.EnableHeadersVisualStyles = False
        Me.dgvPF.Location = New System.Drawing.Point(12, 310)
        Me.dgvPF.Name = "dgvPF"
        Me.dgvPF.RowHeadersVisible = False
        Me.dgvPF.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPF.Size = New System.Drawing.Size(1360, 370)

        ' ========== RM TAB (same structure) ==========
        Me.tabRM.Controls.Add(Me.pnlSearchRM)
        Me.tabRM.Controls.Add(Me.grpInfoRM)
        Me.tabRM.Controls.Add(Me.grpEntryRM)
        Me.tabRM.Controls.Add(Me.dgvRM)
        Me.tabRM.Location = New System.Drawing.Point(4, 34)
        Me.tabRM.Name = "tabRM"
        Me.tabRM.Padding = New System.Windows.Forms.Padding(8)
        Me.tabRM.Size = New System.Drawing.Size(1392, 707)
        Me.tabRM.Text = "  RM  "
        Me.tabRM.UseVisualStyleBackColor = True

        Me.pnlSearchRM.BackColor = System.Drawing.Color.White
        Me.pnlSearchRM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearchRM.Controls.Add(Me.lblSearchRM)
        Me.pnlSearchRM.Controls.Add(Me.txtSearchRM)
        Me.pnlSearchRM.Controls.Add(Me.btnSearchRM)
        Me.pnlSearchRM.Controls.Add(Me.btnClearSearchRM)
        Me.pnlSearchRM.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchRM.Location = New System.Drawing.Point(8, 8)
        Me.pnlSearchRM.Name = "pnlSearchRM"
        Me.pnlSearchRM.Size = New System.Drawing.Size(1376, 45)

        Me.lblSearchRM.AutoSize = True
        Me.lblSearchRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSearchRM.Location = New System.Drawing.Point(12, 12)
        Me.lblSearchRM.Text = "Search :"
        Me.txtSearchRM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchRM.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearchRM.Location = New System.Drawing.Point(80, 9)
        Me.txtSearchRM.Size = New System.Drawing.Size(420, 25)
        Me.txtSearchRM.PlaceholderText = "Customer Name / Mobile / Lead ID / Login ID / App No / Loan No"

        Me.btnSearchRM.BackColor = System.Drawing.Color.FromArgb(0, 123, 255)
        Me.btnSearchRM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSearchRM.ForeColor = System.Drawing.Color.White
        Me.btnSearchRM.Location = New System.Drawing.Point(520, 7)
        Me.btnSearchRM.Size = New System.Drawing.Size(95, 30)
        Me.btnSearchRM.Text = "Search"
        Me.btnSearchRM.UseVisualStyleBackColor = False

        Me.btnClearSearchRM.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearSearchRM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchRM.ForeColor = System.Drawing.Color.White
        Me.btnClearSearchRM.Location = New System.Drawing.Point(625, 7)
        Me.btnClearSearchRM.Size = New System.Drawing.Size(90, 30)
        Me.btnClearSearchRM.Text = "Clear"
        Me.btnClearSearchRM.UseVisualStyleBackColor = False

        Me.grpInfoRM.Controls.Add(Me.lblRMName)
        Me.grpInfoRM.Controls.Add(Me.txtRMName)
        Me.grpInfoRM.Controls.Add(Me.lblRMMobile)
        Me.grpInfoRM.Controls.Add(Me.txtRMMobile)
        Me.grpInfoRM.Controls.Add(Me.lblRMLoan)
        Me.grpInfoRM.Controls.Add(Me.txtRMLoan)
        Me.grpInfoRM.Controls.Add(Me.lblRMProduct)
        Me.grpInfoRM.Controls.Add(Me.txtRMProduct)
        Me.grpInfoRM.Controls.Add(Me.lblRMAppNo)
        Me.grpInfoRM.Controls.Add(Me.txtRMAppNo)
        Me.grpInfoRM.Controls.Add(Me.lblRMLoanNo)
        Me.grpInfoRM.Controls.Add(Me.txtRMLoanNo)
        Me.grpInfoRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpInfoRM.Location = New System.Drawing.Point(12, 60)
        Me.grpInfoRM.Name = "grpInfoRM"
        Me.grpInfoRM.Size = New System.Drawing.Size(1360, 95)
        Me.grpInfoRM.TabStop = False
        Me.grpInfoRM.Text = "Selected Customer (Login)"

        Me.lblRMName.AutoSize = True
        Me.lblRMName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMName.Location = New System.Drawing.Point(15, 28)
        Me.lblRMName.Text = "Name"
        Me.txtRMName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMName.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMName.Location = New System.Drawing.Point(70, 25)
        Me.txtRMName.ReadOnly = True
        Me.txtRMName.Size = New System.Drawing.Size(220, 25)

        Me.lblRMMobile.AutoSize = True
        Me.lblRMMobile.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMMobile.Location = New System.Drawing.Point(310, 28)
        Me.lblRMMobile.Text = "Mobile"
        Me.txtRMMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMMobile.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMMobile.Location = New System.Drawing.Point(370, 25)
        Me.txtRMMobile.ReadOnly = True
        Me.txtRMMobile.Size = New System.Drawing.Size(140, 25)

        Me.lblRMLoan.AutoSize = True
        Me.lblRMLoan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMLoan.Location = New System.Drawing.Point(530, 28)
        Me.lblRMLoan.Text = "Loan Amt"
        Me.txtRMLoan.BackColor = System.Drawing.Color.FromArgb(227, 242, 253)
        Me.txtRMLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMLoan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMLoan.Location = New System.Drawing.Point(610, 25)
        Me.txtRMLoan.ReadOnly = True
        Me.txtRMLoan.Size = New System.Drawing.Size(140, 25)
        Me.txtRMLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblRMProduct.AutoSize = True
        Me.lblRMProduct.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMProduct.Location = New System.Drawing.Point(770, 28)
        Me.lblRMProduct.Text = "Product"
        Me.txtRMProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMProduct.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMProduct.Location = New System.Drawing.Point(840, 25)
        Me.txtRMProduct.ReadOnly = True
        Me.txtRMProduct.Size = New System.Drawing.Size(160, 25)

        Me.lblRMAppNo.AutoSize = True
        Me.lblRMAppNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMAppNo.Location = New System.Drawing.Point(15, 60)
        Me.lblRMAppNo.Text = "App No"
        Me.txtRMAppNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMAppNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMAppNo.Location = New System.Drawing.Point(70, 57)
        Me.txtRMAppNo.ReadOnly = True
        Me.txtRMAppNo.Size = New System.Drawing.Size(220, 25)

        Me.lblRMLoanNo.AutoSize = True
        Me.lblRMLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMLoanNo.Location = New System.Drawing.Point(310, 60)
        Me.lblRMLoanNo.Text = "Loan No"
        Me.txtRMLoanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMLoanNo.Location = New System.Drawing.Point(370, 57)
        Me.txtRMLoanNo.ReadOnly = True
        Me.txtRMLoanNo.Size = New System.Drawing.Size(140, 25)

        Me.grpEntryRM.Controls.Add(Me.lblRMAmount)
        Me.grpEntryRM.Controls.Add(Me.txtRMAmount)
        Me.grpEntryRM.Controls.Add(Me.lblRMDate)
        Me.grpEntryRM.Controls.Add(Me.dtpRMDate)
        Me.grpEntryRM.Controls.Add(Me.lblRMPaidBy)
        Me.grpEntryRM.Controls.Add(Me.cmbRMPaidBy)
        Me.grpEntryRM.Controls.Add(Me.lblRMMode)
        Me.grpEntryRM.Controls.Add(Me.cmbRMMode)
        Me.grpEntryRM.Controls.Add(Me.btnSaveRM)
        Me.grpEntryRM.Controls.Add(Me.btnClearRM)
        Me.grpEntryRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpEntryRM.Location = New System.Drawing.Point(12, 165)
        Me.grpEntryRM.Name = "grpEntryRM"
        Me.grpEntryRM.Size = New System.Drawing.Size(1360, 130)
        Me.grpEntryRM.TabStop = False
        Me.grpEntryRM.Text = "RM Details"

        Me.lblRMAmount.AutoSize = True
        Me.lblRMAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMAmount.Location = New System.Drawing.Point(25, 35)
        Me.lblRMAmount.Text = "Amount"
        Me.txtRMAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRMAmount.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRMAmount.Location = New System.Drawing.Point(110, 32)
        Me.txtRMAmount.Size = New System.Drawing.Size(160, 25)
        Me.txtRMAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblRMDate.AutoSize = True
        Me.lblRMDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMDate.Location = New System.Drawing.Point(300, 35)
        Me.lblRMDate.Text = "Date"
        Me.dtpRMDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpRMDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpRMDate.Location = New System.Drawing.Point(360, 32)
        Me.dtpRMDate.Size = New System.Drawing.Size(140, 25)

        Me.lblRMPaidBy.AutoSize = True
        Me.lblRMPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMPaidBy.Location = New System.Drawing.Point(530, 35)
        Me.lblRMPaidBy.Text = "Paid By"
        Me.cmbRMPaidBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRMPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbRMPaidBy.Location = New System.Drawing.Point(600, 32)
        Me.cmbRMPaidBy.Size = New System.Drawing.Size(180, 25)

        Me.lblRMMode.AutoSize = True
        Me.lblRMMode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRMMode.Location = New System.Drawing.Point(810, 35)
        Me.lblRMMode.Text = "Mode"
        Me.cmbRMMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRMMode.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbRMMode.Location = New System.Drawing.Point(870, 32)
        Me.cmbRMMode.Size = New System.Drawing.Size(150, 25)

        Me.btnSaveRM.BackColor = System.Drawing.Color.FromArgb(40, 167, 69)
        Me.btnSaveRM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSaveRM.ForeColor = System.Drawing.Color.White
        Me.btnSaveRM.Location = New System.Drawing.Point(110, 80)
        Me.btnSaveRM.Size = New System.Drawing.Size(160, 35)
        Me.btnSaveRM.Text = "SAVE RM"
        Me.btnSaveRM.UseVisualStyleBackColor = False

        Me.btnClearRM.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearRM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearRM.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearRM.ForeColor = System.Drawing.Color.White
        Me.btnClearRM.Location = New System.Drawing.Point(290, 80)
        Me.btnClearRM.Size = New System.Drawing.Size(100, 35)
        Me.btnClearRM.Text = "CLEAR"
        Me.btnClearRM.UseVisualStyleBackColor = False

        Me.dgvRM.AllowUserToAddRows = False
        Me.dgvRM.BackgroundColor = System.Drawing.Color.White
        Me.dgvRM.ColumnHeadersHeight = 30
        Me.dgvRM.EnableHeadersVisualStyles = False
        Me.dgvRM.Location = New System.Drawing.Point(12, 310)
        Me.dgvRM.Name = "dgvRM"
        Me.dgvRM.RowHeadersVisible = False
        Me.dgvRM.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRM.Size = New System.Drawing.Size(1360, 370)

        ' ========== FI / RCU / PD TAB ==========
        Me.tabFi.Controls.Add(Me.pnlSearchFi)
        Me.tabFi.Controls.Add(Me.grpInfoFi)
        Me.tabFi.Controls.Add(Me.grpEntryFi)
        Me.tabFi.Controls.Add(Me.dgvFi)
        Me.tabFi.Location = New System.Drawing.Point(4, 34)
        Me.tabFi.Name = "tabFi"
        Me.tabFi.Padding = New System.Windows.Forms.Padding(8)
        Me.tabFi.Size = New System.Drawing.Size(1392, 707)
        Me.tabFi.Text = "  FI / RCU / PD  "
        Me.tabFi.UseVisualStyleBackColor = True

        Me.pnlSearchFi.BackColor = System.Drawing.Color.White
        Me.pnlSearchFi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearchFi.Controls.Add(Me.lblSearchFi)
        Me.pnlSearchFi.Controls.Add(Me.txtSearchFi)
        Me.pnlSearchFi.Controls.Add(Me.btnSearchFi)
        Me.pnlSearchFi.Controls.Add(Me.btnClearSearchFi)
        Me.pnlSearchFi.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchFi.Location = New System.Drawing.Point(8, 8)
        Me.pnlSearchFi.Name = "pnlSearchFi"
        Me.pnlSearchFi.Size = New System.Drawing.Size(1376, 45)

        Me.lblSearchFi.AutoSize = True
        Me.lblSearchFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSearchFi.Location = New System.Drawing.Point(12, 12)
        Me.lblSearchFi.Text = "Search :"
        Me.txtSearchFi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchFi.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearchFi.Location = New System.Drawing.Point(80, 9)
        Me.txtSearchFi.Size = New System.Drawing.Size(420, 25)
        Me.txtSearchFi.PlaceholderText = "Customer Name / Mobile / Lead ID / Login ID / App No / Loan No"

        Me.btnSearchFi.BackColor = System.Drawing.Color.FromArgb(0, 123, 255)
        Me.btnSearchFi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSearchFi.ForeColor = System.Drawing.Color.White
        Me.btnSearchFi.Location = New System.Drawing.Point(520, 7)
        Me.btnSearchFi.Size = New System.Drawing.Size(95, 30)
        Me.btnSearchFi.Text = "Search"
        Me.btnSearchFi.UseVisualStyleBackColor = False

        Me.btnClearSearchFi.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearSearchFi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchFi.ForeColor = System.Drawing.Color.White
        Me.btnClearSearchFi.Location = New System.Drawing.Point(625, 7)
        Me.btnClearSearchFi.Size = New System.Drawing.Size(90, 30)
        Me.btnClearSearchFi.Text = "Clear"
        Me.btnClearSearchFi.UseVisualStyleBackColor = False

        Me.grpInfoFi.Controls.Add(Me.lblFiName)
        Me.grpInfoFi.Controls.Add(Me.txtFiName)
        Me.grpInfoFi.Controls.Add(Me.lblFiMobile)
        Me.grpInfoFi.Controls.Add(Me.txtFiMobile)
        Me.grpInfoFi.Controls.Add(Me.lblFiLoan)
        Me.grpInfoFi.Controls.Add(Me.txtFiLoan)
        Me.grpInfoFi.Controls.Add(Me.lblFiProduct)
        Me.grpInfoFi.Controls.Add(Me.txtFiProduct)
        Me.grpInfoFi.Controls.Add(Me.lblFiAppNo)
        Me.grpInfoFi.Controls.Add(Me.txtFiAppNo)
        Me.grpInfoFi.Controls.Add(Me.lblFiLoanNo)
        Me.grpInfoFi.Controls.Add(Me.txtFiLoanNo)
        Me.grpInfoFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpInfoFi.Location = New System.Drawing.Point(12, 60)
        Me.grpInfoFi.Name = "grpInfoFi"
        Me.grpInfoFi.Size = New System.Drawing.Size(1360, 95)
        Me.grpInfoFi.TabStop = False
        Me.grpInfoFi.Text = "Selected Customer (Login)"

        Me.lblFiName.AutoSize = True
        Me.lblFiName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiName.Location = New System.Drawing.Point(15, 28)
        Me.lblFiName.Text = "Name"
        Me.txtFiName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiName.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiName.Location = New System.Drawing.Point(70, 25)
        Me.txtFiName.ReadOnly = True
        Me.txtFiName.Size = New System.Drawing.Size(220, 25)

        Me.lblFiMobile.AutoSize = True
        Me.lblFiMobile.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiMobile.Location = New System.Drawing.Point(310, 28)
        Me.lblFiMobile.Text = "Mobile"
        Me.txtFiMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiMobile.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiMobile.Location = New System.Drawing.Point(370, 25)
        Me.txtFiMobile.ReadOnly = True
        Me.txtFiMobile.Size = New System.Drawing.Size(140, 25)

        Me.lblFiLoan.AutoSize = True
        Me.lblFiLoan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiLoan.Location = New System.Drawing.Point(530, 28)
        Me.lblFiLoan.Text = "Loan Amt"
        Me.txtFiLoan.BackColor = System.Drawing.Color.FromArgb(227, 242, 253)
        Me.txtFiLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiLoan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiLoan.Location = New System.Drawing.Point(610, 25)
        Me.txtFiLoan.ReadOnly = True
        Me.txtFiLoan.Size = New System.Drawing.Size(140, 25)
        Me.txtFiLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblFiProduct.AutoSize = True
        Me.lblFiProduct.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiProduct.Location = New System.Drawing.Point(770, 28)
        Me.lblFiProduct.Text = "Product"
        Me.txtFiProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiProduct.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiProduct.Location = New System.Drawing.Point(840, 25)
        Me.txtFiProduct.ReadOnly = True
        Me.txtFiProduct.Size = New System.Drawing.Size(160, 25)

        Me.lblFiAppNo.AutoSize = True
        Me.lblFiAppNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiAppNo.Location = New System.Drawing.Point(15, 60)
        Me.lblFiAppNo.Text = "App No"
        Me.txtFiAppNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiAppNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiAppNo.Location = New System.Drawing.Point(70, 57)
        Me.txtFiAppNo.ReadOnly = True
        Me.txtFiAppNo.Size = New System.Drawing.Size(220, 25)

        Me.lblFiLoanNo.AutoSize = True
        Me.lblFiLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiLoanNo.Location = New System.Drawing.Point(310, 60)
        Me.lblFiLoanNo.Text = "Loan No"
        Me.txtFiLoanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiLoanNo.Location = New System.Drawing.Point(370, 57)
        Me.txtFiLoanNo.ReadOnly = True
        Me.txtFiLoanNo.Size = New System.Drawing.Size(140, 25)

        Me.grpEntryFi.Controls.Add(Me.lblFiType)
        Me.grpEntryFi.Controls.Add(Me.cmbFiType)
        Me.grpEntryFi.Controls.Add(Me.lblFiAmount)
        Me.grpEntryFi.Controls.Add(Me.txtFiAmount)
        Me.grpEntryFi.Controls.Add(Me.lblFiDate)
        Me.grpEntryFi.Controls.Add(Me.dtpFiDate)
        Me.grpEntryFi.Controls.Add(Me.lblFiPaidBy)
        Me.grpEntryFi.Controls.Add(Me.cmbFiPaidBy)
        Me.grpEntryFi.Controls.Add(Me.lblFiMode)
        Me.grpEntryFi.Controls.Add(Me.cmbFiMode)
        Me.grpEntryFi.Controls.Add(Me.btnSaveFi)
        Me.grpEntryFi.Controls.Add(Me.btnClearFi)
        Me.grpEntryFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpEntryFi.Location = New System.Drawing.Point(12, 165)
        Me.grpEntryFi.Name = "grpEntryFi"
        Me.grpEntryFi.Size = New System.Drawing.Size(1360, 130)
        Me.grpEntryFi.TabStop = False
        Me.grpEntryFi.Text = "FI / RCU / PD Details"

        Me.lblFiType.AutoSize = True
        Me.lblFiType.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiType.Location = New System.Drawing.Point(25, 35)
        Me.lblFiType.Text = "Type"
        Me.cmbFiType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFiType.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbFiType.Location = New System.Drawing.Point(110, 32)
        Me.cmbFiType.Size = New System.Drawing.Size(160, 25)

        Me.lblFiAmount.AutoSize = True
        Me.lblFiAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiAmount.Location = New System.Drawing.Point(300, 35)
        Me.lblFiAmount.Text = "Amount"
        Me.txtFiAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFiAmount.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiAmount.Location = New System.Drawing.Point(380, 32)
        Me.txtFiAmount.Size = New System.Drawing.Size(140, 25)
        Me.txtFiAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblFiDate.AutoSize = True
        Me.lblFiDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiDate.Location = New System.Drawing.Point(550, 35)
        Me.lblFiDate.Text = "Date"
        Me.dtpFiDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFiDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFiDate.Location = New System.Drawing.Point(610, 32)
        Me.dtpFiDate.Size = New System.Drawing.Size(140, 25)

        Me.lblFiPaidBy.AutoSize = True
        Me.lblFiPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiPaidBy.Location = New System.Drawing.Point(780, 35)
        Me.lblFiPaidBy.Text = "Paid By"
        Me.cmbFiPaidBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFiPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbFiPaidBy.Location = New System.Drawing.Point(850, 32)
        Me.cmbFiPaidBy.Size = New System.Drawing.Size(160, 25)

        Me.lblFiMode.AutoSize = True
        Me.lblFiMode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFiMode.Location = New System.Drawing.Point(25, 75)
        Me.lblFiMode.Text = "Mode"
        Me.cmbFiMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFiMode.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbFiMode.Location = New System.Drawing.Point(110, 72)
        Me.cmbFiMode.Size = New System.Drawing.Size(160, 25)

        Me.btnSaveFi.BackColor = System.Drawing.Color.FromArgb(40, 167, 69)
        Me.btnSaveFi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSaveFi.ForeColor = System.Drawing.Color.White
        Me.btnSaveFi.Location = New System.Drawing.Point(300, 70)
        Me.btnSaveFi.Size = New System.Drawing.Size(160, 35)
        Me.btnSaveFi.Text = "SAVE FI/RCU/PD"
        Me.btnSaveFi.UseVisualStyleBackColor = False

        Me.btnClearFi.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearFi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearFi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearFi.ForeColor = System.Drawing.Color.White
        Me.btnClearFi.Location = New System.Drawing.Point(480, 70)
        Me.btnClearFi.Size = New System.Drawing.Size(100, 35)
        Me.btnClearFi.Text = "CLEAR"
        Me.btnClearFi.UseVisualStyleBackColor = False

        Me.dgvFi.AllowUserToAddRows = False
        Me.dgvFi.BackgroundColor = System.Drawing.Color.White
        Me.dgvFi.ColumnHeadersHeight = 30
        Me.dgvFi.EnableHeadersVisualStyles = False
        Me.dgvFi.Location = New System.Drawing.Point(12, 310)
        Me.dgvFi.Name = "dgvFi"
        Me.dgvFi.RowHeadersVisible = False
        Me.dgvFi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFi.Size = New System.Drawing.Size(1360, 370)

        ' ========== STAFF TAB ==========
        Me.tabStaff.Controls.Add(Me.pnlSearchStaff)
        Me.tabStaff.Controls.Add(Me.grpInfoStaff)
        Me.tabStaff.Controls.Add(Me.grpEntryStaff)
        Me.tabStaff.Controls.Add(Me.dgvStaff)
        Me.tabStaff.Location = New System.Drawing.Point(4, 34)
        Me.tabStaff.Name = "tabStaff"
        Me.tabStaff.Padding = New System.Windows.Forms.Padding(8)
        Me.tabStaff.Size = New System.Drawing.Size(1392, 707)
        Me.tabStaff.Text = "  STAFF SHARING  "
        Me.tabStaff.UseVisualStyleBackColor = True

        Me.pnlSearchStaff.BackColor = System.Drawing.Color.White
        Me.pnlSearchStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearchStaff.Controls.Add(Me.lblSearchStaff)
        Me.pnlSearchStaff.Controls.Add(Me.txtSearchStaff)
        Me.pnlSearchStaff.Controls.Add(Me.btnSearchStaff)
        Me.pnlSearchStaff.Controls.Add(Me.btnClearSearchStaff)
        Me.pnlSearchStaff.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchStaff.Location = New System.Drawing.Point(8, 8)
        Me.pnlSearchStaff.Name = "pnlSearchStaff"
        Me.pnlSearchStaff.Size = New System.Drawing.Size(1376, 45)

        Me.lblSearchStaff.AutoSize = True
        Me.lblSearchStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSearchStaff.Location = New System.Drawing.Point(12, 12)
        Me.lblSearchStaff.Text = "Search :"
        Me.txtSearchStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearchStaff.Location = New System.Drawing.Point(80, 9)
        Me.txtSearchStaff.Size = New System.Drawing.Size(420, 25)
        Me.txtSearchStaff.PlaceholderText = "Customer Name / Mobile / Lead ID / Login ID / App No / Loan No"

        Me.btnSearchStaff.BackColor = System.Drawing.Color.FromArgb(0, 123, 255)
        Me.btnSearchStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSearchStaff.ForeColor = System.Drawing.Color.White
        Me.btnSearchStaff.Location = New System.Drawing.Point(520, 7)
        Me.btnSearchStaff.Size = New System.Drawing.Size(95, 30)
        Me.btnSearchStaff.Text = "Search"
        Me.btnSearchStaff.UseVisualStyleBackColor = False

        Me.btnClearSearchStaff.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearSearchStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchStaff.ForeColor = System.Drawing.Color.White
        Me.btnClearSearchStaff.Location = New System.Drawing.Point(625, 7)
        Me.btnClearSearchStaff.Size = New System.Drawing.Size(90, 30)
        Me.btnClearSearchStaff.Text = "Clear"
        Me.btnClearSearchStaff.UseVisualStyleBackColor = False

        Me.grpInfoStaff.Controls.Add(Me.lblStaffName)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffName)
        Me.grpInfoStaff.Controls.Add(Me.lblStaffMobile)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffMobile)
        Me.grpInfoStaff.Controls.Add(Me.lblStaffLoan)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffLoan)
        Me.grpInfoStaff.Controls.Add(Me.lblStaffProduct)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffProduct)
        Me.grpInfoStaff.Controls.Add(Me.lblStaffAppNo)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffAppNo)
        Me.grpInfoStaff.Controls.Add(Me.lblStaffLoanNo)
        Me.grpInfoStaff.Controls.Add(Me.txtStaffLoanNo)
        Me.grpInfoStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpInfoStaff.Location = New System.Drawing.Point(12, 60)
        Me.grpInfoStaff.Name = "grpInfoStaff"
        Me.grpInfoStaff.Size = New System.Drawing.Size(1360, 95)
        Me.grpInfoStaff.TabStop = False
        Me.grpInfoStaff.Text = "Selected Customer (Login)"

        Me.lblStaffName.AutoSize = True
        Me.lblStaffName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffName.Location = New System.Drawing.Point(15, 28)
        Me.lblStaffName.Text = "Name"
        Me.txtStaffName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffName.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffName.Location = New System.Drawing.Point(70, 25)
        Me.txtStaffName.ReadOnly = True
        Me.txtStaffName.Size = New System.Drawing.Size(220, 25)

        Me.lblStaffMobile.AutoSize = True
        Me.lblStaffMobile.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffMobile.Location = New System.Drawing.Point(310, 28)
        Me.lblStaffMobile.Text = "Mobile"
        Me.txtStaffMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffMobile.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffMobile.Location = New System.Drawing.Point(370, 25)
        Me.txtStaffMobile.ReadOnly = True
        Me.txtStaffMobile.Size = New System.Drawing.Size(140, 25)

        Me.lblStaffLoan.AutoSize = True
        Me.lblStaffLoan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffLoan.Location = New System.Drawing.Point(530, 28)
        Me.lblStaffLoan.Text = "Loan Amt"
        Me.txtStaffLoan.BackColor = System.Drawing.Color.FromArgb(227, 242, 253)
        Me.txtStaffLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffLoan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffLoan.Location = New System.Drawing.Point(610, 25)
        Me.txtStaffLoan.ReadOnly = True
        Me.txtStaffLoan.Size = New System.Drawing.Size(140, 25)
        Me.txtStaffLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblStaffProduct.AutoSize = True
        Me.lblStaffProduct.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffProduct.Location = New System.Drawing.Point(770, 28)
        Me.lblStaffProduct.Text = "Product"
        Me.txtStaffProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffProduct.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffProduct.Location = New System.Drawing.Point(840, 25)
        Me.txtStaffProduct.ReadOnly = True
        Me.txtStaffProduct.Size = New System.Drawing.Size(160, 25)

        Me.lblStaffAppNo.AutoSize = True
        Me.lblStaffAppNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffAppNo.Location = New System.Drawing.Point(15, 60)
        Me.lblStaffAppNo.Text = "App No"
        Me.txtStaffAppNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffAppNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffAppNo.Location = New System.Drawing.Point(70, 57)
        Me.txtStaffAppNo.ReadOnly = True
        Me.txtStaffAppNo.Size = New System.Drawing.Size(220, 25)

        Me.lblStaffLoanNo.AutoSize = True
        Me.lblStaffLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffLoanNo.Location = New System.Drawing.Point(310, 60)
        Me.lblStaffLoanNo.Text = "Loan No"
        Me.txtStaffLoanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffLoanNo.Location = New System.Drawing.Point(370, 57)
        Me.txtStaffLoanNo.ReadOnly = True
        Me.txtStaffLoanNo.Size = New System.Drawing.Size(140, 25)

        Me.grpEntryStaff.Controls.Add(Me.lblStaffAmount)
        Me.grpEntryStaff.Controls.Add(Me.txtStaffAmount)
        Me.grpEntryStaff.Controls.Add(Me.lblStaffDate)
        Me.grpEntryStaff.Controls.Add(Me.dtpStaffDate)
        Me.grpEntryStaff.Controls.Add(Me.lblStaffStatus)
        Me.grpEntryStaff.Controls.Add(Me.cmbStaffStatus)
        Me.grpEntryStaff.Controls.Add(Me.lblStaffPaidBy)
        Me.grpEntryStaff.Controls.Add(Me.cmbStaffPaidBy)
        Me.grpEntryStaff.Controls.Add(Me.lblStaffMode)
        Me.grpEntryStaff.Controls.Add(Me.cmbStaffMode)
        Me.grpEntryStaff.Controls.Add(Me.btnSaveStaff)
        Me.grpEntryStaff.Controls.Add(Me.btnClearStaff)
        Me.grpEntryStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpEntryStaff.Location = New System.Drawing.Point(12, 165)
        Me.grpEntryStaff.Name = "grpEntryStaff"
        Me.grpEntryStaff.Size = New System.Drawing.Size(1360, 130)
        Me.grpEntryStaff.TabStop = False
        Me.grpEntryStaff.Text = "Staff Sharing Details"

        Me.lblStaffAmount.AutoSize = True
        Me.lblStaffAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffAmount.Location = New System.Drawing.Point(25, 35)
        Me.lblStaffAmount.Text = "Amount"
        Me.txtStaffAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStaffAmount.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtStaffAmount.Location = New System.Drawing.Point(110, 32)
        Me.txtStaffAmount.Size = New System.Drawing.Size(160, 25)
        Me.txtStaffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblStaffDate.AutoSize = True
        Me.lblStaffDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffDate.Location = New System.Drawing.Point(300, 35)
        Me.lblStaffDate.Text = "Date"
        Me.dtpStaffDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpStaffDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpStaffDate.Location = New System.Drawing.Point(360, 32)
        Me.dtpStaffDate.Size = New System.Drawing.Size(140, 25)

        Me.lblStaffStatus.AutoSize = True
        Me.lblStaffStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffStatus.Location = New System.Drawing.Point(530, 35)
        Me.lblStaffStatus.Text = "Status"
        Me.cmbStaffStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStaffStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbStaffStatus.Location = New System.Drawing.Point(600, 32)
        Me.cmbStaffStatus.Size = New System.Drawing.Size(140, 25)

        Me.lblStaffPaidBy.AutoSize = True
        Me.lblStaffPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffPaidBy.Location = New System.Drawing.Point(770, 35)
        Me.lblStaffPaidBy.Text = "Paid By"
        Me.cmbStaffPaidBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStaffPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbStaffPaidBy.Location = New System.Drawing.Point(840, 32)
        Me.cmbStaffPaidBy.Size = New System.Drawing.Size(160, 25)

        Me.lblStaffMode.AutoSize = True
        Me.lblStaffMode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStaffMode.Location = New System.Drawing.Point(25, 75)
        Me.lblStaffMode.Text = "Mode"
        Me.cmbStaffMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStaffMode.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbStaffMode.Location = New System.Drawing.Point(110, 72)
        Me.cmbStaffMode.Size = New System.Drawing.Size(160, 25)

        Me.btnSaveStaff.BackColor = System.Drawing.Color.FromArgb(40, 167, 69)
        Me.btnSaveStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSaveStaff.ForeColor = System.Drawing.Color.White
        Me.btnSaveStaff.Location = New System.Drawing.Point(300, 70)
        Me.btnSaveStaff.Size = New System.Drawing.Size(160, 35)
        Me.btnSaveStaff.Text = "SAVE STAFF"
        Me.btnSaveStaff.UseVisualStyleBackColor = False

        Me.btnClearStaff.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearStaff.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearStaff.ForeColor = System.Drawing.Color.White
        Me.btnClearStaff.Location = New System.Drawing.Point(480, 70)
        Me.btnClearStaff.Size = New System.Drawing.Size(100, 35)
        Me.btnClearStaff.Text = "CLEAR"
        Me.btnClearStaff.UseVisualStyleBackColor = False

        Me.dgvStaff.AllowUserToAddRows = False
        Me.dgvStaff.BackgroundColor = System.Drawing.Color.White
        Me.dgvStaff.ColumnHeadersHeight = 30
        Me.dgvStaff.EnableHeadersVisualStyles = False
        Me.dgvStaff.Location = New System.Drawing.Point(12, 310)
        Me.dgvStaff.Name = "dgvStaff"
        Me.dgvStaff.RowHeadersVisible = False
        Me.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStaff.Size = New System.Drawing.Size(1360, 370)

        ' ========== BUILDER TAB ==========
        Me.tabBuilder.Controls.Add(Me.pnlSearchBuilder)
        Me.tabBuilder.Controls.Add(Me.grpInfoBuilder)
        Me.tabBuilder.Controls.Add(Me.grpEntryBuilder)
        Me.tabBuilder.Controls.Add(Me.dgvBuilder)
        Me.tabBuilder.Location = New System.Drawing.Point(4, 34)
        Me.tabBuilder.Name = "tabBuilder"
        Me.tabBuilder.Padding = New System.Windows.Forms.Padding(8)
        Me.tabBuilder.Size = New System.Drawing.Size(1392, 707)
        Me.tabBuilder.Text = "  BUILDER / IDC  "
        Me.tabBuilder.UseVisualStyleBackColor = True

        Me.pnlSearchBuilder.BackColor = System.Drawing.Color.White
        Me.pnlSearchBuilder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearchBuilder.Controls.Add(Me.lblSearchBuilder)
        Me.pnlSearchBuilder.Controls.Add(Me.txtSearchBuilder)
        Me.pnlSearchBuilder.Controls.Add(Me.btnSearchBuilder)
        Me.pnlSearchBuilder.Controls.Add(Me.btnClearSearchBuilder)
        Me.pnlSearchBuilder.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchBuilder.Location = New System.Drawing.Point(8, 8)
        Me.pnlSearchBuilder.Name = "pnlSearchBuilder"
        Me.pnlSearchBuilder.Size = New System.Drawing.Size(1376, 45)

        Me.lblSearchBuilder.AutoSize = True
        Me.lblSearchBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSearchBuilder.Location = New System.Drawing.Point(12, 12)
        Me.lblSearchBuilder.Text = "Search :"
        Me.txtSearchBuilder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtSearchBuilder.Location = New System.Drawing.Point(80, 9)
        Me.txtSearchBuilder.Size = New System.Drawing.Size(420, 25)
        Me.txtSearchBuilder.PlaceholderText = "Customer Name / Mobile / Lead ID / Login ID / App No / Loan No"

        Me.btnSearchBuilder.BackColor = System.Drawing.Color.FromArgb(0, 123, 255)
        Me.btnSearchBuilder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSearchBuilder.ForeColor = System.Drawing.Color.White
        Me.btnSearchBuilder.Location = New System.Drawing.Point(520, 7)
        Me.btnSearchBuilder.Size = New System.Drawing.Size(95, 30)
        Me.btnSearchBuilder.Text = "Search"
        Me.btnSearchBuilder.UseVisualStyleBackColor = False

        Me.btnClearSearchBuilder.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearSearchBuilder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchBuilder.ForeColor = System.Drawing.Color.White
        Me.btnClearSearchBuilder.Location = New System.Drawing.Point(625, 7)
        Me.btnClearSearchBuilder.Size = New System.Drawing.Size(90, 30)
        Me.btnClearSearchBuilder.Text = "Clear"
        Me.btnClearSearchBuilder.UseVisualStyleBackColor = False

        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderName)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderName)
        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderMobile)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderMobile)
        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderLoan)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderLoan)
        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderProduct)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderProduct)
        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderAppNo)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderAppNo)
        Me.grpInfoBuilder.Controls.Add(Me.lblBuilderLoanNo)
        Me.grpInfoBuilder.Controls.Add(Me.txtBuilderLoanNo)
        Me.grpInfoBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpInfoBuilder.Location = New System.Drawing.Point(12, 60)
        Me.grpInfoBuilder.Name = "grpInfoBuilder"
        Me.grpInfoBuilder.Size = New System.Drawing.Size(1360, 95)
        Me.grpInfoBuilder.TabStop = False
        Me.grpInfoBuilder.Text = "Selected Customer (Login)"

        Me.lblBuilderName.AutoSize = True
        Me.lblBuilderName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderName.Location = New System.Drawing.Point(15, 28)
        Me.lblBuilderName.Text = "Name"
        Me.txtBuilderName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderName.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderName.Location = New System.Drawing.Point(70, 25)
        Me.txtBuilderName.ReadOnly = True
        Me.txtBuilderName.Size = New System.Drawing.Size(220, 25)

        Me.lblBuilderMobile.AutoSize = True
        Me.lblBuilderMobile.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderMobile.Location = New System.Drawing.Point(310, 28)
        Me.lblBuilderMobile.Text = "Mobile"
        Me.txtBuilderMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderMobile.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderMobile.Location = New System.Drawing.Point(370, 25)
        Me.txtBuilderMobile.ReadOnly = True
        Me.txtBuilderMobile.Size = New System.Drawing.Size(140, 25)

        Me.lblBuilderLoan.AutoSize = True
        Me.lblBuilderLoan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderLoan.Location = New System.Drawing.Point(530, 28)
        Me.lblBuilderLoan.Text = "Loan Amt"
        Me.txtBuilderLoan.BackColor = System.Drawing.Color.FromArgb(227, 242, 253)
        Me.txtBuilderLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderLoan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderLoan.Location = New System.Drawing.Point(610, 25)
        Me.txtBuilderLoan.ReadOnly = True
        Me.txtBuilderLoan.Size = New System.Drawing.Size(140, 25)
        Me.txtBuilderLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblBuilderProduct.AutoSize = True
        Me.lblBuilderProduct.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderProduct.Location = New System.Drawing.Point(770, 28)
        Me.lblBuilderProduct.Text = "Product"
        Me.txtBuilderProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderProduct.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderProduct.Location = New System.Drawing.Point(840, 25)
        Me.txtBuilderProduct.ReadOnly = True
        Me.txtBuilderProduct.Size = New System.Drawing.Size(160, 25)

        Me.lblBuilderAppNo.AutoSize = True
        Me.lblBuilderAppNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderAppNo.Location = New System.Drawing.Point(15, 60)
        Me.lblBuilderAppNo.Text = "App No"
        Me.txtBuilderAppNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderAppNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderAppNo.Location = New System.Drawing.Point(70, 57)
        Me.txtBuilderAppNo.ReadOnly = True
        Me.txtBuilderAppNo.Size = New System.Drawing.Size(220, 25)

        Me.lblBuilderLoanNo.AutoSize = True
        Me.lblBuilderLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderLoanNo.Location = New System.Drawing.Point(310, 60)
        Me.lblBuilderLoanNo.Text = "Loan No"
        Me.txtBuilderLoanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderLoanNo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderLoanNo.Location = New System.Drawing.Point(370, 57)
        Me.txtBuilderLoanNo.ReadOnly = True
        Me.txtBuilderLoanNo.Size = New System.Drawing.Size(140, 25)

        Me.grpEntryBuilder.Controls.Add(Me.lblBuilderAmount)
        Me.grpEntryBuilder.Controls.Add(Me.txtBuilderAmount)
        Me.grpEntryBuilder.Controls.Add(Me.lblBuilderDate)
        Me.grpEntryBuilder.Controls.Add(Me.dtpBuilderDate)
        Me.grpEntryBuilder.Controls.Add(Me.lblBuilderStatus)
        Me.grpEntryBuilder.Controls.Add(Me.cmbBuilderStatus)
        Me.grpEntryBuilder.Controls.Add(Me.lblBuilderPaidBy)
        Me.grpEntryBuilder.Controls.Add(Me.cmbBuilderPaidBy)
        Me.grpEntryBuilder.Controls.Add(Me.lblBuilderMode)
        Me.grpEntryBuilder.Controls.Add(Me.cmbBuilderMode)
        Me.grpEntryBuilder.Controls.Add(Me.btnSaveBuilder)
        Me.grpEntryBuilder.Controls.Add(Me.btnClearBuilder)
        Me.grpEntryBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpEntryBuilder.Location = New System.Drawing.Point(12, 165)
        Me.grpEntryBuilder.Name = "grpEntryBuilder"
        Me.grpEntryBuilder.Size = New System.Drawing.Size(1360, 130)
        Me.grpEntryBuilder.TabStop = False
        Me.grpEntryBuilder.Text = "Builder / IDC Sharing Details"

        Me.lblBuilderAmount.AutoSize = True
        Me.lblBuilderAmount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderAmount.Location = New System.Drawing.Point(25, 35)
        Me.lblBuilderAmount.Text = "Amount"
        Me.txtBuilderAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuilderAmount.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuilderAmount.Location = New System.Drawing.Point(110, 32)
        Me.txtBuilderAmount.Size = New System.Drawing.Size(160, 25)
        Me.txtBuilderAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right

        Me.lblBuilderDate.AutoSize = True
        Me.lblBuilderDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderDate.Location = New System.Drawing.Point(300, 35)
        Me.lblBuilderDate.Text = "Date"
        Me.dtpBuilderDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpBuilderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpBuilderDate.Location = New System.Drawing.Point(360, 32)
        Me.dtpBuilderDate.Size = New System.Drawing.Size(140, 25)

        Me.lblBuilderStatus.AutoSize = True
        Me.lblBuilderStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderStatus.Location = New System.Drawing.Point(530, 35)
        Me.lblBuilderStatus.Text = "Status"
        Me.cmbBuilderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBuilderStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbBuilderStatus.Location = New System.Drawing.Point(600, 32)
        Me.cmbBuilderStatus.Size = New System.Drawing.Size(140, 25)

        Me.lblBuilderPaidBy.AutoSize = True
        Me.lblBuilderPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderPaidBy.Location = New System.Drawing.Point(770, 35)
        Me.lblBuilderPaidBy.Text = "Paid By"
        Me.cmbBuilderPaidBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBuilderPaidBy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbBuilderPaidBy.Location = New System.Drawing.Point(840, 32)
        Me.cmbBuilderPaidBy.Size = New System.Drawing.Size(160, 25)

        Me.lblBuilderMode.AutoSize = True
        Me.lblBuilderMode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuilderMode.Location = New System.Drawing.Point(25, 75)
        Me.lblBuilderMode.Text = "Mode"
        Me.cmbBuilderMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBuilderMode.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbBuilderMode.Location = New System.Drawing.Point(110, 72)
        Me.cmbBuilderMode.Size = New System.Drawing.Size(160, 25)

        Me.btnSaveBuilder.BackColor = System.Drawing.Color.FromArgb(40, 167, 69)
        Me.btnSaveBuilder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSaveBuilder.ForeColor = System.Drawing.Color.White
        Me.btnSaveBuilder.Location = New System.Drawing.Point(300, 70)
        Me.btnSaveBuilder.Size = New System.Drawing.Size(160, 35)
        Me.btnSaveBuilder.Text = "SAVE BUILDER"
        Me.btnSaveBuilder.UseVisualStyleBackColor = False

        Me.btnClearBuilder.BackColor = System.Drawing.Color.FromArgb(108, 117, 125)
        Me.btnClearBuilder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearBuilder.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearBuilder.ForeColor = System.Drawing.Color.White
        Me.btnClearBuilder.Location = New System.Drawing.Point(480, 70)
        Me.btnClearBuilder.Size = New System.Drawing.Size(100, 35)
        Me.btnClearBuilder.Text = "CLEAR"
        Me.btnClearBuilder.UseVisualStyleBackColor = False

        Me.dgvBuilder.AllowUserToAddRows = False
        Me.dgvBuilder.BackgroundColor = System.Drawing.Color.White
        Me.dgvBuilder.ColumnHeadersHeight = 30
        Me.dgvBuilder.EnableHeadersVisualStyles = False
        Me.dgvBuilder.Location = New System.Drawing.Point(12, 310)
        Me.dgvBuilder.Name = "dgvBuilder"
        Me.dgvBuilder.RowHeadersVisible = False
        Me.dgvBuilder.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBuilder.Size = New System.Drawing.Size(1360, 370)

        ' ========== FORM ==========
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        Me.ClientSize = New System.Drawing.Size(1400, 800)
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.pnlTop)
        Me.MinimumSize = New System.Drawing.Size(1300, 750)
        Me.Name = "frmExpense"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expense Management - PF | RM | FI-RCU-PD | Staff | Builder"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized

        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.tabMain.ResumeLayout(False)
        Me.tabPF.ResumeLayout(False)
        Me.pnlSearchPF.ResumeLayout(False)
        Me.pnlSearchPF.PerformLayout()
        Me.grpInfoPF.ResumeLayout(False)
        Me.grpInfoPF.PerformLayout()
        Me.grpEntryPF.ResumeLayout(False)
        Me.grpEntryPF.PerformLayout()
        CType(Me.dgvPF, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabRM.ResumeLayout(False)
        Me.pnlSearchRM.ResumeLayout(False)
        Me.pnlSearchRM.PerformLayout()
        Me.grpInfoRM.ResumeLayout(False)
        Me.grpInfoRM.PerformLayout()
        Me.grpEntryRM.ResumeLayout(False)
        Me.grpEntryRM.PerformLayout()
        CType(Me.dgvRM, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabFi.ResumeLayout(False)
        Me.pnlSearchFi.ResumeLayout(False)
        Me.pnlSearchFi.PerformLayout()
        Me.grpInfoFi.ResumeLayout(False)
        Me.grpInfoFi.PerformLayout()
        Me.grpEntryFi.ResumeLayout(False)
        Me.grpEntryFi.PerformLayout()
        CType(Me.dgvFi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabStaff.ResumeLayout(False)
        Me.pnlSearchStaff.ResumeLayout(False)
        Me.pnlSearchStaff.PerformLayout()
        Me.grpInfoStaff.ResumeLayout(False)
        Me.grpInfoStaff.PerformLayout()
        Me.grpEntryStaff.ResumeLayout(False)
        Me.grpEntryStaff.PerformLayout()
        CType(Me.dgvStaff, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabBuilder.ResumeLayout(False)
        Me.pnlSearchBuilder.ResumeLayout(False)
        Me.pnlSearchBuilder.PerformLayout()
        Me.grpInfoBuilder.ResumeLayout(False)
        Me.grpInfoBuilder.PerformLayout()
        Me.grpEntryBuilder.ResumeLayout(False)
        Me.grpEntryBuilder.PerformLayout()
        CType(Me.dgvBuilder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    '==================== CONTROLS ====================
    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubTitle As Label
    Friend WithEvents tabMain As TabControl

    Friend WithEvents tabPF As TabPage
    Friend WithEvents pnlSearchPF As Panel
    Friend WithEvents lblSearchPF As Label
    Friend WithEvents txtSearchPF As TextBox
    Friend WithEvents btnSearchPF As Button
    Friend WithEvents btnClearSearchPF As Button
    Friend WithEvents grpInfoPF As GroupBox
    Friend WithEvents lblPFName As Label
    Friend WithEvents txtPFName As TextBox
    Friend WithEvents lblPFMobile As Label
    Friend WithEvents txtPFMobile As TextBox
    Friend WithEvents lblPFLoan As Label
    Friend WithEvents txtPFLoan As TextBox
    Friend WithEvents lblPFProduct As Label
    Friend WithEvents txtPFProduct As TextBox
    Friend WithEvents lblPFAppNo As Label
    Friend WithEvents txtPFAppNo As TextBox
    Friend WithEvents lblPFLoanNo As Label
    Friend WithEvents txtPFLoanNo As TextBox
    Friend WithEvents grpEntryPF As GroupBox
    Friend WithEvents lblPFAmount As Label
    Friend WithEvents txtPFAmount As TextBox
    Friend WithEvents lblPFDate As Label
    Friend WithEvents dtpPFDate As DateTimePicker
    Friend WithEvents lblPFPaidBy As Label
    Friend WithEvents cmbPFPaidBy As ComboBox
    Friend WithEvents lblPFMode As Label
    Friend WithEvents cmbPFMode As ComboBox
    Friend WithEvents btnSavePF As Button
    Friend WithEvents btnClearPF As Button
    Friend WithEvents dgvPF As DataGridView

    Friend WithEvents tabRM As TabPage
    Friend WithEvents pnlSearchRM As Panel
    Friend WithEvents lblSearchRM As Label
    Friend WithEvents txtSearchRM As TextBox
    Friend WithEvents btnSearchRM As Button
    Friend WithEvents btnClearSearchRM As Button
    Friend WithEvents grpInfoRM As GroupBox
    Friend WithEvents lblRMName As Label
    Friend WithEvents txtRMName As TextBox
    Friend WithEvents lblRMMobile As Label
    Friend WithEvents txtRMMobile As TextBox
    Friend WithEvents lblRMLoan As Label
    Friend WithEvents txtRMLoan As TextBox
    Friend WithEvents lblRMProduct As Label
    Friend WithEvents txtRMProduct As TextBox
    Friend WithEvents lblRMAppNo As Label
    Friend WithEvents txtRMAppNo As TextBox
    Friend WithEvents lblRMLoanNo As Label
    Friend WithEvents txtRMLoanNo As TextBox
    Friend WithEvents grpEntryRM As GroupBox
    Friend WithEvents lblRMAmount As Label
    Friend WithEvents txtRMAmount As TextBox
    Friend WithEvents lblRMDate As Label
    Friend WithEvents dtpRMDate As DateTimePicker
    Friend WithEvents lblRMPaidBy As Label
    Friend WithEvents cmbRMPaidBy As ComboBox
    Friend WithEvents lblRMMode As Label
    Friend WithEvents cmbRMMode As ComboBox
    Friend WithEvents btnSaveRM As Button
    Friend WithEvents btnClearRM As Button
    Friend WithEvents dgvRM As DataGridView

    Friend WithEvents tabFi As TabPage
    Friend WithEvents pnlSearchFi As Panel
    Friend WithEvents lblSearchFi As Label
    Friend WithEvents txtSearchFi As TextBox
    Friend WithEvents btnSearchFi As Button
    Friend WithEvents btnClearSearchFi As Button
    Friend WithEvents grpInfoFi As GroupBox
    Friend WithEvents lblFiName As Label
    Friend WithEvents txtFiName As TextBox
    Friend WithEvents lblFiMobile As Label
    Friend WithEvents txtFiMobile As TextBox
    Friend WithEvents lblFiLoan As Label
    Friend WithEvents txtFiLoan As TextBox
    Friend WithEvents lblFiProduct As Label
    Friend WithEvents txtFiProduct As TextBox
    Friend WithEvents lblFiAppNo As Label
    Friend WithEvents txtFiAppNo As TextBox
    Friend WithEvents lblFiLoanNo As Label
    Friend WithEvents txtFiLoanNo As TextBox
    Friend WithEvents grpEntryFi As GroupBox
    Friend WithEvents lblFiType As Label
    Friend WithEvents cmbFiType As ComboBox
    Friend WithEvents lblFiAmount As Label
    Friend WithEvents txtFiAmount As TextBox
    Friend WithEvents lblFiDate As Label
    Friend WithEvents dtpFiDate As DateTimePicker
    Friend WithEvents lblFiPaidBy As Label
    Friend WithEvents cmbFiPaidBy As ComboBox
    Friend WithEvents lblFiMode As Label
    Friend WithEvents cmbFiMode As ComboBox
    Friend WithEvents btnSaveFi As Button
    Friend WithEvents btnClearFi As Button
    Friend WithEvents dgvFi As DataGridView

    Friend WithEvents tabStaff As TabPage
    Friend WithEvents pnlSearchStaff As Panel
    Friend WithEvents lblSearchStaff As Label
    Friend WithEvents txtSearchStaff As TextBox
    Friend WithEvents btnSearchStaff As Button
    Friend WithEvents btnClearSearchStaff As Button
    Friend WithEvents grpInfoStaff As GroupBox
    Friend WithEvents lblStaffName As Label
    Friend WithEvents txtStaffName As TextBox
    Friend WithEvents lblStaffMobile As Label
    Friend WithEvents txtStaffMobile As TextBox
    Friend WithEvents lblStaffLoan As Label
    Friend WithEvents txtStaffLoan As TextBox
    Friend WithEvents lblStaffProduct As Label
    Friend WithEvents txtStaffProduct As TextBox
    Friend WithEvents lblStaffAppNo As Label
    Friend WithEvents txtStaffAppNo As TextBox
    Friend WithEvents lblStaffLoanNo As Label
    Friend WithEvents txtStaffLoanNo As TextBox
    Friend WithEvents grpEntryStaff As GroupBox
    Friend WithEvents lblStaffAmount As Label
    Friend WithEvents txtStaffAmount As TextBox
    Friend WithEvents lblStaffDate As Label
    Friend WithEvents dtpStaffDate As DateTimePicker
    Friend WithEvents lblStaffStatus As Label
    Friend WithEvents cmbStaffStatus As ComboBox
    Friend WithEvents lblStaffPaidBy As Label
    Friend WithEvents cmbStaffPaidBy As ComboBox
    Friend WithEvents lblStaffMode As Label
    Friend WithEvents cmbStaffMode As ComboBox
    Friend WithEvents btnSaveStaff As Button
    Friend WithEvents btnClearStaff As Button
    Friend WithEvents dgvStaff As DataGridView

    Friend WithEvents tabBuilder As TabPage
    Friend WithEvents pnlSearchBuilder As Panel
    Friend WithEvents lblSearchBuilder As Label
    Friend WithEvents txtSearchBuilder As TextBox
    Friend WithEvents btnSearchBuilder As Button
    Friend WithEvents btnClearSearchBuilder As Button
    Friend WithEvents grpInfoBuilder As GroupBox
    Friend WithEvents lblBuilderName As Label
    Friend WithEvents txtBuilderName As TextBox
    Friend WithEvents lblBuilderMobile As Label
    Friend WithEvents txtBuilderMobile As TextBox
    Friend WithEvents lblBuilderLoan As Label
    Friend WithEvents txtBuilderLoan As TextBox
    Friend WithEvents lblBuilderProduct As Label
    Friend WithEvents txtBuilderProduct As TextBox
    Friend WithEvents lblBuilderAppNo As Label
    Friend WithEvents txtBuilderAppNo As TextBox
    Friend WithEvents lblBuilderLoanNo As Label
    Friend WithEvents txtBuilderLoanNo As TextBox
    Friend WithEvents grpEntryBuilder As GroupBox
    Friend WithEvents lblBuilderAmount As Label
    Friend WithEvents txtBuilderAmount As TextBox
    Friend WithEvents lblBuilderDate As Label
    Friend WithEvents dtpBuilderDate As DateTimePicker
    Friend WithEvents lblBuilderStatus As Label
    Friend WithEvents cmbBuilderStatus As ComboBox
    Friend WithEvents lblBuilderPaidBy As Label
    Friend WithEvents cmbBuilderPaidBy As ComboBox
    Friend WithEvents lblBuilderMode As Label
    Friend WithEvents cmbBuilderMode As ComboBox
    Friend WithEvents btnSaveBuilder As Button
    Friend WithEvents btnClearBuilder As Button
    Friend WithEvents dgvBuilder As DataGridView

End Class