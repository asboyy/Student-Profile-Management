<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.gbInput = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnProses = New System.Windows.Forms.Button()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.chkDayung = New System.Windows.Forms.CheckBox()
        Me.chkBersepeda = New System.Windows.Forms.CheckBox()
        Me.rbPerempuan = New System.Windows.Forms.RadioButton()
        Me.rbLaki = New System.Windows.Forms.RadioButton()
        Me.cbPendidikan = New System.Windows.Forms.ComboBox()
        Me.cbJurusan = New System.Windows.Forms.ComboBox()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.gbOutput = New System.Windows.Forms.GroupBox()
        Me.dtpTanggal2 = New System.Windows.Forms.DateTimePicker()
        Me.chkDayung2 = New System.Windows.Forms.CheckBox()
        Me.chkBersepeda2 = New System.Windows.Forms.CheckBox()
        Me.rbPerempuan2 = New System.Windows.Forms.RadioButton()
        Me.rbLaki2 = New System.Windows.Forms.RadioButton()
        Me.txtOutPendidikan = New System.Windows.Forms.TextBox()
        Me.txtOutJurusan = New System.Windows.Forms.TextBox()
        Me.txtOutNama = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.gbInput.SuspendLayout()
        Me.gbOutput.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbInput
        '
        Me.gbInput.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.gbInput.Controls.Add(Me.btnExit)
        Me.gbInput.Controls.Add(Me.btnProses)
        Me.gbInput.Controls.Add(Me.dtpTanggal)
        Me.gbInput.Controls.Add(Me.chkDayung)
        Me.gbInput.Controls.Add(Me.chkBersepeda)
        Me.gbInput.Controls.Add(Me.rbPerempuan)
        Me.gbInput.Controls.Add(Me.rbLaki)
        Me.gbInput.Controls.Add(Me.cbPendidikan)
        Me.gbInput.Controls.Add(Me.cbJurusan)
        Me.gbInput.Controls.Add(Me.txtNama)
        Me.gbInput.Controls.Add(Me.Label7)
        Me.gbInput.Controls.Add(Me.Label6)
        Me.gbInput.Controls.Add(Me.Label5)
        Me.gbInput.Controls.Add(Me.Label4)
        Me.gbInput.Controls.Add(Me.Label3)
        Me.gbInput.Controls.Add(Me.Label2)
        Me.gbInput.Location = New System.Drawing.Point(45, 63)
        Me.gbInput.Name = "gbInput"
        Me.gbInput.Size = New System.Drawing.Size(406, 285)
        Me.gbInput.TabIndex = 0
        Me.gbInput.TabStop = False
        Me.gbInput.Text = "FROM INPUT"
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.btnExit.Location = New System.Drawing.Point(223, 246)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(85, 27)
        Me.btnExit.TabIndex = 18
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnProses
        '
        Me.btnProses.BackColor = System.Drawing.SystemColors.AppWorkspace
        Me.btnProses.Location = New System.Drawing.Point(118, 246)
        Me.btnProses.Name = "btnProses"
        Me.btnProses.Size = New System.Drawing.Size(85, 27)
        Me.btnProses.TabIndex = 17
        Me.btnProses.Text = "PROSES"
        Me.btnProses.UseVisualStyleBackColor = False
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Location = New System.Drawing.Point(122, 210)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(140, 20)
        Me.dtpTanggal.TabIndex = 16
        '
        'chkDayung
        '
        Me.chkDayung.AutoSize = True
        Me.chkDayung.Location = New System.Drawing.Point(122, 183)
        Me.chkDayung.Name = "chkDayung"
        Me.chkDayung.Size = New System.Drawing.Size(63, 17)
        Me.chkDayung.TabIndex = 15
        Me.chkDayung.Text = "Dayung"
        Me.chkDayung.UseVisualStyleBackColor = True
        '
        'chkBersepeda
        '
        Me.chkBersepeda.AutoSize = True
        Me.chkBersepeda.Location = New System.Drawing.Point(122, 160)
        Me.chkBersepeda.Name = "chkBersepeda"
        Me.chkBersepeda.Size = New System.Drawing.Size(77, 17)
        Me.chkBersepeda.TabIndex = 14
        Me.chkBersepeda.Text = "Bersepeda"
        Me.chkBersepeda.UseVisualStyleBackColor = True
        '
        'rbPerempuan
        '
        Me.rbPerempuan.AutoSize = True
        Me.rbPerempuan.Location = New System.Drawing.Point(232, 130)
        Me.rbPerempuan.Name = "rbPerempuan"
        Me.rbPerempuan.Size = New System.Drawing.Size(79, 17)
        Me.rbPerempuan.TabIndex = 13
        Me.rbPerempuan.TabStop = True
        Me.rbPerempuan.Text = "Perempuan"
        Me.rbPerempuan.UseVisualStyleBackColor = True
        '
        'rbLaki
        '
        Me.rbLaki.AutoSize = True
        Me.rbLaki.Location = New System.Drawing.Point(122, 130)
        Me.rbLaki.Name = "rbLaki"
        Me.rbLaki.Size = New System.Drawing.Size(68, 17)
        Me.rbLaki.TabIndex = 12
        Me.rbLaki.TabStop = True
        Me.rbLaki.Text = "Laki Laki"
        Me.rbLaki.UseVisualStyleBackColor = True
        '
        'cbPendidikan
        '
        Me.cbPendidikan.FormattingEnabled = True
        Me.cbPendidikan.Location = New System.Drawing.Point(122, 90)
        Me.cbPendidikan.Name = "cbPendidikan"
        Me.cbPendidikan.Size = New System.Drawing.Size(121, 21)
        Me.cbPendidikan.TabIndex = 11
        '
        'cbJurusan
        '
        Me.cbJurusan.FormattingEnabled = True
        Me.cbJurusan.Location = New System.Drawing.Point(122, 60)
        Me.cbJurusan.Name = "cbJurusan"
        Me.cbJurusan.Size = New System.Drawing.Size(186, 21)
        Me.cbJurusan.TabIndex = 10
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(122, 30)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(121, 20)
        Me.txtNama.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 211)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 13)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Tanggal Lahir"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(16, 158)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(50, 13)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Olahraga"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 128)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(52, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "J.Kelamin"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 92)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Pendidikan "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(16, 62)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Jurusan "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Nama Mahasiswa"
        '
        'gbOutput
        '
        Me.gbOutput.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.gbOutput.Controls.Add(Me.dtpTanggal2)
        Me.gbOutput.Controls.Add(Me.chkDayung2)
        Me.gbOutput.Controls.Add(Me.chkBersepeda2)
        Me.gbOutput.Controls.Add(Me.rbPerempuan2)
        Me.gbOutput.Controls.Add(Me.rbLaki2)
        Me.gbOutput.Controls.Add(Me.txtOutPendidikan)
        Me.gbOutput.Controls.Add(Me.txtOutJurusan)
        Me.gbOutput.Controls.Add(Me.txtOutNama)
        Me.gbOutput.Controls.Add(Me.Label8)
        Me.gbOutput.Controls.Add(Me.Label9)
        Me.gbOutput.Controls.Add(Me.Label10)
        Me.gbOutput.Controls.Add(Me.Label11)
        Me.gbOutput.Controls.Add(Me.Label12)
        Me.gbOutput.Controls.Add(Me.Label13)
        Me.gbOutput.Location = New System.Drawing.Point(501, 63)
        Me.gbOutput.Name = "gbOutput"
        Me.gbOutput.Size = New System.Drawing.Size(406, 285)
        Me.gbOutput.TabIndex = 1
        Me.gbOutput.TabStop = False
        Me.gbOutput.Text = "TAMPILAN"
        '
        'dtpTanggal2
        '
        Me.dtpTanggal2.Location = New System.Drawing.Point(115, 205)
        Me.dtpTanggal2.Name = "dtpTanggal2"
        Me.dtpTanggal2.Size = New System.Drawing.Size(140, 20)
        Me.dtpTanggal2.TabIndex = 17
        '
        'chkDayung2
        '
        Me.chkDayung2.AutoSize = True
        Me.chkDayung2.Location = New System.Drawing.Point(115, 179)
        Me.chkDayung2.Name = "chkDayung2"
        Me.chkDayung2.Size = New System.Drawing.Size(63, 17)
        Me.chkDayung2.TabIndex = 18
        Me.chkDayung2.Text = "Dayung"
        Me.chkDayung2.UseVisualStyleBackColor = True
        '
        'chkBersepeda2
        '
        Me.chkBersepeda2.AutoSize = True
        Me.chkBersepeda2.Location = New System.Drawing.Point(115, 156)
        Me.chkBersepeda2.Name = "chkBersepeda2"
        Me.chkBersepeda2.Size = New System.Drawing.Size(77, 17)
        Me.chkBersepeda2.TabIndex = 17
        Me.chkBersepeda2.Text = "Bersepeda"
        Me.chkBersepeda2.UseVisualStyleBackColor = True
        '
        'rbPerempuan2
        '
        Me.rbPerempuan2.AutoSize = True
        Me.rbPerempuan2.Location = New System.Drawing.Point(219, 126)
        Me.rbPerempuan2.Name = "rbPerempuan2"
        Me.rbPerempuan2.Size = New System.Drawing.Size(79, 17)
        Me.rbPerempuan2.TabIndex = 15
        Me.rbPerempuan2.TabStop = True
        Me.rbPerempuan2.Text = "Perempuan"
        Me.rbPerempuan2.UseVisualStyleBackColor = True
        '
        'rbLaki2
        '
        Me.rbLaki2.AutoSize = True
        Me.rbLaki2.Location = New System.Drawing.Point(115, 126)
        Me.rbLaki2.Name = "rbLaki2"
        Me.rbLaki2.Size = New System.Drawing.Size(68, 17)
        Me.rbLaki2.TabIndex = 14
        Me.rbLaki2.TabStop = True
        Me.rbLaki2.Text = "Laki Laki"
        Me.rbLaki2.UseVisualStyleBackColor = True
        '
        'txtOutPendidikan
        '
        Me.txtOutPendidikan.Location = New System.Drawing.Point(115, 87)
        Me.txtOutPendidikan.Name = "txtOutPendidikan"
        Me.txtOutPendidikan.Size = New System.Drawing.Size(117, 20)
        Me.txtOutPendidikan.TabIndex = 16
        '
        'txtOutJurusan
        '
        Me.txtOutJurusan.Location = New System.Drawing.Point(115, 57)
        Me.txtOutJurusan.Name = "txtOutJurusan"
        Me.txtOutJurusan.Size = New System.Drawing.Size(155, 20)
        Me.txtOutJurusan.TabIndex = 15
        '
        'txtOutNama
        '
        Me.txtOutNama.Location = New System.Drawing.Point(115, 26)
        Me.txtOutNama.Name = "txtOutNama"
        Me.txtOutNama.Size = New System.Drawing.Size(117, 20)
        Me.txtOutNama.TabIndex = 10
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(17, 210)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(72, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Tanggal Lahir"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(17, 158)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(50, 13)
        Me.Label9.TabIndex = 13
        Me.Label9.Text = "Olahraga"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(17, 128)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(52, 13)
        Me.Label10.TabIndex = 12
        Me.Label10.Text = "J.Kelamin"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(17, 92)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(63, 13)
        Me.Label11.TabIndex = 11
        Me.Label11.Text = "Pendidikan "
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(17, 62)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(47, 13)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "Jurusan "
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(17, 31)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(91, 13)
        Me.Label13.TabIndex = 9
        Me.Label13.Text = "Nama Mahasiswa"
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Location = New System.Drawing.Point(409, 24)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(123, 13)
        Me.lblJudul.TabIndex = 2
        Me.lblJudul.Text = "BIODATA MAHASISWA"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Biodata_Mahasiswa.My.Resources.Resources.BG_Sekolah
        Me.ClientSize = New System.Drawing.Size(962, 374)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.gbOutput)
        Me.Controls.Add(Me.gbInput)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.gbInput.ResumeLayout(False)
        Me.gbInput.PerformLayout()
        Me.gbOutput.ResumeLayout(False)
        Me.gbOutput.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gbInput As System.Windows.Forms.GroupBox
    Friend WithEvents cbPendidikan As System.Windows.Forms.ComboBox
    Friend WithEvents cbJurusan As System.Windows.Forms.ComboBox
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents gbOutput As System.Windows.Forms.GroupBox
    Friend WithEvents txtOutJurusan As System.Windows.Forms.TextBox
    Friend WithEvents txtOutNama As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnProses As System.Windows.Forms.Button
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkDayung As System.Windows.Forms.CheckBox
    Friend WithEvents chkBersepeda As System.Windows.Forms.CheckBox
    Friend WithEvents rbPerempuan As System.Windows.Forms.RadioButton
    Friend WithEvents rbLaki As System.Windows.Forms.RadioButton
    Friend WithEvents dtpTanggal2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkDayung2 As System.Windows.Forms.CheckBox
    Friend WithEvents chkBersepeda2 As System.Windows.Forms.CheckBox
    Friend WithEvents rbPerempuan2 As System.Windows.Forms.RadioButton
    Friend WithEvents rbLaki2 As System.Windows.Forms.RadioButton
    Friend WithEvents txtOutPendidikan As System.Windows.Forms.TextBox

End Class
