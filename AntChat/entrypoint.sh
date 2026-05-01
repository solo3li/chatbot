#!/bin/bash
set -e

# Initialize PostgreSQL data directory if it's empty
if [ ! -d "/var/lib/postgresql/data/base" ]; then
    echo "Initializing PostgreSQL..."
    mkdir -p /var/lib/postgresql/data
    chown -R postgres:postgres /var/lib/postgresql/data
    sudo -u postgres /usr/lib/postgresql/15/bin/initdb -D /var/lib/postgresql/data
fi

# Start PostgreSQL
echo "Starting PostgreSQL..."
sudo -u postgres /usr/lib/postgresql/15/bin/pg_ctl -D /var/lib/postgresql/data -l /var/log/postgresql/postgresql.log start

# Wait for Postgres to be ready
echo "Waiting for PostgreSQL to be ready..."
until sudo -u postgres /usr/lib/postgresql/15/bin/pg_isready; do
  sleep 1
done

# Create the database and user if they don't exist
echo "Setting up database..."
sudo -u postgres psql -c "CREATE USER admin WITH PASSWORD 'password';" || true
sudo -u postgres psql -c "CREATE DATABASE antchat OWNER admin;" || true
sudo -u postgres psql -c "GRANT ALL PRIVILEGES ON DATABASE antchat TO admin;" || true

# Start the ASP.NET Core app
echo "Starting AntChat..."
cd /app
dotnet AntChat.dll
