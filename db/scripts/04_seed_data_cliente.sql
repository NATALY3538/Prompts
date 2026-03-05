/*
=============================================================================
Archivo: 04_seed_data_cliente.sql
DescripciÃ³n: Datos semilla para la tabla [dbo].[cliente] (250 registros)
Mercado: MÃ©xico 2025
=============================================================================
*/

USE [utm_market];
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Limpieza e Idempotencia
    PRINT 'Iniciando limpieza de la tabla [dbo].[cliente]...';
    DELETE FROM [dbo].[cliente];
    DBCC CHECKIDENT ('[dbo].[cliente]', RESEED, 0);

    -- 2. Habilitar inserciÃ³n de identidad
    SET IDENTITY_INSERT [dbo].[cliente] ON;

    PRINT 'Insertando registros de clientes...';

-- Registros 1-50
INSERT INTO [dbo].[cliente] ([CustomerID], [FullName], [Email], [IsActive]) VALUES
(1, N'Sofía García Hernández', N'sofia.garcia@gmail.mx', 1),
(2, N'Mateo Hernández López', N'mateo.hdz.2025@outlook.com', 0),
(3, N'Regina López Martínez', N'regina.lopez@hotmail.com', 0),
(4, N'Sebastián Martínez Rodríguez', N'sebastian.mtz@yahoo.com', 0),
(5, N'Valentina Rodríguez González', N'vale.rodriguez@gmail.mx', 1),
(6, N'Emiliano González Pérez', N'emiliano.gonzalez@live.com.mx', 0),
(7, N'Camila Pérez Sánchez', N'camila.perez.mx@outlook.com', 0),
(8, N'Leonardo Sánchez Ramírez', N'leonardo.sanchez@gmail.com', 0),
(9, N'Isabella Ramírez Cruz', N'isabella.ramirez@icloud.com', 1),
(10, N'Santiago Cruz Flores', N'santiago.cruz@hotmail.com', 0),
(11, N'Mariana Flores Gómez', N'mariana.flores@protonmail.com', 0),
(12, N'Diego Gómez Morales', N'diego.gomez@gmail.mx', 0),
(13, N'Lucía Morales Vázquez', N'lucia.morales@outlook.com', 1),
(14, N'Matías Vázquez Reyes', N'matias.vazquez@gmail.com', 0),
(15, N'Victoria Reyes Jiménez', N'victoria.reyes@hotmail.com', 0),
(16, N'Samuel Jiménez Ruiz', N'samuel.jimenez@live.com', 0),
(17, N'Daniela Ruiz Díaz', N'daniela.ruiz@gmail.mx', 1),
(18, N'Nicolás Díaz Salazar', N'nicolas.diaz@outlook.com', 0),
(19, N'Ximena Salazar Castro', N'ximena.salazar@hotmail.com', 0),
(20, N'Benjamín Castro Aguilar', N'benjamin.castro@gmail.com', 0),
(21, N'Fernanda Aguilar Bravo', N'fernanda.aguilar@icloud.com', 1),
(22, N'Joaquín Bravo Mendoza', N'joaquin.bravo@outlook.com', 0),
(23, N'Andrea Mendoza Ortega', N'andrea.mendoza@gmail.mx', 0),
(24, N'Julián Ortega Silva', N'julian.ortega@hotmail.com', 0),
(25, N'Natalia Silva Guerrero', N'natalia.silva@live.com.mx', 1),
(26, N'Gael Guerrero Torres', N'gael.guerrero@gmail.com', 0),
(27, N'Elena Torres Medina', N'elena.torres@outlook.com', 0),
(28, N'Miguel Medina Vega', N'miguel.medina@gmail.mx', 0),
(29, N'Aitana Vega Rojas', N'aitana.vega@hotmail.com', 1),
(30, N'Bruno Rojas Cortés', N'bruno.rojas@gmail.com', 0),
(31, N'Paulina Cortés Luna', N'paulina.cortes@outlook.com', 0),
(32, N'Thiago Luna Juárez', N'thiago.luna@gmail.mx', 0),
(33, N'Renata Juárez Rivas', N'renata.juarez@hotmail.com', 1),
(34, N'Iker Rivas Montes', N'iker.rivas@icloud.com', 0),
(35, N'Sara Montes Parra', N'sara.montes@gmail.com', 0),
(36, N'Alejandro Parra Lara', N'alejandro.parra@outlook.com', 0),
(37, N'Paula Lara Esquivel', N'paula.lara@gmail.mx', 1),
(38, N'Ángel Esquivel Franco', N'angel.esquivel@hotmail.com', 0),
(39, N'Abril Franco Navarrete', N'abril.franco@live.com.mx', 0),
(40, N'Eduardo Navarrete Tapia', N'eduardo.navarrete@gmail.com', 0),
(41, N'Jimena Tapia Aranda', N'jimena.tapia@outlook.com', 1),
(42, N'Rafael Aranda Pineda', N'rafael.aranda@gmail.mx', 0),
(43, N'Valeria Pineda Fuentes', N'valeria.pineda@hotmail.com', 0),
(44, N'Isaac Fuentes Miranda', N'isaac.fuentes@gmail.com', 0),
(45, N'Alexa Miranda Orozco', N'alexa.miranda@icloud.com', 1),
(46, N'Patricio Orozco Duarte', N'patricio.orozco@outlook.com', 0),
(47, N'Romina Duarte Serrato', N'romina.duarte@gmail.mx', 0),
(48, N'Emilio Serrato Villarreal', N'emilio.serrato@hotmail.com', 0),
(49, N'Alondra Villarreal Galindo', N'alondra.villarreal@live.com.mx', 1),
(50, N'Dante Galindo Galván', N'dante.galindo@gmail.com', 0);


-- Registros 51-100
INSERT INTO [dbo].[cliente] ([CustomerID], [FullName], [Email], [IsActive]) VALUES
(51, N'Luciana Galván Beltrán', N'luciana.galvan@outlook.com', 0),
(52, N'Marcos Beltrán Castañeda', N'marcos.beltran@gmail.mx', 0),
(53, N'Paola Castañeda Valenzuela', N'paola.castañeda@hotmail.com', 1),
(54, N'Adrián Valenzuela Cabrera', N'adrian.valenzuela@gmail.com', 0),
(55, N'Fernanda Cabrera Olvera', N'fernanda.cabrera@icloud.com', 0),
(56, N'Javier Olvera Barrera', N'javier.olvera@outlook.com', 0),
(57, N'Sofía Barrera Macías', N'sofia.barrera@gmail.mx', 1),
(58, N'Álvaro Macías Peralta', N'alvaro.macias@hotmail.com', 0),
(59, N'Bianca Peralta Lozano', N'bianca.peralta@live.com.mx', 0),
(60, N'Gael Lozano Esparza', N'gael.lozano@gmail.com', 0),
(61, N'Miranda Esparza Salcedo', N'miranda.esparza@outlook.com', 1),
(62, N'Leonardo Salcedo Camacho', N'leonardo.salcedo@gmail.mx', 0),
(63, N'Daniela Camacho Rocha', N'daniela.camacho@hotmail.com', 0),
(64, N'Hugo Rocha Gallegos', N'hugo.rocha@gmail.com', 0),
(65, N'Bárbara Gallegos Arellano', N'barbara.gallegos@icloud.com', 1),
(66, N'Simón Arellano Meza', N'simon.arellano@outlook.com', 0),
(67, N'Clara Meza Aguirre', N'clara.meza@gmail.mx', 0),
(68, N'Rodrigo Aguirre Montero', N'rodrigo.aguirre@hotmail.com', 0),
(69, N'Ariadna Montero Bernal', N'ariadna.montero@live.com.mx', 1),
(70, N'Damián Bernal Villalobos', N'damian.bernal@gmail.com', 0),
(71, N'Ivanna Villalobos Nava', N'ivanna.villalobos@outlook.com', 0),
(72, N'Joaquín Nava Coronel', N'joaquin.nava@gmail.mx', 0),
(73, N'Julieta Coronel Cordero', N'julieta.coronel@hotmail.com', 1),
(74, N'Oscar Cordero Delgadillo', N'oscar.cordero@gmail.com', 0),
(75, N'Diana Delgadillo Rendón', N'diana.delgadillo@icloud.com', 0),
(76, N'Fabián Rendón Rosas', N'fabian.rendon@outlook.com', 0),
(77, N'Maya Rosas Enríquez', N'maya.rosas@gmail.mx', 1),
(78, N'Arturo Enríquez Cárdenas', N'arturo.enriquez@hotmail.com', 0),
(79, N'Karla Cárdenas Salgado', N'karla.cardenas@live.com.mx', 0),
(80, N'Luis Salgado Trejo', N'luis.salgado@gmail.com', 0),
(81, N'Cecilia Trejo Leyva', N'cecilia.trejo@outlook.com', 1),
(82, N'Cristian Leyva Maldonado', N'cristian.leyva@gmail.mx', 0),
(83, N'Elena Maldonado Cervantes', N'elena.maldonado@hotmail.com', 0),
(84, N'Felipe Cervantes Palacios', N'felipe.cervantes@gmail.com', 0),
(85, N'Lorena Palacios Oceguera', N'lorena.palacios@icloud.com', 1),
(86, N'Ignacio Oceguera Paredes', N'ignacio.oceguera@outlook.com', 0),
(87, N'Silvia Paredes Mares', N'silvia.paredes@gmail.mx', 0),
(88, N'Gonzalo Mares Quiroz', N'gonzalo.mares@hotmail.com', 0),
(89, N'Rebeca Quiroz Soria', N'rebeca.quiroz@live.com.mx', 1),
(90, N'Esteban Soria Escalante', N'esteban.soria@gmail.com', 0),
(91, N'Verónica Escalante Leal', N'veronica.escalante@outlook.com', 0),
(92, N'Rubén Leal Saucedo', N'ruben.leal@gmail.mx', 0),
(93, N'Mónica Saucedo Rangel', N'monica.saucedo@hotmail.com', 1),
(94, N'Héctor Rangel Carrillo', N'hector.rangel@gmail.com', 0),
(95, N'Cristina Carrillo Montiel', N'cristina.carrillo@icloud.com', 0),
(96, N'Jordi Montiel Santillán', N'jordi.montiel@outlook.com', 0),
(97, N'Gloria Santillán Cisneros', N'gloria.santillan@gmail.mx', 1),
(98, N'Enrique Cisneros Venegas', N'enrique.cisneros@hotmail.com', 0),
(99, N'Beatriz Venegas Arévalo', N'beatriz.venegas@live.com.mx', 0),
(100, N'Raúl Arévalo Guevara', N'raul.arevalo@gmail.com', 0);


-- Registros 101-150
INSERT INTO [dbo].[cliente] ([CustomerID], [FullName], [Email], [IsActive]) VALUES
(101, N'Montserrat Guevara Villalvazo', N'montserrat.guevara@outlook.com', 1),
(102, N'Armando Villalvazo Lemus', N'armando.villalvazo@gmail.mx', 0),
(103, N'Luz Lemus Becerra', N'luz.lemus@hotmail.com', 0),
(104, N'Guillermo Becerra Covarrubias', N'guillermo.becerra@gmail.com', 0),
(105, N'Teresa Covarrubias Espinoza', N'teresa.covarrubias@icloud.com', 1),
(106, N'Pedro Espinoza Galván', N'pedro.espinoza@outlook.com', 0),
(107, N'Rosalía Galván Salgado', N'rosalia.galvan@gmail.mx', 0),
(108, N'Emilio Salgado Barajas', N'emilio.salgado@hotmail.com', 0),
(109, N'Yolanda Barajas Grimaldo', N'yolanda.barajas@live.com.mx', 1),
(110, N'Salvador Grimaldo Cedillo', N'salvador.grimaldo@gmail.com', 0),
(111, N'Martha Cedillo Plascencia', N'martha.cedillo@outlook.com', 0),
(112, N'Fernando Plascencia Pulido', N'fernando.plascencia@gmail.mx', 0),
(113, N'Irene Pulido Santacruz', N'irene.pulido@hotmail.com', 1),
(114, N'Hugo Santacruz Velázquez', N'hugo.santacruz@gmail.com', 0),
(115, N'Olivia Velázquez Alatorre', N'olivia.velazquez@icloud.com', 0),
(116, N'Manuel Alatorre Verdugo', N'manuel.alatorre@outlook.com', 0),
(117, N'Isabel Verdugo Ballesteros', N'isabel.verdugo@gmail.mx', 1),
(118, N'Vicente Ballesteros Uribe', N'vicente.ballesteros@hotmail.com', 0),
(119, N'Julia Uribe Meléndez', N'julia.uribe@live.com.mx', 0),
(120, N'Ramón Meléndez Cárdenas', N'ramon.melendez@gmail.com', 0),
(121, N'Consuelo Cárdenas Quiñones', N'consuelo.cardenas@outlook.com', 1),
(122, N'Antonio Quiñones Loya', N'antonio.quiñones@gmail.mx', 0),
(123, N'Graciela Loya Frías', N'graciela.loya@hotmail.com', 0),
(124, N'Gerardo Frías Chapa', N'gerardo.frias@gmail.com', 0),
(125, N'Blanca Chapa Alanís', N'blanca.chapa@icloud.com', 1),
(126, N'Feliciano Alanís Gaona', N'feliciano.alanis@outlook.com', 0),
(127, N'Rosa Gaona Bahena', N'rosa.gaona@gmail.mx', 0),
(128, N'Leopoldo Bahena Carbajal', N'leopoldo.bahena@hotmail.com', 0),
(129, N'Celia Carbajal Alarcón', N'celia.carbajal@live.com.mx', 1),
(130, N'Modesto Alarcón Briceño', N'modesto.alarcon@gmail.com', 0),
(131, N'Juana Briceño Vallejo', N'juana.briceño@outlook.com', 0),
(132, N'Pascual Vallejo Montano', N'pascual.vallejo@gmail.mx', 0),
(133, N'Leticia Montano Zaragoza', N'leticia.montano@hotmail.com', 1),
(134, N'Efrén Zaragoza Negrete', N'efren.zaragoza@gmail.com', 0),
(135, N'Hilda Negrete Borrego', N'hilda.negrete@icloud.com', 0),
(136, N'Clemente Borrego Galarza', N'clemente.borrego@outlook.com', 0),
(137, N'Ofelia Galarza Bustos', N'ofelia.galarza@gmail.mx', 1),
(138, N'Anselmo Bustos Malagón', N'anselmo.bustos@hotmail.com', 0),
(139, N'Elvira Malagón Olmedo', N'elvira.malagon@live.com.mx', 0),
(140, N'Bonifacio Olmedo Villalpando', N'bonifacio.olmedo@gmail.com', 0),
(141, N'Esperanza Villalpando Jáuregui', N'esperanza.villalpando@outlook.com', 1),
(142, N'Eusebio Jáuregui Cuellar', N'eusebio.jauregui@gmail.mx', 0),
(143, N'Antonia Cuellar Robledo', N'antonia.cuellar@hotmail.com', 0),
(144, N'Hipólito Robledo Zúñiga', N'hipolito.robledo@gmail.com', 0),
(145, N'Adela Zúñiga Arcos', N'adela.zuñiga@icloud.com', 1),
(146, N'Benito Arcos Rivas', N'benito.arcos@outlook.com', 0),
(147, N'Inés Rivas Palafox', N'ines.rivas@gmail.mx', 0),
(148, N'Fidencio Palafox Escamilla', N'fidencio.palafox@hotmail.com', 0),
(149, N'Engracia Escamilla Castañeda', N'engracia.escamilla@live.com.mx', 1),
(150, N'Primitivo Castañeda Cerda', N'primitivo.castañeda@gmail.com', 0);


-- Registros 151-200
INSERT INTO [dbo].[cliente] ([CustomerID], [FullName], [Email], [IsActive]) VALUES
(151, N'Amalia Cerda Melchor', N'amalia.cerda@outlook.com', 0),
(152, N'Heriberto Melchor Jaimes', N'heriberto.melchor@gmail.mx', 0),
(153, N'Eulalia Jaimes Téllez', N'eulalia.jaimes@hotmail.com', 1),
(154, N'Gumersindo Téllez Gracia', N'gumersindo.tellez@gmail.com', 0),
(155, N'Agripina Gracia Munguía', N'agripina.gracia@icloud.com', 0),
(156, N'Laureano Munguía Mojica', N'laureano.munguia@outlook.com', 0),
(157, N'Ernestina Mojica Arellano', N'ernestina.mojica@gmail.mx', 1),
(158, N'Casimiro Arellano Villeda', N'casimiro.arellano@hotmail.com', 0),
(159, N'Eustaquia Villeda Alcántar', N'eustaquia.villeda@live.com.mx', 0),
(160, N'Macario Alcántar Verduzco', N'macario.alcantar@gmail.com', 0),
(161, N'Visitación Verduzco Villaseñor', N'visitacion.verduzco@outlook.com', 1),
(162, N'Trinidad Villaseñor Murillo', N'trinidad.villaseñor@gmail.mx', 0),
(163, N'Socorro Murillo Carranza', N'socorro.murillo@hotmail.com', 0),
(164, N'Candelario Carranza Galindo', N'candelario.carranza@gmail.com', 0),
(165, N'Refugio Galindo Bañuelos', N'refugio.galindo@icloud.com', 1),
(166, N'Zenón Bañuelos Chaires', N'zenon.bañuelos@outlook.com', 0),
(167, N'Librada Chaires Grijalva', N'librada.chaires@gmail.mx', 0),
(168, N'Anacleto Grijalva Pantoja', N'anacleto.grijalva@hotmail.com', 0),
(169, N'Efigenia Pantoja Sedano', N'efigenia.pantoja@live.com.mx', 1),
(170, N'Indalecio Sedano Rentería', N'indalecio.sedano@gmail.com', 0),
(171, N'Apolonia Rentería Marroquín', N'apolonia.renteria@outlook.com', 0),
(172, N'Eleuterio Marroquín Amador', N'eleuterio.marroquin@gmail.mx', 0),
(173, N'Dorotea Amador Montelongo', N'dorotea.amador@hotmail.com', 1),
(174, N'Wenceslao Montelongo Galván', N'wenceslao.montelongo@gmail.com', 0),
(175, N'Prudencia Galván Magaña', N'prudencia.galvan@icloud.com', 0),
(176, N'Dionisio Magaña Granados', N'dionisio.magaña@outlook.com', 0),
(177, N'Inocencia Granados Olivas', N'inocencia.granados@gmail.mx', 1),
(178, N'Tiburcio Olivas Terán', N'tiburcio.olivas@hotmail.com', 0),
(179, N'Pascuala Terán Quiroz', N'pascuala.teran@live.com.mx', 0),
(180, N'Serafín Quiroz Saldaña', N'serafin.quiroz@gmail.com', 0),
(181, N'Brígida Saldaña Valles', N'brigida.saldaña@outlook.com', 1),
(182, N'Timoteo Valles Gurrola', N'timoteo.valles@gmail.mx', 0),
(183, N'Eutiquia Gurrola Valadez', N'eutiquia.gurrola@hotmail.com', 0),
(184, N'Toribio Valadez Escobedo', N'toribio.valadez@gmail.com', 0),
(185, N'Marciana Escobedo Jurado', N'marciana.escobedo@icloud.com', 1),
(186, N'Nicéforo Jurado Godínez', N'niceforo.jurado@outlook.com', 0),
(187, N'Gaudencia Godínez Lemus', N'gaudencia.godinez@gmail.mx', 0),
(188, N'Regino Lemus Llamas', N'regino.lemus@hotmail.com', 0),
(189, N'Teodolinda Llamas Macías', N'teodolinda.llamas@live.com.mx', 1),
(190, N'Aurelio Macías Mena', N'aurelio.macias@gmail.com', 0),
(191, N'Petronila Mena Mireles', N'petronila.mena@outlook.com', 0),
(192, N'Onésimo Mireles Nevárez', N'onesimo.mireles@gmail.mx', 0),
(193, N'Hermelinda Nevárez Nájera', N'hermelinda.nevarez@hotmail.com', 1),
(194, N'Ambrocio Nájera Osorio', N'ambrocio.najera@gmail.com', 0),
(195, N'Eustolia Osorio Perales', N'eustolia.osorio@icloud.com', 0),
(196, N'Donato Perales Perea', N'donato.perales@outlook.com', 0),
(197, N'Rafaela Perea Prado', N'rafaela.perea@gmail.mx', 1),
(198, N'Filemón Prado Puente', N'filemon.prado@hotmail.com', 0),
(199, N'Micaela Puente Puentes', N'micaela.puente@live.com.mx', 0),
(200, N'Epifanio Puentes Quintero', N'epifanio.puentes@gmail.com', 0);


-- Registros 201-250
INSERT INTO [dbo].[cliente] ([CustomerID], [FullName], [Email], [IsActive]) VALUES
(201, N'Florencia Quintero Recio', N'florencia.quintero@outlook.com', 1),
(202, N'Lauro Recio Rivas', N'lauro.recio@gmail.mx', 0),
(203, N'Tomasa Rivas Rodarte', N'tomasa.rivas@hotmail.com', 0),
(204, N'Sisenando Rodarte Sauceda', N'sisenando.rodarte@gmail.com', 0),
(205, N'Hilaria Sauceda Segovia', N'hilaria.sauceda@icloud.com', 1),
(206, N'Severiano Segovia Sifuentes', N'severiano.segovia@outlook.com', 0),
(207, N'Luzgarda Sifuentes Solís', N'luzgarda.sifuentes@gmail.mx', 0),
(208, N'Telesforo Solís Sosa', N'telesforo.solis@hotmail.com', 0),
(209, N'Sotera Sosa Tovar', N'sotera.sosa@live.com.mx', 1),
(210, N'Ursulo Tovar Trujillo', N'ursulo.tovar@gmail.com', 0),
(211, N'Urbana Trujillo Urbina', N'urbana.trujillo@outlook.com', 0),
(212, N'Valente Urbina Valdés', N'valente.urbina@gmail.mx', 0),
(213, N'Vicenta Valdés Valle', N'vicenta.valdes@hotmail.com', 1),
(214, N'Wilebaldo Valle Valles', N'wilebaldo.valle@gmail.com', 0),
(215, N'Xenia Valles Vara', N'xenia.valles@icloud.com', 0),
(216, N'Yadira Vara Varela', N'yadira.vara@outlook.com', 0),
(217, N'Zacarías Varela Vargas', N'zacarias.varela@gmail.mx', 1),
(218, N'Albina Vargas Vega', N'albina.vargas@hotmail.com', 0),
(219, N'Braulio Vega Vela', N'braulio.vega@live.com.mx', 0),
(220, N'Celia Vela Velasco', N'celia.vela@gmail.com', 0),
(221, N'Delfino Velasco Velázquez', N'delfino.velasco@outlook.com', 1),
(222, N'Eufemia Velázquez Vélez', N'eufemia.velázquez@gmail.mx', 0),
(223, N'Fausto Vélez Venegas', N'fausto.velez@hotmail.com', 0),
(224, N'Gorgonia Venegas Vera', N'gorgonia.venegas@gmail.com', 0),
(225, N'Hermilo Vera Verduzco', N'hermilo.vera@icloud.com', 1),
(226, N'Isidra Verduzco Vidales', N'isidra.verduzco@outlook.com', 0),
(227, N'Justino Vidales Villagómez', N'justino.vidales@gmail.mx', 0),
(228, N'Katia Villagómez Villalobos', N'katia.villagomez@hotmail.com', 0),
(229, N'Lázaro Villalobos Villalpando', N'lazaro.villalobos@live.com.mx', 1),
(230, N'Margarita Villalpando Villarreal', N'margarita.villalpando@gmail.com', 0),
(231, N'Nabor Villarreal Villegas', N'nabor.villarreal@outlook.com', 0),
(232, N'Otilia Villegas Yáñez', N'otilia.villegas@gmail.mx', 0),
(233, N'Plácido Yáñez Zambrano', N'placido.yañez@hotmail.com', 1),
(234, N'Quirino Zambrano Zamora', N'quirino.zambrano@gmail.com', 0),
(235, N'Ricarda Zamora Zapata', N'ricarda.zamora@icloud.com', 0),
(236, N'Servando Zapata Zaragoza', N'servando.zapata@outlook.com', 0),
(237, N'Tránsito Zaragoza Zavala', N'transito.zaragoza@gmail.mx', 1),
(238, N'Ubaldo Zavala Zepeda', N'ubaldo.zavala@hotmail.com', 0),
(239, N'Virginia Zepeda Zúñiga', N'virginia.zepeda@live.com.mx', 0),
(240, N'Waldo Zúñiga Abad', N'waldo.zuñiga@gmail.com', 0),
(241, N'Ximena Abad Acevedo', N'ximena.abad@outlook.com', 1),
(242, N'Yahir Acevedo Acosta', N'yahir.acevedo@gmail.mx', 0),
(243, N'Zita Acosta Alanís', N'zita.acosta@hotmail.com', 0),
(244, N'Abel Alanís Alarcón', N'abel.alanis@gmail.com', 0),
(245, N'Bárbara Alarcón Alba', N'barbara.alarcon@icloud.com', 1),
(246, N'Ciro Alba Alcántar', N'ciro.alba@outlook.com', 0),
(247, N'Dora Alcántar Alfaro', N'dora.alcantar@gmail.mx', 0),
(248, N'Elías Alfaro Almazán', N'elias.alfaro@hotmail.com', 0),
(249, N'Fabiola Almazán Alonso', N'fabiola.almazan@live.com.mx', 1),
(250, N'Gino Alonso Alvarado', N'gino.alonso@gmail.com', 0);


    -- 3. Deshabilitar inserción de identidad
    SET IDENTITY_INSERT [dbo].[cliente] OFF;

    -- 4. Sincronizar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[cliente]', RESEED, 250);

    -- 5. Confirmar transacción
    COMMIT TRANSACTION;
    PRINT 'Carga de 250 clientes completada exitosamente.';

END TRY
BEGIN CATCH
    -- Manejo de errores
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;
GO

