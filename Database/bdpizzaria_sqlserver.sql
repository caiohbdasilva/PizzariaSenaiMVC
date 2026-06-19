-- =====================================================================
-- Banco de Dados: bdpizzaria
-- Adaptado para SQL Server (T-SQL) a partir do script original enviado
-- (que estava em sintaxe MySQL: AUTO_INCREMENT, BOOLEAN, etc.)
--
-- Equivalências aplicadas nesta adaptação:
--   AUTO_INCREMENT  ->  IDENTITY(1,1)
--   BOOLEAN         ->  BIT
--   CURRENT_TIMESTAMP (default) -> GETDATE()
--
-- A estrutura das tabelas (nomes de colunas e tipos de dados) foi mantida
-- fiel ao arquivo bdpizzaria.sql original enviado pelo usuário.
-- =====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'bdpizzaria')
BEGIN
    CREATE DATABASE bdpizzaria;
END
GO

USE bdpizzaria;
GO

-- ---------------------------------------------------------------------
-- Tabela: cliente
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'cliente')
BEGIN
    CREATE TABLE cliente (
        id_cliente      INT IDENTITY(1,1) PRIMARY KEY,
        nome            VARCHAR(100) NOT NULL,
        email           VARCHAR(100) UNIQUE NOT NULL,
        telefone        VARCHAR(20) NOT NULL,
        data_cadastro   DATETIME DEFAULT GETDATE()
    );
END
GO

-- ---------------------------------------------------------------------
-- Tabela: funcionario
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'funcionario')
BEGIN
    CREATE TABLE funcionario (
        id_funcionario  INT IDENTITY(1,1) PRIMARY KEY,
        nome            VARCHAR(100) NOT NULL,
        cargo           VARCHAR(50) NOT NULL,
        salario         DECIMAL(10, 2) NOT NULL,
        ativo           BIT DEFAULT 1
    );
END
GO

-- ---------------------------------------------------------------------
-- Tabela: pizza  (entidade "Produto" do sistema MVC)
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'pizza')
BEGIN
    CREATE TABLE pizza (
        id_pizza                INT IDENTITY(1,1) PRIMARY KEY,
        nome                    VARCHAR(100) NOT NULL,
        descricao               TEXT,
        preco                   DECIMAL(10, 2) NOT NULL,
        tempo_preparo_minutos   INT NOT NULL,
        disponivel              BIT DEFAULT 1
    );
END
GO

-- ---------------------------------------------------------------------
-- (Opcional) Dados iniciais de exemplo para já ver a listagem funcionando
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM pizza)
BEGIN
    INSERT INTO pizza (nome, descricao, preco, tempo_preparo_minutos, disponivel)
    VALUES
        ('O Padrão ISO 9000', 'A clássica receita italiana com a precisão de um processo certificado.', 89.90, 25, 1),
        ('A Fundição', 'Calabresa artesanal e cebola caramelizada.', 79.90, 30, 1),
        ('A Injeção', 'Frango desfiado com cremoso Catupiry.', 84.90, 28, 1),
        ('Marguerita de Precisão', 'Tomate, manjericão fresco e muçarela de búfala.', 72.00, 22, 0);
END
GO
