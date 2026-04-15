# 🛒 Tienda Sánchez - Sistema de Gestión

## 📋 Información del Sistema

**Framework**: .NET Framework 4.7.2  
**Base de Datos**: SQL Server LocalDB (DBCARRITO1)  
**Puerto**: 8080  
**Arquitectura**: MVC con capas (Datos, Negocio, Entidad)

---

## 🚀 Inicio Rápido

### 1. Levantar el Servidor

```powershell
cd C:\Users\mchav\Desktop\TiendaSanchezCalidad\TiendaSanchezCalidad
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD" /port:8080
```

**URL**: http://localhost:8080

### 2. Credenciales de Acceso

| Rol | Correo | Contraseña |
|-----|--------|------------|
| **Administrador** | admin@tienda.com | admin123 |
| **Vendedor** | vendedor@tienda.com | vendedor123 |
| **Cliente** | cliente@tienda.com | cliente123 |

---

## 📊 Estructura de Base de Datos

### Tablas del Sistema (11 tablas)

1. **CATEGORIA** - Categorías de productos
2. **MARCA** - Marcas de productos
3. **PRODUCTO** - Catálogo de productos
4. **USUARIO** - Usuarios del sistema (Admin/Vendedor)
5. **CLIENTE** - Clientes/Compradores
6. **VENTA** - Registros de ventas
7. **DETALLEVENTA** - Detalle de productos por venta
8. **CARRITO** - Carrito de compras temporal
9. **DEPARTAMENTO** - Departamentos geográficos
10. **PROVINCIA** - Provincias geográficas
11. **DISTRITO** - Distritos geográficos

### Poblar Base de Datos

1. Login como **admin@tienda.com**
2. Dashboard → Botón verde **"Poblar Base de Datos"**
3. Esperar 30-60 segundos
4. Se insertarán:
   - 20 categorías
   - 50 marcas
   - 200 productos
   - 50 clientes
   - 10 usuarios
   - 22 departamentos, 8 provincias, 35 distritos

---

## 🔧 Módulos del Sistema

| Módulo | Ruta | Permisos | Funcionalidades |
|--------|------|----------|----------------|
| **Dashboard** | `/Home` | Cualquiera | Estadísticas, gráficos |
| **Usuarios** | `/Usuarios` | Admin | CRUD, Activar/Desactivar |
| **Productos** | `/Productos` | Admin | CRUD, Gestión stock |
| **Clientes** | `/Clientes` | Cualquiera | CRUD |
| **Categorías** | `/Categorias` | Admin | CRUD |
| **Marcas** | `/Marcas` | Admin | CRUD |
| **Ventas** | `/Ventas` | Cualquiera | Ver, Detalle |
| **Carrito** | `/Carrito` | Cliente | Agregar, Eliminar |

---

## 🔐 Seguridad Implementada

- ✅ **CSRF Tokens** en todos los formularios POST
- ✅ **Hash SHA256** para contraseñas
- ✅ **SQL Parametrizado** (anti SQL Injection)
- ✅ **Validación de sesiones** por rol
- ✅ **Usuarios inactivos** no pueden hacer login

---

## 📁 Estructura del Proyecto

```
TiendaSanchezCalidad/
├── Controllers/          # 10 controladores MVC
├── Views/               # Vistas Razor (.cshtml)
│   ├── Usuarios/
│   ├── Productos/
│   ├── Clientes/
│   ├── Categorias/
│   ├── Marcas/
│   └── ...
├── App_Data/            # Scripts SQL
├── Scripts/             # JavaScript (Bootstrap, FontAwesome)
├── Content/             # CSS
└── Models/              # (Capas separadas)

CapaDatos/              # Acceso a BD
CapaNegocio/            # Lógica de negocio
CapaEntidad/            # Modelos/DTOs
```

---

## ✅ Funcionalidades Verificadas

### CRUD Completo en:
- ✅ Usuarios (con Activar/Desactivar)
- ✅ Productos
- ✅ Clientes
- ✅ Categorías
- ✅ Marcas

### Validaciones:
- ✅ Solo Admin puede gestionar Usuarios, Productos, Categorías, Marcas
- ✅ Vendedores pueden ver estadísticas
- ✅ Clientes solo acceden a su carrito

---

## 📝 Documentación Técnica

### Archivos Importantes

| Archivo | Descripción |
|---------|-------------|
| `CREDENCIALES_SISTEMA_ACTUALIZADO.md` | Todas las credenciales y hashes |
| `INFORME_VERIFICACION_COMPLETA_BD_EDITAR.md` | Análisis completo de BD y funcionalidades |
| `VERIFICACION_PRACTICA_COMPLETA.md` | Pruebas funcionales y checklist |
| `SOLUCION_ACTIVAR_DESACTIVAR_USUARIOS.md` | Implementación activar/desactivar |
| `SOLUCION_ERROR_POBLADO_BD.md` | Fix del script SQL |
| `INSTRUCCIONES_LEVANTAR_APP.md` | Guía completa para iniciar |
| `GUIA_GESTION_BD_MASIVA.md` | Gestión de datos masivos |
| `SQLQuery.sql` | Script de creación de BD |
| `POBLACION_MASIVA_BD.sql` | Script de población masiva |

---

## 🐛 Solución de Problemas

### El servidor no inicia
```powershell
# Verificar si hay otro proceso en puerto 8080
Get-NetTCPConnection -LocalPort 8080

# Matar proceso si existe
Stop-Process -Id [PID]
```

### Error de base de datos
```sql
-- Verificar conexión a BD
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION"

-- Verificar que DBCARRITO1 existe
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT name FROM sys.databases"
```

### Error de población masiva
1. Login como admin
2. Dashboard → Botón rojo **"Limpiar Base de Datos"**
3. Confirmar escribiendo **CONFIRMAR**
4. Luego usar **"Poblar Base de Datos"**

---

## 🎨 Características UI

- 🎨 **Bootstrap 5** con diseño moderno
- 📱 **Responsive** (móvil, tablet, desktop)
- 🎭 **FontAwesome** para iconos
- 📊 **Chart.js** para gráficos
- 🌈 **Gradientes** y animaciones CSS
- 🔔 **Alertas** con TempData

---

## 🔄 Arquitectura en 3 Capas

```
┌─────────────────┐
│   Controllers   │ ← Recibe requests, valida sesión
└────────┬────────┘
         │
┌────────▼────────┐
│  Capa Negocio   │ ← Lógica de negocio (CN_*)
└────────┬────────┘
         │
┌────────▼────────┐
│   Capa Datos    │ ← Acceso a BD (CD_*)
└────────┬────────┘
         │
┌────────▼────────┐
│   SQL Server    │ ← Base de datos
└─────────────────┘
```

---

## 📊 Estado del Sistema

**Última Verificación**: 2025  
**Estado**: ✅ **100% FUNCIONAL**

- ✅ 11 tablas de BD operativas
- ✅ 10 controladores funcionales
- ✅ 20+ vistas implementadas
- ✅ Seguridad CSRF + SHA256
- ✅ Población masiva de BD
- ✅ CRUD completo en 5 módulos
- ✅ Sistema de roles (Admin/Vendedor/Cliente)

---

## 🚀 Próximos Pasos

1. **Poblar la BD** con datos de prueba
2. **Explorar módulos** (Usuarios, Productos, etc.)
3. **Probar funcionalidades** CRUD
4. **Verificar seguridad** (acceso por roles)
5. **Revisar reportes** y gráficos

---

## 📞 Soporte

Para problemas o dudas, revisar los archivos de documentación en la raíz del proyecto:
- `INSTRUCCIONES_LEVANTAR_APP.md`
- `VERIFICACION_PRACTICA_COMPLETA.md`
- `INFORME_VERIFICACION_COMPLETA_BD_EDITAR.md`

---

**Desarrollado con .NET Framework 4.7.2 | ASP.NET MVC | SQL Server LocalDB**
