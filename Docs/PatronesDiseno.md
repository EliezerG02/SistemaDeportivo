# 6. Patrones de Diseno Aplicados

## 6.1 Factory Pattern

Se utilizo el patron Factory para centralizar la creacion de usuarios segun su rol dentro del sistema deportivo. En lugar de construir objetos `Usuario` directamente en cada controlador, se creo la clase `UsuarioFactory`, responsable de crear clientes, entrenadores y administradores con los valores obligatorios: nombre, correo, telefono, password encriptado y rol.

Este patron se uso porque el sistema maneja distintos tipos de usuario con reglas similares, pero con roles diferentes. Si en el futuro cada tipo de usuario necesita reglas adicionales, por ejemplo permisos iniciales, validaciones especiales o datos por defecto, esos cambios se realizan en una sola clase y no en todos los controladores.

Aplicacion en el prototipo:

```csharp
public interface IUsuarioFactory
{
    Usuario CrearCliente(string nombre, string correo, string password, string? telefono);
    Usuario CrearEntrenador(string nombre, string correo, string password, string? telefono);
    Usuario CrearAdministrador(string nombre, string correo, string password, string? telefono);
}
```

```csharp
public class UsuarioFactory : IUsuarioFactory
{
    public Usuario CrearCliente(string nombre, string correo, string password, string? telefono) =>
        CrearUsuario(nombre, correo, password, telefono, "Cliente");

    public Usuario CrearEntrenador(string nombre, string correo, string password, string? telefono) =>
        CrearUsuario(nombre, correo, password, telefono, "Entrenador");
}
```

Ejemplo de uso:

```csharp
var usuario = _usuarioFactory.CrearCliente(dto.Nombre, dto.Correo, dto.Password, dto.Telefono);
await _usuarios.CrearAsync(usuario);
```

## 6.2 Singleton Pattern

Se utilizo el patron Singleton para el servicio de auditoria `AuditoriaService`. Este servicio registra acciones importantes del sistema, como registro de clientes, inicio de sesion, creacion de entrenadores, reservas, cancelaciones y cambios de asistencia.

El patron se aplico registrando el servicio como una unica instancia durante toda la ejecucion de la aplicacion mediante la inyeccion de dependencias de ASP.NET Core:

```csharp
builder.Services.AddSingleton<IAuditoriaService, AuditoriaService>();
```

La justificacion de usar Singleton es que la auditoria debe comportarse como un servicio compartido y consistente para toda la aplicacion. Como escribe en un mismo archivo de log, mantener una unica instancia permite controlar mejor el acceso al recurso compartido. Para evitar conflictos cuando varias solicitudes escriben al mismo tiempo, el servicio usa un bloqueo interno (`lock`).

Aplicacion en el prototipo:

```csharp
public class AuditoriaService : IAuditoriaService
{
    private readonly object _lock = new();
    private readonly string _rutaArchivo;

    public void Registrar(string accion, string detalle)
    {
        var linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {accion} | {detalle}";

        lock (_lock)
        {
            File.AppendAllText(_rutaArchivo, linea + Environment.NewLine);
        }
    }
}
```

Ejemplo de uso:

```csharp
_auditoria.Registrar("Reserva creada", $"Usuario {usuarioId}, actividad {actividadId}");
```

## 6.3 Fragmento de estructura

Estructura agregada al proyecto:

```text
Patterns/
  Factory/
    IUsuarioFactory.cs
    UsuarioFactory.cs

Services/
  IAuditoriaService.cs
  AuditoriaService.cs

Logs/
  auditoria.log
```

Diagrama simple de relacion:

```text
AuthController / UsersController
        |
        v
 IUsuarioFactory  --->  UsuarioFactory  --->  Usuario

ReservasController / Repositories
        |
        v
 IAuditoriaService  --->  AuditoriaService (Singleton)  --->  Logs/auditoria.log
```

Con estos dos patrones se mejora la organizacion del backend: Factory separa la logica de creacion de usuarios y Singleton mantiene un servicio unico para registrar acciones criticas del sistema.
