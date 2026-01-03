# AutoPartsWarehouse (Вариант 41)

[![AutoPartsWarehouse CI](https://github.com/Evklidiy/lab6/actions/workflows/main.yml/badge.svg)](https://github.com/Evklidiy/lab6/actions/workflows/main.yml)

## Описание
Лабораторная работа №6. Тема: **«Система управления складом автозапчастей»**.
Реализован Web API на ASP.NET Core 8.0 для учета поставок, поставщиков и запчастей.

## Функционал
- **Поставщики (Suppliers):** Справочник поставщиков (один-ко-многим).
- **Поставки (Deliveries):** Основная сущность. Просмотр, добавление, редактирование, удаление.
- **Позиции (SupplyItems):** Детализация поставки (запчасти).
- **Валидация:** Запрет удаления поставки, если в ней числятся запчасти.
- **Unit-тесты:** Покрытие методов контроллера тестами (xUnit + InMemory DB).

## Технологии
- **Backend:** C# .NET 8.0, Entity Framework Core.
- **Database:** MS SQL Server.
- **Frontend:** HTML5, CSS3, Vanilla JS (Fetch API).
- **Docs:** Swagger UI.

## Инструкция по запуску

1. **Настройка базы данных:**
   - Откройте `appsettings.json` и убедитесь, что `ConnectionStrings` указывает на ваш SQL Server.
   - Выполните SQL-скрипт `InitScript.sql` (находится в корне) для создания таблиц и начального заполнения (30 записей).

2. **Запуск приложения:**
   ```bash
   dotnet run --project AutoPartsWarehouse
Работа с системой:
Интерфейс доступен по адресу: https://localhost:7123/index.html (порт может отличаться).
Swagger документация: https://localhost:7123/swagger
Тестирование
Проект содержит 30 модульных тестов. Для запуска выполните:
code
Bash
dotnet test
