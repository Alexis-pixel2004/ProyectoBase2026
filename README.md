![ITESHU](ITESHU_R.jpg)

# Proyecto Base 2024

ProyectoBase2024 es una solución basada en .NET 8 que utiliza Blazor para la capa de presentación. El objetivo del proyecto es servir como base para aplicaciones empresariales modernas, facilitando la integración de servicios, lógica de negocio y acceso a datos de manera desacoplada y escalable.

## Estructura del Proyecto

La solución está organizada en varias capas y proyectos, siguiendo buenas prácticas de arquitectura para aplicaciones empresariales:

## Capas del Proyecto

### 1. Capa de Presentación (Web)
- **Tecnología:** Blazor (.NET 8)
- **Responsabilidad:** Interfaz de usuario, interacción con el usuario y consumo de servicios de negocio a través de inyección de dependencias.
- **Ubicación:** Carpeta `Web/`

### 2. Capa de Negocio (BIZ)
- **Responsabilidad:** Implementa la lógica de negocio, reglas de validación y orquestación de procesos.
- **Servicios Incluidos:**  
  - `EmailService`: Envío de correos electrónicos.
  - `ExcelService`: Lectura y conversión de archivos Excel.
  - `LogService`: Registro de eventos y errores.
  - `MqttService`: Comunicación con brokers MQTT.
  - Otros servicios de dominio según necesidades.
- **Ubicación:** Carpeta `BIZ/Services/`

### 3. Capa de Datos (Data) *(opcional)*
- **Responsabilidad:** Acceso a bases de datos, repositorios y modelos de persistencia.
- **Ubicación:** Carpeta `Data/` (si existe en la solución).

### 4. Capa Compartida (Shared) *(opcional)*
- **Responsabilidad:** Definición de modelos, DTOs y contratos compartidos entre cliente y servidor.
- **Ubicación:** Carpeta `Shared/` (si existe en la solución).

## Principales Características

- Arquitectura en capas para facilitar el mantenimiento y la escalabilidad.
- Uso de servicios desacoplados y fácilmente testeables.
- Integración con tecnologías modernas como Blazor y MQTT.
- Preparado para ampliaciones futuras (nuevos servicios, integración de datos, etc.).

## Cómo empezar

1. Realiza un FORK del repositorio.
2. Abre la solución en Visual Studio 2022 o superior.
3. Restaura los paquetes NuGet.
4. En el proyecto WebAPI, en el archivo *appsetings.json*, configura la sección de:

 <pre>
  "Config": {
    "SecretKey": "CREA UNA NUEVA CLAVE!!!!",
    "ConectionString": "Data Source=;Initial Catalog=;User ID=;Password=;TrustServerCertificate=True",
    "UserJWT": "",
    "PasswordJWT": "",
    "NombreAPI": "NombreAPI",
    "VersionAPI": "v1",
    "MostrarSwagger": "false"
  }
 </pre>

5. En el proyecto de **BIZ**, en el archivo de *Params.cs* configura de acuerdo con los datos que colocaste en el archivo anterior y donde se publica la WEBAPI, si es local entonces quedara de manera similar a *https://localhost:4545/*
6. En el mismo proyecto, en el archivo *tools.cs* genera una nueva clave para la llave de encriptación
7. Crea entidades, 
---

**Nota:**  
Este proyecto está pensado como base y puede ser extendido según las necesidades específicas de cada solución empresarial.

---

## Control de Cambios

| Versión | Fecha         | Descripción                                                                 |
|---------|--------------|------------------------------------------------------------------------------|
| 1.0.0   | 2024-06-20    | Versión inicial del proyecto. Estructura de capas, servicios base y README.  |
| 1.1.0   | 2024-06-20    | Documentación de servicios principales y mejoras en la estructura del README.|
| 1.2.0   | 2024-06-20    | Se agregan ejemplos de uso y se mejora la documentación de la arquitectura.  |
| 1.3.0	  | 2025-05-20    | Se agregan servicios utiles como reportes |

## Licencia

Este proyecto está licenciado bajo los términos de la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más información.

## Comentarios

Cualquier comentario sobre este repositorio realizarlo a [Carlos Espinoza](mailto:cespinoza@iteshu.edu.mx) en la División de ingenieria en sistemas computacionales