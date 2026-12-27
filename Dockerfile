FROM mcr.microsoft.com/dotnet/sdk:6.0-alpine AS build

WORKDIR /src

COPY ESTG-Movies-Social-Network/ESTG-Movies-Social-Network/ ./

RUN dotnet restore
RUN dotnet publish -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:6.0-alpine AS final

RUN apk add --no-cache icu-libs
RUN adduser -D -u 10001 appuser

WORKDIR /app

COPY --from=build /app ./

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV ASPNETCORE_URLS=http://+:80

USER appuser

EXPOSE 80

ENTRYPOINT ["dotnet", "ESTG-Movies-Social-Network.dll"]