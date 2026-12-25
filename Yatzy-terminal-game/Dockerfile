# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
# For more information, please see https://aka.ms/containercompat

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
WORKDIR /app

# folder for the database, writabole by the non-root user
RUN mkdir /data && chown $APP_UID /data
ENV YATZY_DB=/data/yatzy.db
USER $APP_UID

# Used to build the app
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Yatzy-terminal-game/Yatzy-terminal-game.csproj", "Yatzy-terminal-game/"]
RUN dotnet restore "./Yatzy-terminal-game/Yatzy-terminal-game.csproj"
COPY . .
WORKDIR "/src/Yatzy-terminal-game"
RUN dotnet build "./Yatzy-terminal-game.csproj" -c $BUILD_CONFIGURATION -o /app/build


#Used to publish the app
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Yatzy-terminal-game.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# Final Image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Yatzy-terminal-game.dll"]