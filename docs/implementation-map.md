# Карта реализации ТЗ

| Требование ТЗ | Первая реализация |
|---|---|
| Каталог, поиск и фильтрация | `GET /api/products` |
| Продажи и заказы | `POST /api/orders` |
| Контроль остатков | проверка количества в `StoreService` |
| Складские движения | `GET /api/dashboard/movements` |
| Отчётность | `GET /api/dashboard/summary` |
| Роли пользователей | `POST /api/auth/login`, демонстрационные роли |
| Backend .NET 8 | `backend/TechStore.Api` |
| Frontend TypeScript + React | `frontend` |
| PostgreSQL / Docker Compose | `docker-compose.yml`, `appsettings.json` |

Документ ТЗ остаётся источником требований; этот файл фиксирует только соответствие первого учебного инкремента.
