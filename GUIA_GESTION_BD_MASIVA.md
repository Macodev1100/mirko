# 🗄️ Sistema de Gestión de Base de Datos - Comercial Sánchez

## ✅ IMPLEMENTACIÓN COMPLETADA

Se han implementado **dos métodos** para poblar y limpiar la base de datos con datos masivos de prueba:

---

## 📊 MÉTODO 1: Botones en el Dashboard (Recomendado)

### Acceso

1. Iniciar sesión como **Administrador**
   - Correo: `admin@tienda.com`
   - Contraseña: `admin123`

2. Ir al Dashboard (página principal)

3. Verás un panel especial: **"Panel de Administración de Base de Datos"**
   - ⚠️ Solo visible para usuarios con rol "Administrador"

### Botones Disponibles

#### 🟢 Poblar Base de Datos
- **Función**: Limpia toda la BD e inserta datos masivos de prueba
- **Datos insertados**:
  - ✅ 22 Departamentos (Perú completo)
  - ✅ 8 Provincias
  - ✅ 35 Distritos (Lima)
  - ✅ 20 Categorías
  - ✅ 50 Marcas
  - ✅ 15 Usuarios (2 Administradores, 13 Vendedores)
  - ✅ 100 Clientes
  - ✅ 200 Productos (con nombres, descripciones y precios realistas)
  - ✅ 50 Ventas
  - ✅ ~150 Detalles de venta
  - ✅ ~30 Items en carrito

- **Tiempo estimado**: 10-15 segundos
- **Confirmación**: Solicita confirmación antes de ejecutar

#### 🔴 Limpiar Base de Datos
- **Función**: Elimina TODOS los datos
- **Mantiene**: Solo 1 usuario administrador y geografía básica (Lima)
- **Tiempo estimado**: 5 segundos
- **Seguridad**: Doble confirmación
  1. Primera confirmación con advertencia
  2. Debe escribir "CONFIRMAR" en mayúsculas

---

## 📝 MÉTODO 2: Script SQL Manual

### Archivo

📁 **Ubicación del script**:
```
C:\Users\mchav\Desktop\TiendaSanchezCalidad\POBLACION_MASIVA_BD.sql
```

También copiado en:
```
C:\Users\mchav\Desktop\TiendaSanchezCalidad\TiendaSanchezCalidad\App_Data\POBLACION_MASIVA_BD.sql
```

### Ejecución Manual

1. **Abrir SQL Server Management Studio (SSMS)**

2. **Conectarse a la instancia**:
   ```
   Servidor: (localdb)\MSSQLLocalDB
   Base de datos: DBCARRITO1
   ```

3. **Cargar el script**:
   - File → Open → File
   - Seleccionar: `POBLACION_MASIVA_BD.sql`

4. **Ejecutar el script**:
   - Presionar **F5** o click en "Execute"
   - Tiempo de ejecución: ~15 segundos

5. **Verificar resultados**:
   ```sql
   -- Ver totales
   SELECT 'Categorías' AS Tabla, COUNT(*) AS Total FROM CATEGORIA UNION ALL
   SELECT 'Marcas', COUNT(*) FROM MARCA UNION ALL
   SELECT 'Productos', COUNT(*) FROM PRODUCTO UNION ALL
   SELECT 'Clientes', COUNT(*) FROM CLIENTE UNION ALL
   SELECT 'Usuarios', COUNT(*) FROM USUARIO UNION ALL
   SELECT 'Ventas', COUNT(*) FROM VENTA;
   ```

---

## 🎯 DATOS GENERADOS (Detalle Completo)

### 🌎 Geografía

#### Departamentos (22)
```
Lima, Arequipa, Cusco, La Libertad, Piura, Lambayeque, 
Junín, Puno, Ica, Áncash, Huánuco, Tacna, Cajamarca, 
Ayacucho, Loreto, San Martín, Ucayali, Tumbes, Madre de Dios,
Apurímac, Huancavelica, Amazonas
```

#### Distritos de Lima (35)
```
Cercado de Lima, Miraflores, San Isidro, San Borja, Surco,
La Molina, Jesús María, Lince, Magdalena, Pueblo Libre,
Barranco, Chorrillos, San Miguel, Los Olivos, Comas,
San Juan de Lurigancho, Ate, La Victoria, El Agustino,
San Martín de Porres, Independencia, Rímac, Breña,
Santa Anita, Lurín, Pachacámac, Villa El Salvador,
Villa María del Triunfo, San Juan de Miraflores, Surquillo,
Carabayllo, Puente Piedra, Ancón, Pucusana, Lurigancho
```

### 📦 Categorías (20)

```
1. Lácteos y Derivados
2. Abarrotes
3. Bebidas
4. Carnes y Embutidos
5. Frutas y Verduras
6. Panadería y Pastelería
7. Limpieza del Hogar
8. Cuidado Personal
9. Bebidas Alcohólicas
10. Snacks y Golosinas
11. Congelados
12. Enlatados y Conservas
13. Condimentos y Salsas
14. Desayuno y Cereales
15. Mascotas
16. Bebés y Niños
17. Electrónica
18. Hogar y Decoración
19. Ferretería
20. Papelería y Librería
```

### 🏷️ Marcas (50)

```
Gloria, Nestlé, Coca-Cola, PepsiCo, Laive, Ajinomoto, Alicorp,
San Fernando, Braedt, Otto Kunz, Donofrio, Arcor, Kelloggs,
Quaker, Sayon, Bolivar, Pilsen, Cristal, Backus, Colgate,
Palmolive, Head & Shoulders, Pantene, Sedal, Dove, Rexona,
Ariel, Ace, Suavitel, Sapolio, Ayudín, Clorox, Johnson & Johnson,
Huggies, Pampers, Pedigree, Ricocan, Whiskas, Samsung, LG,
Sony, Philips, Oster, Imaco, Umco, Faber Castell, Artesco,
Standford, Pilot, Bic
```

### 👥 Usuarios (15)

| Nombre | Correo | Rol | Contraseña |
|--------|--------|-----|------------|
| Carlos Administrador | admin@tienda.com | Administrador | admin123 |
| María Rodríguez | maria.rodriguez@tienda.com | Administrador | admin123 |
| Juan Pérez | juan.perez@tienda.com | Vendedor | admin123 |
| Ana González | ana.gonzalez@tienda.com | Vendedor | admin123 |
| Pedro López | pedro.lopez@tienda.com | Vendedor | admin123 |
| Carmen Martínez | carmen.martinez@tienda.com | Vendedor | admin123 |
| Luis Sánchez | luis.sanchez@tienda.com | Vendedor | admin123 |
| Rosa Torres | rosa.torres@tienda.com | Vendedor | admin123 |
| Miguel Ramírez | miguel.ramirez@tienda.com | Vendedor | admin123 |
| Laura Flores | laura.flores@tienda.com | Vendedor | admin123 |
| Jorge Castro | jorge.castro@tienda.com | Vendedor | admin123 |
| Sofía Vargas | sofia.vargas@tienda.com | Vendedor | admin123 |
| Diego Mendoza | diego.mendoza@tienda.com | Vendedor | admin123 |
| Valeria Rojas | valeria.rojas@tienda.com | Vendedor | admin123 |
| Ricardo Guzmán | ricardo.guzman@tienda.com | Vendedor | admin123 |

### 👤 Clientes (100)

**Primeros 20 con nombres reales**:
```
Roberto Silva - roberto.silva@email.com
Patricia Morales - patricia.morales@email.com
Fernando Quispe - fernando.quispe@email.com
Gabriela Chávez - gabriela.chavez@email.com
Andrés Paredes - andres.paredes@email.com
Mónica Vega - monica.vega@email.com
Alejandro Ruiz - alejandro.ruiz@email.com
Daniela Campos - daniela.campos@email.com
Francisco Núñez - francisco.nunez@email.com
Isabella Salazar - isabella.salazar@email.com
Cristian Herrera - cristian.herrera@email.com
Camila Reyes - camila.reyes@email.com
Sebastián Castillo - sebastian.castillo@email.com
Valentina Ortiz - valentina.ortiz@email.com
Matías Navarro - matias.navarro@email.com
Renata Jiménez - renata.jimenez@email.com
Emilio Medina - emilio.medina@email.com
Luciana Aguilar - luciana.aguilar@email.com
Nicolás Fernández - nicolas.fernandez@email.com
Martina Ramos - martina.ramos@email.com
```

**80 clientes adicionales** generados como: `cliente21@email.com` hasta `cliente100@email.com`

**Contraseña para todos**: `cliente123`

### 📦 Productos (200)

#### Ejemplos de Productos Realistas

**Lácteos (15 productos)**:
- Leche Evaporada Gloria 400g - S/ 4.50
- Leche Fresca Laive 1L - S/ 5.20
- Yogurt Gloria Frutado 1L - S/ 6.80
- Queso Fresco Laive 500g - S/ 12.50
- Mantequilla Gloria 200g - S/ 7.90
- ...

**Bebidas (20 productos)**:
- Coca Cola 1.5L - S/ 6.80
- Inca Kola 1.5L - S/ 6.50
- Agua San Luis 2.5L - S/ 3.80
- Jugo Pulp Naranja 1L - S/ 4.50
- Cerveza Pilsen 650ml - S/ 5.50
- ...

**Carnes (15 productos)**:
- Pollo Entero x kg - S/ 9.80
- Pechuga de Pollo x kg - S/ 15.90
- Hot Dog San Fernando x 5 - S/ 6.80
- Bisteck de Res x kg - S/ 28.90
- ...

**Frutas y Verduras (20 productos)**:
- Manzana Delicia x kg - S/ 5.80
- Plátano de Isla x kg - S/ 3.50
- Papa Blanca x kg - S/ 2.20
- Tomate x kg - S/ 4.50
- ...

**Snacks (15 productos)**:
- Papas Lays 180g - S/ 6.50
- Doritos 150g - S/ 5.80
- Sublime Clásico 30g - S/ 2.00
- ...

**Limpieza (15 productos)**:
- Detergente Ariel 780g - S/ 12.50
- Lejía Clorox 1L - S/ 3.80
- Papel Higiénico Suave 12 rollos - S/ 18.50
- ...

**Cuidado Personal (20 productos)**:
- Shampoo Head & Shoulders 375ml - S/ 15.90
- Pasta Dental Colgate 90ml - S/ 5.80
- Desodorante Rexona 150ml - S/ 11.80
- ...

**40 productos genéricos adicionales** con precios y stock variables

### 🛒 Ventas (50 ventas)

- **Fechas**: Distribuidas en los últimos 6 meses
- **Clientes**: Aleatorios (1-100)
- **Productos por venta**: 1-5 productos
- **Cantidades**: 1-10 unidades por producto
- **Totales**: Calculados automáticamente
- **Transacciones**: TRX-00001 hasta TRX-00050

### 🛍️ Carrito (~30 items)

- Distribuidos entre diferentes clientes
- Productos variados
- Cantidades: 1-5 unidades

---

## 🔧 ARQUITECTURA TÉCNICA

### Controlador: `DatabaseController.cs`

```csharp
public class DatabaseController : Controller
{
    // POST: Database/PoblarBD
    [HttpPost]
    public ActionResult PoblarBD()
    
    // POST: Database/LimpiarBD
    [HttpPost]
    public ActionResult LimpiarBD()
    
    // POST: Database/EstadisticasBD (JSON)
    [HttpPost]
    public JsonResult EstadisticasBD()
}
```

### Seguridad

- ✅ Solo usuarios con rol "Administrador" pueden ejecutar
- ✅ Validación de sesión en cada acción
- ✅ Confirmación doble para operaciones destructivas
- ✅ Mensajes de error/éxito con TempData

### Transacciones

- ✅ Deshabilita constraints antes de limpiar
- ✅ Resetea identities correctamente
- ✅ Rehabilita constraints después
- ✅ Timeout de 300 segundos (5 minutos)

---

## 🧪 PRUEBAS Y VERIFICACIÓN

### Verificar Datos Insertados

```sql
-- Consulta de verificación completa
USE DBCARRITO1;
GO

SELECT 
    'Categorías' AS Tabla, 
    COUNT(*) AS Total, 
    'Clasificación de productos' AS Descripción
FROM CATEGORIA
UNION ALL
SELECT 'Marcas', COUNT(*), 'Fabricantes y marcas comerciales' FROM MARCA
UNION ALL
SELECT 'Productos', COUNT(*), 'Inventario de productos' FROM PRODUCTO
UNION ALL
SELECT 'Clientes', COUNT(*), 'Base de clientes registrados' FROM CLIENTE
UNION ALL
SELECT 'Usuarios', COUNT(*), 'Personal del sistema' FROM USUARIO
UNION ALL
SELECT 'Ventas', COUNT(*), 'Transacciones completadas' FROM VENTA
UNION ALL
SELECT 'Detalles Venta', COUNT(*), 'Líneas de productos vendidos' FROM DETALLEVENTA
UNION ALL
SELECT 'Carrito', COUNT(*), 'Items pendientes de compra' FROM CARRITO
UNION ALL
SELECT 'Departamentos', COUNT(*), 'División geográfica nivel 1' FROM DEPARTAMENTO
UNION ALL
SELECT 'Provincias', COUNT(*), 'División geográfica nivel 2' FROM PROVINCIA
UNION ALL
SELECT 'Distritos', COUNT(*), 'División geográfica nivel 3' FROM DISTRITO;
```

### Resultado Esperado

| Tabla | Total | Descripción |
|-------|-------|-------------|
| Categorías | 20 | Clasificación de productos |
| Marcas | 50 | Fabricantes y marcas comerciales |
| Productos | 200 | Inventario de productos |
| Clientes | 100 | Base de clientes registrados |
| Usuarios | 15 | Personal del sistema |
| Ventas | 50 | Transacciones completadas |
| Detalles Venta | ~150 | Líneas de productos vendidos |
| Carrito | ~30 | Items pendientes de compra |
| Departamentos | 22 | División geográfica nivel 1 |
| Provincias | 8 | División geográfica nivel 2 |
| Distritos | 35 | División geográfica nivel 3 |

### Consultas de Prueba Adicionales

```sql
-- Top 10 productos más caros
SELECT TOP 10 
    Nombre, 
    Precio, 
    Stock,
    (SELECT Descripcion FROM MARCA WHERE IdMarca = P.IdMarca) AS Marca,
    (SELECT Descripcion FROM CATEGORIA WHERE IdCategoria = P.IdCategoria) AS Categoria
FROM PRODUCTO P
ORDER BY Precio DESC;

-- Top 10 ventas más grandes
SELECT TOP 10 
    IdVenta,
    (SELECT Nombre + ' ' + Apellido FROM CLIENTE WHERE IdCliente = V.IdCliente) AS Cliente,
    TotalProducto,
    MontoTotal,
    FechaVenta
FROM VENTA V
ORDER BY MontoTotal DESC;

-- Productos por categoría
SELECT 
    C.Descripcion AS Categoria,
    COUNT(P.IdProducto) AS TotalProductos,
    AVG(P.Precio) AS PrecioPromedio,
    SUM(P.Stock) AS StockTotal
FROM CATEGORIA C
LEFT JOIN PRODUCTO P ON C.IdCategoria = P.IdCategoria
GROUP BY C.Descripcion
ORDER BY TotalProductos DESC;

-- Clientes con más compras
SELECT TOP 10
    C.Nombre + ' ' + C.Apellido AS Cliente,
    C.Correo,
    COUNT(V.IdVenta) AS TotalCompras,
    SUM(V.MontoTotal) AS MontoTotalGastado
FROM CLIENTE C
INNER JOIN VENTA V ON C.IdCliente = V.IdCliente
GROUP BY C.Nombre, C.Apellido, C.Correo
ORDER BY TotalCompras DESC, MontoTotalGastado DESC;
```

---

## 📸 CAPTURAS DE PANTALLA (Esperadas)

### Dashboard con Panel de Administración

```
┌─────────────────────────────────────────────────────────┐
│  PANEL DE ADMINISTRACIÓN DE BASE DE DATOS              │
├─────────────────────────────────────────────────────────┤
│  Gestión de Datos de Prueba                            │
│  ⚠️ Advertencia: Acciones irreversibles                │
│                                                         │
│  ✅ Poblar BD: 100 clientes, 200 productos, 50 ventas  │
│  🗑️ Limpiar BD: Elimina TODOS los datos               │
│                                                         │
│           [Poblar Base de Datos]  [Limpiar BD]         │
└─────────────────────────────────────────────────────────┘
```

### Confirmación de Población

```
¿Estás seguro de que deseas poblar la base de datos?

Esto agregará:
- 100 clientes
- 200 productos
- 50 ventas
- Categorías, marcas, usuarios y más datos de prueba

[Aceptar]  [Cancelar]
```

### Confirmación de Limpieza (Doble seguridad)

```
Primera confirmación:
⚠️ ADVERTENCIA CRÍTICA ⚠️

¿Estás ABSOLUTAMENTE SEGURO de que deseas ELIMINAR TODOS los datos?

Esta acción:
- Eliminará TODOS los productos
- Eliminará TODAS las ventas
- Eliminará TODOS los clientes
- Solo mantendrá 1 usuario administrador

Esta acción NO se puede deshacer.

[Aceptar]  [Cancelar]

Segunda confirmación:
Escribe "CONFIRMAR" en mayúsculas para proceder:
[_____________]
```

---

## ⚡ RENDIMIENTO

### Tiempos de Ejecución

| Operación | Tiempo Estimado | Registros Afectados |
|-----------|-----------------|---------------------|
| Poblar BD | 10-15 segundos | ~800 registros |
| Limpiar BD | 5 segundos | Todos excepto 1 admin |
| Consulta Verificación | < 1 segundo | 11 tablas |

### Optimizaciones

- ✅ Constraints deshabilitados durante operaciones masivas
- ✅ Transacciones batch para inserts múltiples
- ✅ Timeout de 300 segundos
- ✅ Reseteo de identities para evitar gaps

---

## 🔒 SEGURIDAD Y RESTRICCIONES

### Acceso Restringido

```csharp
// Solo administradores
if (Session["UsuarioRol"] == null || 
    Session["UsuarioRol"].ToString() != "Administrador")
{
    TempData["MensajeError"] = "No tienes permisos...";
    return RedirectToAction("Index", "Home");
}
```

### Panel Condicional en Vista

```razor
@if (Session["UsuarioRol"] != null && 
     Session["UsuarioRol"].ToString() == "Administrador")
{
    <!-- Panel de administración BD -->
}
```

### Validaciones JavaScript

- Confirmación doble para limpiar BD
- Debe escribir "CONFIRMAR" exacto
- Deshabilita botón durante ejecución
- Muestra spinner de carga

---

## 📋 CHECKLIST DE IMPLEMENTACIÓN

### ✅ Archivos Creados

- [x] `POBLACION_MASIVA_BD.sql` (Script SQL principal)
- [x] `TiendaSanchezCalidad/App_Data/POBLACION_MASIVA_BD.sql` (Copia en proyecto)
- [x] `TiendaSanchezCalidad/Controllers/DatabaseController.cs` (Controlador)

### ✅ Archivos Modificados

- [x] `TiendaSanchezCalidad/Views/Home/Index.cshtml` (Panel + JavaScript)

### ✅ Funcionalidades

- [x] Botón "Poblar Base de Datos"
- [x] Botón "Limpiar Base de Datos"
- [x] Validación de permisos (solo admin)
- [x] Confirmación doble para limpiar
- [x] Mensajes de éxito/error con TempData
- [x] Spinner de carga durante ejecución
- [x] Script SQL con 800+ registros de prueba

### ✅ Seguridad

- [x] Validación de rol en controlador
- [x] Validación de rol en vista
- [x] Confirmación JavaScript
- [x] Mensajes de advertencia
- [x] Timeout de 5 minutos

---

## 🚀 INSTRUCCIONES DE USO

### Para Poblar la BD (Método Rápido)

1. Login como admin: `admin@tienda.com` / `admin123`
2. Ver panel "Administración de Base de Datos" en dashboard
3. Click en "Poblar Base de Datos"
4. Confirmar acción
5. Esperar 10-15 segundos
6. Ver mensaje de éxito
7. Dashboard mostrará estadísticas actualizadas

### Para Limpiar la BD

1. Login como admin
2. Click en "Limpiar Base de Datos"
3. Aceptar primera advertencia
4. Escribir "CONFIRMAR" (mayúsculas)
5. Esperar 5 segundos
6. Ver mensaje de éxito
7. Login nuevamente: `admin@tienda.com` / `admin123`

---

## 📌 NOTAS IMPORTANTES

### ⚠️ Advertencias

- La limpieza de BD **NO se puede deshacer**
- Mantiene solo 1 usuario admin después de limpiar
- Todas las ventas, clientes y productos se eliminan
- Cerrarás sesión después de limpiar (debes volver a hacer login)

### ✅ Ventajas

- Datos realistas para demos y pruebas
- 200 productos con nombres, precios y stock
- 100 clientes con nombres y correos
- 50 ventas distribuidas en 6 meses
- Geografía completa del Perú
- Marcas y categorías del mercado real

### 🎯 Casos de Uso

- **Desarrollo**: Probar funcionalidades con datos realistas
- **Testing**: Verificar rendimiento con volumen de datos
- **Demos**: Mostrar sistema poblado a clientes
- **Training**: Capacitar usuarios con data de ejemplo
- **QA**: Pruebas de integración y end-to-end

---

**Fecha de Implementación**: 2025-04-14  
**Estado**: ✅ COMPLETO Y FUNCIONAL  
**Versión**: 1.0  
**Autor**: Sistema Automático de Gestión BD
