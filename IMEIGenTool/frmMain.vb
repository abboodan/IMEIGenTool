Imports System.IO
Imports System.Text

Public Class frmMain
    Private ReadOnly _random As New Random()

    Private Sub txtIMEI_TextChanged(sender As Object, e As EventArgs) Handles txtIMEI.TextChanged
        HandleImeiTextChanged(txtIMEI, Imei1L, Imei1ValPic, AutoComplete.Checked)
    End Sub

    Private Sub txtIMEI2_TextChanged(sender As Object, e As EventArgs) Handles txtIMEI2.TextChanged
        HandleImeiTextChanged(txtIMEI2, imei2L, Imei2ValPic, AutoComplete.Checked)
    End Sub

    Private Sub txtRandom1_TextChanged(sender As Object, e As EventArgs) Handles txtRandom1.TextChanged
        HandleImeiTextChanged(txtRandom1, RL1, P1, False)
    End Sub

    Private Sub txtRandom2_TextChanged(sender As Object, e As EventArgs) Handles txtRandom2.TextChanged
        HandleImeiTextChanged(txtRandom2, RL2, P2, False)
    End Sub

    Private Sub NumericTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIMEI.KeyPress, txtIMEI2.KeyPress, txtRandom1.KeyPress, txtRandom2.KeyPress, Countofimei.KeyPress, txtIMEICustom.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub NumericTextBox_TextChanged(sender As Object, e As EventArgs) Handles Countofimei.TextChanged, txtIMEICustom.TextChanged
        Dim textBox As TextBox = TryCast(sender, TextBox)
        If textBox Is Nothing Then
            Return
        End If

        SanitizeDigits(textBox)
    End Sub

    Private Sub btnGenerateImei1_Click(sender As Object, e As EventArgs) Handles btnGenerateImei1.Click
        txtRandom1.Text = GenerateImei()
    End Sub

    Private Sub btnGenerateImei2_Click(sender As Object, e As EventArgs) Handles btnGenerateImei2.Click
        txtRandom2.Text = GenerateImei()
    End Sub

    Private Sub btnGenerateBulk_Click(sender As Object, e As EventArgs) Handles btnGenerateBulk.Click
        Dim count As Integer
        If Not TryGetRequestedCount(count) Then
            Return
        End If

        Dim results As New StringBuilder()
        For i As Integer = 1 To count
            results.AppendLine("[+] " & GenerateImei())
        Next

        TopInfoBox.Text = results.ToString()
    End Sub

    Private Sub btnGenerateCustom_Click(sender As Object, e As EventArgs) Handles btnGenerateCustom.Click
        Dim count As Integer
        If Not TryGetRequestedCount(count) Then
            Return
        End If

        If txtIMEICustom.TextLength <> 12 OrElse Not ImeiService.IsDigitsOnly(txtIMEICustom.Text) Then
            MessageBox.Show("Enter a 12-digit prefix before generating custom IMEIs.", "Invalid prefix", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtIMEICustom.Focus()
            Return
        End If

        Dim results As New StringBuilder()
        For i As Integer = 1 To count
            Dim baseImei As String = txtIMEICustom.Text & ImeiService.GenerateBaseDigits(2, _random)
            results.AppendLine(ImeiService.CompleteImei(baseImei))
        Next

        TopInfoBox.Text = results.ToString()
    End Sub

    Private Sub btnSaveAsTXT_Click(sender As Object, e As EventArgs) Handles btnSaveAsTXT.Click
        If String.IsNullOrWhiteSpace(TopInfoBox.Text) Then
            MessageBox.Show("There are no results to save.", "Nothing to save", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        SaveTextToFile(TopInfoBox.Text)
    End Sub

    Private Sub btnClearResults_Click(sender As Object, e As EventArgs) Handles btnClearResults.Click
        TopInfoBox.Clear()
    End Sub

    Private Sub btnCopyResults_Click(sender As Object, e As EventArgs) Handles btnCopyResults.Click
        If String.IsNullOrWhiteSpace(TopInfoBox.Text) Then
            MessageBox.Show("There are no results to copy.", "Nothing to copy", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Clipboard.SetText(TopInfoBox.Text)
    End Sub

    Private Sub HandleImeiTextChanged(ByVal imeiTextBox As TextBox, ByVal lengthTextBox As TextBox, ByVal validationIcon As PictureBox, ByVal autoCompleteImei As Boolean)
        SanitizeDigits(imeiTextBox)

        If autoCompleteImei AndAlso imeiTextBox.TextLength = 14 Then
            imeiTextBox.Text = ImeiService.CompleteImei(imeiTextBox.Text)
            imeiTextBox.SelectionStart = imeiTextBox.TextLength
        End If

        UpdateValidationIcon(imeiTextBox, validationIcon)
        UpdateLengthIndicator(imeiTextBox, lengthTextBox)
    End Sub

    Private Sub UpdateLengthIndicator(ByVal imeiTextBox As TextBox, ByVal lengthTextBox As TextBox)
        lengthTextBox.Text = imeiTextBox.TextLength.ToString()
        lengthTextBox.BackColor = If(imeiTextBox.TextLength = 15, Color.Lime, Color.White)
    End Sub

    Private Sub UpdateValidationIcon(ByVal imeiTextBox As TextBox, ByVal validationIcon As PictureBox)
        If imeiTextBox.TextLength <> 15 Then
            SetValidationState(validationIcon, Nothing)
        ElseIf ImeiService.IsValidImei(imeiTextBox.Text) Then
            SetValidationState(validationIcon, True)
        Else
            SetValidationState(validationIcon, False)
        End If
    End Sub

    Private Sub SetValidationState(ByVal validationIcon As PictureBox, ByVal isValid As Boolean?)
        validationIcon.Image = Nothing

        If Not isValid.HasValue Then
            validationIcon.BackColor = Color.Transparent
            validationIcon.BorderStyle = BorderStyle.None
        ElseIf isValid.Value Then
            validationIcon.BackColor = Color.Lime
            validationIcon.BorderStyle = BorderStyle.FixedSingle
        Else
            validationIcon.BackColor = Color.Red
            validationIcon.BorderStyle = BorderStyle.FixedSingle
        End If
    End Sub

    Private Function TryGetRequestedCount(ByRef count As Integer) As Boolean
        If Not Integer.TryParse(Countofimei.Text, count) OrElse count <= 0 Then
            MessageBox.Show("Enter a valid count greater than zero.", "Invalid count", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Countofimei.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function GenerateImei() As String
        Return ImeiService.CompleteImei(ImeiService.GenerateBaseDigits(14, _random))
    End Function

    Private Sub SaveTextToFile(ByVal textToSave As String)
        Using saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt"
            saveFileDialog.Title = "Save as text file"

            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                File.WriteAllText(saveFileDialog.FileName, textToSave, Encoding.UTF8)
            End If
        End Using
    End Sub

    Private Sub SanitizeDigits(ByVal textBox As TextBox)
        Dim originalText As String = textBox.Text
        Dim digits As New StringBuilder(originalText.Length)

        For Each character As Char In originalText
            If Char.IsDigit(character) Then
                digits.Append(character)
            End If
        Next

        Dim sanitizedText As String = digits.ToString()
        If sanitizedText = originalText Then
            Return
        End If

        Dim selectionStart As Integer = Math.Min(textBox.SelectionStart, sanitizedText.Length)
        textBox.Text = sanitizedText
        textBox.SelectionStart = selectionStart
    End Sub
End Class
