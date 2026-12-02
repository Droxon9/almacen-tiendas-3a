# Sistema de gestion de almacenamiento - Tiendas 3A

Aplicacion web para controlar el inventario de una cadena de tiendas: catalogo de articulos, entradas y salidas de mercaderia, Kardex valorizado y reporte de stock bajo. Proyecto final del curso Desarrollo de Software II (Universidad de Ciencias y Humanidades, 2026-2).

## Tecnologias

- ASP.NET MVC (.NET Framework 4.8) con Razor
- SQL Server: 8 tablas, 24 stored procedures y 2 vistas
- ADO.NET con arquitectura de 3 capas (Entidades, CapaDatos, CapaNegocio)
- Bootstrap 5, Chart.js y JavaScript para el detalle dinamico de los movimientos
- ClosedXML para exportar a Excel

## Funciones

- Inicio de sesion con roles **Administrador** y **Encargado**, con filtro global de autorizacion.
- Mantenimiento de categorias, articulos y proveedores (solo Administrador).
- Entradas y salidas con detalle dinamico y transaccion: si una linea no tiene stock, no se guarda nada.
- Kardex por articulo y rango de fechas, y reporte de stock bajo con cantidad sugerida a reponer, ambos exportables a Excel.
- Dashboard de inicio con indicadores y graficos.
- Cambio de contrasena y pagina de ayuda.

## Como ejecutarlo

1. Ejecutar `database/BD_Tiendas3A.sql` en SQL Server (crea la base `BD_Tiendas3A` con datos de ejemplo).
2. En `AlmacenTiendas3A/Web.config`, ajustar `Data Source` de la cadena `Tiendas3A` si no se usa la instancia local `.`.
3. Abrir `AlmacenTiendas3A.slnx` con Visual Studio 2022 o superior y ejecutar (los paquetes NuGet se restauran al compilar).

## Usuarios de prueba

Cuentas de demostracion creadas por el script; ver la tabla `Usuario`. Las contrasenas estan en texto plano porque es un proyecto academico y no deben usarse en produccion.

## Equipo

Proyecto desarrollado en equipo de tres integrantes. Autor de este repositorio: Jorge Portocarrero.