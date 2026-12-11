-- Instalación nueva. No ejecutar sobre una base con tablas existentes.
-- Incluye una cuenta Administrador inicial para el primer acceso; no incluye datos personales del volcado original.
-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 16-09-2026 a las 01:16:54
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `sistema_hotelero`
--
CREATE DATABASE IF NOT EXISTS `sistema_hotelero` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `sistema_hotelero`;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `auditoria`
--

CREATE TABLE `auditoria` (
  `id_auditoria` int(11) NOT NULL,
  `id_usuario` int(11) DEFAULT NULL,
  `accion` varchar(100) NOT NULL,
  `tabla_afectada` varchar(50) DEFAULT NULL,
  `id_registro_afectado` int(11) DEFAULT NULL,
  `detalle` varchar(500) DEFAULT NULL,
  `fecha_hora` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Bitacora de operaciones importantes realizadas por los usuarios';

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `clientes`
--

CREATE TABLE `clientes` (
  `id_cliente` int(11) NOT NULL,
  `nombre` varchar(50) NOT NULL,
  `apellido` varchar(50) NOT NULL,
  `documento_identidad` varchar(30) NOT NULL,
  `id_pais` int(11) DEFAULT NULL,
  `telefono` varchar(20) DEFAULT NULL,
  `correo_electronico` varchar(100) DEFAULT NULL,
  `direccion` varchar(200) DEFAULT NULL,
  `fecha_registro` datetime NOT NULL DEFAULT current_timestamp(),
  `activo` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Huespedes registrados en el hotel';

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detalle_reserva`
--

CREATE TABLE `detalle_reserva` (
  `id_detalle_reserva` int(11) NOT NULL,
  `id_reserva` int(11) NOT NULL,
  `id_habitacion` int(11) NOT NULL,
  `tarifa_noche` decimal(10,2) NOT NULL,
  `cantidad_noches` int(11) NOT NULL,
  `subtotal_habitacion` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

--
-- Disparadores `detalle_reserva`
--
DELIMITER $$
CREATE TRIGGER `trg_detres_after_delete` AFTER DELETE ON `detalle_reserva` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = OLD.id_reserva;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detres_after_insert` AFTER INSERT ON `detalle_reserva` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = NEW.id_reserva;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detres_after_update` AFTER UPDATE ON `detalle_reserva` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = NEW.id_reserva;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detres_valida_antes_actualizar` BEFORE UPDATE ON `detalle_reserva` FOR EACH ROW BEGIN
    DECLARE v_fecha_entrada DATE;
    DECLARE v_fecha_salida DATE;
    DECLARE v_conflictos INT DEFAULT 0;

    SELECT fecha_entrada, fecha_salida
      INTO v_fecha_entrada, v_fecha_salida
      FROM reservas WHERE id_reserva = NEW.id_reserva;

    SELECT COUNT(*) INTO v_conflictos
      FROM detalle_reserva dr
      INNER JOIN reservas r ON r.id_reserva = dr.id_reserva
      INNER JOIN estados_reserva er ON er.id_estado_reserva = r.id_estado_reserva
      WHERE dr.id_habitacion = NEW.id_habitacion
        AND dr.id_detalle_reserva <> NEW.id_detalle_reserva
        AND er.nombre_estado IN ('Pendiente', 'Confirmada', 'En curso')
        AND r.fecha_entrada < v_fecha_salida
        AND r.fecha_salida   > v_fecha_entrada;

    IF v_conflictos > 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La habitacion ya tiene una reserva activa en ese rango de fechas.';
    END IF;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detres_valida_antes_insertar` BEFORE INSERT ON `detalle_reserva` FOR EACH ROW BEGIN
    DECLARE v_fecha_entrada DATE;
    DECLARE v_fecha_salida DATE;
    DECLARE v_id_estado_hab INT;
    DECLARE v_id_mantenimiento INT;
    DECLARE v_conflictos INT DEFAULT 0;

    SELECT fecha_entrada, fecha_salida
      INTO v_fecha_entrada, v_fecha_salida
      FROM reservas WHERE id_reserva = NEW.id_reserva;

    SELECT id_estado_habitacion INTO v_id_estado_hab
      FROM habitaciones WHERE id_habitacion = NEW.id_habitacion;

    SELECT id_estado_habitacion INTO v_id_mantenimiento
      FROM estados_habitacion WHERE nombre_estado = 'En mantenimiento';

    IF v_id_estado_hab = v_id_mantenimiento THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'No se puede reservar una habitacion en mantenimiento.';
    END IF;

    SELECT COUNT(*) INTO v_conflictos
      FROM detalle_reserva dr
      INNER JOIN reservas r ON r.id_reserva = dr.id_reserva
      INNER JOIN estados_reserva er ON er.id_estado_reserva = r.id_estado_reserva
      WHERE dr.id_habitacion = NEW.id_habitacion
        AND er.nombre_estado IN ('Pendiente', 'Confirmada', 'En curso')
        AND r.fecha_entrada < v_fecha_salida
        AND r.fecha_salida   > v_fecha_entrada;

    IF v_conflictos > 0 THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'La habitacion ya tiene una reserva activa en ese rango de fechas.';
    END IF;

    IF NEW.cantidad_noches IS NULL OR NEW.cantidad_noches = 0 THEN
        SET NEW.cantidad_noches = DATEDIFF(v_fecha_salida, v_fecha_entrada);
    END IF;
    IF NEW.subtotal_habitacion IS NULL OR NEW.subtotal_habitacion = 0 THEN
        SET NEW.subtotal_habitacion = NEW.tarifa_noche * NEW.cantidad_noches;
    END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detalle_servicios`
--

CREATE TABLE `detalle_servicios` (
  `id_detalle_servicio` int(11) NOT NULL,
  `id_reserva` int(11) NOT NULL,
  `id_servicio` int(11) NOT NULL,
  `cantidad` int(11) NOT NULL DEFAULT 1,
  `precio_unitario` decimal(10,2) NOT NULL,
  `subtotal` decimal(10,2) NOT NULL,
  `fecha_registro` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

--
-- Disparadores `detalle_servicios`
--
DELIMITER $$
CREATE TRIGGER `trg_detserv_after_delete` AFTER DELETE ON `detalle_servicios` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = OLD.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = OLD.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = OLD.id_reserva;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detserv_after_insert` AFTER INSERT ON `detalle_servicios` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = NEW.id_reserva;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_detserv_after_update` AFTER UPDATE ON `detalle_servicios` FOR EACH ROW BEGIN
    UPDATE reservas r
       SET subtotal = IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00),
           impuestos = ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2),
           total = GREATEST(0.00, (IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) + ROUND((IFNULL((SELECT SUM(subtotal_habitacion) FROM detalle_reserva WHERE id_reserva = NEW.id_reserva), 0.00) + IFNULL((SELECT SUM(subtotal) FROM detalle_servicios WHERE id_reserva = NEW.id_reserva), 0.00)) * 0.07, 2) - IFNULL(r.descuento, 0.00))
     WHERE r.id_reserva = NEW.id_reserva;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estados_habitacion`
--

CREATE TABLE `estados_habitacion` (
  `id_estado_habitacion` int(11) NOT NULL,
  `nombre_estado` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Catalogo: Disponible, Reservada, Ocupada, En mantenimiento';

--
-- Volcado de datos para la tabla `estados_habitacion`
--

INSERT INTO `estados_habitacion` (`id_estado_habitacion`, `nombre_estado`) VALUES
(1, 'Disponible'),
(4, 'En mantenimiento'),
(3, 'Ocupada'),
(2, 'Reservada');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estados_reserva`
--

CREATE TABLE `estados_reserva` (
  `id_estado_reserva` int(11) NOT NULL,
  `nombre_estado` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Catalogo: Pendiente, Confirmada, Cancelada, En curso, Finalizada';

--
-- Volcado de datos para la tabla `estados_reserva`
--

INSERT INTO `estados_reserva` (`id_estado_reserva`, `nombre_estado`) VALUES
(3, 'Cancelada'),
(2, 'Confirmada'),
(4, 'En curso'),
(5, 'Finalizada'),
(1, 'Pendiente');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `habitaciones`
--

CREATE TABLE `habitaciones` (
  `id_habitacion` int(11) NOT NULL,
  `numero_habitacion` varchar(10) NOT NULL,
  `id_tipo_habitacion` int(11) NOT NULL,
  `capacidad` int(11) NOT NULL,
  `precio_noche` decimal(10,2) NOT NULL,
  `id_estado_habitacion` int(11) NOT NULL DEFAULT 1,
  `activo` tinyint(1) NOT NULL DEFAULT 1,
  `descripcion` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `metodos_pago`
--

CREATE TABLE `metodos_pago` (
  `id_metodo_pago` int(11) NOT NULL,
  `nombre_metodo` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Catalogo: Efectivo, Tarjeta de credito, Tarjeta de debito, Transferencia bancaria';

--
-- Volcado de datos para la tabla `metodos_pago`
--

INSERT INTO `metodos_pago` (`id_metodo_pago`, `nombre_metodo`) VALUES
(1, 'Efectivo'),
(2, 'Tarjeta de credito'),
(3, 'Tarjeta de debito'),
(4, 'Transferencia bancaria');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `pagos`
--

CREATE TABLE `pagos` (
  `id_pago` int(11) NOT NULL,
  `id_reserva` int(11) NOT NULL,
  `fecha_pago` datetime NOT NULL DEFAULT current_timestamp(),
  `monto` decimal(10,2) NOT NULL,
  `id_metodo_pago` int(11) NOT NULL,
  `id_usuario_registro` int(11) DEFAULT NULL,
  `justificacion_excedente` varchar(255) DEFAULT NULL COMMENT 'Obligatorio solo si el pago supera el saldo pendiente de la reserva'
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

--
-- Disparadores `pagos`
--
DELIMITER $$
CREATE TRIGGER `trg_pagos_valida_saldo` BEFORE INSERT ON `pagos` FOR EACH ROW BEGIN
    DECLARE v_total DECIMAL(10,2);
    DECLARE v_pagado DECIMAL(10,2);
    DECLARE v_saldo DECIMAL(10,2);

    SELECT total INTO v_total FROM reservas WHERE id_reserva = NEW.id_reserva;
    SELECT IFNULL(SUM(monto), 0) INTO v_pagado FROM pagos WHERE id_reserva = NEW.id_reserva;
    SET v_saldo = v_total - v_pagado;

    IF NEW.monto > v_saldo AND (NEW.justificacion_excedente IS NULL OR NEW.justificacion_excedente = '') THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'El pago supera el saldo pendiente y no tiene justificacion.';
    END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `pais`
--

CREATE TABLE `pais` (
  `id_pais` int(11) NOT NULL,
  `codigo_iso` char(2) NOT NULL,
  `nombre` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Volcado de datos para la tabla `pais`
--

INSERT INTO `pais` (`id_pais`, `codigo_iso`, `nombre`) VALUES
(1, 'AF', 'Afganistán'),
(2, 'AL', 'Albania'),
(3, 'DE', 'Alemania'),
(4, 'AD', 'Andorra'),
(5, 'AO', 'Angola'),
(6, 'AG', 'Antigua y Barbuda'),
(7, 'SA', 'Arabia Saudita'),
(8, 'DZ', 'Argelia'),
(9, 'AR', 'Argentina'),
(10, 'AM', 'Armenia'),
(11, 'AU', 'Australia'),
(12, 'AT', 'Austria'),
(13, 'AZ', 'Azerbaiyán'),
(14, 'BS', 'Bahamas'),
(15, 'BH', 'Baréin'),
(16, 'BD', 'Bangladés'),
(17, 'BB', 'Barbados'),
(18, 'BE', 'Bélgica'),
(19, 'BZ', 'Belice'),
(20, 'BJ', 'Benín'),
(21, 'BY', 'Bielorrusia'),
(22, 'MM', 'Birmania'),
(23, 'BO', 'Bolivia'),
(24, 'BA', 'Bosnia y Herzegovina'),
(25, 'BW', 'Botsuana'),
(26, 'BR', 'Brasil'),
(27, 'BN', 'Brunéi'),
(28, 'BG', 'Bulgaria'),
(29, 'BF', 'Burkina Faso'),
(30, 'BI', 'Burundi'),
(31, 'BT', 'Bután'),
(32, 'CV', 'Cabo Verde'),
(33, 'KH', 'Camboya'),
(34, 'CM', 'Camerún'),
(35, 'CA', 'Canadá'),
(36, 'QA', 'Catar'),
(37, 'TD', 'Chad'),
(38, 'CL', 'Chile'),
(39, 'CN', 'China'),
(40, 'CY', 'Chipre'),
(41, 'CO', 'Colombia'),
(42, 'KM', 'Comoras'),
(43, 'CG', 'Congo'),
(44, 'CD', 'Congo Democrático'),
(45, 'KP', 'Corea del Norte'),
(46, 'KR', 'Corea del Sur'),
(47, 'CI', 'Costa de Marfil'),
(48, 'CR', 'Costa Rica'),
(49, 'HR', 'Croacia'),
(50, 'CU', 'Cuba'),
(51, 'DK', 'Dinamarca'),
(52, 'DM', 'Dominica'),
(53, 'EC', 'Ecuador'),
(54, 'EG', 'Egipto'),
(55, 'SV', 'El Salvador'),
(56, 'AE', 'Emiratos Árabes Unidos'),
(57, 'ER', 'Eritrea'),
(58, 'SK', 'Eslovaquia'),
(59, 'SI', 'Eslovenia'),
(60, 'ES', 'España'),
(61, 'US', 'Estados Unidos'),
(62, 'EE', 'Estonia'),
(63, 'SZ', 'Esuatini'),
(64, 'ET', 'Etiopía'),
(65, 'PH', 'Filipinas'),
(66, 'FI', 'Finlandia'),
(67, 'FJ', 'Fiyi'),
(68, 'FR', 'Francia'),
(69, 'GA', 'Gabón'),
(70, 'GM', 'Gambia'),
(71, 'GE', 'Georgia'),
(72, 'GH', 'Ghana'),
(73, 'GD', 'Granada'),
(74, 'GR', 'Grecia'),
(75, 'GT', 'Guatemala'),
(76, 'GY', 'Guyana'),
(77, 'GN', 'Guinea'),
(78, 'GW', 'Guinea-Bisáu'),
(79, 'GQ', 'Guinea Ecuatorial'),
(80, 'HT', 'Haití'),
(81, 'HN', 'Honduras'),
(82, 'HU', 'Hungría'),
(83, 'IN', 'India'),
(84, 'ID', 'Indonesia'),
(85, 'IQ', 'Irak'),
(86, 'IR', 'Irán'),
(87, 'IE', 'Irlanda'),
(88, 'IS', 'Islandia'),
(89, 'MH', 'Islas Marshall'),
(90, 'SB', 'Islas Salomón'),
(91, 'IL', 'Israel'),
(92, 'IT', 'Italia'),
(93, 'JM', 'Jamaica'),
(94, 'JP', 'Japón'),
(95, 'JO', 'Jordania'),
(96, 'KZ', 'Kazajistán'),
(97, 'KE', 'Kenia'),
(98, 'KG', 'Kirguistán'),
(99, 'KI', 'Kiribati'),
(100, 'KW', 'Kuwait'),
(101, 'LA', 'Laos'),
(102, 'LS', 'Lesoto'),
(103, 'LV', 'Letonia'),
(104, 'LB', 'Líbano'),
(105, 'LR', 'Liberia'),
(106, 'LY', 'Libia'),
(107, 'LI', 'Liechtenstein'),
(108, 'LT', 'Lituania'),
(109, 'LU', 'Luxemburgo'),
(110, 'MK', 'Macedonia del Norte'),
(111, 'MG', 'Madagascar'),
(112, 'MY', 'Malasia'),
(113, 'MW', 'Malaui'),
(114, 'MV', 'Maldivas'),
(115, 'ML', 'Mali'),
(116, 'MT', 'Malta'),
(117, 'MA', 'Marruecos'),
(118, 'MU', 'Mauricio'),
(119, 'MR', 'Mauritania'),
(120, 'MX', 'México'),
(121, 'FM', 'Micronesia'),
(122, 'MD', 'Moldavia'),
(123, 'MC', 'Mónaco'),
(124, 'MN', 'Mongolia'),
(125, 'ME', 'Montenegro'),
(126, 'MZ', 'Mozambique'),
(127, 'NA', 'Namibia'),
(128, 'NR', 'Nauru'),
(129, 'NP', 'Nepal'),
(130, 'NI', 'Nicaragua'),
(131, 'NE', 'Níger'),
(132, 'NG', 'Nigeria'),
(133, 'NO', 'Noruega'),
(134, 'NZ', 'Nueva Zelanda'),
(135, 'OM', 'Omán'),
(136, 'NL', 'Países Bajos'),
(137, 'PK', 'Pakistán'),
(138, 'PW', 'Palaos'),
(139, 'PA', 'Panamá'),
(140, 'PG', 'Papúa Nueva Guinea'),
(141, 'PY', 'Paraguay'),
(142, 'PE', 'Perú'),
(143, 'PL', 'Polonia'),
(144, 'PT', 'Portugal'),
(145, 'GB', 'Reino Unido'),
(146, 'CF', 'República Centroafricana'),
(147, 'CZ', 'República Checa'),
(148, 'DO', 'República Dominicana'),
(149, 'RW', 'Ruanda'),
(150, 'RO', 'Rumanía'),
(151, 'RU', 'Rusia'),
(152, 'WS', 'Samoa'),
(153, 'KN', 'San Cristóbal y Nieves'),
(154, 'SM', 'San Marino'),
(155, 'VC', 'San Vicente y las Granadinas'),
(156, 'LC', 'Santa Lucía'),
(157, 'ST', 'Santo Tomé y Príncipe'),
(158, 'SN', 'Senegal'),
(159, 'RS', 'Serbia'),
(160, 'SC', 'Seychelles'),
(161, 'SL', 'Sierra Leona'),
(162, 'SG', 'Singapur'),
(163, 'SY', 'Siria'),
(164, 'SO', 'Somalia'),
(165, 'LK', 'Sri Lanka'),
(166, 'ZA', 'Sudáfrica'),
(167, 'SD', 'Sudán'),
(168, 'SS', 'Sudán del Sur'),
(169, 'SE', 'Suecia'),
(170, 'CH', 'Suiza'),
(171, 'SR', 'Surinam'),
(172, 'TH', 'Tailandia'),
(173, 'TW', 'Taiwán'),
(174, 'TJ', 'Tayikistán'),
(175, 'TZ', 'Tanzanía'),
(176, 'TL', 'Timor Oriental'),
(177, 'TG', 'Togo'),
(178, 'TO', 'Tonga'),
(179, 'TT', 'Trinidad y Tobago'),
(180, 'TN', 'Túnez'),
(181, 'TM', 'Turkmenistán'),
(182, 'TR', 'Turquía'),
(183, 'TV', 'Tuvalu'),
(184, 'UA', 'Ucrania'),
(185, 'UG', 'Uganda'),
(186, 'UY', 'Uruguay'),
(187, 'UZ', 'Uzbekistán'),
(188, 'VU', 'Vanuatu'),
(189, 'VA', 'Vaticano'),
(190, 'VE', 'Venezuela'),
(191, 'VN', 'Vietnam'),
(192, 'YE', 'Yemen'),
(193, 'DJ', 'Yibuti'),
(194, 'ZM', 'Zambia'),
(195, 'ZW', 'Zimbabue');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `reservas`
--

CREATE TABLE `reservas` (
  `id_reserva` int(11) NOT NULL,
  `id_cliente` int(11) NOT NULL,
  `fecha_entrada` date NOT NULL,
  `fecha_salida` date NOT NULL,
  `cantidad_huespedes` int(11) NOT NULL,
  `descuento` decimal(10,2) NOT NULL DEFAULT 0.00,
  `impuestos` decimal(10,2) NOT NULL DEFAULT 0.00,
  `subtotal` decimal(10,2) NOT NULL DEFAULT 0.00,
  `total` decimal(10,2) NOT NULL DEFAULT 0.00,
  `id_estado_reserva` int(11) NOT NULL DEFAULT 1,
  `observaciones` varchar(500) DEFAULT NULL,
  `fecha_creacion` datetime NOT NULL DEFAULT current_timestamp(),
  `id_usuario_registro` int(11) DEFAULT NULL,
  `fecha_hora_checkin` datetime DEFAULT NULL,
  `id_usuario_checkin` int(11) DEFAULT NULL,
  `fecha_hora_checkout` datetime DEFAULT NULL,
  `id_usuario_checkout` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `roles`
--

CREATE TABLE `roles` (
  `id_rol` int(11) NOT NULL,
  `nombre_rol` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Roles del sistema: Administrador, Recepcionista, Supervisor';

--
-- Volcado de datos para la tabla `roles`
--

INSERT INTO `roles` (`id_rol`, `nombre_rol`, `descripcion`) VALUES
(1, 'Administrador', 'Acceso total al sistema'),
(2, 'Recepcionista', 'Clientes, habitaciones, reservas, check-in/out, pagos y consultas'),
(3, 'Supervisor', 'Consultas, reportes y estadisticas');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `servicios`
--

CREATE TABLE `servicios` (
  `id_servicio` int(11) NOT NULL,
  `nombre_servicio` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `precio` decimal(10,2) NOT NULL,
  `activo` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

--
-- Volcado de datos para la tabla `servicios`
--

INSERT INTO `servicios` (`id_servicio`, `nombre_servicio`, `descripcion`, `precio`, `activo`) VALUES
(1, 'Desayuno', 'Desayuno buffet incluido por dia', 8.00, 1),
(2, 'Estacionamiento', 'Espacio de parqueo por dia', 5.00, 1);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tipos_habitacion`
--

CREATE TABLE `tipos_habitacion` (
  `id_tipo_habitacion` int(11) NOT NULL,
  `nombre_tipo` varchar(50) NOT NULL,
  `descripcion` varchar(255) DEFAULT NULL,
  `capacidad_maxima` int(11) NOT NULL,
  `precio_base` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1 COLLATE=latin1_swedish_ci;

--
-- Volcado de datos para la tabla `tipos_habitacion`
--

INSERT INTO `tipos_habitacion` (`id_tipo_habitacion`, `nombre_tipo`, `descripcion`, `capacidad_maxima`, `precio_base`) VALUES
(1, 'Sencilla', 'Habitacion individual con una cama', 1, 45.00),
(2, 'Doble', 'Habitacion con dos camas o cama matrimonial', 2, 65.00),
(3, 'Suite', 'Habitacion amplia con sala privada', 4, 120.00),
(4, 'Familiar', 'Habitacion para grupos familiares', 6, 150.00);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

CREATE TABLE `usuarios` (
  `id_usuario` int(11) NOT NULL,
  `nombre_usuario` varchar(50) NOT NULL,
  `contrasena_hash` varchar(255) NOT NULL,
  `primer_nombre` varchar(50) NOT NULL,
  `segundo_nombre` varchar(50) DEFAULT NULL,
  `primer_apellido` varchar(50) NOT NULL,
  `segundo_apellido` varchar(50) DEFAULT NULL,
  `correo_electronico` varchar(100) DEFAULT NULL,
  `id_rol` int(11) NOT NULL,
  `activo` tinyint(1) NOT NULL DEFAULT 1,
  `fecha_creacion` datetime NOT NULL DEFAULT current_timestamp(),
  `ultimo_acceso` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Usuarios internos del sistema (login, roles y permisos)';

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios`
(`id_usuario`, `nombre_usuario`, `contrasena_hash`, `primer_nombre`,
 `segundo_nombre`, `primer_apellido`, `segundo_apellido`,
 `correo_electronico`, `id_rol`, `activo`)
VALUES
(1,
 'admin',
 'Typ8HZO26EFaDHfS6fMUaA==:FbA0VKdLx9Lmy5QRy5Mf5dAVJeOduuhuHL95iCeWCQk=',
 'Administrador',
 NULL,
 'Sistema',
 NULL,
 'admin@hotelautum.local',
 1,
 1);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vista_disponibilidad_habitaciones`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vista_disponibilidad_habitaciones` (
`id_habitacion` int(11)
,`numero_habitacion` varchar(10)
,`nombre_tipo` varchar(50)
,`capacidad` int(11)
,`precio_noche` decimal(10,2)
,`estado_actual` varchar(30)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vista_resumen_habitaciones`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vista_resumen_habitaciones` (
`nombre_estado` varchar(30)
,`cantidad` bigint(21)
);

-- --------------------------------------------------------

--
-- Estructura Stand-in para la vista `vista_saldo_reservas`
-- (Véase abajo para la vista actual)
--
CREATE TABLE `vista_saldo_reservas` (
`id_reserva` int(11)
,`nombre` varchar(50)
,`apellido` varchar(50)
,`total` decimal(10,2)
,`total_pagado` decimal(32,2)
,`saldo_pendiente` decimal(33,2)
,`estado_reserva` varchar(30)
);

-- --------------------------------------------------------

--
-- Estructura para la vista `vista_disponibilidad_habitaciones`
--
DROP TABLE IF EXISTS `vista_disponibilidad_habitaciones`;

CREATE ALGORITHM=UNDEFINED SQL SECURITY INVOKER VIEW `vista_disponibilidad_habitaciones`  AS SELECT `h`.`id_habitacion` AS `id_habitacion`, `h`.`numero_habitacion` AS `numero_habitacion`, `th`.`nombre_tipo` AS `nombre_tipo`, `h`.`capacidad` AS `capacidad`, `h`.`precio_noche` AS `precio_noche`, `eh`.`nombre_estado` AS `estado_actual` FROM ((`habitaciones` `h` join `tipos_habitacion` `th` on(`th`.`id_tipo_habitacion` = `h`.`id_tipo_habitacion`)) join `estados_habitacion` `eh` on(`eh`.`id_estado_habitacion` = `h`.`id_estado_habitacion`)) ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vista_resumen_habitaciones`
--
DROP TABLE IF EXISTS `vista_resumen_habitaciones`;

CREATE ALGORITHM=UNDEFINED SQL SECURITY INVOKER VIEW `vista_resumen_habitaciones`  AS SELECT `eh`.`nombre_estado` AS `nombre_estado`, count(0) AS `cantidad` FROM (`habitaciones` `h` join `estados_habitacion` `eh` on(`eh`.`id_estado_habitacion` = `h`.`id_estado_habitacion`)) GROUP BY `eh`.`nombre_estado` ;

-- --------------------------------------------------------

--
-- Estructura para la vista `vista_saldo_reservas`
--
DROP TABLE IF EXISTS `vista_saldo_reservas`;

CREATE ALGORITHM=UNDEFINED SQL SECURITY INVOKER VIEW `vista_saldo_reservas`  AS SELECT `r`.`id_reserva` AS `id_reserva`, `c`.`nombre` AS `nombre`, `c`.`apellido` AS `apellido`, `r`.`total` AS `total`, ifnull(sum(`p`.`monto`),0) AS `total_pagado`, `r`.`total`- ifnull(sum(`p`.`monto`),0) AS `saldo_pendiente`, `er`.`nombre_estado` AS `estado_reserva` FROM (((`reservas` `r` join `clientes` `c` on(`c`.`id_cliente` = `r`.`id_cliente`)) join `estados_reserva` `er` on(`er`.`id_estado_reserva` = `r`.`id_estado_reserva`)) left join `pagos` `p` on(`p`.`id_reserva` = `r`.`id_reserva`)) GROUP BY `r`.`id_reserva`, `c`.`nombre`, `c`.`apellido`, `r`.`total`, `er`.`nombre_estado` ;

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `auditoria`
--
ALTER TABLE `auditoria`
  ADD PRIMARY KEY (`id_auditoria`),
  ADD KEY `fk_auditoria_usuario` (`id_usuario`);

--
-- Indices de la tabla `clientes`
--
ALTER TABLE `clientes`
  ADD PRIMARY KEY (`id_cliente`),
  ADD UNIQUE KEY `documento_identidad` (`documento_identidad`),
  ADD KEY `fk_clientes_pais` (`id_pais`);

--
-- Indices de la tabla `detalle_reserva`
--
ALTER TABLE `detalle_reserva`
  ADD PRIMARY KEY (`id_detalle_reserva`),
  ADD UNIQUE KEY `uq_reserva_habitacion` (`id_reserva`,`id_habitacion`),
  ADD KEY `idx_detres_habitacion` (`id_habitacion`);

--
-- Indices de la tabla `detalle_servicios`
--
ALTER TABLE `detalle_servicios`
  ADD PRIMARY KEY (`id_detalle_servicio`),
  ADD KEY `fk_detserv_reserva` (`id_reserva`),
  ADD KEY `fk_detserv_servicio` (`id_servicio`);

--
-- Indices de la tabla `estados_habitacion`
--
ALTER TABLE `estados_habitacion`
  ADD PRIMARY KEY (`id_estado_habitacion`),
  ADD UNIQUE KEY `nombre_estado` (`nombre_estado`);

--
-- Indices de la tabla `estados_reserva`
--
ALTER TABLE `estados_reserva`
  ADD PRIMARY KEY (`id_estado_reserva`),
  ADD UNIQUE KEY `nombre_estado` (`nombre_estado`);

--
-- Indices de la tabla `habitaciones`
--
ALTER TABLE `habitaciones`
  ADD PRIMARY KEY (`id_habitacion`),
  ADD UNIQUE KEY `numero_habitacion` (`numero_habitacion`),
  ADD KEY `fk_habitaciones_tipo` (`id_tipo_habitacion`),
  ADD KEY `fk_habitaciones_estado` (`id_estado_habitacion`);

--
-- Indices de la tabla `metodos_pago`
--
ALTER TABLE `metodos_pago`
  ADD PRIMARY KEY (`id_metodo_pago`),
  ADD UNIQUE KEY `nombre_metodo` (`nombre_metodo`);

--
-- Indices de la tabla `pagos`
--
ALTER TABLE `pagos`
  ADD PRIMARY KEY (`id_pago`),
  ADD KEY `fk_pagos_reserva` (`id_reserva`),
  ADD KEY `fk_pagos_metodo` (`id_metodo_pago`),
  ADD KEY `fk_pagos_usuario` (`id_usuario_registro`);

--
-- Indices de la tabla `pais`
--
ALTER TABLE `pais`
  ADD PRIMARY KEY (`id_pais`),
  ADD UNIQUE KEY `codigo_iso` (`codigo_iso`),
  ADD UNIQUE KEY `nombre` (`nombre`);

--
-- Indices de la tabla `reservas`
--
ALTER TABLE `reservas`
  ADD PRIMARY KEY (`id_reserva`),
  ADD KEY `fk_reservas_cliente` (`id_cliente`),
  ADD KEY `fk_reservas_estado` (`id_estado_reserva`),
  ADD KEY `fk_reservas_usu_reg` (`id_usuario_registro`),
  ADD KEY `fk_reservas_usu_ci` (`id_usuario_checkin`),
  ADD KEY `fk_reservas_usu_co` (`id_usuario_checkout`),
  ADD KEY `idx_reservas_fechas` (`fecha_entrada`,`fecha_salida`);

--
-- Indices de la tabla `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`id_rol`),
  ADD UNIQUE KEY `nombre_rol` (`nombre_rol`);

--
-- Indices de la tabla `servicios`
--
ALTER TABLE `servicios`
  ADD PRIMARY KEY (`id_servicio`),
  ADD UNIQUE KEY `nombre_servicio` (`nombre_servicio`);

--
-- Indices de la tabla `tipos_habitacion`
--
ALTER TABLE `tipos_habitacion`
  ADD PRIMARY KEY (`id_tipo_habitacion`),
  ADD UNIQUE KEY `nombre_tipo` (`nombre_tipo`);

--
-- Indices de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`id_usuario`),
  ADD UNIQUE KEY `nombre_usuario` (`nombre_usuario`),
  ADD UNIQUE KEY `correo_electronico` (`correo_electronico`),
  ADD KEY `fk_usuarios_rol` (`id_rol`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `auditoria`
--
ALTER TABLE `auditoria`
  MODIFY `id_auditoria` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `clientes`
--
ALTER TABLE `clientes`
  MODIFY `id_cliente` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `detalle_reserva`
--
ALTER TABLE `detalle_reserva`
  MODIFY `id_detalle_reserva` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `detalle_servicios`
--
ALTER TABLE `detalle_servicios`
  MODIFY `id_detalle_servicio` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `estados_habitacion`
--
ALTER TABLE `estados_habitacion`
  MODIFY `id_estado_habitacion` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `estados_reserva`
--
ALTER TABLE `estados_reserva`
  MODIFY `id_estado_reserva` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `habitaciones`
--
ALTER TABLE `habitaciones`
  MODIFY `id_habitacion` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `metodos_pago`
--
ALTER TABLE `metodos_pago`
  MODIFY `id_metodo_pago` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `pagos`
--
ALTER TABLE `pagos`
  MODIFY `id_pago` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `pais`
--
ALTER TABLE `pais`
  MODIFY `id_pais` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `reservas`
--
ALTER TABLE `reservas`
  MODIFY `id_reserva` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `roles`
--
ALTER TABLE `roles`
  MODIFY `id_rol` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `servicios`
--
ALTER TABLE `servicios`
  MODIFY `id_servicio` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `tipos_habitacion`
--
ALTER TABLE `tipos_habitacion`
  MODIFY `id_tipo_habitacion` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  MODIFY `id_usuario` int(11) NOT NULL AUTO_INCREMENT;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `auditoria`
--
ALTER TABLE `auditoria`
  ADD CONSTRAINT `fk_auditoria_usuario` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Filtros para la tabla `clientes`
--
ALTER TABLE `clientes`
  ADD CONSTRAINT `fk_clientes_pais` FOREIGN KEY (`id_pais`) REFERENCES `pais` (`id_pais`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Filtros para la tabla `detalle_reserva`
--
ALTER TABLE `detalle_reserva`
  ADD CONSTRAINT `fk_detres_habitacion` FOREIGN KEY (`id_habitacion`) REFERENCES `habitaciones` (`id_habitacion`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_detres_reserva` FOREIGN KEY (`id_reserva`) REFERENCES `reservas` (`id_reserva`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Filtros para la tabla `detalle_servicios`
--
ALTER TABLE `detalle_servicios`
  ADD CONSTRAINT `fk_detserv_reserva` FOREIGN KEY (`id_reserva`) REFERENCES `reservas` (`id_reserva`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_detserv_servicio` FOREIGN KEY (`id_servicio`) REFERENCES `servicios` (`id_servicio`) ON UPDATE CASCADE;

--
-- Filtros para la tabla `habitaciones`
--
ALTER TABLE `habitaciones`
  ADD CONSTRAINT `fk_habitaciones_estado` FOREIGN KEY (`id_estado_habitacion`) REFERENCES `estados_habitacion` (`id_estado_habitacion`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_habitaciones_tipo` FOREIGN KEY (`id_tipo_habitacion`) REFERENCES `tipos_habitacion` (`id_tipo_habitacion`) ON UPDATE CASCADE;

--
-- Filtros para la tabla `pagos`
--
ALTER TABLE `pagos`
  ADD CONSTRAINT `fk_pagos_metodo` FOREIGN KEY (`id_metodo_pago`) REFERENCES `metodos_pago` (`id_metodo_pago`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_pagos_reserva` FOREIGN KEY (`id_reserva`) REFERENCES `reservas` (`id_reserva`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_pagos_usuario` FOREIGN KEY (`id_usuario_registro`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Filtros para la tabla `reservas`
--
ALTER TABLE `reservas`
  ADD CONSTRAINT `fk_reservas_cliente` FOREIGN KEY (`id_cliente`) REFERENCES `clientes` (`id_cliente`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_reservas_estado` FOREIGN KEY (`id_estado_reserva`) REFERENCES `estados_reserva` (`id_estado_reserva`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_reservas_usu_ci` FOREIGN KEY (`id_usuario_checkin`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_reservas_usu_co` FOREIGN KEY (`id_usuario_checkout`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_reservas_usu_reg` FOREIGN KEY (`id_usuario_registro`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Filtros para la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD CONSTRAINT `fk_usuarios_rol` FOREIGN KEY (`id_rol`) REFERENCES `roles` (`id_rol`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
