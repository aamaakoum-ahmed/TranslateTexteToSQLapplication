CREATE DATABASE IF NOT EXISTS BD_Propositions
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE BD_Propositions;

CREATE TABLE IF NOT EXISTS BD_propositions (
    id CHAR(36) PRIMARY KEY,
    question TEXT NOT NULL,
    proposal_text TEXT NOT NULL,
    sql_generated TEXT NULL,
    intent VARCHAR(20) NOT NULL,
    statut VARCHAR(20) NOT NULL DEFAULT 'pending',
    date_creation DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    date_expiration DATETIME NOT NULL,
    date_decision DATETIME NULL,
    INDEX idx_date_creation (date_creation),
    INDEX idx_statut (statut)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;