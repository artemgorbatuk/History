# Образ Node.js для сборки Angular приложения
FROM node:22-alpine AS build
WORKDIR /app

# Копируем package.json и package-lock.json
COPY package*.json ./

# Устанавливаем зависимости
RUN npm install --omit=dev

# Копируем исходный код
COPY . .

# Собираем Angular приложение
RUN npm run build

# Образ nginx для раздачи статических файлов
FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html

# Удаляем стандартные файлы nginx
RUN rm -rf ./*

# Копируем собранное Angular приложение
COPY --from=build /app/dist/client ./

# Копируем конфигурацию nginx для SPA
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Открываем порт 80
EXPOSE 80

# Запускаем nginx
CMD ["nginx", "-g", "daemon off;"]
