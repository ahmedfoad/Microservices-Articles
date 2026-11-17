# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/Submission/Submission.API/Submission.API.csproj","Services/Submission/Submission.API/"]
COPY ["BuildingBlocks/Blocks.Exceptions/Blocks.Exceptions.csproj","BuildingBlocks/Blocks.Exceptions/"]
COPY ["Services/Submission/Submission.Application/Submission.Application.csproj","Services/Submission/Submission.Application/"]
COPY ["BuildingBlocks/Articles.Abstractions/Articles.Abstractions.csproj","BuildingBlocks/Articles.Abstractions/"]
COPY ["BuildingBlocks/Blocks.MediatR/Blocks.MediatR.csproj","BuildingBlocks/Blocks.MediatR/"]
COPY ["Services/Submission/Submission.Domain/Submission.Domain.csproj","Services/Submission/Submission.Domain/"]
COPY ["BuildingBlocks/Block.EntityFramework/Blocks.EntityFramework.csproj","BuildingBlocks/Block.EntityFramework/"]
COPY ["BuildingBlocks/Blocks.Domain/Blocks.Domain.csproj","BuildingBlocks/Blocks.Domain/"]
COPY ["Services/Submission/Submission.Persistence/Submission.Persistence.csproj","Services/Submission/Submission.Persistence/"]
RUN dotnet restore "./Services/Submission/Submission.API/Submission.API.csproj"
COPY . .
WORKDIR "/src/Services/Submission/Submission.API"

# This stage publishes the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Submission.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1
ENTRYPOINT ["dotnet", "Submission.API.dll"]