# REFLEXIÓN

## 1. Cómo Copilot asistió
- Generó rápidamente el andamiaje de integración entre el cliente Blazor WebAssembly y el ServerApp: endpoints, inyección de dependencias y llamadas HTTP reutilizables.
- Sugirió patrones robustos de parsing y manejo de errores (DTO tipados, `JsonSerializerOptions.PropertyNameCaseInsensitive`, timeouts y captura de `HttpRequestException`/`JsonException`/`OperationCanceledException`) que evitaron fallos comunes en tiempo de ejecución.
- Propuso refactorizaciones para rendimiento y mantenimiento: un `ProductService` centralizado en el cliente con caché local y coalescencia de peticiones, y uso de `IMemoryCache` en el servidor para reducir carga.
- Ayudó a identificar y explicar problemas observados en DevTools (CORS, rutas incorrectas, mixed content) y recomendaciones concretas para solucionarlos.

## 2. Retos encontrados y cómo Copilot ayudó a resolverlos
- CORS bloqueando peticiones: DevTools mostraba errores de origen. Copilot recomendó una política CORS nombrada y su aplicación en `Program.cs`, lo que permitió continuar las pruebas de integración.
- Ruta API desalineada: el cliente invocaba una ruta distinta (`/api/products` vs `/api/productList`). Copilot propuso añadir un endpoint de compatibilidad o actualizar la constante de endpoint en el cliente para evitar errores.
- JSON con diferencias de casing/estructura: la respuesta JSON usaba propiedades en minúsculas y la deserialización fallaba. Copilot sugirió DTO tipados en el servidor y `PropertyNameCaseInsensitive = true` en el cliente, además de registrar el JSON crudo para depuración.
- Error de DI (ScopedInSingletonException): `ProductService` se registró con lifetime inadecuado. Copilot indicó registrar el servicio como `Scoped` (o usar una fábrica) para coincidir con el `HttpClient` de WASM.
- Diagnóstico: Copilot propuso middleware global para devolver Problem JSON y registrar excepciones, facilitando distinguir fallos de red, CORS y errores internos.

## 3. Lecciones sobre usar Copilot en desarrollo full‑stack
- Iterar rápido pero validar: Copilot acelera la generación de código, pero es esencial ejecutar, revisar DevTools/console y ajustar (CORS, rutas, formatos JSON).
- Preferir contratos explícitos: DTO tipados y servicios centralizados minimizan regresiones cuando la API cambia.
- Registrar y devolver errores estructurados mejora la depuración sin exponer detalles sensibles.
- Copilot es una herramienta de productividad: genera soluciones y buenas prácticas, pero siempre requerirá revisión de seguridad (CORS, políticas) y ajustes de rendimiento (duración de caché, ETag/304).
- Integrar pruebas y mediciones: después de aplicar cachés y coalescencia, medir con DevTools o perfiles para confirmar ganancias y detectar regressiones.

---

Resumen: Copilot aceleró la integración, el diagnóstico y las optimizaciones (caché cliente/servidor, manejo de errores y refactorización). Las recomendaciones más valiosas fueron centralizar llamadas, tipar las respuestas JSON y asegurar la coherencia de las lifetimes DI. Próximos pasos: ajustar duraciones de caché, considerar ETag/If‑None‑Match y añadir pruebas automatizadas para evitar regresiones.