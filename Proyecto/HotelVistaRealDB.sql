-- Hotel Vista Real - Sistema de Gestión Hotelera (SGH)
-- Entregable 3: script de creación de la base de datos, tablas y datos de prueba.
-- Ejecutar completo en SQL Server Management Studio (servidor: localhost\SQLEXPRESS).
-- Usuarios de prueba (contraseña de todos: Hotel2026):
--   admin | recepcion | facturacion | gerente

IF DB_ID('HotelVistaRealDB') IS NOT NULL
BEGIN
 ALTER DATABASE HotelVistaRealDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
 DROP DATABASE HotelVistaRealDB;
END
GO
CREATE DATABASE HotelVistaRealDB;
GO
USE HotelVistaRealDB;
GO

-- ============================================================
-- TABLAS
-- ============================================================

CREATE TABLE Roles(
 IdRol INT IDENTITY PRIMARY KEY,
 NombreRol VARCHAR(50) NOT NULL UNIQUE,
 Descripcion VARCHAR(150)
);

CREATE TABLE Usuarios(
 IdUsuario INT IDENTITY PRIMARY KEY,
 Nombre VARCHAR(80) NOT NULL,
 NombreUsuario VARCHAR(40) NOT NULL UNIQUE,
 ContrasenaHash VARCHAR(100) NOT NULL,
 IdRol INT NOT NULL REFERENCES Roles(IdRol),
 Activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE Clientes(
 IdCliente INT IDENTITY PRIMARY KEY,
 Identificacion VARCHAR(20) NOT NULL UNIQUE,
 Nombre VARCHAR(50) NOT NULL,
 Apellidos VARCHAR(80) NOT NULL,
 Telefono VARCHAR(20),
 Correo VARCHAR(80),
 Direccion VARCHAR(150)
);

CREATE TABLE Habitaciones(
 IdHabitacion INT IDENTITY PRIMARY KEY,
 NumeroHabitacion INT NOT NULL UNIQUE,
 Tipo VARCHAR(30) NOT NULL
  CHECK (Tipo IN ('Sencilla','Doble','Familiar','Suite')),
 Capacidad INT NOT NULL CHECK (Capacidad > 0),
 Tarifa DECIMAL(10,2) NOT NULL CHECK (Tarifa > 0),
 Estado VARCHAR(20) NOT NULL DEFAULT 'Disponible'
  CHECK (Estado IN ('Disponible','Reservada','Ocupada','Limpieza','Mantenimiento'))
);

CREATE TABLE Reservaciones(
 IdReservacion INT IDENTITY PRIMARY KEY,
 IdCliente INT NOT NULL REFERENCES Clientes(IdCliente),
 IdHabitacion INT NOT NULL REFERENCES Habitaciones(IdHabitacion),
 FechaReservacion DATETIME NOT NULL DEFAULT GETDATE(),
 FechaEntrada DATE NOT NULL,
 FechaSalida DATE NOT NULL,
 CantidadHuespedes INT NOT NULL DEFAULT 1 CHECK (CantidadHuespedes > 0),
 Estado VARCHAR(20) NOT NULL DEFAULT 'Activa'
  CHECK (Estado IN ('Activa','Cancelada','Completada')),
 CONSTRAINT CK_Reservaciones_Fechas CHECK (FechaSalida > FechaEntrada)
);

CREATE TABLE Hospedajes(
 IdHospedaje INT IDENTITY PRIMARY KEY,
 IdReservacion INT NOT NULL REFERENCES Reservaciones(IdReservacion),
 FechaCheckIn DATETIME NOT NULL,
 FechaCheckOut DATETIME NULL,
 Estado VARCHAR(20) NOT NULL DEFAULT 'Activo'
  CHECK (Estado IN ('Activo','Finalizado'))
);

CREATE TABLE Servicios(
 IdServicio INT IDENTITY PRIMARY KEY,
 Nombre VARCHAR(60) NOT NULL UNIQUE,
 Descripcion VARCHAR(150),
 Precio DECIMAL(10,2) NOT NULL CHECK (Precio >= 0)
);

CREATE TABLE DetalleServicios(
 IdDetalleServicio INT IDENTITY PRIMARY KEY,
 IdHospedaje INT NOT NULL REFERENCES Hospedajes(IdHospedaje),
 IdServicio INT NOT NULL REFERENCES Servicios(IdServicio),
 Cantidad INT NOT NULL CHECK (Cantidad > 0),
 Subtotal DECIMAL(10,2) NOT NULL
);

CREATE TABLE Facturas(
 IdFactura INT IDENTITY PRIMARY KEY,
 IdHospedaje INT NOT NULL REFERENCES Hospedajes(IdHospedaje),
 FechaFactura DATETIME NOT NULL DEFAULT GETDATE(),
 Subtotal DECIMAL(10,2) NOT NULL,
 Impuesto DECIMAL(10,2) NOT NULL,
 Descuento DECIMAL(10,2) NOT NULL DEFAULT 0,
 Total DECIMAL(10,2) NOT NULL
);
GO

-- ============================================================
-- DATOS DE PRUEBA
-- ============================================================

INSERT INTO Roles(NombreRol,Descripcion) VALUES
('Administrador','Gestiona usuarios y todo el sistema'),
('Recepcionista','Atiende clientes, reservaciones y hospedaje'),
('Facturacion','Genera y consulta facturas'),
('Gerente','Consulta reportes e ingresos');

-- Contraseña de todos los usuarios: Hotel2026 (guardada como hash SHA-256)
INSERT INTO Usuarios(Nombre,NombreUsuario,ContrasenaHash,IdRol) VALUES
('Administrador del sistema','admin','7ac537a87df441ecba914c34b932dc57623c9001d63773647b29dc6f59d19460',1),
('Recepcionista del hotel','recepcion','7ac537a87df441ecba914c34b932dc57623c9001d63773647b29dc6f59d19460',2),
('Encargado de facturación','facturacion','7ac537a87df441ecba914c34b932dc57623c9001d63773647b29dc6f59d19460',3),
('Gerente del hotel','gerente','7ac537a87df441ecba914c34b932dc57623c9001d63773647b29dc6f59d19460',4);

INSERT INTO Clientes(Identificacion,Nombre,Apellidos,Telefono,Correo,Direccion) VALUES
('101110234','Mario','Morales Soto','88884512','mario@correo.com','Heredia'),
('202220345','Lucía','Vargas Rojas','88776655','lucia@correo.com','Alajuela'),
('303330456','Carlos','Jiménez Mora','88112233','carlos@correo.com','San José'),
('404440567','Andrea','Castro Solano','88445566','andrea@correo.com','Cartago'),
('505550678','Sofía','Ramírez Quesada','88990011','sofia@correo.com','Heredia'),
('606660789','Diego','Herrera Campos','88223344','diego@correo.com','Puntarenas'),
('707770890','Valeria','Rojas Mena','88556677','valeria@correo.com','Limón'),
('808880901','Andrés','Salas Arce','88778899','andres@correo.com','Guanacaste');

INSERT INTO Habitaciones(NumeroHabitacion,Tipo,Capacidad,Tarifa,Estado) VALUES
(101,'Sencilla',1,35000,'Disponible'),
(102,'Doble',2,50000,'Disponible'),
(103,'Doble',2,50000,'Ocupada'),
(104,'Sencilla',1,35000,'Limpieza'),
(201,'Familiar',4,75000,'Disponible'),
(202,'Suite',2,110000,'Mantenimiento'),
(203,'Suite',3,130000,'Disponible'),
(204,'Familiar',4,75000,'Reservada'),
(301,'Doble',2,52000,'Disponible'),
(302,'Sencilla',1,36000,'Disponible');

INSERT INTO Servicios(Nombre,Descripcion,Precio) VALUES
('Desayuno','Desayuno buffet por persona',8000),
('Lavandería','Lavado de ropa por servicio',6000),
('Spa','Masaje relajante',25000),
('Transporte','Traslado desde o hacia el aeropuerto',20000),
('Cena','Cena a la carta por persona',12000);

INSERT INTO Reservaciones(IdCliente,IdHabitacion,FechaReservacion,FechaEntrada,FechaSalida,CantidadHuespedes,Estado) VALUES
(1,3,'2026-12-01','2026-12-08','2026-12-12',2,'Activa'),
(2,2,'2026-12-05','2026-12-20','2026-12-23',2,'Activa'),
(3,8,'2026-12-06','2026-12-14','2026-12-16',4,'Activa'),
(4,1,'2026-10-28','2026-11-03','2026-11-06',1,'Completada'),
(5,7,'2026-11-02','2026-11-10','2026-11-14',3,'Completada'),
(6,5,'2026-11-10','2026-11-18','2026-11-21',4,'Completada'),
(7,9,'2026-11-18','2026-11-25','2026-11-27',2,'Completada'),
(8,6,'2026-11-25','2026-12-01','2026-12-03',2,'Cancelada'),
(1,10,'2026-10-05','2026-10-12','2026-10-15',1,'Completada'),
(2,4,'2026-10-14','2026-10-20','2026-10-22',1,'Completada');

INSERT INTO Hospedajes(IdReservacion,FechaCheckIn,FechaCheckOut,Estado) VALUES
(1,'2026-12-08 14:00',NULL,'Activo'),
(4,'2026-11-03 14:00','2026-11-06 11:00','Finalizado'),
(5,'2026-11-10 15:00','2026-11-14 11:00','Finalizado'),
(6,'2026-11-18 14:30','2026-11-21 11:00','Finalizado'),
(7,'2026-11-25 14:00','2026-11-27 10:30','Finalizado'),
(9,'2026-10-12 15:00','2026-10-15 11:00','Finalizado'),
(10,'2026-10-20 14:00','2026-10-22 11:00','Finalizado');

INSERT INTO DetalleServicios(IdHospedaje,IdServicio,Cantidad,Subtotal) VALUES
(1,1,2,16000),
(2,1,3,24000),
(3,3,1,25000),
(4,1,4,32000),
(4,2,1,6000),
(5,5,2,24000),
(6,4,1,20000),
(7,1,2,16000);

-- Impuesto = (Subtotal - Descuento) * 13 %     Total = Subtotal - Descuento + Impuesto
INSERT INTO Facturas(IdHospedaje,FechaFactura,Subtotal,Impuesto,Descuento,Total) VALUES
(2,'2026-11-06 11:30',129000,16770,0,145770),
(3,'2026-11-14 11:30',545000,68250,20000,593250),
(4,'2026-11-21 11:30',263000,34190,0,297190),
(5,'2026-11-27 11:00',128000,16640,0,144640),
(6,'2026-10-15 11:30',128000,16640,0,144640),
(7,'2026-10-22 11:30',86000,11180,0,97180);
GO

-- Verificación rápida: cantidad de filas por tabla
SELECT 'Roles' AS Tabla, COUNT(*) AS Filas FROM Roles
UNION ALL SELECT 'Usuarios', COUNT(*) FROM Usuarios
UNION ALL SELECT 'Clientes', COUNT(*) FROM Clientes
UNION ALL SELECT 'Habitaciones', COUNT(*) FROM Habitaciones
UNION ALL SELECT 'Reservaciones', COUNT(*) FROM Reservaciones
UNION ALL SELECT 'Hospedajes', COUNT(*) FROM Hospedajes
UNION ALL SELECT 'Servicios', COUNT(*) FROM Servicios
UNION ALL SELECT 'DetalleServicios', COUNT(*) FROM DetalleServicios
UNION ALL SELECT 'Facturas', COUNT(*) FROM Facturas;
