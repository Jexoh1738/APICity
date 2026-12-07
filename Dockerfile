# ---- build ----
# IMPORTANT: use the same version as <TargetFramework> in your .csproj
# (net10.0 -> 10.0, net11.0 -> 11.0).
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY *.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# ---- run ----
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

# Render gives the app a PORT; listen on it. Trust Render's proxy headers (https redirect).
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENV ASPNETCORE_ENVIRONMENT=Production

# If your project file is not APICity.csproj, change APICity.dll to <YourProjectName>.dll
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000} dotnet APICity.dll"]
