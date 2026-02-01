# STAGE 1: Build the application
# We use the 'sdk' image which has all the build tools (heavy)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file first (Better caching)
COPY *.csproj ./
# Restore dependencies (like NuGet restore)
RUN dotnet restore

# Copy the rest of the source code
COPY . .
# Build and Publish the app to a folder called /app/publish
RUN dotnet publish -c Release -o /app/publish

# STAGE 2: Run the application
# We switch to the 'aspnet' image (lightweight, no build tools)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the compiled files from Stage 1 into this new stage
COPY --from=build /app/publish .

# NETWORKING: .NET 8 containers listen on port 8080 by default
EXPOSE 8080

# The command to start the app
ENTRYPOINT ["dotnet", "Webapi.dll"]