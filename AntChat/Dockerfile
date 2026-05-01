# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app

# Install PostgreSQL, bash, sudo, and sed for Alpine
RUN apk update && apk add --no-cache \
    postgresql \
    postgresql-client \
    bash \
    sudo \
    sed \
    && mkdir -p /run/postgresql \
    && chown -R postgres:postgres /run/postgresql \
    && touch /var/log/postgresql.log \
    && chown postgres:postgres /var/log/postgresql.log

# Copy the published app
COPY --from=build /app/publish .

# Copy and fix line endings for entrypoint
COPY entrypoint.sh .
RUN sed -i 's/\r$//' entrypoint.sh
RUN chmod +x entrypoint.sh

# Environment variables
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

# Run everything via the entrypoint script
ENTRYPOINT ["/bin/bash", "./entrypoint.sh"]
