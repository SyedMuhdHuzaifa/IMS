FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG IMS_PROJECT=IMS_API
WORKDIR /source
COPY . .
RUN dotnet publish "$IMS_PROJECT/$IMS_PROJECT.csproj" -c Release -o /publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
ARG IMS_PROJECT=IMS_API
ENV IMS_ASSEMBLY=$IMS_PROJECT.dll ASPNETCORE_HTTP_PORTS=8080
WORKDIR /app
COPY --from=build /publish ./
RUN install -d -o "$APP_UID" /keys
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet \"$IMS_ASSEMBLY\""]
