# 🚀 Instalación CORRECTA para VS Code + Cline

## Paso 1: Instalar Cline

1. Abre VS Code
2. Extensions (`Ctrl+Shift+X`)
3. Busca **"Cline"** (o "Roo-Cline" si prefieres esa versión)
4. Instala
5. Configura API Key de Anthropic:
   - https://console.anthropic.com
   - Genera API Key
   - Pégala en Cline Settings

---

## Paso 2: Configurar tu Proyecto .NET

Crea esta estructura en tu proyecto:

```
MiProyectoAPI/
├── .clinerules                    ← Descarga este archivo
├── Models/
├── Repositories/
├── Controllers/
└── Program.cs
```

**Descarga e incluye:**
- `.clinerules` (configuración principal)

**Opcional pero útil:**
- `.cline/plantillas/PlantillaModelo.cs`
- `.cline/plantillas/PlantillaControlador.cs`

---

## Paso 3: Configurar Custom Instructions (Opcional)

En Cline Settings → Custom Instructions:

```
Lee y sigue las instrucciones en el archivo .clinerules del proyecto.
Especialízate en generar código .NET 8 API con SQL Server y Dapper.
```

---

## Paso 4: ¡Listo para Usar!

Abre Cline en VS Code y escribe:

```
Genera código para la tabla Clientes:

CREATE TABLE Clientes (
    ClienteId INT PRIMARY KEY IDENTITY,
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20),
    FechaRegistro DATETIME DEFAULT GETDATE()
)

Namespace: MiEmpresa.API
```

Cline generará automáticamente:
- ✅ Models/Cliente.cs
- ✅ Repositories/ClienteRepository.cs
- ✅ Controllers/ClientesController.cs

---

## 🎯 Comandos Útiles en Cline:

| Comando | Resultado |
|---------|-----------|
| `Genera código para tabla X` | Modelo + Repo + Controller |
| `@Models/Cliente.cs agrega validación de email` | Edita archivo existente |
| `Crea DTOs para Cliente` | GeneraClienteDto, CreateClienteDto |
| `Muestra cómo registrar repositorios` | Código para Program.cs |
| `Lista todas las tablas` | Muestra archivos generados |

---

## ⚙️ Herramientas que Cline USA realmente:

- **read_file** - Lee archivos del proyecto
- **write_to_file** - Crea/edita archivos
- **execute_command** - Ejecuta comandos (dotnet, git, etc)
- **list_files** - Lista archivos en directorio
- **search_files** - Busca en archivos
- **ask_followup_question** - Te hace preguntas si necesita info

**NO hay "file_editor" o "code_analyzer"** como herramientas separadas.
Cline usa las herramientas nativas que vienen incorporadas.

---

## 📦 Paquetes NuGet necesarios:

```bash
dotnet add package Dapper
dotnet add package Microsoft.Data.SqlClient
```

---

## 🔧 Troubleshooting:

**Cline no lee .clinerules:**
- Asegúrate que está en la raíz del proyecto
- Reinicia VS Code
- Menciona explícitamente: "Lee el archivo .clinerules"

**Cline no genera archivos:**
- Verifica que las carpetas Models/, Repositories/, Controllers/ existan
- Si no existen, dile: "Crea las carpetas necesarias primero"

**Error de API Key:**
- Verifica que la key sea válida
- Asegúrate que tienes créditos en tu cuenta Anthropic