# API REST - Sistema de Gestión de Gimnasio

## 1. Descripción del proyecto

El proyecto consiste en el desarrollo de una API REST para gestionar las operaciones de un gimnasio. Permite administrar socios, entrenadores, membresías, asistencias, ejercicios y rutinas de entrenamiento.

El sistema utiliza autenticación mediante JWT y control de acceso basado en roles para proteger los recursos de la API.

## 2. Tecnologías utilizadas

- C# y ASP.NET Core Web API.
- .NET 10.
- SQL Server.
- Entity Framework Core.
- Scaffold-DbContext para generar las entidades y el contexto desde la base de datos.
- JWT (JSON Web Token) para la autenticación.
- Postman para las pruebas de los endpoints.

## 3. Arquitectura del proyecto

El proyecto está organizado en las siguientes carpetas:

| Carpeta | Descripción |
|---|---|
| Controllers | Contiene los controladores y endpoints de la API. |
| Datos | Contiene el contexto de Entity Framework y el servicio de tokens. |
| Dto | Contiene las clases utilizadas para recibir y transferir datos. |
| Entidades | Contiene las entidades generadas a partir de la base de datos. |
| Middleware | Contiene el middleware para el manejo centralizado de excepciones. |
| Repositorios | Contiene las operaciones de acceso y gestión de datos. |

## 4. Base de datos

La aplicación utiliza SQL Server con una base de datos llamada `GimnasioDB`.

Las principales tablas son:

- Roles
- Users
- UserRoles
- Socios
- Entrenadores
- SocioEntrenador
- Membresias
- SocioMembresia
- Asistencias
- Ejercicios
- Rutinas
- RutinaEjercicios

También se utiliza una vista para consultar la última membresía de los socios y un procedimiento almacenado para consultar sus asistencias.

## 5. Seguridad y roles

La API utiliza JWT para autenticar a los usuarios. Después de iniciar sesión, el sistema genera un token que debe enviarse en las solicitudes protegidas mediante el encabezado Bearer.

Los roles disponibles son:

- **ADMIN:** administra socios, entrenadores, membresías, ejercicios y rutinas.
- **ENTRENADOR:** consulta sus socios asignados y gestiona sus rutinas y asistencias.
- **SOCIO:** consulta su historial de asistencias y su plan de entrenamiento.

## 6. Requisitos para ejecutar el proyecto

- Tener instalado .NET SDK 10.
- Tener SQL Server.
- Tener SQL Server Management Studio (SSMS) o una herramienta equivalente.
- Tener Visual Studio Code o Visual Studio.
- Tener Postman para realizar las pruebas.

## 7. Configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Ejecutar el archivo `script-bdgym.sql` para crear la base de datos y sus tablas.
3. Verificar que la base de datos `GimnasioDB` se haya creado correctamente.
4. Revisar la cadena de conexión en `appsettings.json` y adaptarla al servidor SQL Server utilizado.

## 8. Configuración de la conexión

En el archivo `appsettings.json` se configura la conexión a SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(local);Database=GimnasioDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si se utiliza otro servidor, se debe modificar el valor de `Server` según la instalación local.

## 9. Instalación y ejecución

Abrir una terminal en la carpeta principal del proyecto y ejecutar:

```powershell
dotnet restore
dotnet build
dotnet run
```

La API mostrará en la terminal la dirección local donde está escuchando.

## 10. Evidencias de pruebas

Se realizaron pruebas de funcionamiento de la API utilizando Postman, verificando los endpoints, la autenticación mediante JWT, los permisos según los roles y las operaciones disponibles.

Se comprobaron las siguientes funcionalidades:

1. Inicio de sesión correcto e incorrecto.
2. Acceso a las rutas según los roles ADMIN, ENTRENADOR y SOCIO.
3. Registro, consulta, actualización y desactivación de socios, entrenadores, membresías y ejercicios.
4. Registro y consulta de asistencias.
5. Consulta del historial de asistencias y planes de entrenamiento.
6. Validación de datos y manejo centralizado de excepciones.

Las evidencias de estas pruebas se encuentran en la carpeta `Pruebas_Postman`, que contiene las capturas de pantalla de los resultados obtenidos.
## 11. Manejo de excepciones

El proyecto implementa un middleware de excepciones que centraliza el tratamiento de errores. También contempla errores relacionados con restricciones de SQL Server, como registros duplicados y relaciones entre tablas.
