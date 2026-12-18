
USE FinShark;

DROP PROCEDURE IF EXISTS sp_GetAllStocks;

DELIMITER $$

CREATE PROCEDURE sp_GetAllStocks(
    IN p_Symbol VARCHAR(100),
    IN p_CompanyName VARCHAR(255),
    IN p_SortBy VARCHAR(50),
    IN p_IsDescending BOOLEAN,
    IN p_PageNumber INT,
    IN p_PageSize INT
)
BEGIN
    DECLARE v_Offset INT;

    SET v_Offset = (p_PageNumber - 1) * p_PageSize;

    DROP TEMPORARY TABLE IF EXISTS tmp_stock_page;

    CREATE TEMPORARY TABLE tmp_stock_page AS
    SELECT Id
    FROM Stocks
    WHERE
        (p_Symbol IS NULL OR p_Symbol = ''
            OR Symbol LIKE CONCAT('%', p_Symbol, '%'))
        AND
        (p_CompanyName IS NULL OR p_CompanyName = ''
            OR CompanyName LIKE CONCAT('%', p_CompanyName, '%'))
    ORDER BY
        CASE
            WHEN LOWER(p_SortBy) = 'symbol'
                AND p_IsDescending = FALSE
            THEN Symbol
        END ASC,
        CASE
            WHEN LOWER(p_SortBy) = 'symbol'
                AND p_IsDescending = TRUE
            THEN Symbol
        END DESC
    LIMIT v_Offset, p_PageSize;

    -- RESULT SET 1: STOCKS
    SELECT
        s.Id,
        s.Symbol,
        s.CompanyName,
        s.Purchase,
        s.LastDiv,
        s.Industry,
        s.MarketCap
    FROM Stocks s
    INNER JOIN tmp_stock_page t
        ON s.Id = t.Id
    ORDER BY
        CASE
            WHEN LOWER(p_SortBy) = 'symbol'
                AND p_IsDescending = FALSE
            THEN s.Symbol
        END ASC,
        CASE
            WHEN LOWER(p_SortBy) = 'symbol'
                AND p_IsDescending = TRUE
            THEN s.Symbol
        END DESC;

    -- RESULT SET 2: COMMENTS WITH USERNAME
    SELECT
        c.Id,
        c.StockId,
        c.Title,
        c.Content,
        c.CreatedOn,
        c.AppUserId,
        u.UserName AS CreatedBy
    FROM Comments c
    INNER JOIN tmp_stock_page t
        ON c.StockId = t.Id
    LEFT JOIN AspNetUsers u
        ON c.AppUserId = u.Id
    ORDER BY c.StockId, c.Id;

    DROP TEMPORARY TABLE IF EXISTS tmp_stock_page;

END $$

DELIMITER ;
