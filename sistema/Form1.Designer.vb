<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.CadetBlue
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatAppearance.MouseDownBackColor = Color.SteelBlue
        Button1.FlatAppearance.MouseOverBackColor = Color.RoyalBlue
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ControlLight
        Button1.Location = New Point(12, 228)
        Button1.Name = "Button1"
        Button1.Size = New Size(301, 79)
        Button1.TabIndex = 5
        Button1.Text = "💳Consulta"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.CadetBlue
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatAppearance.MouseDownBackColor = Color.SteelBlue
        Button2.FlatAppearance.MouseOverBackColor = Color.RoyalBlue
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.ControlLight
        Button2.Location = New Point(12, 348)
        Button2.Name = "Button2"
        Button2.Size = New Size(301, 78)
        Button2.TabIndex = 6
        Button2.Text = "💵Depósito"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.CadetBlue
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatAppearance.MouseDownBackColor = Color.SteelBlue
        Button3.FlatAppearance.MouseOverBackColor = Color.RoyalBlue
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = Color.LightCyan
        Button3.Location = New Point(727, 228)
        Button3.Name = "Button3"
        Button3.Size = New Size(301, 79)
        Button3.TabIndex = 7
        Button3.Text = "💰Retiro"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.CadetBlue
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatAppearance.MouseDownBackColor = Color.SteelBlue
        Button4.FlatAppearance.MouseOverBackColor = Color.RoyalBlue
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.ControlLightLight
        Button4.Location = New Point(727, 348)
        Button4.Name = "Button4"
        Button4.Size = New Size(301, 78)
        Button4.TabIndex = 8
        Button4.Text = ChrW(55357) & ChrW(57042) & "Compras Online"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(346, 66)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(349, 310)
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.FlatStyle = FlatStyle.Flat
        Label1.Font = New Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(-2, -1)
        Label1.Name = "Label1"
        Label1.Size = New Size(432, 31)
        Label1.TabIndex = 10
        Label1.Text = "Simulación De Sistema Bancario vb"
        ' 
        ' Label2
        ' 
        Label2.FlatStyle = FlatStyle.Flat
        Label2.Font = New Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(-2, 470)
        Label2.Name = "Label2"
        Label2.Size = New Size(432, 31)
        Label2.TabIndex = 11
        Label2.Text = "Bachiller Tecnológico"
        ' 
        ' Label3
        ' 
        Label3.FlatStyle = FlatStyle.Flat
        Label3.Font = New Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(12, 492)
        Label3.Name = "Label3"
        Label3.Size = New Size(432, 31)
        Label3.TabIndex = 12
        Label3.Text = "Instituto David"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RoyalBlue
        ClientSize = New Size(1040, 519)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label

End Class
