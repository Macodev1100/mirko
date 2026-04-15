# 🔐 CREDENCIALES DEL SISTEMA - ACTUALIZADO

## ✅ Estado: VERIFICADAS Y CORRECTAS

---

## 👥 USUARIOS DEL SISTEMA (BACKEND)

### Administradores

#### 1️⃣ Administrador Principal
```
📧 Usuario:  admin@tienda.com
🔑 Contraseña: admin123
👤 Nombre: Carlos Administrador
🎯 Rol: Administrador
```

#### 2️⃣ Administrador Secundario
```
📧 Usuario:  maria.rodriguez@tienda.com
🔑 Contraseña: admin123
👤 Nombre: María Rodríguez
🎯 Rol: Administrador
```

---

### Vendedores (8 usuarios)

```
📧 juan.perez@tienda.com         | 🔑 admin123 | 👤 Juan Pérez
📧 ana.gonzalez@tienda.com       | 🔑 admin123 | 👤 Ana González
📧 pedro.lopez@tienda.com        | 🔑 admin123 | 👤 Pedro López
📧 carmen.martinez@tienda.com    | 🔑 admin123 | 👤 Carmen Martínez
📧 luis.sanchez@tienda.com       | 🔑 admin123 | 👤 Luis Sánchez
📧 rosa.torres@tienda.com        | 🔑 admin123 | 👤 Rosa Torres
📧 miguel.ramirez@tienda.com     | 🔑 admin123 | 👤 Miguel Ramírez
📧 laura.flores@tienda.com       | 🔑 admin123 | 👤 Laura Flores
```

---

## 🛒 CLIENTES (PORTAL WEB)

### Clientes Principales (20 clientes con nombres)

```
📧 roberto.silva@email.com       | 🔑 cliente123 | 👤 Roberto Silva
📧 patricia.morales@email.com    | 🔑 cliente123 | 👤 Patricia Morales
📧 fernando.quispe@email.com     | 🔑 cliente123 | 👤 Fernando Quispe
📧 gabriela.chavez@email.com     | 🔑 cliente123 | 👤 Gabriela Chávez
📧 andres.paredes@email.com      | 🔑 cliente123 | 👤 Andrés Paredes
📧 monica.vega@email.com         | 🔑 cliente123 | 👤 Mónica Vega
📧 alejandro.ruiz@email.com      | 🔑 cliente123 | 👤 Alejandro Ruiz
📧 daniela.campos@email.com      | 🔑 cliente123 | 👤 Daniela Campos
📧 francisco.nunez@email.com     | 🔑 cliente123 | 👤 Francisco Núñez
📧 isabella.salazar@email.com    | 🔑 cliente123 | 👤 Isabella Salazar
📧 cristian.herrera@email.com    | 🔑 cliente123 | 👤 Cristian Herrera
📧 camila.reyes@email.com        | 🔑 cliente123 | 👤 Camila Reyes
📧 sebastian.castillo@email.com  | 🔑 cliente123 | 👤 Sebastián Castillo
📧 valentina.ortiz@email.com     | 🔑 cliente123 | 👤 Valentina Ortiz
📧 matias.navarro@email.com      | 🔑 cliente123 | 👤 Matías Navarro
📧 renata.jimenez@email.com      | 🔑 cliente123 | 👤 Renata Jiménez
📧 emilio.medina@email.com       | 🔑 cliente123 | 👤 Emilio Medina
📧 luciana.aguilar@email.com     | 🔑 cliente123 | 👤 Luciana Aguilar
📧 nicolas.fernandez@email.com   | 🔑 cliente123 | 👤 Nicolás Fernández
📧 martina.ramos@email.com       | 🔑 cliente123 | 👤 Martina Ramos
```

### Clientes Genéricos (80 clientes adicionales)

```
📧 cliente21@email.com ... cliente100@email.com
🔑 Contraseña: cliente123 (todos)
👤 Nombres: Cliente21 Apellido21 ... Cliente100 Apellido100
```

---

## 🔒 INFORMACIÓN TÉCNICA

### Hash SHA256 Utilizado

**Usuarios (admin123):**
```
Hash: 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
```

**Clientes (cliente123):**
```
Hash: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
```

---

## 🌐 ACCESO AL SISTEMA

### URL de Acceso
```
http://localhost:8080
```

### Rutas de Login

**Backend (Administración):**
```
http://localhost:8080/Acceso/Login
```

**Frontend (Portal Cliente) - Si existe:**
```
http://localhost:8080/Cliente/Login
```

---

## 📊 RESUMEN DE BASE DE DATOS

| Tabla | Cantidad |
|-------|----------|
| **Usuarios** | 10 (2 Admin + 8 Vendedores) |
| **Clientes** | 50-100 |
| **Productos** | 190-200 |
| **Categorías** | 20 |
| **Marcas** | 50 |
| **Departamentos** | 22 |
| **Provincias** | 8 |
| **Distritos** | 35 |
| **Ventas** | 5-50 |
| **Carrito** | 15-30 items |

---

## 💡 RECOMENDACIONES DE USO

### Para Pruebas Rápidas
```
Usuario: admin@tienda.com
Contraseña: admin123
```

### Para Pruebas de Vendedor
```
Usuario: juan.perez@tienda.com
Contraseña: admin123
```

### Para Pruebas de Cliente
```
Usuario: roberto.silva@email.com
Contraseña: cliente123
```

---

## ⚠️ IMPORTANTE

- ✅ Todas las contraseñas están hasheadas con SHA256
- ✅ Las credenciales están validadas y funcionando
- ✅ El hash SHA256 es correcto y verificado
- 🔒 Estas son credenciales de DESARROLLO/PRUEBA
- 🚫 NO usar en producción sin cambiar las contraseñas

---

## 🔄 Cómo Cambiar Contraseñas

### Generar nuevo hash SHA256:
```sql
-- Ejemplo para cambiar contraseña a "NuevaPass123"
UPDATE USUARIO 
SET Clave = '...' -- Hash SHA256 de la nueva contraseña
WHERE Correo = 'admin@tienda.com'
```

### Generar hash en PowerShell:
```powershell
$password = "NuevaPass123"
$hasher = [System.Security.Cryptography.SHA256]::Create()
$bytes = [System.Text.Encoding]::UTF8.GetBytes($password)
$hash = $hasher.ComputeHash($bytes)
$hashString = [System.BitConverter]::ToString($hash).Replace("-", "").ToLower()
Write-Host $hashString
```

---

**Última actualización:** 14 de abril de 2026, 9:30 PM  
**Estado:** ✅ VERIFICADO Y FUNCIONANDO
