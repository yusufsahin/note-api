###############################################################################
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ./NoteApi.csproj ./
RUN dotnet restore "NoteApi.csproj"

# Copy everything and build
COPY . ./
RUN dotnet publish "NoteApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

###############################################################################
# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Ensure Kestrel binds to 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "NoteApi.dll"]

