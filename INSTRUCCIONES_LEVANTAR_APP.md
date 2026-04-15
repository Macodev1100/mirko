# 🚀 INSTRUCCIONES PARA LEVANTAR LA APLICACIÓN

## ✅ TODO ESTÁ LISTO

- ✅ Base de datos: **DBCARRITO1** creada y poblada
- ✅ Visual Studio: Abierto con la solución
- ✅ Compilación: Exitosa sin errores
- ✅ Configuración: Web.config apuntando a la BD correcta

---

## 🎯 PASOS PARA EJECUTAR

### **Opción 1: Presionar F5 (RECOMENDADO)**

1. En Visual Studio, presiona la tecla **F5**
2. O presiona **Ctrl + F5** (ejecutar sin depuración)

### **Opción 2: Usar el Botón de Play**

1. En la barra de herramientas superior de Visual Studio
2. Busca el botón verde **▶ IIS Express** o **▶ Google Chrome**
3. Haz clic en él

### **Opción 3: Desde el Menú**

1. Menú **Depurar** → **Iniciar depuración** (F5)
2. O **Depurar** → **Iniciar sin depurar** (Ctrl + F5)

---

## 🌐 QUÉ ESPERAR

1. **Se compilará el proyecto** (unos segundos)
2. **Se abrirá tu navegador** automáticamente
3. **Verás la página de Login** en: `https://localhost:44300` (o similar)

---

## 🔑 CREDENCIALES PARA PROBAR

### **👨‍💼 Administrador**
```
Correo: admin@tienda.com
Clave: admin123
```

### **🛒 Vendedor**
```
Correo: vendedor@tienda.com
Clave: vendedor123
```

### **👤 Cliente**
```
Correo: cliente@tienda.com
Clave: cliente123
```

---

## 📊 FUNCIONALIDADES DISPONIBLES

### Como **Administrador** puedes:
- ✅ Ver Dashboard con estadísticas
- ✅ Administrar Usuarios
- ✅ Administrar Clientes
- ✅ Administrar Categorías
- ✅ Administrar Marcas
- ✅ Administrar Productos
- ✅ Gestionar Carrito
- ✅ Ver Ventas

### Como **Vendedor** puedes:
- ✅ Ver Dashboard
- ✅ Administrar Clientes
- ✅ Gestionar Carrito
- ✅ Ver Ventas

---

## ⚠️ PROBLEMAS COMUNES

### **Error de conexión a BD**
```
Solución: Ejecuta este comando en PowerShell:
sqllocaldb start MSSQLLocalDB
```

### **Error "Puerto ya en uso"**
```
Solución: 
1. Cierra otras instancias de Visual Studio
2. O cambia el puerto en Propiedades del proyecto → Web
```

### **Error "No se puede encontrar la BD"**
```
Solución: Ejecuta en PowerShell:
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "SQLQuery.sql"
```

---

## 🎉 ¡LISTO PARA USAR!

**AHORA PRESIONA F5 EN VISUAL STUDIO** 

La aplicación se abrirá en tu navegador predeterminado.

---

## 📝 NOTAS IMPORTANTES

- La aplicación usa **LocalDB** de SQL Server
- Asegúrate de tener permisos de administrador si hay problemas
- El primer inicio puede tardar un poco más (compilación inicial)
- Si ves errores de certificado SSL, acepta el certificado de desarrollo

---

## 🔧 VERIFICACIÓN RÁPIDA

Si quieres verificar que todo está OK antes de ejecutar:

```powershell
# Verificar que LocalDB está corriendo
sqllocaldb info MSSQLLocalDB

# Verificar que la BD existe
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT name FROM sys.databases WHERE name = 'DBCARRITO1'"
```

---

**¡Presiona F5 y disfruta de tu aplicación!** 🎊
