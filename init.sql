CREATE EXTENSION IF NOT EXISTS postgis;
CREATE EXTENSION IF NOT EXISTS fuzzystrmatch;
CREATE EXTENSION IF NOT EXISTS postgis_tiger_geocoder;
CREATE EXTENSION IF NOT EXISTS postgis_topology;

CREATE TABLE IF NOT EXISTS printers (
    id SERIAL PRIMARY KEY,
    name TEXT,
    description TEXT,
    owner_id VARCHAR(255),
    location geography(Point,4326),
    status SMALLINT,
    created_at TIMESTAMPTZ DEFAULT now()
);

CREATE INDEX IF NOT EXISTS idx_printers_location ON printers USING gist(location);
CREATE INDEX IF NOT EXISTS idx_printers_status ON printers(status);

CREATE TABLE IF NOT EXISTS orders (
    id SERIAL PRIMARY KEY,
    user_id VARCHAR(255),
    printer_id SMALLINT,
    description VARCHAR(255),
    file_to_print VARCHAR(500),
    status SMALLINT,
    created_at TIMESTAMPTZ DEFAULT now()
);
