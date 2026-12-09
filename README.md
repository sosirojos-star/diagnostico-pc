# Diagnóstico PC

Aplicación de consola en **C# (.NET 8)** que muestra información básica de un equipo de cómputo y genera un reporte sencillo de diagnóstico en un archivo `.txt`.

Proyecto de portafolio de **Luis Mario Medina Bucio** — Técnico Analista Programador, Colima, México.

## Qué hace

- Muestra el sistema operativo, su arquitectura y la versión del framework.
- Muestra el procesador y la cantidad de núcleos lógicos.
- Muestra la memoria RAM total disponible del equipo.
- Lista los discos conectados con su espacio total, espacio libre y una alerta cuando queda menos del 10% libre.
- Genera un **reporte de diagnóstico** en un archivo de texto con fecha y hora, listo para entregar o archivar.

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) o superior.
- No usa dependencias externas.

## Cómo compilar y ejecutar

```bash
dotnet run
```

O, para generar el ejecutable:

```bash
dotnet build -c Release
```

Al iniciar verás un menú:

```text
1. Ver información del equipo
2. Generar reporte de diagnóstico (.txt)
3. Salir
```

La opción 2 crea un archivo como `diagnostico-20261208-203000.txt` en la misma carpeta, con toda la información del equipo.

## Ejemplo de salida

```text
===== INFORMACIÓN DEL EQUIPO =====
Fecha y hora: 08/12/2026 20:30

--- Sistema operativo ---
Sistema: Microsoft Windows 11
Arquitectura: X64

--- Procesador ---
Procesador: Intel64 Family 6 Model 140
Núcleos lógicos: 8

--- Memoria RAM ---
Memoria total disponible: 15.78 GB

--- Discos ---
C:\ (Fixed) - Total: 476.00 GB, Libre: 210.50 GB (44.2%) - OK
```

## Qué demuestra

- Diagnóstico básico de **hardware y software** de un equipo de cómputo.
- Lectura de información del sistema (sistema operativo, procesador, memoria y discos).
- Generación de reportes, útil para documentar revisiones de equipos en campo.
- Programación estructurada en C# con menús de consola.
