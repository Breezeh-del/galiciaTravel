# Reusable Travel Hub

Plantilla móvil en ASP.NET Core 9 para crear guías completas de varios viajes sin modificar el código de la aplicación.

## Viaje activo

`galicia-2026` está seleccionado en `appsettings.json` y `render.yaml`. Al ejecutar o desplegar este repositorio se muestra la guía de Galicia.

## Estructura

Cada viaje vive en `Trips/{id-del-viaje}` y contiene:

- `trip-settings.json`: identidad, fechas, destinos, presupuesto y secciones.
- `travel-guide.json`: itinerario, ruta, hoteles, reservas y listas.
- `activity-guides.json`: explicaciones desplegables de lugares y experiencias.
- `source-guide.docx`: documento original, cuando está disponible.

También se conservan `asia-2026` como ejemplo completo y `_template` como base vacía.

## Ejecutar

```powershell
dotnet run
```

Para abrir otro viaje temporalmente:

```powershell
$env:TRIP_ID='asia-2026'
dotnet run
```

## Render

Consulta `RENDER_BLUEPRINT.md`. El Blueprint despliega el viaje indicado por `TRIP_ID` en `render.yaml`.

Los gastos se guardan en el `localStorage` del navegador y quedan aislados por identificador de viaje.
