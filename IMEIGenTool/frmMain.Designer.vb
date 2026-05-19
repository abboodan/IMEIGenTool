<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.btnGenerateImei2 = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.txtIMEICustom = New System.Windows.Forms.TextBox()
        Me.Countofimei = New System.Windows.Forms.TextBox()
        Me.TopInfoBox = New System.Windows.Forms.TextBox()
        Me.btnClearResults = New System.Windows.Forms.Button()
        Me.btnCopyResults = New System.Windows.Forms.Button()
        Me.btnGenerateCustom = New System.Windows.Forms.Button()
        Me.btnSaveAsTXT = New System.Windows.Forms.Button()
        Me.btnGenerateBulk = New System.Windows.Forms.Button()
        Me.P2 = New System.Windows.Forms.PictureBox()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.RL1 = New System.Windows.Forms.TextBox()
        Me.txtRandom1 = New System.Windows.Forms.TextBox()
        Me.RL2 = New System.Windows.Forms.TextBox()
        Me.txtRandom2 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.AutoComplete = New System.Windows.Forms.CheckBox()
        Me.Imei2ValPic = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Imei1ValPic = New System.Windows.Forms.PictureBox()
        Me.Imei1L = New System.Windows.Forms.TextBox()
        Me.txtIMEI = New System.Windows.Forms.TextBox()
        Me.imei2L = New System.Windows.Forms.TextBox()
        Me.txtIMEI2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnGenerateImei1 = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3.SuspendLayout()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.Imei2ValPic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.Imei1ValPic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnGenerateImei2
        '
        Me.btnGenerateImei2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerateImei2.Location = New System.Drawing.Point(227, 300)
        Me.btnGenerateImei2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnGenerateImei2.Name = "btnGenerateImei2"
        Me.btnGenerateImei2.Size = New System.Drawing.Size(185, 136)
        Me.btnGenerateImei2.TabIndex = 51
        Me.btnGenerateImei2.Text = "Generate IMEI 2"
        Me.btnGenerateImei2.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblCount)
        Me.GroupBox3.Controls.Add(Me.Countofimei)
        Me.GroupBox3.Controls.Add(Me.TopInfoBox)
        Me.GroupBox3.Controls.Add(Me.btnClearResults)
        Me.GroupBox3.Controls.Add(Me.btnCopyResults)
        Me.GroupBox3.Controls.Add(Me.btnSaveAsTXT)
        Me.GroupBox3.Controls.Add(Me.btnGenerateBulk)
        Me.GroupBox3.Location = New System.Drawing.Point(420, 10)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(263, 426)
        Me.GroupBox3.TabIndex = 50
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Generate Random IMEI"
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.Location = New System.Drawing.Point(139, 314)
        Me.lblCount.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(41, 16)
        Me.lblCount.TabIndex = 48
        Me.lblCount.Text = "Count"
        '
        'txtIMEICustom
        '
        Me.txtIMEICustom.Location = New System.Drawing.Point(119, 22)
        Me.txtIMEICustom.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtIMEICustom.MaxLength = 12
        Me.txtIMEICustom.Name = "txtIMEICustom"
        Me.txtIMEICustom.Size = New System.Drawing.Size(265, 22)
        Me.txtIMEICustom.TabIndex = 45
        Me.txtIMEICustom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Countofimei
        '
        Me.Countofimei.Location = New System.Drawing.Point(191, 310)
        Me.Countofimei.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Countofimei.MaxLength = 5
        Me.Countofimei.Name = "Countofimei"
        Me.Countofimei.Size = New System.Drawing.Size(63, 22)
        Me.Countofimei.TabIndex = 45
        Me.Countofimei.Text = "1"
        Me.Countofimei.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TopInfoBox
        '
        Me.TopInfoBox.BackColor = System.Drawing.Color.Black
        Me.TopInfoBox.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopInfoBox.Font = New System.Drawing.Font("Microsoft PhagsPa", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TopInfoBox.ForeColor = System.Drawing.Color.Lime
        Me.TopInfoBox.Location = New System.Drawing.Point(4, 19)
        Me.TopInfoBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TopInfoBox.Multiline = True
        Me.TopInfoBox.Name = "TopInfoBox"
        Me.TopInfoBox.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.TopInfoBox.Size = New System.Drawing.Size(255, 283)
        Me.TopInfoBox.TabIndex = 44
        '
        'btnClearResults
        '
        Me.btnClearResults.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClearResults.Location = New System.Drawing.Point(8, 385)
        Me.btnClearResults.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnClearResults.Name = "btnClearResults"
        Me.btnClearResults.Size = New System.Drawing.Size(251, 29)
        Me.btnClearResults.TabIndex = 47
        Me.btnClearResults.Text = "Clear Results"
        Me.btnClearResults.UseVisualStyleBackColor = True
        '
        'btnCopyResults
        '
        Me.btnCopyResults.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCopyResults.Location = New System.Drawing.Point(8, 347)
        Me.btnCopyResults.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCopyResults.Name = "btnCopyResults"
        Me.btnCopyResults.Size = New System.Drawing.Size(119, 30)
        Me.btnCopyResults.TabIndex = 46
        Me.btnCopyResults.Text = "Copy Results"
        Me.btnCopyResults.UseVisualStyleBackColor = True
        '
        'btnGenerateCustom
        '
        Me.btnGenerateCustom.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerateCustom.Location = New System.Drawing.Point(7, 18)
        Me.btnGenerateCustom.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnGenerateCustom.Name = "btnGenerateCustom"
        Me.btnGenerateCustom.Size = New System.Drawing.Size(104, 30)
        Me.btnGenerateCustom.TabIndex = 1
        Me.btnGenerateCustom.Text = "Custom"
        Me.btnGenerateCustom.UseVisualStyleBackColor = True
        '
        'btnSaveAsTXT
        '
        Me.btnSaveAsTXT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSaveAsTXT.Location = New System.Drawing.Point(151, 343)
        Me.btnSaveAsTXT.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSaveAsTXT.Name = "btnSaveAsTXT"
        Me.btnSaveAsTXT.Size = New System.Drawing.Size(104, 30)
        Me.btnSaveAsTXT.TabIndex = 1
        Me.btnSaveAsTXT.Text = "Save TXT"
        Me.btnSaveAsTXT.UseVisualStyleBackColor = True
        '
        'btnGenerateBulk
        '
        Me.btnGenerateBulk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerateBulk.Location = New System.Drawing.Point(8, 309)
        Me.btnGenerateBulk.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnGenerateBulk.Name = "btnGenerateBulk"
        Me.btnGenerateBulk.Size = New System.Drawing.Size(120, 30)
        Me.btnGenerateBulk.TabIndex = 1
        Me.btnGenerateBulk.Text = "Generate"
        Me.btnGenerateBulk.UseVisualStyleBackColor = True
        '
        'P2
        '
        Me.P2.Location = New System.Drawing.Point(356, 63)
        Me.P2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.P2.Name = "P2"
        Me.P2.Size = New System.Drawing.Size(27, 25)
        Me.P2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.P2.TabIndex = 31
        Me.P2.TabStop = False
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(356, 33)
        Me.P1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(27, 25)
        Me.P1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.P1.TabIndex = 30
        Me.P1.TabStop = False
        '
        'RL1
        '
        Me.RL1.BackColor = System.Drawing.SystemColors.Window
        Me.RL1.Location = New System.Drawing.Point(324, 33)
        Me.RL1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.RL1.MaxLength = 2
        Me.RL1.Name = "RL1"
        Me.RL1.ReadOnly = True
        Me.RL1.Size = New System.Drawing.Size(25, 22)
        Me.RL1.TabIndex = 28
        Me.RL1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtRandom1
        '
        Me.txtRandom1.Location = New System.Drawing.Point(76, 33)
        Me.txtRandom1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtRandom1.MaxLength = 15
        Me.txtRandom1.Name = "txtRandom1"
        Me.txtRandom1.Size = New System.Drawing.Size(243, 22)
        Me.txtRandom1.TabIndex = 24
        Me.txtRandom1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'RL2
        '
        Me.RL2.BackColor = System.Drawing.SystemColors.Window
        Me.RL2.Location = New System.Drawing.Point(324, 63)
        Me.RL2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.RL2.MaxLength = 2
        Me.RL2.Name = "RL2"
        Me.RL2.ReadOnly = True
        Me.RL2.Size = New System.Drawing.Size(25, 22)
        Me.RL2.TabIndex = 29
        Me.RL2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtRandom2
        '
        Me.txtRandom2.Location = New System.Drawing.Point(76, 63)
        Me.txtRandom2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtRandom2.MaxLength = 15
        Me.txtRandom2.Name = "txtRandom2"
        Me.txtRandom2.Size = New System.Drawing.Size(243, 22)
        Me.txtRandom2.TabIndex = 25
        Me.txtRandom2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label3.Location = New System.Drawing.Point(13, 37)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 16)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "IMEI 1"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label4.Location = New System.Drawing.Point(13, 66)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 16)
        Me.Label4.TabIndex = 26
        Me.Label4.Text = "IMEI 2"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.P2)
        Me.GroupBox2.Controls.Add(Me.P1)
        Me.GroupBox2.Controls.Add(Me.RL1)
        Me.GroupBox2.Controls.Add(Me.txtRandom1)
        Me.GroupBox2.Controls.Add(Me.RL2)
        Me.GroupBox2.Controls.Add(Me.txtRandom2)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Location = New System.Drawing.Point(16, 128)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(396, 106)
        Me.GroupBox2.TabIndex = 49
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Generate Random IMEI"
        '
        'AutoComplete
        '
        Me.AutoComplete.AutoSize = True
        Me.AutoComplete.Location = New System.Drawing.Point(315, 0)
        Me.AutoComplete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.AutoComplete.Name = "AutoComplete"
        Me.AutoComplete.Size = New System.Drawing.Size(59, 20)
        Me.AutoComplete.TabIndex = 24
        Me.AutoComplete.Text = "Auto "
        Me.AutoComplete.UseVisualStyleBackColor = True
        '
        'Imei2ValPic
        '
        Me.Imei2ValPic.Location = New System.Drawing.Point(357, 69)
        Me.Imei2ValPic.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Imei2ValPic.Name = "Imei2ValPic"
        Me.Imei2ValPic.Size = New System.Drawing.Size(27, 25)
        Me.Imei2ValPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.Imei2ValPic.TabIndex = 23
        Me.Imei2ValPic.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.AutoComplete)
        Me.GroupBox1.Controls.Add(Me.Imei2ValPic)
        Me.GroupBox1.Controls.Add(Me.Imei1ValPic)
        Me.GroupBox1.Controls.Add(Me.Imei1L)
        Me.GroupBox1.Controls.Add(Me.txtIMEI)
        Me.GroupBox1.Controls.Add(Me.imei2L)
        Me.GroupBox1.Controls.Add(Me.txtIMEI2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 10)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(396, 110)
        Me.GroupBox1.TabIndex = 48
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "IMEI Checksum Digit Calculator"
        '
        'Imei1ValPic
        '
        Me.Imei1ValPic.Location = New System.Drawing.Point(357, 39)
        Me.Imei1ValPic.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Imei1ValPic.Name = "Imei1ValPic"
        Me.Imei1ValPic.Size = New System.Drawing.Size(27, 25)
        Me.Imei1ValPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.Imei1ValPic.TabIndex = 22
        Me.Imei1ValPic.TabStop = False
        '
        'Imei1L
        '
        Me.Imei1L.BackColor = System.Drawing.SystemColors.Window
        Me.Imei1L.Location = New System.Drawing.Point(325, 39)
        Me.Imei1L.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Imei1L.MaxLength = 2
        Me.Imei1L.Name = "Imei1L"
        Me.Imei1L.ReadOnly = True
        Me.Imei1L.Size = New System.Drawing.Size(25, 22)
        Me.Imei1L.TabIndex = 20
        Me.Imei1L.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtIMEI
        '
        Me.txtIMEI.Location = New System.Drawing.Point(77, 39)
        Me.txtIMEI.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtIMEI.MaxLength = 15
        Me.txtIMEI.Name = "txtIMEI"
        Me.txtIMEI.Size = New System.Drawing.Size(243, 22)
        Me.txtIMEI.TabIndex = 16
        Me.txtIMEI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'imei2L
        '
        Me.imei2L.BackColor = System.Drawing.SystemColors.Window
        Me.imei2L.Location = New System.Drawing.Point(325, 69)
        Me.imei2L.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.imei2L.MaxLength = 2
        Me.imei2L.Name = "imei2L"
        Me.imei2L.ReadOnly = True
        Me.imei2L.Size = New System.Drawing.Size(25, 22)
        Me.imei2L.TabIndex = 21
        Me.imei2L.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtIMEI2
        '
        Me.txtIMEI2.Location = New System.Drawing.Point(77, 69)
        Me.txtIMEI2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtIMEI2.MaxLength = 15
        Me.txtIMEI2.Name = "txtIMEI2"
        Me.txtIMEI2.Size = New System.Drawing.Size(243, 22)
        Me.txtIMEI2.TabIndex = 17
        Me.txtIMEI2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label1.Location = New System.Drawing.Point(15, 43)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 16)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "IMEI 1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label2.Location = New System.Drawing.Point(15, 73)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 16)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "IMEI 2"
        '
        'btnGenerateImei1
        '
        Me.btnGenerateImei1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerateImei1.Location = New System.Drawing.Point(16, 300)
        Me.btnGenerateImei1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnGenerateImei1.Name = "btnGenerateImei1"
        Me.btnGenerateImei1.Size = New System.Drawing.Size(185, 136)
        Me.btnGenerateImei1.TabIndex = 47
        Me.btnGenerateImei1.Text = "Generate IMEI 1"
        Me.btnGenerateImei1.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.btnGenerateCustom)
        Me.GroupBox4.Controls.Add(Me.txtIMEICustom)
        Me.GroupBox4.Location = New System.Drawing.Point(16, 241)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(396, 58)
        Me.GroupBox4.TabIndex = 52
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "12-digit prefix"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(699, 440)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.btnGenerateImei2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnGenerateImei1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "IMEI GEN TOOL"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.Imei2ValPic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.Imei1ValPic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnGenerateImei2 As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblCount As Label
    Friend WithEvents Countofimei As TextBox
    Friend WithEvents TopInfoBox As TextBox
    Friend WithEvents btnClearResults As Button
    Friend WithEvents btnCopyResults As Button
    Friend WithEvents btnGenerateBulk As Button
    Friend WithEvents P2 As PictureBox
    Friend WithEvents P1 As PictureBox
    Friend WithEvents RL1 As TextBox
    Friend WithEvents txtRandom1 As TextBox
    Friend WithEvents RL2 As TextBox
    Friend WithEvents txtRandom2 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents AutoComplete As CheckBox
    Friend WithEvents Imei2ValPic As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Imei1ValPic As PictureBox
    Friend WithEvents Imei1L As TextBox
    Friend WithEvents txtIMEI As TextBox
    Friend WithEvents imei2L As TextBox
    Friend WithEvents txtIMEI2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnGenerateImei1 As Button
    Friend WithEvents txtIMEICustom As TextBox
    Friend WithEvents btnGenerateCustom As Button
    Friend WithEvents btnSaveAsTXT As Button
    Friend WithEvents GroupBox4 As GroupBox
End Class
