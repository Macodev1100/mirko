/* ========================================
   TIENDA SÁNCHEZ - JAVASCRIPT PERSONALIZADO
   ======================================== */

// === UTILIDADES GLOBALES ===

// Formatear moneda
function formatCurrency(amount) {
    return 'S/ ' + parseFloat(amount).toFixed(2).replace(/\d(?=(\d{3})+\.)/g, '$&,');
}

// Formatear fecha
function formatDate(date) {
    const d = new Date(date);
    const day = String(d.getDate()).padStart(2, '0');
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const year = d.getFullYear();
    return `${day}/${month}/${year}`;
}

// Mostrar notificación toast
function showToast(message, type = 'success') {
    const toastHTML = `
        <div class="toast align-items-center text-white bg-${type} border-0 animate-fadeIn" role="alert" style="position: fixed; top: 20px; right: 20px; z-index: 9999;">
            <div class="d-flex">
                <div class="toast-body">
                    <i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-circle'} me-2"></i>
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>
    `;
    
    document.body.insertAdjacentHTML('beforeend', toastHTML);
    const toastElement = document.querySelector('.toast:last-child');
    const toast = new bootstrap.Toast(toastElement, { delay: 3000 });
    toast.show();
    
    toastElement.addEventListener('hidden.bs.toast', function () {
        toastElement.remove();
    });
}

// Confirmar acción
function confirmAction(message, callback) {
    if (confirm(message)) {
        callback();
    }
}

// === BÚSQUEDA EN TABLAS ===
function initTableSearch(inputId, tableId) {
    const input = document.getElementById(inputId);
    if (!input) return;

    input.addEventListener('keyup', function() {
        const searchTerm = this.value.toLowerCase();
        const table = document.getElementById(tableId);
        const rows = table.querySelectorAll('tbody tr');

        rows.forEach(row => {
            const text = row.textContent.toLowerCase();
            row.style.display = text.includes(searchTerm) ? '' : 'none';
        });
    });
}

// === VALIDACIÓN DE FORMULARIOS ===
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (!form) return true;

    const inputs = form.querySelectorAll('input[required], select[required], textarea[required]');
    let isValid = true;

    inputs.forEach(input => {
        if (!input.value.trim()) {
            input.classList.add('is-invalid');
            isValid = false;
        } else {
            input.classList.remove('is-invalid');
        }
    });

    return isValid;
}

// === LOADING SPINNER ===
function showLoading() {
    const loadingHTML = `
        <div id="globalLoading" class="position-fixed top-0 start-0 w-100 h-100 d-flex justify-content-center align-items-center" style="background: rgba(0,0,0,0.5); z-index: 9999;">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;" role="status">
                <span class="visually-hidden">Cargando...</span>
            </div>
        </div>
    `;
    document.body.insertAdjacentHTML('beforeend', loadingHTML);
}

function hideLoading() {
    const loading = document.getElementById('globalLoading');
    if (loading) {
        loading.remove();
    }
}

// === TOOLTIPS Y POPOVERS ===
document.addEventListener('DOMContentLoaded', function() {
    // Inicializar tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Inicializar popovers
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    var popoverList = popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });

    // Auto-hide alerts
    setTimeout(function() {
        const alerts = document.querySelectorAll('.alert');
        alerts.forEach(alert => {
            const bsAlert = new bootstrap.Alert(alert);
            setTimeout(() => {
                bsAlert.close();
            }, 5000);
        });
    }, 100);
});

// === SIDEBAR TOGGLE Y ACCORDION MEJORADO ===
document.addEventListener('DOMContentLoaded', function() {
    console.log('🚀 Inicializando sidebar...');

    // 1. Toggle del sidebar principal
    const sidebarToggle = document.getElementById('sidebarToggle');
    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', function(e) {
            e.preventDefault();
            document.body.classList.toggle('sb-sidenav-toggled');
            localStorage.setItem('sb|sidebar-toggle', document.body.classList.contains('sb-sidenav-toggled'));
            console.log('✅ Sidebar toggled');
        });

        // Restaurar estado del sidebar
        if (localStorage.getItem('sb|sidebar-toggle') === 'true') {
            document.body.classList.add('sb-sidenav-toggled');
        }
    }

    // 2. Verificar que Bootstrap esté cargado
    if (typeof bootstrap === 'undefined') {
        console.error('❌ Bootstrap no está cargado! Verifique BundleConfig.cs');
        return;
    }

    // 3. Configurar acordeones con Bootstrap 5
    const accordionButtons = document.querySelectorAll('.accordion-button-custom');
    console.log('🎯 Botones de acordeón encontrados:', accordionButtons.length);

    accordionButtons.forEach(button => {
        const targetId = button.getAttribute('data-bs-target');
        const targetElement = document.querySelector(targetId);

        if (targetElement) {
            // Eventos nativos de Bootstrap 5 Collapse
            targetElement.addEventListener('show.bs.collapse', function () {
                console.log('📂 Abriendo:', targetId);
                button.classList.remove('collapsed');
                button.setAttribute('aria-expanded', 'true');
            });

            targetElement.addEventListener('hide.bs.collapse', function () {
                console.log('📁 Cerrando:', targetId);
                button.classList.add('collapsed');
                button.setAttribute('aria-expanded', 'false');
            });
        }
    });

    // 4. Abrir automáticamente el acordeón que contiene la página actual
    setTimeout(function() {
        const currentPath = window.location.pathname.toLowerCase();
        console.log('📍 Ruta actual:', currentPath);

        // Buscar enlaces activos en menús anidados
        const activeLinks = document.querySelectorAll('.sb-sidenav-menu-nested .nav-link.active');

        activeLinks.forEach(link => {
            const collapseParent = link.closest('.collapse');
            if (collapseParent) {
                console.log('✨ Abriendo menú con enlace activo:', collapseParent.id);

                // Usar Bootstrap Collapse API
                const bsCollapse = new bootstrap.Collapse(collapseParent, {
                    toggle: false
                });
                bsCollapse.show();

                // Actualizar el botón
                const toggleButton = document.querySelector(`[data-bs-target="#${collapseParent.id}"]`);
                if (toggleButton) {
                    toggleButton.classList.remove('collapsed');
                    toggleButton.setAttribute('aria-expanded', 'true');
                }
            }
        });

        // Fallback: buscar por URL si no hay enlace marcado como active
        if (activeLinks.length === 0) {
            const allNestedLinks = document.querySelectorAll('.sb-sidenav-menu-nested .nav-link');
            allNestedLinks.forEach(link => {
                const linkHref = link.getAttribute('href');
                if (linkHref && currentPath.includes(linkHref.toLowerCase())) {
                    console.log('🔗 Enlace coincidente encontrado:', linkHref);
                    link.classList.add('active');

                    const collapseParent = link.closest('.collapse');
                    if (collapseParent) {
                        const bsCollapse = new bootstrap.Collapse(collapseParent, {
                            toggle: false
                        });
                        bsCollapse.show();

                        const toggleButton = document.querySelector(`[data-bs-target="#${collapseParent.id}"]`);
                        if (toggleButton) {
                            toggleButton.classList.remove('collapsed');
                            toggleButton.setAttribute('aria-expanded', 'true');
                        }
                    }
                }
            });
        }
    }, 100);

    console.log('✅ Sidebar y acordeones inicializados correctamente');
});

// === CONFIRMACIÓN DE ELIMINACIÓN ===
document.addEventListener('DOMContentLoaded', function() {
    const deleteForms = document.querySelectorAll('form[action*="Eliminar"]');
    deleteForms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!confirm('¿Está seguro de que desea eliminar este registro?')) {
                e.preventDefault();
            }
        });
    });
});

// === NÚMEROS ANIMADOS ===
function animateValue(element, start, end, duration) {
    let startTimestamp = null;
    const step = (timestamp) => {
        if (!startTimestamp) startTimestamp = timestamp;
        const progress = Math.min((timestamp - startTimestamp) / duration, 1);
        element.textContent = Math.floor(progress * (end - start) + start);
        if (progress < 1) {
            window.requestAnimationFrame(step);
        }
    };
    window.requestAnimationFrame(step);
}

// Animar números en el dashboard
document.addEventListener('DOMContentLoaded', function() {
    const statValues = document.querySelectorAll('.stat-value');
    statValues.forEach(stat => {
        const value = parseInt(stat.textContent) || 0;
        if (value > 0) {
            animateValue(stat, 0, value, 1000);
        }
    });
});

// === COPIAR AL PORTAPAPELES ===
function copyToClipboard(text) {
    navigator.clipboard.writeText(text).then(() => {
        showToast('Copiado al portapapeles', 'success');
    }).catch(() => {
        showToast('Error al copiar', 'danger');
    });
}

// === IMPRIMIR ===
function printElement(elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;

    const printWindow = window.open('', '', 'height=600,width=800');
    printWindow.document.write('<html><head><title>Imprimir</title>');
    printWindow.document.write('<link rel="stylesheet" href="/Content/bootstrap.min.css">');
    printWindow.document.write('</head><body>');
    printWindow.document.write(element.innerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    printWindow.print();
}

// === EXPORTAR A EXCEL (básico) ===
function exportTableToExcel(tableId, filename = 'export.xls') {
    const table = document.getElementById(tableId);
    if (!table) return;

    const html = table.outerHTML;
    const url = 'data:application/vnd.ms-excel,' + encodeURIComponent(html);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
}

// === SCROLL TO TOP ===
document.addEventListener('DOMContentLoaded', function() {
    // Crear botón scroll to top
    const scrollBtn = document.createElement('button');
    scrollBtn.innerHTML = '<i class="fas fa-arrow-up"></i>';
    scrollBtn.className = 'btn btn-primary position-fixed';
    scrollBtn.style.cssText = 'bottom: 20px; right: 20px; z-index: 1000; display: none; border-radius: 50%; width: 50px; height: 50px;';
    scrollBtn.onclick = () => window.scrollTo({ top: 0, behavior: 'smooth' });
    document.body.appendChild(scrollBtn);

    // Mostrar/ocultar botón
    window.addEventListener('scroll', () => {
        scrollBtn.style.display = window.pageYOffset > 300 ? 'block' : 'none';
    });
});

// === DARK MODE (opcional) ===
function toggleDarkMode() {
    document.body.classList.toggle('dark-mode');
    localStorage.setItem('darkMode', document.body.classList.contains('dark-mode'));
}

// === VALIDACIÓN DE EMAIL ===
function isValidEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

// === FORMATEAR NÚMERO DE TELÉFONO ===
function formatPhone(phone) {
    const cleaned = ('' + phone).replace(/\D/g, '');
    const match = cleaned.match(/^(\d{3})(\d{3})(\d{3})$/);
    if (match) {
        return match[1] + '-' + match[2] + '-' + match[3];
    }
    return phone;
}

// === DEBOUNCE ===
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

// === CONSOLE LOG CON ESTILO ===
console.log('%c🏪 Comercial Sánchez - Sistema cargado correctamente', 'color: #667eea; font-size: 16px; font-weight: bold;');
