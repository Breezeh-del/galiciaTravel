# Publicar Galicia 2026 mediante Blueprint

1. Sube el contenido completo de esta carpeta a la raíz de un repositorio de GitHub.
2. En Render selecciona **New > Blueprint**.
3. Conecta el repositorio y deja que Render lea `render.yaml`.
4. Comprueba que aparece `galicia-2026-travel-hub`, runtime Docker y plan Free.
5. Pulsa **Apply** y espera a que el estado sea Live.

El Blueprint ya fija `TRIP_ID=galicia-2026`, usa Docker con .NET 9 y configura `/health`. No hay que crear variables manualmente.

Cada `git push` volverá a desplegar automáticamente la versión actualizada.
