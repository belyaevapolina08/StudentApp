-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: electronicarchive
-- ------------------------------------------------------
-- Server version	8.0.28

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `auditlog`
--

DROP TABLE IF EXISTS `auditlog`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `auditlog` (
  `log_id` int NOT NULL AUTO_INCREMENT,
  `user_login` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `action_type` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `action_time` datetime DEFAULT CURRENT_TIMESTAMP,
  `details` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`log_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `auditlog`
--

LOCK TABLES `auditlog` WRITE;
/*!40000 ALTER TABLE `auditlog` DISABLE KEYS */;
INSERT INTO `auditlog` VALUES (1,'Admin','Добавление','2026-11-23 21:48:45','Добавлен документ: hhhh'),(2,'Admin','Удаление','2026-11-23 21:50:29','Удален документ с ID: 31'),(3,'Admin','Одобрение','2026-11-25 17:50:16','Админ одобрил заявку ID 2'),(4,'Admin','Одобрение','2026-11-25 17:50:20','Админ одобрил заявку ID 3');
/*!40000 ALTER TABLE `auditlog` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `category_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `retention_period` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`category_id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'Orders','75 years'),(2,'Contracts','5 years'),(3,'Reports','10 years'),(4,'Letters','3 years'),(5,'Technical Passports','Permanent');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `documents`
--

DROP TABLE IF EXISTS `documents`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `documents` (
  `document_id` int NOT NULL AUTO_INCREMENT,
  `title` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `reg_number` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `status` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'Active',
  `created_date` date DEFAULT NULL,
  `employee_id` int DEFAULT NULL,
  `category_id` int DEFAULT NULL,
  `is_secret` tinyint(1) DEFAULT '0',
  PRIMARY KEY (`document_id`),
  UNIQUE KEY `reg_number` (`reg_number`),
  KEY `employee_id` (`employee_id`),
  KEY `category_id` (`category_id`),
  CONSTRAINT `documents_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`) ON DELETE SET NULL,
  CONSTRAINT `documents_ibfk_2` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `documents`
--

LOCK TABLES `documents` WRITE;
/*!40000 ALTER TABLE `documents` DISABLE KEYS */;
INSERT INTO `documents` VALUES (1,'Document number 1','REG-0001','Active','2026-07-24',1,2,1),(2,'Document number 2','REG-0002','Active','2026-09-07',2,3,1),(3,'Document number 3','REG-0003','Active','2026-03-30',5,2,0),(4,'Document number 4','REG-0004','Active','2026-07-22',3,3,0),(5,'Document number 5','REG-0005','Active','2026-08-31',3,4,0),(6,'Document number 6','REG-0006','Active','2026-11-11',1,2,0),(7,'Document number 7','REG-0007','Active','2026-08-25',2,5,0),(8,'Document number 8','REG-0008','Active','2026-03-17',4,5,0),(9,'Document number 9','REG-0009','Active','2026-09-27',4,3,0),(10,'Document number 10','REG-0010','Active','2026-03-13',2,2,0),(11,'Document number 11','REG-0011','Active','2026-06-09',3,2,0),(12,'Document number 12','REG-0012','Active','2026-04-23',2,3,0),(13,'Document number 13','REG-0013','Active','2026-07-29',2,5,0),(14,'Document number 14','REG-0014','Active','2026-05-11',5,4,0),(15,'Document number 15','REG-0015','Active','2026-11-02',1,2,0),(16,'Document number 16','REG-0016','Active','2026-01-11',4,4,0),(17,'Document number 17','REG-0017','Active','2026-05-27',2,3,0),(18,'Document number 18','REG-0018','Active','2025-12-05',3,5,0),(19,'Document number 19','REG-0019','Active','2026-01-18',3,5,0),(20,'Document number 20','REG-0020','Active','2026-06-16',2,4,0),(21,'Document number 21','REG-0021','Active','2025-12-06',4,3,0),(22,'Document number 22','REG-0022','Active','2026-10-13',2,1,0),(23,'Document number 23','REG-0023','Active','2026-01-29',4,5,0),(24,'Document number 24','REG-0024','Active','2026-10-08',1,3,0),(25,'Document number 25','REG-0025','Active','2026-03-05',2,1,0),(26,'Document number 26','REG-0026','Active','2026-10-12',1,4,0),(27,'Document number 27','REG-0027','Active','2026-06-13',1,2,0),(28,'Document number 28','REG-0028','Active','2026-07-21',4,2,0),(29,'Document number 29','REG-0029','Active','2026-08-23',3,5,0),(30,'Document number 30','REG-0030','Active','2026-04-23',3,3,0);
/*!40000 ALTER TABLE `documents` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'STRICT_TRANS_TABLES,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`belka`@`%`*/ /*!50003 TRIGGER `AfterDocumentInsert` AFTER INSERT ON `documents` FOR EACH ROW BEGIN
    INSERT INTO Metadata (document_id, author, document_date, keywords)
    VALUES (NEW.document_id, 'Auto-generated', CURDATE(), 'new document, auto');
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `documentversions`
--

DROP TABLE IF EXISTS `documentversions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `documentversions` (
  `version_id` int NOT NULL AUTO_INCREMENT,
  `document_id` int DEFAULT NULL,
  `version_number` int DEFAULT NULL,
  `file_path` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `file_size` int DEFAULT NULL,
  PRIMARY KEY (`version_id`),
  KEY `document_id` (`document_id`),
  CONSTRAINT `documentversions_ibfk_1` FOREIGN KEY (`document_id`) REFERENCES `documents` (`document_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `documentversions`
--

LOCK TABLES `documentversions` WRITE;
/*!40000 ALTER TABLE `documentversions` DISABLE KEYS */;
INSERT INTO `documentversions` VALUES (1,1,1,'/files/doc1_v1.pdf',1024),(2,1,2,'/files/doc1_v2.pdf',2048),(3,2,1,'/files/doc2_v1.pdf',1500);
/*!40000 ALTER TABLE `documentversions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `employees`
--

DROP TABLE IF EXISTS `employees`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employees` (
  `employee_id` int NOT NULL AUTO_INCREMENT,
  `email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `login` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `password` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `gender` varchar(10) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `role` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT 'Employee',
  `last_name` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `first_name` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `middle_name` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`employee_id`),
  UNIQUE KEY `login` (`login`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `employees`
--

LOCK TABLES `employees` WRITE;
/*!40000 ALTER TABLE `employees` DISABLE KEYS */;
INSERT INTO `employees` VALUES (1,'lydqry@pdlo.ux','ivan','202CB962AC59075B964B07152D234B70','Male','Admin','Ivanov','Ivan','Ivanovich'),(2,'shwuryd@pdlo.ux','anna','827CCB0EEA8A706C4C34A16891F84E7B','Female','Employee','Petrova','Anna','Sergeevna'),(3,'vlgrury@pdlo.ux','petr','21232F297A57A5A743894A0E4A801FC3','Male','Employee','Sidorov','Petr','Alekseevich'),(4,'nxcqhwvryd@pdlo.ux','maria','D8578EDF8458CE06FBC5BB76A58C5CA4','Female','Employee','Kuznetsova','Maria','Igorevna'),(5,'vpluqry@pdlo.ux','alex','5F4DCC3B5AA765D61D8327DEB882CF99','Male','Employee','Smirnov','Aleksey','Vladimirovich'),(6,'whvw@pdlo.ux','test','827CCB0EEA8A706C4C34A16891F84E7B','Female','Employee','Мирная','Виктория','Ивановна');
/*!40000 ALTER TABLE `employees` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `metadata`
--

DROP TABLE IF EXISTS `metadata`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `metadata` (
  `metadata_id` int NOT NULL AUTO_INCREMENT,
  `document_id` int DEFAULT NULL,
  `author` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `document_date` date DEFAULT NULL,
  `keywords` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`metadata_id`),
  UNIQUE KEY `document_id` (`document_id`),
  CONSTRAINT `metadata_ibfk_1` FOREIGN KEY (`document_id`) REFERENCES `documents` (`document_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `metadata`
--

LOCK TABLES `metadata` WRITE;
/*!40000 ALTER TABLE `metadata` DISABLE KEYS */;
INSERT INTO `metadata` VALUES (1,1,'Ivanov I.I.','2023-10-01','order, HR'),(2,2,'Petrova A.S.','2023-10-02','contract, rent'),(3,3,'Sidorov P.A.','2023-10-03','report, finance'),(4,4,'Kuznetsova M.I.','2023-10-04','letter, partner'),(5,5,'Smirnov A.V.','2023-10-05','passport, tech');
/*!40000 ALTER TABLE `metadata` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `requests`
--

DROP TABLE IF EXISTS `requests`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `requests` (
  `request_id` int NOT NULL AUTO_INCREMENT,
  `employee_id` int DEFAULT NULL,
  `document_id` int DEFAULT NULL,
  `request_type` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `status` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'Pending',
  PRIMARY KEY (`request_id`),
  KEY `employee_id` (`employee_id`),
  KEY `document_id` (`document_id`),
  CONSTRAINT `requests_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`) ON DELETE CASCADE,
  CONSTRAINT `requests_ibfk_2` FOREIGN KEY (`document_id`) REFERENCES `documents` (`document_id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `requests`
--

LOCK TABLES `requests` WRITE;
/*!40000 ALTER TABLE `requests` DISABLE KEYS */;
INSERT INTO `requests` VALUES (1,2,1,'Issuance','Approved'),(2,3,2,'Issuance','Approved'),(3,4,3,'Placement','Approved'),(4,2,1,'oo','Rejected'),(5,2,1,'Для отчета','Rejected');
/*!40000 ALTER TABLE `requests` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-29 21:35:57
