/*!
    * Start Bootstrap - SB Admin v7.0.7 (https://startbootstrap.com/template/sb-admin)
    * Copyright 2013-2023 Start Bootstrap
    * Licensed under MIT (https://github.com/StartBootstrap/startbootstrap-sb-admin/blob/master/LICENSE)
    */
    // 
// Scripts
// 

window.addEventListener('DOMContentLoaded', event => {

    const closeSidebarOnMobile = () => {
        if (window.innerWidth < 992) {
            document.body.classList.remove('sb-sidenav-toggled');
        }
    };

    const saveSidebarState = () => {
        try {
            localStorage.setItem('sb|sidebar-toggle', document.body.classList.contains('sb-sidenav-toggled'));
        } catch (e) {
        }
    };

    closeSidebarOnMobile();

    // Toggle the side navigation
    const sidebarToggle = document.body.querySelector('#sidebarToggle');
    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', event => {
            event.preventDefault();
            document.body.classList.toggle('sb-sidenav-toggled');
            saveSidebarState();
        });
    }

    document.querySelectorAll('#layoutSidenav_nav .nav-link').forEach(link => {
        link.addEventListener('click', () => {
            closeSidebarOnMobile();
        });
    });

    window.addEventListener('resize', closeSidebarOnMobile);

});
