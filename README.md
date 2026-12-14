# Presto Cloud – Extracción masiva de datos (C#)

Herramienta de línea de comandos en **C#** que muestra cómo realizar una **extracción masiva de registros** de una obra de **Presto Cloud** utilizando la **Presto Web API**.

Está construida sobre el esqueleto [PrestoCloud-client-base](https://github.com/RIB-Presto/PrestoCloud-client-base) y sirve como ejemplo práctico para leer grandes volúmenes de datos con una sola llamada.

---

# 🔄 Funcionamiento

1. **Inicia sesión** en Presto Cloud con las credenciales indicadas.
2. **Abre la obra** indicada con el parámetro `-j`.
3. Solicita en **una única operación `GetRecord`** todos los registros de la tabla `Conceptos`, con los campos:
   * `Código`
   * `Resumen`
   * `Nat` (naturaleza)
4. Construye un índice de campos por nombre y recorre las filas devueltas.
5. Muestra cada concepto en consola en formato tabulado:

   ```
   Código                  Nat   Resumen
   ```

6. Cierra la obra y la sesión, y muestra el tiempo total de ejecución.

La herramienta es de **solo lectura**: no modifica la obra.

---

# ⚙️ Parámetros de línea de comandos

| Parámetro | Nombre largo | Descripción                       |
| --------- | ------------ | --------------------------------- |
| `-s`      | `--server`   | URL de la Web API                 |
| `-i`      | `--instance` | Instancia de Presto Cloud         |
| `-u`      | `--user`     | Usuario de Presto Cloud           |
| `-p`      | `--password` | Contraseña del usuario            |
| `-j`      | `--project`  | Nombre de la obra (**obligatorio**) |

Ejemplo:

```
PrestoCloud-massive-getting.exe -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA -j "Obra para pruebas.Presto"
```

---

# 🚀 Uso

1. Clonar el repositorio:

   ```
   git clone https://github.com/RIB-Presto/PrestoCloud-massive-getting.git
   ```

2. Configurar los argumentos en `Properties/launchSettings.json` (para depurar desde Visual Studio) o pasarlos por línea de comandos.

3. Compilar y ejecutar:

   ```
   dotnet build
   dotnet run -- -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA -j "Obra para pruebas.Presto"
   ```

---

# 🧩 Adaptarlo a otros usos

* Cambiar la tabla de origen en `new DataBaseOpGetRecord("Conceptos")`.
* Añadir campos con `SetFieldRow(new DataBaseOpField("Campo"))` y leerlos con `GetValue(fieldIndex, row, "Campo")`.
* Sustituir la salida por consola por la exportación a CSV, Excel u otro sistema.

---

# 📂 Estructura

```
PrestoCloud-massive-getting
│
├── Program.cs                 Punto de entrada y medición de tiempo
├── CommandLineOptions.cs      Parámetros de línea de comandos
├── PrestoCommunication.cs     Apertura de la obra y lectura masiva
├── Utils.cs                   Utilidades de salida por consola
├── Properties/
│   └── launchSettings.json    Argumentos de ejemplo para depuración
└── libraries/
    ├── PrestoCloudApiClient.dll
    └── PrestoCloudJsonModel.dll
```

---

# 👨‍💻 Requisitos

* .NET 8 SDK
* Acceso a un servidor con **Presto Web API** (Presto Cloud)
* Credenciales válidas y una obra existente en el servidor

Dependencias NuGet: `CommandLineParser` 2.9.1 y `Newtonsoft.Json` 13.0.4.

---

# 📄 Licencia

Publicado bajo **The Unlicense** (dominio público).
Puedes adaptarlo y reutilizarlo según tus necesidades.
