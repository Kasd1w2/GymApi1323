-- 2. feladat: új táblák (lessons, memberlesson) + mintaadatok
-- Futtatás: phpMyAdmin > gymdb > SQL fül (az adatbazis.sql importálása UTÁN)
USE `gymdb`;

DROP TABLE IF EXISTS `memberlesson`;
DROP TABLE IF EXISTS `lessons`;

CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int NOT NULL,
  `Level` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`) VALUES
('a1b2c3d4-0001-4a00-9000-000000000001', 'Spinning', 'Fehér Bence', 45, 2),
('a1b2c3d4-0002-4a00-9000-000000000002', 'Jóga', 'Lakatos Eszter', 60, 1),
('a1b2c3d4-0003-4a00-9000-000000000003', 'CrossFit', 'Balogh Ádám', 50, 3),
('a1b2c3d4-0004-4a00-9000-000000000004', 'Pilates', 'Simon Kata', 55, 1),
('a1b2c3d4-0005-4a00-9000-000000000005', 'Kick-box', 'Farkas Tamás', 60, 2);

CREATE TABLE `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL,
  PRIMARY KEY (`MemberId`, `LessonId`),
  KEY `LessonId` (`LessonId`),
  CONSTRAINT `memberlesson_ibfk_1` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `memberlesson_ibfk_2` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `memberlesson` (`MemberId`, `LessonId`) VALUES
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'a1b2c3d4-0001-4a00-9000-000000000001'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'a1b2c3d4-0003-4a00-9000-000000000003'),
('42342b60-476d-5ec3-8853-230fe538914e', 'a1b2c3d4-0002-4a00-9000-000000000002'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'a1b2c3d4-0005-4a00-9000-000000000005'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'a1b2c3d4-0004-4a00-9000-000000000004'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'a1b2c3d4-0002-4a00-9000-000000000002');
