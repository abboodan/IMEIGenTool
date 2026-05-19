Imports System
Module Program
    Public Sub Main()
        CompletesKnownFourteenDigitImei()
        ValidatesKnownGoodAndBadImei()
        GeneratesBaseDigitsWithExpectedLength()
    End Sub

    Private Sub CompletesKnownFourteenDigitImei()
        AssertEqual("490154203237518", ImeiService.CompleteImei("49015420323751"), "CompleteImei should preserve the known IMEI check digit result.")
        AssertEqual(8, ImeiService.CalculateCheckDigit("49015420323751"), "CalculateCheckDigit should return the known check digit.")
    End Sub

    Private Sub ValidatesKnownGoodAndBadImei()
        AssertTrue(ImeiService.IsValidImei("490154203237518"), "Known valid IMEI should validate.")
        AssertFalse(ImeiService.IsValidImei("490154203237519"), "IMEI with wrong check digit should not validate.")
        AssertFalse(ImeiService.IsValidImei("49015420323751A"), "Non-digit IMEI should not validate.")
        AssertFalse(ImeiService.IsValidImei("49015420323751"), "Short IMEI should not validate.")
    End Sub

    Private Sub GeneratesBaseDigitsWithExpectedLength()
        Dim random As New Random(123)
        Dim value As String = ImeiService.GenerateBaseDigits(14, random)

        AssertEqual(14, value.Length, "GenerateBaseDigits should return the requested number of digits.")
        AssertTrue(value(0) >= "1"c AndAlso value(0) <= "9"c, "Generated base should not start with zero.")
        AssertTrue(value.All(AddressOf Char.IsDigit), "Generated base should contain digits only.")
    End Sub

    Private Sub AssertEqual(Of T)(expected As T, actual As T, message As String)
        If Not Object.Equals(expected, actual) Then
            Throw New InvalidOperationException(String.Format("{0} Expected: {1}. Actual: {2}.", message, expected, actual))
        End If
    End Sub

    Private Sub AssertTrue(condition As Boolean, message As String)
        If Not condition Then
            Throw New InvalidOperationException(message)
        End If
    End Sub

    Private Sub AssertFalse(condition As Boolean, message As String)
        If condition Then
            Throw New InvalidOperationException(message)
        End If
    End Sub
End Module
