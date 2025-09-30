
# CONTROL DE CAMBIOS

## 20250408
### SystemHcpro

* refactorización de módulo, avance en adopción **Patrón Repository + DTO**
* mejoras rendimiento y calidad

## 20250305

### SystemHcpro

* refactorización de controlador
* habilitación de endpoint en controlador para ingesta de datos
  

## 20250122

### SystemTraza

**AOCS**

#### [1 -Almacenes para Instrucción AOCS](https://bitbucket.org/tic_ventisqueros/sysglobalvq/commits/54eacf619218dc3db206d195b8b7b310a6517b5a)

Visualizar y gestionar almacenes que se usan en AOCS

*  1.1 - Listar Almacenes disponibles
*  1.2 - Actualizar Almacenes disponibles
 

## 20250121

### SystemOee

* actualización y estándarización

## 20250121

* actualización de core


## 20250121

**sacamos sistemas descontinuados**

* SystemProject
* SystemFarmingMortalityClassification
* SystemTrazaMaquilas
* SystemAdmin


## 20250121

### SystemComex

**Comercial Invoice**

* Agrupamos documentos mercantiles en instrumento Excel
  * Commercial Invoice KG
  * Commercial Invoice LB
  * PKL
  * Instructivo de Embarque
* Habilitamos capacidad de descargar instrumento Excel
* Visualización de datos editables en formulario


## 20241227

### SystemComex

* Actualización: Despachos innova snp 


## 20241223

### SystemTraza

**AOCS**

#### 1 - Estatus de Instrucción AOCS

Visualizar y gestionar registros AOCS creados

*  1.1 - Buscar por rango de fechas
*  1.2 - Descargar documento XML
*  1.3 - Actualizar registro AOCS

#### 2 - Preparar AOCS

Crear nuevos registros AOCS

* 2.1 - Buscar por Folio SAP
* 2.2 - Guardar nuevo registro AOCS

## 20241217

### SubasTIC

|||
|--|--|
|1|incorporar columna con última oferta recibida por producto|
|2|Actualizar modelo para considerar instancia de objetos para imagenes, ofertas y favoritos|
|3|Automatizar apertura de plataforma de subastas utilizando variable de entorno|


## 20241212

### SubasTIC

|||
|--|--|
|1|Actualización de términos y condiciones|


## 20241211

### SubasTIC

|||
|--|--|
|1|Usuario administrador tiene la posibilidad de editar productos y eliminar imagenes|
|2|Los productos registrados quedan con estado 'desactivado' y el administrador puede gestionar el estado desde la edición del producto|
|3|se incorporan nuevos atributos para enriquecer y mejorar la gestión de productos (**estado**: desactivado, activado, subastado'; **placa de inventario**: texto )|
|4|El usuario interesado en productos puede visualizar productos con estado 'activado' |




## 20241128

### SubasTIC

||||
|--|--|--|
|1|Ofertar Productos|considerar múltiplos de 1000 en el ingreso de ofertas|
|2|mensaje de confirmación|Incorporar enlace "términos y condiciones" en mensaje de confirmación al momento de ofertar un producto|
|3|detalle del producto ofertado|En la tabla de productos ofertados mostrar el nombre del usuario que realizo la oferta, considerar solo mostrar si inicio sesión.|
|4|productos ofertados|Enlace para ingresar a "productos destacados" se debe destacar para apoyar al usuario|
|5|productos destacados|Los productos destacados deben quedar en primera lugar en la tabla de productos|




## 20241111

### Modularidad

La modularidad en una aplicación .NET Core permite una mejor organización del código, facilitando su mantenimiento y escalabilidad. Al dividir la aplicación en módulos independientes, cada uno puede ser desarrollado, probado y desplegado de manera autónoma, lo que reduce la complejidad y mejora la reutilización del código. Además, esta práctica promueve la separación de responsabilidades, lo que resulta en un código más limpio y fácil de entender.

### Sistemas

||||
|--|--|--|
||SystemAdminExceptionHandling|sistema encargado de capturar las excepciones en tiempo de ejecución, los errores son almacenado en base de datos para lograr trazabilidad|
||SystemAdminUserAD|sistema encargado de integrar usuarios de Active Directory|
||SystemAdminUserADAuth|sistema encargado de autenticar usuarios contra Active Directory|
||SystemAdminUsers|sistema encargado de gestionar los permisos de usuarios en cada sistema y módulos del sistema|
||SystemHcpro|sistema integrado con apis de biostar y geovictoria, tiene como propósito dar seguimientos a marcas de asistencias y registros de molinetes en las instalaciones de la planta|
||SystemMtp|sistema encargado de centralizar el presupuesto registrado por los diferentes centros de costos|
||SystemSubasTic|sistema encargado de gestionar la subasta de determinados dispositivos tecnológicos|
||SystemSubasticAdmin|sistema encargado de registrar los determinados dispositivos tencológicos que serán subastados|
||SystemSurveysTic|sistema encargado de gestionar la captura de respuestas por concepto de soporte TIC|
||SystemUser|sistema dedicado a gestionar datos del usuario que utiliza el sistema|

