<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Datos_personales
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
        Button1 = New Button()
        Salir = New Button()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.CornflowerBlue
        Button1.Cursor = Cursors.AppStarting
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatAppearance.MouseDownBackColor = Color.Teal
        Button1.FlatAppearance.MouseOverBackColor = Color.Teal
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(249, 330)
        Button1.Name = "Button1"
        Button1.Size = New Size(541, 71)
        Button1.TabIndex = 0
        Button1.Text = "Registrarse"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Salir
        ' 
        Salir.BackColor = Color.RoyalBlue
        Salir.Cursor = Cursors.AppStarting
        Salir.FlatAppearance.BorderSize = 0
        Salir.FlatAppearance.MouseDownBackColor = Color.Teal
        Salir.FlatAppearance.MouseOverBackColor = Color.Teal
        Salir.FlatStyle = FlatStyle.Flat
        Salir.Font = New Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Salir.Location = New Point(411, 407)
        Salir.Name = "Salir"
        Salir.Size = New Size(214, 34)
        Salir.TabIndex = 1
        Salir.Text = "Salir"
        Salir.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(332, 165)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(385, 35)
        TextBox1.TabIndex = 2
        TextBox1.Text = "👤Nombre De Usuario"
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(332, 205)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(385, 35)
        TextBox2.TabIndex = 3
        TextBox2.Text = "🔑 Contraseña"
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox3.Location = New Point(332, 247)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(385, 35)
        TextBox3.TabIndex = 4
        TextBox3.Text = "🔑 Confirmar Contraseña"
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Times New Roman", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(100, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(855, 78)
        Label1.TabIndex = 5
        Label1.Text = "💲Bienvenido A Trusth Bank💲"
        ' 
        ' Datos_personales
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RoyalBlue
        ClientSize = New Size(1032, 514)
        Controls.Add(Label1)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Salir)
        Controls.Add(Button1)
        Name = "Datos_personales"
        Text = "Datos_personales"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Salir As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label1 As Label
End Class
