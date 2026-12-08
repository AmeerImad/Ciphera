' Playfair cipher — Ameer Imad Abdul Sattar (AE), 2017
' Revised 2026: standard Playfair rules (J merged with I, X between doubled
' letters, X padding), so every pair is really encrypted and decrypts back.

Public Class Form1

    ' مصفوفة المفتاح 5×5 مبنية من كلمة المفتاح HARPSICHORD (الحرف J يُدمج مع I)
    Dim key(,) As String = {{"H", "A", "R", "P", "S"}, {"I", "C", "O", "D", "B"}, {"E", "F", "G", "K", "L"}, {"M", "N", "Q", "T", "U"}, {"V", "W", "X", "Y", "Z"}}

    ' تهيئة النص: حروف إنجليزية كبيرة فقط، J تصبح I، ثم التقطيع إلى أزواج
    ' مع إدخال X بين الحرفين المتشابهين وإكمال الزوج الأخير بـ X
    Function normalize(ByVal mas As String) As String
        Dim letters As String = ""
        For Each ch As Char In mas.ToUpper()
            If ch >= "A"c And ch <= "Z"c Then
                If ch = "J"c Then ch = "I"c
                letters &= ch
            End If
        Next

        Dim pairs As New System.Text.StringBuilder()
        Dim i As Integer = 0
        Do While i < letters.Length
            Dim a As Char = letters(i)
            Dim b As Char
            If i + 1 >= letters.Length Then
                b = "X"c
                i += 1
            ElseIf letters(i + 1) = a Then
                b = If(a = "X"c, "Q"c, "X"c)
                i += 1
            Else
                b = letters(i + 1)
                i += 2
            End If
            If pairs.Length > 0 Then pairs.Append(" ")
            pairs.Append(a).Append(b)
        Loop
        Return pairs.ToString()
    End Function

    ' البحث عن موقع الحرف داخل المصفوفة
    Sub index(ByVal key(,) As String, ByVal ch As String, ByRef x As Integer, ByRef y As Integer)
        For i = 0 To 4
            For j = 0 To 4
                If ch = key(i, j) Then
                    x = i
                    y = j
                    Exit Sub
                End If
            Next
        Next
    End Sub

    ' تطبيق قواعد Playfair على زوج واحد. shift = 1 للتشفير و 4 (أي -1) لفك التشفير
    Function transformPair(ByVal c1 As String, ByVal c2 As String, ByVal shift As Integer) As String
        Dim x1, y1, x2, y2 As Integer
        index(key, c1, x1, y1)
        index(key, c2, x2, y2)

        If x1 = x2 Then                                   ' نفس الصف
            Return key(x1, (y1 + shift) Mod 5) & key(x2, (y2 + shift) Mod 5)
        ElseIf y1 = y2 Then                               ' نفس العمود
            Return key((x1 + shift) Mod 5, y1) & key((x2 + shift) Mod 5, y2)
        Else                                              ' مستطيل
            Return key(x1, y2) & key(x2, y1)
        End If
    End Function

    Function transformText(ByVal mas As String, ByVal shift As Integer) As String
        Dim clean As String = mas.Replace(" ", "").ToUpper().Replace("J", "I")
        Dim result As New System.Text.StringBuilder()
        For i = 0 To clean.Length - 2 Step 2
            If result.Length > 0 Then result.Append(" ")
            result.Append(transformPair(clean(i), clean(i + 1), shift))
        Next
        Return result.ToString()
    End Function

    Sub encryption(ByVal mas As String, ByVal key(,) As String)
        TextBox4.Text = transformText(mas, 1)
    End Sub

    Sub decryption(ByVal mas As String, ByVal key(,) As String)
        TextBox1.Text = transformText(mas, 4)
    End Sub

    Sub showKey()
        TextBox3.Text = ""
        For i = 0 To 4
            For j = 0 To 4
                TextBox3.Text &= key(i, j) & " "
            Next
            TextBox3.Text &= vbCrLf
        Next
    End Sub

    ' أي نص مشفّر يجب أن يتكوّن من أزواج حروف كاملة
    Function validCipher(ByVal mas As String) As Boolean
        Dim clean As String = mas.Replace(" ", "")
        If clean = "" Or clean.Length Mod 2 <> 0 Then Return False
        For Each ch As Char In clean.ToUpper()
            If ch < "A"c Or ch > "Z"c Then Return False
        Next
        Return True
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox2.Text = normalize(TextBox1.Text)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        showKey()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If TextBox2.Text = "" Then TextBox2.Text = normalize(TextBox1.Text)
        If TextBox2.Text = "" Then
            MsgBox("Enter an English text first")
            Return
        End If
        encryption(TextBox2.Text, key)
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If Not validCipher(TextBox4.Text) Then
            MsgBox("The cipher must be English letters in complete pairs")
            Return
        End If
        TextBox2.Clear()
        TextBox3.Text = ""
        decryption(TextBox4.Text, key)
    End Sub

    Private Sub ShowKeyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowKeyToolStripMenuItem.Click
        showKey()
    End Sub

    Private Sub NormalizeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NormalizeToolStripMenuItem.Click
        Button2_Click(sender, e)
    End Sub

    Private Sub EncryptionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EncryptionToolStripMenuItem.Click
        Button4_Click(sender, e)
    End Sub

    Private Sub DecryptionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DecryptionToolStripMenuItem.Click
        Button5_Click(sender, e)
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        End
    End Sub

    ' حفظ نص في ملف (UTF-8) مع إضافة الامتداد .txt مرة واحدة فقط
    Sub saveText(ByVal text As String, ByVal emptyMessage As String)
        If text = "" Then
            MsgBox(emptyMessage)
            Return
        End If
        Using dlg As New SaveFileDialog
            dlg.Title = "Save File..."
            dlg.Filter = "Text Files|*.txt|All Files|*.*"
            dlg.DefaultExt = "txt"
            If dlg.ShowDialog() = DialogResult.OK Then
                System.IO.File.WriteAllText(dlg.FileName, text, System.Text.Encoding.UTF8)
            End If
        End Using
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        saveText(TextBox4.Text, "Field Cipher empty enter any text and save it")
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        saveText(TextBox1.Text, "Field PlainText empty enter any text and save it")
    End Sub

    Private Sub ToolStripDropDownButton1_Click(sender As Object, e As EventArgs) Handles ToolStripDropDownButton1.Click
        Form2.ShowDialog()
    End Sub

End Class
