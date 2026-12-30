
# مرحله اول: Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build

WORKDIR /src

# کپی فایل پروژه
COPY ["PaymentMicroservice.csproj", "./"]

# دریافت پکیج ها
RUN dotnet restore "PaymentMicroservice.csproj"

# کپی تمام فایل های پروژه
COPY . .

# کامپایل پروژه
RUN dotnet build "PaymentMicroservice.csproj" -c Release -o /app/build


# مرحله دوم: Publish
FROM build AS publish

RUN dotnet publish "PaymentMicroservice.csproj" -c Release -o /app/publish --no-restore


# مرحله سوم: اجرای برنامه
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "PaymentMicroservice.dll"]
