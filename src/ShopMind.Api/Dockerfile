# --- Stage 1: Build & Publish ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# اول فایل‌های csproj رو کپی می‌کنیم تا لایه NuGet Cache بشه
COPY ["src/ShopMind.Core/ShopMind.Core.csproj", "src/ShopMind.Core/"]
COPY ["src/ShopMind.Infrastructure/ShopMind.Infrastructure.csproj", "src/ShopMind.Infrastructure/"]
COPY ["src/ShopMind.Api/ShopMind.Api.csproj", "src/ShopMind.Api/"]

RUN dotnet restore "src/ShopMind.Api/ShopMind.Api.csproj"

# حالا کل سورس‌کدها رو کپی و پابلیش می‌کنیم
COPY src/ src/
WORKDIR "/src/src/ShopMind.Api"
RUN dotnet publish "ShopMind.Api.csproj" -c Release -o /app/publish --no-restore

# --- Stage 2: Final Lightweight Runtime Image ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# اجرای برنامه با یوزر غیر-روت برای امنیت بالا
USER app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ShopMind.Api.dll"]