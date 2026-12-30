
# مرحله اول: Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

WORKDIR /src

COPY ["ViewProject.csproj", "./"]

RUN dotnet restore "ViewProject.csproj"

COPY . .

RUN dotnet build "ViewProject.csproj" -c Release -o /app/build


# مرحله دوم: Publish
FROM build AS publish

RUN dotnet publish "ViewProject.csproj" -c Release -o /app/publish --no-restore


# مرحله سوم: اجرای برنامه
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .

# کپی پوشه Content به داخل کانتینر
COPY --from=build /src/Content ./Content/

EXPOSE 8080

ENTRYPOINT ["dotnet", "ViewProject.dll"]
