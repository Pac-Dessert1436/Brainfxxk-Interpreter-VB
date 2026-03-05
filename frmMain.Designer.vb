<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtInputField = New TextBox()
        lblInputPrompt = New Label()
        lblOutputField = New Label()
        btnRunCode = New Button()
        lblOutputPrompt = New Label()
        SuspendLayout()
        ' 
        ' txtInputField
        ' 
        txtInputField.BackColor = Color.Black
        txtInputField.Font = New Font("Lucida Console", 14F)
        txtInputField.ForeColor = Color.White
        txtInputField.Location = New Point(28, 49)
        txtInputField.Multiline = True
        txtInputField.Name = "txtInputField"
        txtInputField.Size = New Size(750, 289)
        txtInputField.TabIndex = 0
        ' 
        ' lblInputPrompt
        ' 
        lblInputPrompt.AutoSize = True
        lblInputPrompt.Font = New Font("Lucida Console", 14F)
        lblInputPrompt.ForeColor = Color.LightGreen
        lblInputPrompt.Location = New Point(28, 9)
        lblInputPrompt.Name = "lblInputPrompt"
        lblInputPrompt.Size = New Size(497, 37)
        lblInputPrompt.TabIndex = 1
        lblInputPrompt.Text = "Enter your Brainfxxk(BF) code:"
        ' 
        ' lblOutputField
        ' 
        lblOutputField.AutoSize = True
        lblOutputField.Font = New Font("Lucida Console", 14F)
        lblOutputField.ForeColor = Color.White
        lblOutputField.Location = New Point(28, 380)
        lblOutputField.Name = "lblOutputField"
        lblOutputField.Size = New Size(0, 37)
        lblOutputField.TabIndex = 2
        ' 
        ' btnRunCode
        ' 
        btnRunCode.BackColor = Color.DarkGreen
        btnRunCode.Font = New Font("Lucida Console", 14F)
        btnRunCode.ForeColor = Color.White
        btnRunCode.Location = New Point(628, 3)
        btnRunCode.Name = "btnRunCode"
        btnRunCode.Size = New Size(150, 43)
        btnRunCode.TabIndex = 3
        btnRunCode.Text = "RUN"
        btnRunCode.UseVisualStyleBackColor = False
        ' 
        ' lblOutputPrompt
        ' 
        lblOutputPrompt.AutoSize = True
        lblOutputPrompt.Font = New Font("Lucida Console", 14F)
        lblOutputPrompt.ForeColor = Color.LightGreen
        lblOutputPrompt.Location = New Point(28, 341)
        lblOutputPrompt.Name = "lblOutputPrompt"
        lblOutputPrompt.Size = New Size(257, 37)
        lblOutputPrompt.TabIndex = 4
        lblOutputPrompt.Text = "BF code output:"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(11F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(800, 450)
        Controls.Add(lblOutputPrompt)
        Controls.Add(btnRunCode)
        Controls.Add(lblOutputField)
        Controls.Add(lblInputPrompt)
        Controls.Add(txtInputField)
        Name = "frmMain"
        Text = "Brainfxxk Interpreter"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtInputField As TextBox
    Friend WithEvents lblInputPrompt As Label
    Friend WithEvents lblOutputField As Label
    Friend WithEvents btnRunCode As Button
    Friend WithEvents lblOutputPrompt As Label

End Class
