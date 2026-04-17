# dart_bemafi64

Implementacion Dart FFI para consumir BemaFI64.dll (Windows x64).

## Requisitos

- Dart SDK 3.x
- Windows 64 bits
- BemaFI64.dll ubicada en la raiz del repo (o ajustar ruta en el constructor)
- BemaFI32.ini en una ruta visible para la DLL (raiz del repo, misma carpeta del ejecutable o carpeta de sistema)
- Driver/puerto de la maquina fiscal correctamente configurado

## Instalacion

```powershell
cd dart_bemafi64
dart pub get
```

## Ejecucion de ejemplo

```powershell
dart run bin/demo_fiscal.dart
```

Para cambiar el puerto serial antes de ejecutar el flujo:

```powershell
dart run bin/demo_fiscal.dart COM7
```

Para ejecutar una prueba de documento no fiscal vinculado:

```powershell
dart run bin/demo_fiscal.dart COM7 nonfiscal
```

Esto actualiza `Puerta=COM7` en BemaFI32.ini.

Si `BemaFI32.ini` no existe, el demo lo instala automaticamente con una plantilla minima y puerto por defecto (`COM4`) o el puerto que pases por argumento.

## Funciones envueltas en el wrapper

- Bematech_FI_AbrePuertaSerial
- Bematech_FI_CierraPuertaSerial
- Bematech_FI_VerificaImpresoraPrendida
- Bematech_FI_AbreComprobanteDeVentaEx
- Bematech_FI_VendeArticulo
- Bematech_FI_IniciaCierreCupon
- Bematech_FI_IniciaCierreCuponIGTF
- Bematech_FI_EfectuaFormaPago
- Bematech_FI_FinalizarCierreCupon
- Bematech_FI_AbreNotaDeCredito
- Bematech_FI_AbreComprobanteNoFiscalVinculado
- Bematech_FI_ImprimeComprobanteNoFiscalVinculado
- Bematech_FI_CierraComprobanteNoFiscalVinculado
- Bematech_FI_LecturaX
- Bematech_FI_ReduccionZ
- Bematech_FI_NumeroSerie
- Bematech_FI_NumeroCupon
- Bematech_FI_DatosUltimaReduccion

## Componentes de la implementacion

- `BemaFi64`: cliente FFI directo de la DLL.
- `BemaFiIni`: lectura/escritura de `BemaFI32.ini` (incluye cambio de puerto e instalacion automatica si falta).
- `FiscalService`: flujo de negocio (conexion, venta simple, nota de credito y reporte Z).
- `ZReportParser`: parser de salida para obtener campos estructurados.

## Resultados estructurados de documentos

- `facturarSimple(...)` retorna `FiscalDocumentResult` con `codigoRetorno` y `numeroDocumento`.
- `emitirNotaDeCredito(...)` retorna `FiscalDocumentResult` con el numero del documento generado.
- `emitirDocumentoNoFiscal(...)` acepta `NonFiscalDocumentRequest` como firma homologada.
- `imprimirDocumentoNoFiscal(...)` y `imprimirDocumentoNoFiscalDePrueba(...)` se mantienen como aliases compatibles.
- `imprimirDocumentoNoFiscalDePrueba(...)` retorna `NonFiscalDocumentResult` con el codigo final y la cantidad de lineas procesadas.
- `ventaSimple(...)` se mantiene por compatibilidad y devuelve solo `codigoRetorno`.

El numero del documento se consulta con `Bematech_FI_NumeroCupon` despues de cerrar exitosamente el comprobante.

## Documento no fiscal de prueba

Si necesitas validar integracion sin emitir una factura completa, el servicio ahora expone un flujo de comprobante no fiscal vinculado:

```dart
final result = service.emitirDocumentoNoFiscal(
	const NonFiscalDocumentRequest(
		formaPago: '01',
		valor: '000000001000',
		numeroCuponVinculado: '00000123',
		lines: <NonFiscalLine>[
			NonFiscalLine(description: 'DOCUMENTO NO FISCAL DE PRUEBA'),
			NonFiscalLine(description: 'SEGUNDA LINEA DE PRUEBA'),
		],
	),
);

print(result.codigoRetorno);
print(result.processedLines);
```

Este flujo usa `Bematech_FI_AbreComprobanteNoFiscalVinculado`, imprime cada linea y cierra el comprobante. Es util para probar comunicacion, formato y cierre desde Dart sin reconstruir el proceso a mano.

La matriz sugerida para validacion real de hardware esta en `MATRIZ_PRUEBAS_DOCUMENTO_NO_FISCAL.md` en la raiz del workspace.

## Reporte Z estructurado

La estrategia implementada es:

1. Ejecutar `Bematech_FI_ReduccionZ`.
2. Leer `Bematech_FI_DatosUltimaReduccion`.
3. Parsear texto crudo en mapa de campos (`key -> value`).

Esto permite acceder programaticamente a datos del Z sin depender solo de texto plano impreso.

## Ejecutar tests

```powershell
dart test
```

Incluye pruebas de:

- parser del reporte Z.
- cambio de puerto en INI.
- servicio fiscal con cliente fake (sin hardware).

## Nota de formato de texto

Se codifican parametros String en Latin-1 para compatibilidad con la DLL.
Si necesitas caracteres fuera de Latin-1, hay que validar que la DLL los soporte.

## Troubleshooting rapido

- Si AbrePuertaSerial retorna -5: normalmente hay error de comunicacion serial.
- Verifica la linea Puerta=COMx en BemaFI32.ini y que ese COM exista en Windows.
- Valida BaudRate, cable, convertidor USB-serial y permisos del puerto.
- Si usas emulador, confirma que el par virtual este enlazado correctamente.
- Si retorna -4: la DLL no encuentra BemaFI32.ini en una ruta visible.
