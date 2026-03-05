Public NotInheritable Class Brainfxxk
    Private ReadOnly m_codeText As String

    Private ReadOnly m_cells(30000) As Integer
    Private ReadOnly m_loopAnchors As New List(Of Integer)
    Private m_ptr As Integer = 0

    Public Sub New(codeText As String)
        m_codeText = codeText
    End Sub

    Public Sub OutputResultTo(label As Label)
        label.Text = ""
        For idx As Integer = 0 To m_codeText.Length - 1
            Dim current As Integer
            Select Case m_codeText(idx)
                Case "+"c
                    current = If(m_cells.Length > m_ptr, m_cells(m_ptr), 0)
                    m_cells(m_ptr) = If(current = 255, 0, current + 1)
                Case "-"c
                    current = If(m_cells.Length > m_ptr, m_cells(m_ptr), 0)
                        m_cells(m_ptr) = If(current = 0, 255, current - 1)
                Case ">"c
                    If m_ptr < m_cells.Length Then m_ptr += 1
                Case "<"c
                    If m_ptr > 0 Then m_ptr -= 1
                Case "["c
                    m_loopAnchors.Add(idx)
                Case "]"c
                    If m_cells(m_ptr) <> 0 Then
                        ' Go back to the last set anchor.
                        idx = m_loopAnchors(m_loopAnchors.Count - 1)
                    Else
                        ' Remove the last anchor.
                        m_loopAnchors.RemoveAt(m_loopAnchors.Count - 1)
                    End If
                Case "."c
                    label.Text &= Chr(m_cells(m_ptr))
                Case ","c
                    Try
                        m_cells(m_ptr) = Asc(InputBox("Enter a character:"))
                    Catch ex As Exception
                        MsgBox("Invaild character input. Program aborted.")
                        Exit For
                    End Try
            End Select
        Next idx
    End Sub
End Class