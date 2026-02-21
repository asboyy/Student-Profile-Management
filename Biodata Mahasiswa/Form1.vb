Public Class Form1

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOutJurusan.TextChanged

    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbPerempuan2.CheckedChanged

    End Sub
    Private Sub btnProses_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProses.Click
        Dim tanya As DialogResult
        tanya = MessageBox.Show("Tampilkan?", "info", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            ' Nama, Jurusan, Pendidikan
            txtOutNama.Text = txtNama.Text
            txtOutJurusan.Text = cbJurusan.Text
            txtOutPendidikan.Text = cbPendidikan.Text

            ' Tanggal Lahir
            dtpTanggal2.Value = dtpTanggal.Value ' pastikan DateTimePicker output diberi nama dtpTanggal2 atau ubah sesuai nama sebenarnya

            ' Jenis Kelamin
            If rbLaki.Checked Then
                rbLaki2.Checked = True
            ElseIf rbPerempuan.Checked Then
                rbPerempuan2.Checked = True
            End If

            ' Olahraga
            chkBersepeda2.Checked = chkBersepeda.Checked
            chkDayung2.Checked = chkDayung.Checked
        End If
    End Sub



    Private Sub btnExit_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub gbInput_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gbInput.Enter

    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ' Isi ComboBox Jurusan
        cbJurusan.Items.Add("Manajemen Informatika")
        cbJurusan.Items.Add("Sistem Informasi")
        cbJurusan.Items.Add("Teknik Informatika")
        cbJurusan.Items.Add("Rekayasa Perangkat Lunak")

        ' Isi ComboBox Pendidikan
        cbPendidikan.Items.Add("D1")
        cbPendidikan.Items.Add("D2")
        cbPendidikan.Items.Add("D3")
        cbPendidikan.Items.Add("S1")
        cbPendidikan.Items.Add("S2")
        cbPendidikan.Items.Add("S3")

        ' Efek transparansi saat form muncul
        Dim d As Double
        For d = 0 To 1 Step 0.1
            Me.Opacity = d
            Me.Refresh()
        Next
        Me.Opacity = 1
    End Sub

    Private Sub dtpOutput_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpTanggal2.ValueChanged

    End Sub
End Class