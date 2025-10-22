Module BancoSimple

    ' Listas sincronizadas por índice
    Public Usuarios As New List(Of String)
    Public Contrasenas As New List(Of String)
    Public Saldos As New List(Of Decimal)

    ' Inicializar con un usuario demo (opcional)
    Public Sub Inicializar()
        Usuarios.Add("demo")
        Contrasenas.Add("1234")
        Saldos.Add(1000D) ' saldo inicial del demo
    End Sub

    ' -----------------------
    ' Registro
    ' -----------------------
    Public Function Registrar(nombre As String, contrasena As String, confirmar As String) As String
        If String.IsNullOrWhiteSpace(nombre) Then Return "Ingrese un nombre de usuario."
        If String.IsNullOrWhiteSpace(contrasena) Then Return "Ingrese una contraseña."
        If contrasena <> confirmar Then Return "Las contraseñas no coinciden."

        ' Verificar si ya existe
        If Usuarios.Contains(nombre) Then Return "El usuario ya existe."

        ' Agregar a las listas
        Usuarios.Add(nombre)
        Contrasenas.Add(contrasena)
        Saldos.Add(1000D) ' saldo inicial automático
        Return "Registro exitoso. Su saldo inicial es 1000."
    End Function

    ' -----------------------
    ' Login
    ' -----------------------
    Public Function Login(nombre As String, contrasena As String) As String
        If String.IsNullOrWhiteSpace(nombre) Then Return "Ingrese su nombre de usuario."
        If String.IsNullOrWhiteSpace(contrasena) Then Return "Ingrese su contraseña."

        Dim index = Usuarios.IndexOf(nombre)
        If index = -1 Then Return "Usuario no encontrado."
        If Contrasenas(index) <> contrasena Then Return "Contraseña incorrecta."

        Return $"Login exitoso. Saldo actual: {Saldos(index)}"
    End Function

    ' -----------------------
    ' Consultar saldo
    ' -----------------------
    Public Function ConsultarSaldo(nombre As String) As Decimal
        Dim index = Usuarios.IndexOf(nombre)
        If index = -1 Then Return -1D
        Return Saldos(index)
    End Function

    ' -----------------------
    ' Depositar saldo
    ' -----------------------
    Public Function Depositar(nombre As String, monto As Decimal) As String
        If monto <= 0 Then Return "Ingrese un monto válido."
        Dim index = Usuarios.IndexOf(nombre)
        If index = -1 Then Return "Usuario no encontrado."
        Saldos(index) += monto
        Return $"Depósito exitoso. Saldo actual: {Saldos(index)}"
    End Function

    ' -----------------------
    ' Retirar saldo
    ' -----------------------
    Public Function Retirar(nombre As String, monto As Decimal) As String
        If monto <= 0 Then Return "Ingrese un monto válido."
        Dim index = Usuarios.IndexOf(nombre)
        If index = -1 Then Return "Usuario no encontrado."
        If Saldos(index) < monto Then Return "Saldo insuficiente."
        Saldos(index) -= monto
        Return $"Retiro exitoso. Saldo actual: {Saldos(index)}"
    End Function
    Public Function Comprar(usuario As String, monto As Decimal) As String
        Dim index = Usuarios.IndexOf(usuario)
        If index = -1 Then Return "Usuario no encontrado."
        If Saldos(index) < monto Then Return "Saldo insuficiente."
        Saldos(index) -= monto
        Return $"Compra realizada. Saldo actual: {Saldos(index)}"
    End Function

End Module
