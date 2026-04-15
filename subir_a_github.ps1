# Script para subir proyecto a GitHub
# URL del repositorio: https://github.com/Macodev1100/mirko.git

Write-Host ""
Write-Host "╔════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║                                                        ║" -ForegroundColor Cyan
Write-Host "║         📤 SUBIENDO PROYECTO A GITHUB 📤              ║" -ForegroundColor Cyan
Write-Host "║              Tienda Sánchez - Sistema                  ║" -ForegroundColor Cyan
Write-Host "║                                                        ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Navegar a la carpeta del proyecto
cd C:\Users\mchav\Desktop\TiendaSanchezCalidad

# Configurar Git (necesario para el primer commit)
Write-Host "⚙️  Configurando Git..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" config --global user.name "Macodev1100"
& "C:\Program Files\Git\bin\git.exe" config --global user.email "macodev1100@users.noreply.github.com"

# Inicializar repositorio Git
Write-Host "📂 Inicializando repositorio Git..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" init

# Agregar todos los archivos
Write-Host "📝 Agregando archivos al staging area..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" add .

# Crear commit inicial
Write-Host "💾 Creando commit inicial..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" commit -m "Initial commit - Tienda Sánchez Sistema de Gestión"

# Configurar rama principal como 'main'
Write-Host "🌿 Configurando rama principal..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" branch -M main

# Agregar remote
Write-Host "🔗 Conectando con GitHub..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/Macodev1100/mirko.git

# Hacer push
Write-Host "🚀 Subiendo archivos a GitHub..." -ForegroundColor Yellow
& "C:\Program Files\Git\bin\git.exe" push -u origin main --force

Write-Host ""
Write-Host "✅ PROYECTO SUBIDO EXITOSAMENTE A GITHUB" -ForegroundColor Green -BackgroundColor Black
Write-Host ""
Write-Host "🌐 URL del repositorio: https://github.com/Macodev1100/mirko.git" -ForegroundColor White
Write-Host ""
