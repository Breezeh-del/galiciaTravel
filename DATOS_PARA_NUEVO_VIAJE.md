# Datos que debes proporcionar para crear otro viaje

Puedes entregar los datos de dos formas.

## Opción sencilla: enviarme un DOCX

Envíame un documento con esta información. No hace falta que programes ni escribas JSON.

### 1. Resumen general

- Nombre del viaje.
- Fechas y horarios de inicio y final.
- Países o regiones.
- Ciudades base y número de noches.
- Presupuesto máximo, vuelos y hoteles ya pagados.
- Estilo de viaje, ritmo e intereses.

### 2. Vuelos

Para cada vuelo: fecha, origen, destino, compañía, número, horarios, precio, localizador y asiento.

### 3. Hoteles

Para cada hotel: ciudad, nombre, dirección, fechas, noches, precio, estado del pago y comentario sobre la zona.

### 4. Itinerario diario

Para cada día:

- Fecha y título.
- Ciudad y hotel base.
- Transporte o reservas necesarias.
- Plan principal en orden.
- Alternativas si sobra tiempo o cambia el clima.
- Comidas y cafés que quieras probar.

### 5. Lugares que quieres visitar

Incluye museos, barrios, templos, tiendas, mercados, galerías, restaurantes y experiencias. Si solo indicas el nombre, se puede redactar después la explicación histórica y qué observar en cada lugar.

### 6. Pendientes

Entradas por comprar, transportes por reservar, exposiciones por comprobar, restaurantes, eventos y cualquier decisión abierta.

## Formato recomendado del DOCX

- Usa **Título 1** para cada sección principal.
- Usa **Título 3** para cada día: `05 mayo - Centro histórico`.
- Escribe `Base: Ciudad - Hotel`.
- Escribe `Transporte / logística:` seguido de las indicaciones.
- Usa listas con viñetas bajo `Plan principal:`, `Opciones / capa alternativa:` y `Comida / cafes sugeridos:`.
- Usa tablas para vuelos, hoteles, presupuesto y transportes.

El archivo `tools/import_docx.py` convierte automáticamente ese DOCX en `travel-guide.json`.

## Opción técnica: crear una carpeta de datos

Ejecuta:

```powershell
powershell -ExecutionPolicy Bypass -File tools/new-trip.ps1 -TripId italia-2027
```

Después edita:

- `Trips/italia-2027/trip-settings.json`: título, fechas, países, presupuesto y correspondencia de secciones.
- `Trips/italia-2027/travel-guide.json`: itinerario, vuelos, hoteles y listas.
- `Trips/italia-2027/activity-guides.json`: explicaciones desplegables de los lugares.

Para importar un DOCX:

```powershell
pip install -r tools/requirements.txt
python tools/import_docx.py C:\Ruta\Guia_Italia.docx italia-2027
```

Para ejecutar ese viaje:

```powershell
$env:TRIP_ID='italia-2027'
dotnet run
```

En Render cambia la variable `TRIP_ID` del Blueprint al identificador del viaje.
