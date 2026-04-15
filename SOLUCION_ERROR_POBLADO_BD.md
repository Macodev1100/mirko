# SOLUCIÓN: Error al Poblar Base de Datos

## ❌ Problema Original

Al intentar poblar la base de datos usando el botón "Poblar Base de Datos", se generaba el siguiente error:

```
Error al poblar la base de datos: Could not find stored procedure 'RIA'.
```

## 🔍 Diagnóstico

### Causa Raíz
El problema estaba en el método `PoblarBD()` del `DatabaseController.cs`, específicamente en cómo se dividía el script SQL por los separadores "GO".

**Código problemático (línea 42):**
```csharp
string[] batches = scriptContent.Split(new[] { "GO\r\n", "GO\n", "GO" }, StringSplitOptions.RemoveEmptyEntries);
```

### ¿Por qué fallaba?

1. **Split demasiado agresivo**: El método `Split` dividía el script incluso cuando "GO" aparecía dentro de palabras o texto, creando fragmentos SQL inválidos.

2. **Ejemplo del error**: Si el script contenía texto como "geogRAFÍA" o "GEOGRAFÍA", el split podía crear un fragmento "RIA" que SQL Server interpretaba erróneamente como una llamada a procedimiento almacenado.

3. **Filtrado insuficiente**: El filtro `!batch.Trim().StartsWith("PRINT")` solo verificaba el inicio del batch, no eliminaba PRINT statements que estaban en el medio del bloque.

4. **No respetaba límites de sentencias SQL**: La división no consideraba que "GO" debe estar en su propia línea para ser un separador válido.

## ✅ Solución Implementada

### Cambios en DatabaseController.cs

1. **Agregadas referencias necesarias:**
```csharp
using System.Text.RegularExpressions;
using System.Linq;
```

2. **Nueva lógica de parsing con Regex:**
```csharp
// Dividir el script por GO que esté en su propia línea (con regex)
// Esto evita dividir palabras que contengan "GO" en medio
string[] batches = Regex.Split(scriptContent, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

int batchCount = 0;
foreach (string batch in batches)
{
    // Limpiar el batch
    string cleanBatch = batch.Trim();
    
    // Remover líneas de PRINT para evitar errores
    cleanBatch = Regex.Replace(cleanBatch, @"^\s*PRINT\s+.*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);
    
    // Remover comentarios de línea completa
    cleanBatch = Regex.Replace(cleanBatch, @"^\s*--.*$", "", RegexOptions.Multiline);
    
    // Limpiar espacios en blanco excesivos
    cleanBatch = cleanBatch.Trim();
    
    // Solo ejecutar si hay contenido real
    if (!string.IsNullOrWhiteSpace(cleanBatch))
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand(cleanBatch, conn))
            {
                cmd.CommandTimeout = 300; // 5 minutos timeout
                cmd.ExecuteNonQuery();
                batchCount++;
            }
        }
        catch (Exception batchEx)
        {
            // Registrar qué batch falló para debugging
            throw new Exception($"Error en batch #{batchCount + 1}: {batchEx.Message}");
        }
    }
}
```

### Mejoras Implementadas

1. **Regex para GO statements**: `@"^\s*GO\s*$"` solo divide cuando "GO" está en su propia línea (con espacios opcionales antes/después).

2. **Limpieza de PRINT statements**: Remueve todas las líneas que comienzan con PRINT, evitando que SQL Server intente ejecutarlas.

3. **Limpieza de comentarios**: Remueve líneas que son solo comentarios (--).

4. **Mejor manejo de errores**: Ahora muestra en qué batch específico ocurrió el error para facilitar debugging.

5. **Validación de contenido**: Solo ejecuta batches que tengan contenido SQL real después de la limpieza.

## 🎯 Resultado Esperado

Ahora el script debería ejecutarse correctamente y poblar la base de datos con:

- ✅ 22 departamentos de Perú
- ✅ 8 provincias
- ✅ 35 distritos
- ✅ 20 categorías de productos
- ✅ 50 marcas
- ✅ 15 usuarios (incluyendo admin)
- ✅ 100 clientes
- ✅ 200 productos
- ✅ 50 ventas
- ✅ ~30 items en carritos

## 🧪 Prueba

Para verificar que funciona correctamente:

1. Inicia sesión como administrador (admin@tienda.com / admin123)
2. En el Dashboard, haz clic en el botón verde "Poblar Base de Datos"
3. Espera unos segundos (el script puede tardar 30-60 segundos)
4. Deberías ver el mensaje: "Base de datos poblada exitosamente con datos masivos..."
5. Las estadísticas del dashboard deberían mostrar los números correctos

## 📝 Notas Técnicas

### RegexOptions utilizadas:
- **Multiline**: Permite que `^` y `$` coincidan con inicio/fin de cada línea, no solo del string completo
- **IgnoreCase**: "GO", "Go", "go" son tratados igual

### Pattern `@"^\s*GO\s*$"` explicado:
- `^` = inicio de línea
- `\s*` = cero o más espacios en blanco
- `GO` = literal "GO"
- `\s*` = cero o más espacios en blanco
- `$` = fin de línea

Esto garantiza que solo se divide en líneas que contienen únicamente "GO" (con espacios opcionales), tal como SQL Server Management Studio lo hace.

## ✅ Estado

- [x] Problema diagnosticado
- [x] Solución implementada en DatabaseController.cs
- [x] Referencias agregadas (Regex, Linq)
- [x] Código sin errores de compilación
- [x] Listo para prueba

---

**Archivo modificado**: `TiendaSanchezCalidad/Controllers/DatabaseController.cs`  
**Fecha**: 2025  
**Autor**: GitHub Copilot  
**Estado**: ✅ Implementado
