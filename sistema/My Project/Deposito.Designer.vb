<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Deposito
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label4 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        SuspendLayout()
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Times New Roman", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(114, 9)
        Label4.Name = "Label4"
        Label4.Size = New Size(855, 78)
        Label4.TabIndex = 7
        Label4.Text = "💲Bienvenido A Trusth Bank💲"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Times New Roman", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(238, 87)
        Label2.Name = "Label2"
        Label2.Size = New Size(581, 52)
        Label2.TabIndex = 8
        Label2.Text = " ¿Cuánto Dinero Desea Depósitar?"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.LightBlue
        Label3.FlatStyle = FlatStyle.Flat
        Label3.Location = New Point(256, 148)
        Label3.Name = "Label3"
        Label3.Size = New Size(552, 67)
        Label3.TabIndex = 9
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.CornflowerBlue
        Button1.Cursor = Cursors.Help
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ControlLight
        Button1.Location = New Point(386, 242)
        Button1.Name = "Button1"
        Button1.Size = New Size(274, 72)
        Button1.TabIndex = 10
        Button1.Text = "Aceptar"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.PowderBlue
        Button2.Cursor = Cursors.Help
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.ControlLight
        Button2.Location = New Point(12, 338)
        Button2.Name = "Button2"
        Button2.Size = New Size(380, 108)
        Button2.TabIndex = 11
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.PowderBlue
        Button3.Cursor = Cursors.Help
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.ControlLight
        Button3.Location = New Point(657, 338)
        Button3.Name = "Button3"
        Button3.Size = New Size(380, 108)
        Button3.TabIndex = 12
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.SlateGray
        Button4.Cursor = Cursors.Help
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.ControlLight
        Button4.Location = New Point(409, 452)
        Button4.Name = "Button4"
        Button4.Size = New Size(240, 51)
        Button4.TabIndex = 13
        Button4.Text = "Salir"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Deposito
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RoyalBlue
        ClientSize = New Size(1049, 515)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label4)
        Name = "Deposito"
        Text = "Deposito"
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
End Class
