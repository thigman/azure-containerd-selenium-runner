FROM mcr.microsoft.com/dotnet/sdk:8.0

# install chrome + dependencies
RUN apt-get update && apt-get install -y \
    chromium \
    chromium-driver \
    fonts-liberation \
    libnss3 \
    libatk-bridge2.0-0 \
    libxss1 \
    libasound2 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY . .

RUN dotnet restore
RUN dotnet build -c Release

CMD ["dotnet", "run"]