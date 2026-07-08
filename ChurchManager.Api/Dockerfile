# ── Stage 1 : Build ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# Copier les fichiers de projet UNIQUEMENT (couche cachée, réutilisable)
COPY ChurchManager.Api.csproj ./

# Restaurer les dépendances pour la cible Alpine/musl (nécessaire pour ReadyToRun)
RUN dotnet restore ChurchManager.Api.csproj -r linux-musl-x64 -p:PublishReadyToRun=true

# Copier le reste du code source
COPY . ./

# Publier en mode Release vers /app/publish (optimisations: ReadyToRun, SelfContained=false)
RUN dotnet publish ChurchManager.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    -r linux-musl-x64 \
    -p:PublishReadyToRun=true \
    -p:SelfContained=false

# ── Stage 2 : Runtime ────────────────────────────────────────────────────────
# Utiliser aspnet-alpine pour réduire la taille (base ~100MB vs 200MB)
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app

# Installer dépendances runtime (healthcheck + globalisation)
RUN apk add --no-cache curl icu-libs

# Créer utilisateur non-root pour la sécurité
RUN adduser -D -H -s /sbin/nologin appuser
USER appuser

# Copier les artefacts publiés du stage build
COPY --from=build --chown=appuser:appuser /app/publish .

# Variables d'environnement
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

EXPOSE 8080

# Healthcheck pour Kubernetes/Orchestration
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/api/health || exit 1

ENTRYPOINT ["dotnet", "ChurchManager.Api.dll"]
