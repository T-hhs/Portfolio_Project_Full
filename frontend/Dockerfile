FROM node:22-alpine AS build
WORKDIR /app
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

ENV API_ORIGIN=http://api:8080
EXPOSE 8080