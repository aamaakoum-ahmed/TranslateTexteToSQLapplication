-- Utilisateur lecture seule
CREATE USER app_readonly WITH PASSWORD 'ReadOnly!2026';
GRANT CONNECT ON DATABASE demo_sql TO app_readonly;
GRANT USAGE ON SCHEMA public TO app_readonly;

-- Tables de démo
CREATE TABLE clients (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(150) NOT NULL,
    email VARCHAR(255) UNIQUE,
    ville VARCHAR(100)
);

CREATE TABLE vendeurs (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(150) NOT NULL,
    zone VARCHAR(100)
);

CREATE TABLE ventes2026 (
    id SERIAL PRIMARY KEY,
    client_id INT REFERENCES clients(id),
    vendeur_id INT REFERENCES vendeurs(id),
    montant NUMERIC(12,2) NOT NULL,
    date_vente DATE NOT NULL
);

CREATE TABLE produits (
    id SERIAL PRIMARY KEY,
    libelle VARCHAR(150) NOT NULL,
    prix_unitaire NUMERIC(12,2)
);

-- Données d'exemple
INSERT INTO clients (nom, email, ville) VALUES
 ('Alice Dupont', 'alice@example.com', 'Paris'),
 ('Bob Martin', 'bob@example.com', 'Lyon'),
 ('Victor Hugo', 'victor@example.com', 'Besançon');

INSERT INTO vendeurs (nom, zone) VALUES
 ('Victor', 'Nord'),
 ('Sophie', 'Sud'),
 ('Marc', 'Est');

INSERT INTO ventes2026 (client_id, vendeur_id, montant, date_vente) VALUES
 (1, 1, 150.00, '2026-01-15'),
 (2, 2, 200.50, '2026-02-10'),
 (3, 1, 300.00, '2026-03-05');

INSERT INTO produits (libelle, prix_unitaire) VALUES
 ('Ordinateur', 1200.00),
 ('Souris', 25.00),
 ('Clavier', 45.00);

-- Droits SELECT
GRANT SELECT ON ALL TABLES IN SCHEMA public TO app_readonly;
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT ON TABLES TO app_readonly;