#!/bin/bash
set -e

# Path to PostgreSQL binaries in Alpine
PG_BIN="/usr/bin"
PG_DATA="/var/lib/postgresql/data"

# Initialize PostgreSQL data directory if it's empty
if [ ! -d "$PG_DATA/base" ]; then
    echo "Initializing PostgreSQL in Alpine..."
    mkdir -p "$PG_DATA"
    chown -R postgres:postgres "$PG_DATA"
    sudo -u postgres "$PG_BIN/initdb" -D "$PG_DATA"
fi

# Start PostgreSQL
echo "Starting PostgreSQL..."
sudo -u postgres "$PG_BIN/pg_ctl" -D "$PG_DATA" -l /var/log/postgresql.log start

# Wait for Postgres to be ready
echo "Waiting for PostgreSQL to be ready..."
until sudo -u postgres "$PG_BIN/pg_isready"; do
  sleep 1
done

# Create the database and user if they don't exist
echo "Setting up database..."
sudo -u postgres psql -c "CREATE USER admin WITH PASSWORD 'password';" || true
sudo -u postgres psql -c "CREATE DATABASE antchat OWNER admin;" || true
sudo -u postgres psql -c "GRANT ALL PRIVILEGES ON DATABASE antchat TO admin;" || true

# Start the ASP.NET Core app
echo "Starting AntChat on Alpine..."
cd /app
dotnet AntChat.dll
