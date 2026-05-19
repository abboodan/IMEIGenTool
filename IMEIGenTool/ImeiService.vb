Public NotInheritable Class ImeiService
    Private Sub New()
    End Sub

    Public Shared Function CalculateCheckDigit(ByVal baseImei As String) As Integer
        If Not IsDigitsOnly(baseImei) Then
            Throw New ArgumentException("IMEI base must contain digits only.", NameOf(baseImei))
        End If

        Dim addValue As Integer = 0

        For i As Integer = 0 To baseImei.Length - 1
            Dim digit As Integer = Integer.Parse(baseImei(baseImei.Length - i - 1).ToString())

            If i Mod 2 = 0 Then
                Dim result As Integer = digit * 2
                If result > 9 Then
                    addValue += result - 9
                Else
                    addValue += result
                End If
            Else
                addValue += digit
            End If
        Next

        If addValue Mod 10 = 0 Then
            Return 0
        End If

        Return 10 - (addValue Mod 10)
    End Function

    Public Shared Function CompleteImei(ByVal baseImei As String) As String
        Return baseImei & CalculateCheckDigit(baseImei).ToString()
    End Function

    Public Shared Function IsValidImei(ByVal imei As String) As Boolean
        If imei Is Nothing OrElse imei.Length <> 15 OrElse Not IsDigitsOnly(imei) Then
            Return False
        End If

        Dim expectedCheckDigit As Integer = CalculateCheckDigit(imei.Substring(0, 14))
        Dim actualCheckDigit As Integer = Integer.Parse(imei(14).ToString())
        Return expectedCheckDigit = actualCheckDigit
    End Function

    Public Shared Function GenerateBaseDigits(ByVal length As Integer, ByVal random As Random) As String
        If length <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(length), "Length must be greater than zero.")
        End If

        If random Is Nothing Then
            Throw New ArgumentNullException(NameOf(random))
        End If

        Dim value As New System.Text.StringBuilder(length)
        value.Append(random.Next(1, 10).ToString())

        For i As Integer = 2 To length
            value.Append(random.Next(0, 10).ToString())
        Next

        Return value.ToString()
    End Function

    Public Shared Function IsDigitsOnly(ByVal value As String) As Boolean
        If String.IsNullOrEmpty(value) Then
            Return False
        End If

        For Each character As Char In value
            If Not Char.IsDigit(character) Then
                Return False
            End If
        Next

        Return True
    End Function
End Class
