#Disable Warning IDE1006
Public Class frmMain
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FormBorderStyle = FormBorderStyle.Fixed3D
        MaximizeBox = False
    End Sub

    Private Sub btnRunCode_Click(sender As Object, e As EventArgs) Handles btnRunCode.Click
        Try
            Call New Brainfxxk(txtInputField.Text).OutputResultTo(lblOutputField)
        Catch ex As Exception
            MessageBox.Show(ex.Message, ex.GetType().ToString())
        End Try
    End Sub

    <STAThread> Friend Shared Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New frmMain)
    End Sub
End Class
#Enable Warning IDE1006
