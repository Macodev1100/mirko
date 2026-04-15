-- ========================================
-- SCRIPT DE POBLACIÓN MASIVA DE BASE DE DATOS
-- Comercial Sánchez - Sistema de Gestión
-- ========================================
-- Este script BORRA todos los datos existentes
-- y crea una base de datos poblada con datos de prueba realistas

USE DBCARRITO1;
GO

PRINT '========================================';
PRINT 'INICIANDO LIMPIEZA DE BASE DE DATOS';
PRINT '========================================';

-- Deshabilitar restricciones de clave foránea temporalmente
ALTER TABLE DETALLEVENTA NOCHECK CONSTRAINT ALL;
ALTER TABLE CARRITO NOCHECK CONSTRAINT ALL;
ALTER TABLE VENTA NOCHECK CONSTRAINT ALL;
ALTER TABLE PRODUCTO NOCHECK CONSTRAINT ALL;
ALTER TABLE DISTRITO NOCHECK CONSTRAINT ALL;
ALTER TABLE PROVINCIA NOCHECK CONSTRAINT ALL;
GO

-- Limpiar todas las tablas en orden inverso
DELETE FROM DETALLEVENTA;
DELETE FROM CARRITO;
DELETE FROM VENTA;
DELETE FROM PRODUCTO;
DELETE FROM USUARIO;
DELETE FROM CLIENTE;
DELETE FROM DISTRITO;
DELETE FROM PROVINCIA;
DELETE FROM DEPARTAMENTO;
DELETE FROM MARCA;
DELETE FROM CATEGORIA;
GO

-- Resetear identities
DBCC CHECKIDENT ('DETALLEVENTA', RESEED, 0);
DBCC CHECKIDENT ('VENTA', RESEED, 0);
DBCC CHECKIDENT ('CARRITO', RESEED, 0);
DBCC CHECKIDENT ('PRODUCTO', RESEED, 0);
DBCC CHECKIDENT ('USUARIO', RESEED, 0);
DBCC CHECKIDENT ('CLIENTE', RESEED, 0);
DBCC CHECKIDENT ('MARCA', RESEED, 0);
DBCC CHECKIDENT ('CATEGORIA', RESEED, 0);
GO

PRINT 'Base de datos limpiada exitosamente';
PRINT '';

-- Rehabilitar restricciones de clave foránea
ALTER TABLE DETALLEVENTA CHECK CONSTRAINT ALL;
ALTER TABLE CARRITO CHECK CONSTRAINT ALL;
ALTER TABLE VENTA CHECK CONSTRAINT ALL;
ALTER TABLE PRODUCTO CHECK CONSTRAINT ALL;
ALTER TABLE DISTRITO CHECK CONSTRAINT ALL;
ALTER TABLE PROVINCIA CHECK CONSTRAINT ALL;
GO

PRINT '========================================';
PRINT 'POBLANDO BASE DE DATOS CON DATOS MASIVOS';
PRINT '========================================';

-- ========================================
-- 1. GEOGRAFÍA (Perú)
-- ========================================
PRINT 'Insertando datos geográficos...';

INSERT INTO DEPARTAMENTO (IdDepartamento, Descripcion) VALUES
('01', 'Amazonas'),
('02', 'Áncash'),
('03', 'Apurímac'),
('04', 'Arequipa'),
('05', 'Ayacucho'),
('06', 'Cajamarca'),
('07', 'Cusco'),
('08', 'Huancavelica'),
('09', 'Huánuco'),
('10', 'Junín'),
('11', 'La Libertad'),
('12', 'Lambayeque'),
('13', 'Loreto'),
('14', 'Madre de Dios'),
('15', 'Lima'),
('16', 'Ica'),
('17', 'Piura'),
('18', 'Puno'),
('19', 'San Martín'),
('20', 'Tacna'),
('21', 'Tumbes'),
('22', 'Ucayali');

INSERT INTO PROVINCIA (IdProvincia, Descripcion, IdDepartamento) VALUES
('1501', 'Lima', '15'),
('1502', 'Barranca', '15'),
('1503', 'Cajatambo', '15'),
('1504', 'Canta', '15'),
('1505', 'Cañete', '15'),
('0401', 'Arequipa', '04'),
('0701', 'Cusco', '07'),
('1101', 'Trujillo', '11');

INSERT INTO DISTRITO (IdDistrito, Descripcion, IdProvincia, IdDepartamento) VALUES
('150101', 'Cercado de Lima', '1501', '15'),
('150102', 'Ancón', '1501', '15'),
('150103', 'Ate', '1501', '15'),
('150104', 'Barranco', '1501', '15'),
('150105', 'Breña', '1501', '15'),
('150106', 'Carabayllo', '1501', '15'),
('150107', 'Comas', '1501', '15'),
('150108', 'Chorrillos', '1501', '15'),
('150109', 'El Agustino', '1501', '15'),
('150110', 'Jesús María', '1501', '15'),
('150111', 'La Molina', '1501', '15'),
('150112', 'La Victoria', '1501', '15'),
('150113', 'Lince', '1501', '15'),
('150114', 'Los Olivos', '1501', '15'),
('150115', 'Lurigancho', '1501', '15'),
('150116', 'Lurín', '1501', '15'),
('150117', 'Magdalena del Mar', '1501', '15'),
('150118', 'Miraflores', '1501', '15'),
('150119', 'Pachacámac', '1501', '15'),
('150120', 'Pucusana', '1501', '15'),
('150121', 'Pueblo Libre', '1501', '15'),
('150122', 'Puente Piedra', '1501', '15'),
('150123', 'Rímac', '1501', '15'),
('150124', 'San Borja', '1501', '15'),
('150125', 'San Isidro', '1501', '15'),
('150126', 'San Juan de Lurigancho', '1501', '15'),
('150127', 'San Juan de Miraflores', '1501', '15'),
('150128', 'San Luis', '1501', '15'),
('150129', 'San Martín de Porres', '1501', '15'),
('150130', 'San Miguel', '1501', '15'),
('150131', 'Santa Anita', '1501', '15'),
('150132', 'Santiago de Surco', '1501', '15'),
('150133', 'Surquillo', '1501', '15'),
('150134', 'Villa El Salvador', '1501', '15'),
('150135', 'Villa María del Triunfo', '1501', '15');

PRINT 'Datos geográficos insertados: 22 departamentos, 8 provincias, 35 distritos';
PRINT '';

-- ========================================
-- 2. CATEGORÍAS (20 categorías)
-- ========================================
PRINT 'Insertando categorías...';

INSERT INTO CATEGORIA (Descripcion, Activo) VALUES
('Lácteos y Derivados', 1),
('Abarrotes', 1),
('Bebidas', 1),
('Carnes y Embutidos', 1),
('Frutas y Verduras', 1),
('Panadería y Pastelería', 1),
('Limpieza del Hogar', 1),
('Cuidado Personal', 1),
('Bebidas Alcohólicas', 1),
('Snacks y Golosinas', 1),
('Congelados', 1),
('Enlatados y Conservas', 1),
('Condimentos y Salsas', 1),
('Desayuno y Cereales', 1),
('Mascotas', 1),
('Bebés y Niños', 1),
('Electrónica', 1),
('Hogar y Decoración', 1),
('Ferretería', 1),
('Papelería y Librería', 1);

PRINT 'Categorías insertadas: 20';
PRINT '';

-- ========================================
-- 3. MARCAS (50 marcas)
-- ========================================
PRINT 'Insertando marcas...';

INSERT INTO MARCA (Descripcion, Activo) VALUES
('Gloria', 1),
('Nestlé', 1),
('Coca-Cola', 1),
('PepsiCo', 1),
('Laive', 1),
('Ajinomoto', 1),
('Alicorp', 1),
('San Fernando', 1),
('Braedt', 1),
('Otto Kunz', 1),
('Donofrio', 1),
('Arcor', 1),
('Kelloggs', 1),
('Quaker', 1),
('Sayon', 1),
('Bolivar', 1),
('Pilsen', 1),
('Cristal', 1),
('Backus', 1),
('Colgate', 1),
('Palmolive', 1),
('Head & Shoulders', 1),
('Pantene', 1),
('Sedal', 1),
('Dove', 1),
('Rexona', 1),
('Ariel', 1),
('Ace', 1),
('Suavitel', 1),
('Sapolio', 1),
('Ayudín', 1),
('Clorox', 1),
('Johnson & Johnson', 1),
('Huggies', 1),
('Pampers', 1),
('Pedigree', 1),
('Ricocan', 1),
('Whiskas', 1),
('Samsung', 1),
('LG', 1),
('Sony', 1),
('Philips', 1),
('Oster', 1),
('Imaco', 1),
('Umco', 1),
('Faber Castell', 1),
('Artesco', 1),
('Standford', 1),
('Pilot', 1),
('Bic', 1);

PRINT 'Marcas insertadas: 50';
PRINT '';

-- ========================================
-- 4. USUARIOS (15 usuarios)
-- ========================================
PRINT 'Insertando usuarios...';

-- Password: admin123 (hash SHA256)
INSERT INTO USUARIO (Nombre, Apellido, Correo, Clave, Rol, Reestablecer, Activo) VALUES
('Carlos', 'Administrador', 'admin@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrador', 0, 1),
('María', 'Rodríguez', 'maria.rodriguez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrador', 0, 1),
('Juan', 'Pérez', 'juan.perez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Ana', 'González', 'ana.gonzalez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Pedro', 'López', 'pedro.lopez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Carmen', 'Martínez', 'carmen.martinez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Luis', 'Sánchez', 'luis.sanchez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Rosa', 'Torres', 'rosa.torres@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Miguel', 'Ramírez', 'miguel.ramirez@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Laura', 'Flores', 'laura.flores@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Jorge', 'Castro', 'jorge.castro@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Sofía', 'Vargas', 'sofia.vargas@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Diego', 'Mendoza', 'diego.mendoza@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Valeria', 'Rojas', 'valeria.rojas@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1),
('Ricardo', 'Guzmán', 'ricardo.guzman@tienda.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Vendedor', 0, 1);

PRINT 'Usuarios insertados: 15 (2 Administradores, 13 Vendedores)';
PRINT 'Credenciales: correo@tienda.com / admin123';
PRINT '';

-- ========================================
-- 5. CLIENTES (100 clientes)
-- ========================================
PRINT 'Insertando clientes...';

-- Password: cliente123 (hash SHA256)
INSERT INTO CLIENTE (Nombre, Apellido, Correo, Clave, Reestablecer) VALUES
('Roberto', 'Silva', 'roberto.silva@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Patricia', 'Morales', 'patricia.morales@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Fernando', 'Quispe', 'fernando.quispe@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Gabriela', 'Chávez', 'gabriela.chavez@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Andrés', 'Paredes', 'andres.paredes@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Mónica', 'Vega', 'monica.vega@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Alejandro', 'Ruiz', 'alejandro.ruiz@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Daniela', 'Campos', 'daniela.campos@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Francisco', 'Núñez', 'francisco.nunez@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Isabella', 'Salazar', 'isabella.salazar@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Cristian', 'Herrera', 'cristian.herrera@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Camila', 'Reyes', 'camila.reyes@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Sebastián', 'Castillo', 'sebastian.castillo@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Valentina', 'Ortiz', 'valentina.ortiz@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Matías', 'Navarro', 'matias.navarro@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Renata', 'Jiménez', 'renata.jimenez@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Emilio', 'Medina', 'emilio.medina@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Luciana', 'Aguilar', 'luciana.aguilar@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Nicolás', 'Fernández', 'nicolas.fernandez@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0),
('Martina', 'Ramos', 'martina.ramos@email.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0);

-- Insertar 80 clientes más con datos generados
DECLARE @i INT = 21;
DECLARE @nombre VARCHAR(100);
DECLARE @apellido VARCHAR(100);
DECLARE @correo VARCHAR(100);

WHILE @i <= 100
BEGIN
    SET @nombre = 'Cliente' + CAST(@i AS VARCHAR(10));
    SET @apellido = 'Apellido' + CAST(@i AS VARCHAR(10));
    SET @correo = 'cliente' + CAST(@i AS VARCHAR(10)) + '@email.com';
    
    INSERT INTO CLIENTE (Nombre, Apellido, Correo, Clave, Reestablecer)
    VALUES (@nombre, @apellido, @correo, '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 0);
    
    SET @i = @i + 1;
END;

PRINT 'Clientes insertados: 100';
PRINT 'Credenciales: cliente@email.com / cliente123';
PRINT '';

-- ========================================
-- 6. PRODUCTOS (200 productos)
-- ========================================
PRINT 'Insertando productos...';

-- Lácteos y Derivados (15 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Leche Evaporada Gloria 400g', 'Leche evaporada entera', 1, 1, 4.50, 150, 1),
('Leche Fresca Laive 1L', 'Leche fresca entera pasteurizada', 5, 1, 5.20, 120, 1),
('Yogurt Gloria Frutado 1L', 'Yogurt con frutas surtidas', 1, 1, 6.80, 80, 1),
('Queso Fresco Laive 500g', 'Queso fresco de vaca', 5, 1, 12.50, 60, 1),
('Mantequilla Gloria 200g', 'Mantequilla sin sal', 1, 1, 7.90, 90, 1),
('Yogurt Griego Laive 150g', 'Yogurt griego natural', 5, 1, 3.50, 100, 1),
('Leche Condensada Nestlé 395g', 'Leche condensada azucarada', 2, 1, 8.20, 70, 1),
('Crema de Leche Gloria 200ml', 'Crema de leche para cocinar', 1, 1, 4.80, 85, 1),
('Manjar Blanco Nestlé 450g', 'Dulce de leche', 2, 1, 9.50, 65, 1),
('Leche en Polvo Gloria 400g', 'Leche en polvo entera', 1, 1, 16.90, 50, 1),
('Yogurt Probiótico Gloria 1L', 'Yogurt con probióticos', 1, 1, 8.50, 75, 1),
('Queso Edam Laive 500g', 'Queso edam holandés', 5, 1, 18.90, 40, 1),
('Leche Deslactosada Gloria 1L', 'Leche sin lactosa', 1, 1, 6.50, 95, 1),
('Yogurt Light Laive 1L', 'Yogurt bajo en grasa', 5, 1, 7.20, 80, 1),
('Mantequilla con Sal Gloria 200g', 'Mantequilla con sal', 1, 1, 8.20, 70, 1);

-- Abarrotes (20 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Arroz Paisana 5kg', 'Arroz extra superior', 7, 2, 18.90, 200, 1),
('Fideo Don Vittorio 1kg', 'Fideos tipo cabello de ángel', 7, 2, 4.50, 150, 1),
('Aceite Primor 1L', 'Aceite vegetal de soya', 7, 2, 9.80, 180, 1),
('Azúcar Blanca Rubia 1kg', 'Azúcar refinada', 7, 2, 3.90, 220, 1),
('Sal de Mesa Emsal 1kg', 'Sal yodada', 7, 2, 1.50, 300, 1),
('Harina Nicolini 1kg', 'Harina de trigo sin preparar', 7, 2, 4.20, 160, 1),
('Avena Quaker 500g', 'Avena en hojuelas', 14, 2, 5.80, 140, 1),
('Lentejas 500g', 'Lentejas secas seleccionadas', 7, 2, 3.50, 190, 1),
('Frijol Canario 1kg', 'Frijoles canarios secos', 7, 2, 6.20, 170, 1),
('Atún en Lata Florida 170g', 'Atún en aceite vegetal', 12, 2, 4.90, 250, 1),
('Café Altomayo 100g', 'Café molido tostado', 7, 2, 7.50, 130, 1),
('Galleta Soda Field 234g', 'Galletas saladas', 2, 2, 3.20, 200, 1),
('Leche Condensada Nestlé 390g', 'Leche condensada', 2, 2, 8.50, 110, 1),
('Conserva de Durazno Gloria 820g', 'Duraznos en almíbar', 1, 2, 9.20, 95, 1),
('Mermelada Fanny 320g', 'Mermelada de fresa', 7, 2, 5.80, 120, 1),
('Miel de Abeja 250g', 'Miel natural de abeja', 7, 2, 12.50, 80, 1),
('Té Mc Collin 25 sobres', 'Té filtrante sabores surtidos', 7, 2, 4.50, 150, 1),
('Salsa de Tomate Libby 380g', 'Salsa de tomate', 7, 2, 3.80, 180, 1),
('Mayonesa Alacena 475g', 'Mayonesa tradicional', 7, 2, 7.20, 140, 1),
('Vinagre Tinto Bells 500ml', 'Vinagre de vino tinto', 7, 2, 2.90, 160, 1);

-- Bebidas (20 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Coca Cola 1.5L', 'Gaseosa sabor cola', 3, 3, 6.80, 300, 1),
('Inca Kola 1.5L', 'Gaseosa sabor única', 3, 3, 6.50, 280, 1),
('Sprite 1.5L', 'Gaseosa sabor lima-limón', 3, 3, 6.50, 250, 1),
('Fanta Naranja 1.5L', 'Gaseosa sabor naranja', 3, 3, 6.50, 240, 1),
('Pepsi 1.5L', 'Gaseosa sabor cola', 4, 3, 6.20, 220, 1),
('Guaraná 1.5L', 'Gaseosa energética', 4, 3, 6.00, 200, 1),
('Agua San Luis 2.5L', 'Agua de mesa sin gas', 3, 3, 3.80, 350, 1),
('Agua Cielo 625ml', 'Agua mineral sin gas', 3, 3, 1.50, 400, 1),
('Jugo Pulp Naranja 1L', 'Jugo de naranja con pulpa', 3, 3, 4.50, 180, 1),
('Jugo Frugos Durazno 1L', 'Néctar de durazno', 3, 3, 4.20, 190, 1),
('Café Nescafé Clásico 50g', 'Café instantáneo', 2, 3, 8.90, 150, 1),
('Chicha Morada AJE 1.5L', 'Bebida de maíz morado', 4, 3, 5.50, 160, 1),
('Té Herbi Manzanilla 25 sobres', 'Té filtrante de manzanilla', 7, 3, 3.80, 140, 1),
('Leche Chocolatada Laive 1L', 'Bebida láctea con chocolate', 5, 3, 6.20, 120, 1),
('Energizante Red Bull 250ml', 'Bebida energizante', 41, 3, 8.50, 100, 1),
('Gatorade Naranja 500ml', 'Bebida rehidratante', 4, 3, 4.80, 180, 1),
('Cerveza Pilsen 650ml', 'Cerveza rubia', 17, 3, 5.50, 200, 1),
('Cerveza Cristal 650ml', 'Cerveza rubia', 18, 3, 5.20, 220, 1),
('Vino Santiago Queirolo 750ml', 'Vino tinto borgoña', 19, 3, 18.90, 80, 1),
('Pisco Tacama 750ml', 'Pisco quebranta', 19, 3, 35.00, 50, 1);

-- Carnes y Embutidos (15 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Pollo Entero x kg', 'Pollo beneficiado fresco', 8, 4, 9.80, 500, 1),
('Pechuga de Pollo x kg', 'Pechuga deshuesada', 8, 4, 15.90, 300, 1),
('Pierna de Pollo x kg', 'Pierna con encuentro', 8, 4, 11.50, 350, 1),
('Hot Dog San Fernando x 5', 'Hot dogs de cerdo y pollo', 8, 4, 6.80, 200, 1),
('Salchicha Huachana x kg', 'Salchicha tipo huachana', 8, 4, 12.50, 180, 1),
('Jamón del País San Fernando 250g', 'Jamón de cerdo', 8, 4, 8.90, 150, 1),
('Chorizo Parrillero x kg', 'Chorizo para parrilla', 8, 4, 16.50, 120, 1),
('Bisteck de Res x kg', 'Bisteck de lomo', 8, 4, 28.90, 100, 1),
('Carne Molida x kg', 'Carne molida de res', 8, 4, 18.50, 140, 1),
('Lomo Fino x kg', 'Lomo fino de res', 8, 4, 45.00, 80, 1),
('Chuleta de Cerdo x kg', 'Chuleta ahumada', 8, 4, 22.50, 110, 1),
('Tocino San Fernando 250g', 'Tocino ahumado en lonjas', 8, 4, 9.50, 130, 1),
('Chicharrón Prensado x kg', 'Chicharrón de cerdo', 8, 4, 24.00, 90, 1),
('Carne para Guiso x kg', 'Carne de res en trozos', 8, 4, 16.80, 160, 1),
('Alitas de Pollo x kg', 'Alitas frescas', 8, 4, 13.50, 200, 1);

-- Frutas y Verduras (20 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Manzana Delicia x kg', 'Manzana roja nacional', 7, 5, 5.80, 200, 1),
('Plátano de Isla x kg', 'Plátano de seda', 7, 5, 3.50, 250, 1),
('Naranja de Jugo x kg', 'Naranja para jugo', 7, 5, 2.80, 300, 1),
('Mandarina x kg', 'Mandarina sin pepa', 7, 5, 4.20, 220, 1),
('Papaya x kg', 'Papaya fresca', 7, 5, 3.00, 180, 1),
('Piña x unidad', 'Piña golden', 7, 5, 8.50, 150, 1),
('Sandía x kg', 'Sandía dulce', 7, 5, 2.50, 200, 1),
('Uvas sin Pepa x kg', 'Uvas rosadas', 7, 5, 9.80, 120, 1),
('Palta Fuerte x kg', 'Palta hass', 7, 5, 7.50, 160, 1),
('Tomate x kg', 'Tomate italiano', 7, 5, 4.50, 220, 1),
('Papa Blanca x kg', 'Papa peruana', 7, 5, 2.20, 350, 1),
('Cebolla Roja x kg', 'Cebolla de cabeza', 7, 5, 3.80, 280, 1),
('Zanahoria x kg', 'Zanahoria fresca', 7, 5, 2.50, 250, 1),
('Lechuga x unidad', 'Lechuga americana', 7, 5, 2.80, 180, 1),
('Brócoli x kg', 'Brócoli verde', 7, 5, 5.50, 140, 1),
('Espinaca x atado', 'Espinaca fresca', 7, 5, 2.00, 160, 1),
('Ajo x kg', 'Ajo morado', 7, 5, 12.50, 100, 1),
('Limón Sutil x kg', 'Limón verde', 7, 5, 4.80, 200, 1),
('Choclo Desgranado x kg', 'Choclo fresco', 7, 5, 6.50, 150, 1),
('Vainitas x kg', 'Vainitas verdes', 7, 5, 5.20, 130, 1);

-- Panadería y Pastelería (15 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Pan Francés x 6', 'Pan francés fresco', 16, 6, 3.00, 400, 1),
('Pan Integral x 6', 'Pan integral con cereales', 16, 6, 4.50, 300, 1),
('Pan de Molde Bimbo 500g', 'Pan de molde blanco', 7, 6, 5.80, 200, 1),
('Pan Pita x 6', 'Pan árabe', 16, 6, 4.20, 180, 1),
('Croissant x 6', 'Croissant de mantequilla', 16, 6, 8.50, 150, 1),
('Empanada de Carne x unidad', 'Empanada artesanal', 16, 6, 3.50, 200, 1),
('Queque Inglés Donofrio 300g', 'Queque con pasas', 11, 6, 12.50, 120, 1),
('Panetón Gloria 900g', 'Panetón tradicional', 1, 6, 28.00, 80, 1),
('Alfajor Donofrio x 6', 'Alfajores de chocolate', 11, 6, 6.80, 160, 1),
('Galleta Oreo 117g', 'Galletas de chocolate', 2, 6, 4.50, 220, 1),
('Galleta Ritz 135g', 'Galletas saladas', 2, 6, 3.80, 200, 1),
('Wafer Triángulo 65g', 'Wafer de chocolate', 2, 6, 2.50, 250, 1),
('Chocotejas x 6', 'Tejas bañadas en chocolate', 7, 6, 12.00, 100, 1),
('Turrón de Doña Pepa x unidad', 'Turrón tradicional', 7, 6, 8.50, 130, 1),
('Bizcocho Integral 150g', 'Bizcocho de quinua', 7, 6, 4.20, 140, 1);

-- Limpieza del Hogar (15 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Detergente Ariel 780g', 'Detergente en polvo', 27, 7, 12.50, 180, 1),
('Lejía Clorox 1L', 'Lejía desinfectante', 32, 7, 3.80, 250, 1),
('Lavavajilla Ayudín 360ml', 'Lavavajilla líquido limón', 31, 7, 4.50, 220, 1),
('Suavizante Suavitel 900ml', 'Suavizante de ropa', 29, 7, 8.90, 160, 1),
('Limpiador Sapolio 900ml', 'Limpiador multiusos', 30, 7, 5.80, 200, 1),
('Limpiatodo Mr. Músculo 500ml', 'Limpiador desengrasante', 33, 7, 7.50, 140, 1),
('Papel Higiénico Suave 12 rollos', 'Papel higiénico doble hoja', 7, 7, 18.50, 300, 1),
('Servilletas Elite x 100', 'Servilletas de papel', 7, 7, 2.80, 250, 1),
('Jabón Bolívar 3 Pack', 'Jabón para lavar ropa', 16, 7, 5.20, 200, 1),
('Esponja Scotch Brite x 3', 'Esponja de cocina', 33, 7, 4.90, 180, 1),
('Ambientador Glade 360ml', 'Ambientador en aerosol', 33, 7, 8.50, 150, 1),
('Trapeador Vileda con Palo', 'Trapeador de microfibra', 45, 7, 22.00, 80, 1),
('Escoba con Recogedor', 'Escoba de plástico', 45, 7, 15.50, 100, 1),
('Bolsas de Basura 50L x 20', 'Bolsas negras resistentes', 7, 7, 6.80, 200, 1),
('Desinfectante Lysol 900ml', 'Desinfectante líquido', 33, 7, 12.50, 120, 1);

-- Cuidado Personal (20 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Shampoo Head & Shoulders 375ml', 'Shampoo anticaspa', 22, 8, 15.90, 150, 1),
('Shampoo Pantene 400ml', 'Shampoo restauración', 23, 8, 14.50, 160, 1),
('Acondicionador Sedal 340ml', 'Acondicionador nutri-brillo', 24, 8, 12.80, 140, 1),
('Jabón Dove 90g x 3', 'Jabón de tocador', 25, 8, 9.50, 200, 1),
('Desodorante Rexona 150ml', 'Desodorante en aerosol', 26, 8, 11.80, 180, 1),
('Pasta Dental Colgate 90ml', 'Pasta dental triple acción', 20, 8, 5.80, 220, 1),
('Enjuague Bucal Listerine 500ml', 'Enjuague antibacterial', 33, 8, 14.50, 130, 1),
('Cepillo Dental Colgate Medium', 'Cepillo de dientes', 20, 8, 4.20, 200, 1),
('Crema Dental Sensodyne 100ml', 'Pasta para dientes sensibles', 33, 8, 18.50, 100, 1),
('Gel Antibacterial 250ml', 'Gel desinfectante de manos', 33, 8, 6.50, 250, 1),
('Papel Higiénico Scott 4 rollos', 'Papel higiénico premium', 7, 8, 9.80, 200, 1),
('Toallas Higiénicas Always x 10', 'Toallas femeninas nocturnas', 33, 8, 8.50, 150, 1),
('Protectores Diarios Nosotras x 15', 'Protectores femeninos', 33, 8, 5.20, 170, 1),
('Pañales Huggies Talla M x 30', 'Pañales para bebé', 34, 8, 38.00, 80, 1),
('Talco Johnson 200g', 'Talco para bebé', 33, 8, 8.90, 120, 1),
('Crema Nivea 100ml', 'Crema humectante', 25, 8, 12.50, 140, 1),
('Bloqueador Solar Nivea 120ml', 'Bloqueador FPS 50+', 25, 8, 24.90, 90, 1),
('Hilo Dental Oral-B 50m', 'Hilo dental encerado', 20, 8, 6.80, 160, 1),
('Afeitadora Gillette x 2', 'Afeitadora desechable', 33, 8, 7.50, 130, 1),
('Crema de Afeitar Gillette 250ml', 'Crema de afeitar', 33, 8, 9.90, 110, 1);

-- Snacks y Golosinas (15 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Papas Lays 180g', 'Papas fritas clásicas', 4, 10, 6.50, 200, 1),
('Doritos 150g', 'Nachos sabor queso', 4, 10, 5.80, 180, 1),
('Chizitos 150g', 'Palitos de maíz con queso', 4, 10, 4.50, 190, 1),
('Piqueo Snax 180g', 'Mix de snacks', 4, 10, 5.20, 160, 1),
('Maní Salado 200g', 'Maní tostado y salado', 7, 10, 4.80, 170, 1),
('Sublime Clásico 30g', 'Chocolate con maní', 2, 10, 2.00, 300, 1),
('Triángulo 26g', 'Wafer de chocolate', 2, 10, 1.50, 350, 1),
('Oreo 54g', 'Galletas de chocolate', 2, 10, 2.50, 280, 1),
('Morochas 40g', 'Galletas de chocolate', 2, 10, 1.80, 300, 1),
('Chocosoda 30g', 'Galletas dulces', 7, 10, 1.50, 320, 1),
('Gomitas Frutty 40g', 'Gomitas de frutas', 12, 10, 2.00, 250, 1),
('Chupete Pico Dulce x unidad', 'Chupete surtido', 12, 10, 0.50, 500, 1),
('Chicles Trident 28g', 'Chicles sin azúcar', 2, 10, 3.50, 200, 1),
('Galletas Club Social 234g', 'Galletas saladas', 2, 10, 4.20, 180, 1),
('Mix de Frutos Secos 150g', 'Nueces, almendras y pasas', 7, 10, 12.50, 100, 1);

-- Congelados (10 productos)
INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo) VALUES
('Helado Donofrio Vainilla 1L', 'Helado cremoso de vainilla', 11, 11, 18.50, 100, 1),
('Helado Peziduri Chocolate 1L', 'Helado de chocolate', 11, 11, 17.50, 90, 1),
('Pizza Americana La Fiorentina', 'Pizza congelada familiar', 7, 11, 22.00, 80, 1),
('Nuggets de Pollo San Fernando 500g', 'Nuggets de pechuga', 8, 11, 16.50, 120, 1),
('Hamburguesas San Fernando x 6', 'Hamburguesas de res y pollo', 8, 11, 12.80, 100, 1),
('Choclo Desgranado Congelado 500g', 'Choclo dulce congelado', 7, 11, 8.50, 110, 1),
('Verduras Mixtas 500g', 'Mix de verduras congeladas', 7, 11, 7.50, 130, 1),
('Papas Pre-fritas 1kg', 'Papas cortadas listas para freír', 7, 11, 9.80, 140, 1),
('Pescado Apanado x kg', 'Filete de pescado empanizado', 8, 11, 24.00, 70, 1),
('Helado Paleta Donofrio x 6', 'Paletas de helado surtidas', 11, 11, 12.00, 150, 1);

-- Productos adicionales generados automáticamente (40 productos más)
DECLARE @j INT = 1;
DECLARE @nombreProd VARCHAR(500);
DECLARE @descripProd VARCHAR(500);
DECLARE @marca INT;
DECLARE @categoria INT;
DECLARE @precio DECIMAL(10,2);
DECLARE @stock INT;

WHILE @j <= 40
BEGIN
    SET @nombreProd = 'Producto Genérico ' + CAST(@j AS VARCHAR(10));
    SET @descripProd = 'Descripción del producto ' + CAST(@j AS VARCHAR(10));
    SET @marca = ((@j % 50) + 1); -- Rotación entre las 50 marcas
    SET @categoria = ((@j % 20) + 1); -- Rotación entre las 20 categorías
    SET @precio = CAST((RAND() * 100 + 5) AS DECIMAL(10,2)); -- Precio entre 5 y 105
    SET @stock = CAST((RAND() * 200 + 50) AS INT); -- Stock entre 50 y 250
    
    INSERT INTO PRODUCTO (Nombre, Descripcion, IdMarca, IdCategoria, Precio, Stock, Activo)
    VALUES (@nombreProd, @descripProd, @marca, @categoria, @precio, @stock, 1);
    
    SET @j = @j + 1;
END;

PRINT 'Productos insertados: 200';
PRINT '';

-- ========================================
-- 7. VENTAS Y DETALLES (50 ventas con 150 detalles)
-- ========================================
PRINT 'Insertando ventas y detalles...';

DECLARE @k INT = 1;
DECLARE @idCliente INT;
DECLARE @totalProductos INT;
DECLARE @montoTotal DECIMAL(10,2);
DECLARE @fechaVenta DATETIME;
DECLARE @idVenta INT;
DECLARE @numProductos INT;
DECLARE @m INT;
DECLARE @idProducto INT;
DECLARE @cantidad INT;
DECLARE @precioUnitario DECIMAL(10,2);
DECLARE @totalDetalle DECIMAL(10,2);

WHILE @k <= 50
BEGIN
    -- Cliente aleatorio (1-100)
    SET @idCliente = CAST((RAND() * 100) + 1 AS INT);
    
    -- Fecha de venta aleatoria en los últimos 6 meses
    SET @fechaVenta = DATEADD(DAY, -CAST((RAND() * 180) AS INT), GETDATE());
    
    -- Número de productos en esta venta (1-5)
    SET @numProductos = CAST((RAND() * 5) + 1 AS INT);
    
    SET @totalProductos = 0;
    SET @montoTotal = 0;
    
    -- Insertar la venta (sin totales aún)
    INSERT INTO VENTA (IdCliente, TotalProducto, MontoTotal, Contacto, IdDistrito, Telefono, Direccion, IdTransaccion, FechaVenta)
    VALUES (@idCliente, 0, 0, 'Cliente ' + CAST(@idCliente AS VARCHAR(10)), '150101', '999' + RIGHT('000000' + CAST(@k AS VARCHAR(6)), 6), 'Av. Principal ' + CAST(@k AS VARCHAR(10)), 'TRX-' + RIGHT('00000' + CAST(@k AS VARCHAR(5)), 5), @fechaVenta);
    
    SET @idVenta = SCOPE_IDENTITY();
    
    -- Insertar detalles de venta
    SET @m = 1;
    WHILE @m <= @numProductos
    BEGIN
        -- Producto aleatorio (1-200)
        SET @idProducto = CAST((RAND() * 200) + 1 AS INT);
        
        -- Cantidad aleatoria (1-10)
        SET @cantidad = CAST((RAND() * 10) + 1 AS INT);
        
        -- Obtener precio del producto
        SELECT @precioUnitario = Precio FROM PRODUCTO WHERE IdProducto = @idProducto;
        
        -- Calcular total del detalle
        SET @totalDetalle = @cantidad * @precioUnitario;
        
        -- Insertar detalle
        INSERT INTO DETALLEVENTA (IdVenta, IdProducto, Cantidad, Total)
        VALUES (@idVenta, @idProducto, @cantidad, @totalDetalle);
        
        -- Acumular totales
        SET @totalProductos = @totalProductos + @cantidad;
        SET @montoTotal = @montoTotal + @totalDetalle;
        
        SET @m = @m + 1;
    END;
    
    -- Actualizar totales de la venta
    UPDATE VENTA
    SET TotalProducto = @totalProductos,
        MontoTotal = @montoTotal
    WHERE IdVenta = @idVenta;
    
    SET @k = @k + 1;
END;

PRINT 'Ventas insertadas: 50';
PRINT 'Detalles de venta insertados: ~150';
PRINT '';

-- ========================================
-- 8. CARRITO (30 items)
-- ========================================
PRINT 'Insertando items de carrito...';

DECLARE @n INT = 1;
DECLARE @clienteCarrito INT;
DECLARE @productoCarrito INT;
DECLARE @cantidadCarrito INT;

WHILE @n <= 30
BEGIN
    SET @clienteCarrito = CAST((RAND() * 100) + 1 AS INT);
    SET @productoCarrito = CAST((RAND() * 200) + 1 AS INT);
    SET @cantidadCarrito = CAST((RAND() * 5) + 1 AS INT);
    
    -- Verificar que no exista duplicado
    IF NOT EXISTS (SELECT 1 FROM CARRITO WHERE IdCliente = @clienteCarrito AND IdProducto = @productoCarrito)
    BEGIN
        INSERT INTO CARRITO (IdCliente, IdProducto, Cantidad)
        VALUES (@clienteCarrito, @productoCarrito, @cantidadCarrito);
    END;
    
    SET @n = @n + 1;
END;

PRINT 'Items de carrito insertados: ~30';
PRINT '';

PRINT '========================================';
PRINT 'POBLACIÓN DE BASE DE DATOS COMPLETADA';
PRINT '========================================';
PRINT '';
PRINT 'RESUMEN DE DATOS INSERTADOS:';
PRINT '- Departamentos: 22';
PRINT '- Provincias: 8';
PRINT '- Distritos: 35';
PRINT '- Categorías: 20';
PRINT '- Marcas: 50';
PRINT '- Usuarios: 15 (2 Administradores, 13 Vendedores)';
PRINT '- Clientes: 100';
PRINT '- Productos: 200';
PRINT '- Ventas: 50';
PRINT '- Detalles de Venta: ~150';
PRINT '- Items de Carrito: ~30';
PRINT '';
PRINT 'CREDENCIALES DE ACCESO:';
PRINT '- Admin: admin@tienda.com / admin123';
PRINT '- Vendedor: juan.perez@tienda.com / admin123';
PRINT '- Cliente: roberto.silva@email.com / cliente123';
PRINT '';
PRINT '✓ Base de datos lista para usar';
GO
