#!/bin/bash
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" <<-EOSQL
    CREATE DATABASE patients_db;
    CREATE DATABASE doctors_db;
    CREATE DATABASE appointments_db;
    CREATE DATABASE documents_db;
EOSQL

echo "Databases created successfully!"
