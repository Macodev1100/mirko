// ========================================
// SCRIPT DE PRUEBA DEL ACORDEÓN
// ========================================
// Copia y pega este código en la consola del navegador (F12)

console.log('%c🧪 INICIANDO PRUEBA DEL ACORDEÓN', 'background: #667eea; color: white; font-size: 16px; padding: 10px;');

// Test 1: Verificar Bootstrap
console.log('\n%c📦 TEST 1: Verificar Bootstrap', 'background: #4f46e5; color: white; padding: 5px;');
if (typeof bootstrap !== 'undefined') {
    console.log('✅ Bootstrap está cargado');
    console.log('   Versión:', bootstrap.Collapse ? 'Collapse disponible' : 'Collapse NO disponible');
} else {
    console.error('❌ Bootstrap NO está cargado!');
    console.log('   🔧 Solución: Verifica BundleConfig.cs y recarga la página con Ctrl+F5');
}

// Test 2: Verificar jQuery
console.log('\n%c💲 TEST 2: Verificar jQuery', 'background: #4f46e5; color: white; padding: 5px;');
if (typeof jQuery !== 'undefined') {
    console.log('✅ jQuery está cargado');
    console.log('   Versión:', jQuery.fn.jquery);
} else {
    console.error('❌ jQuery NO está cargado!');
}

// Test 3: Verificar botones de acordeón
console.log('\n%c🎯 TEST 3: Botones de Acordeón', 'background: #4f46e5; color: white; padding: 5px;');
const accordionButtons = document.querySelectorAll('[data-bs-toggle="collapse"]');
console.log(`   Encontrados: ${accordionButtons.length} botones`);
accordionButtons.forEach((btn, index) => {
    const target = btn.getAttribute('data-bs-target');
    const targetExists = document.querySelector(target) !== null;
    console.log(`   ${index + 1}. ${target} - ${targetExists ? '✅ Existe' : '❌ NO existe'}`);
});

// Test 4: Verificar elementos collapse
console.log('\n%c📂 TEST 4: Elementos Collapse', 'background: #4f46e5; color: white; padding: 5px;');
const collapseElements = document.querySelectorAll('.collapse');
console.log(`   Encontrados: ${collapseElements.length} elementos`);
collapseElements.forEach((el, index) => {
    const isShown = el.classList.contains('show');
    console.log(`   ${index + 1}. #${el.id} - ${isShown ? '🔽 Abierto' : '🔼 Cerrado'}`);
});

// Test 5: Probar apertura manual
console.log('\n%c🔧 TEST 5: Prueba Manual', 'background: #4f46e5; color: white; padding: 5px;');
if (typeof bootstrap !== 'undefined' && bootstrap.Collapse) {
    const testCollapse = document.querySelector('#collapseAdmin');
    if (testCollapse) {
        console.log('   Intentando abrir #collapseAdmin...');
        try {
            const bsCollapse = new bootstrap.Collapse(testCollapse, { toggle: false });
            bsCollapse.show();
            
            setTimeout(() => {
                const isOpen = testCollapse.classList.contains('show');
                if (isOpen) {
                    console.log('   ✅ Acordeón se abrió correctamente');
                    console.log('   🔄 Cerrando en 2 segundos...');
                    setTimeout(() => {
                        bsCollapse.hide();
                        console.log('   ✅ Acordeón cerrado');
                    }, 2000);
                } else {
                    console.error('   ❌ Acordeón NO se abrió');
                }
            }, 500);
        } catch (error) {
            console.error('   ❌ Error al abrir acordeón:', error);
        }
    } else {
        console.error('   ❌ #collapseAdmin no encontrado');
    }
} else {
    console.error('   ❌ No se puede probar sin Bootstrap Collapse');
}

// Test 6: Verificar eventos
console.log('\n%c📡 TEST 6: Eventos de Acordeón', 'background: #4f46e5; color: white; padding: 5px;');
collapseElements.forEach(el => {
    el.addEventListener('show.bs.collapse', function() {
        console.log(`   🔽 Evento: Abriendo #${this.id}`);
    });
    el.addEventListener('hide.bs.collapse', function() {
        console.log(`   🔼 Evento: Cerrando #${this.id}`);
    });
});
console.log('   ✅ Listeners de eventos configurados');
console.log('   💡 Ahora haz clic en un acordeón para ver los eventos');

// Test 7: Información del sistema
console.log('\n%c💻 TEST 7: Información del Sistema', 'background: #4f46e5; color: white; padding: 5px;');
console.log('   Navegador:', navigator.userAgent.split(' ').slice(-2).join(' '));
console.log('   Ruta actual:', window.location.pathname);
console.log('   Tamaño ventana:', `${window.innerWidth}x${window.innerHeight}`);

// Resumen final
console.log('\n%c📊 RESUMEN DE LA PRUEBA', 'background: #10b981; color: white; font-size: 14px; padding: 8px;');
const allPassed = 
    typeof bootstrap !== 'undefined' && 
    typeof jQuery !== 'undefined' && 
    accordionButtons.length > 0 && 
    collapseElements.length > 0;

if (allPassed) {
    console.log('%c✅ TODOS LOS TESTS PASARON', 'background: #10b981; color: white; font-weight: bold; padding: 5px;');
    console.log('El acordeón debería funcionar correctamente.');
    console.log('Si aún no funciona, revisa los mensajes arriba para detalles.');
} else {
    console.log('%c⚠️ ALGUNOS TESTS FALLARON', 'background: #f59e0b; color: white; font-weight: bold; padding: 5px;');
    console.log('Revisa los mensajes de error arriba y sigue las soluciones sugeridas.');
}

console.log('\n%c🎯 SIGUIENTE PASO', 'background: #667eea; color: white; font-size: 12px; padding: 5px;');
console.log('Haz clic en uno de los menús desplegables (Administración, Mantenimiento, Ventas)');
console.log('y observa los eventos que aparecen en la consola.');
