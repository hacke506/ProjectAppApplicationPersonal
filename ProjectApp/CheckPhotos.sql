-- Проверка таблицы Users на наличие фотографий PNG

-- Решение 1: Посмотреть все данные в таблице Users
SELECT UserID, Login, Email, Photo 
FROM Users;

-- Решение 2: Посчитать сколько записей с фотографиями в Users
SELECT 
	COUNT(*) AS Всего_пользователей,
	SUM(CASE WHEN Photo IS NOT NULL AND Photo != '' THEN 1 ELSE 0 END) AS С_фото,
	SUM(CASE WHEN Photo LIKE '%.png' THEN 1 ELSE 0 END) AS PNG_файлы,
	SUM(CASE WHEN Photo LIKE '%.jpg' THEN 1 ELSE 0 END) AS JPG_файлы,
	SUM(CASE WHEN Photo LIKE '%.jpeg' THEN 1 ELSE 0 END) AS JPEG_файлы
FROM Users;

-- Решение 3: Список всех фотографий PNG в Users
SELECT UserID, Login, Photo 
FROM Users 
WHERE Photo LIKE '%.png';

-- Решение 4: Проверить таблицу Candidates (там тоже есть фото)
SELECT CandidateID, FirstName, LastName, Photo 
FROM Candidates 
WHERE Photo LIKE '%.png';
