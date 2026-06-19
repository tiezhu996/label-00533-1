# 构建阶段
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 复制项目文件并还原依赖
COPY StudentManagement/StudentManagement.csproj StudentManagement/
RUN dotnet restore StudentManagement/StudentManagement.csproj

# 复制源代码并构建
COPY . .
WORKDIR /src/StudentManagement
RUN dotnet publish -c Release -o /app/publish

# 运行阶段
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# 创建数据存储目录
RUN mkdir -p /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DataStore__Directory=/app/data

EXPOSE 5000

ENTRYPOINT ["dotnet", "StudentManagement.dll"]
