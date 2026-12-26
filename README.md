# 🏭 WarehouseStockSystem

> **Система учёта складских запасов** — desktop-приложение для автоматизации складского учёта на **C# Windows Forms** с базой данных **PostgreSQL**.

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Npgsql](https://img.shields.io/badge/Npgsql-ADO.NET-336791?style=for-the-badge)

---

## 📋 О проекте

**WarehouseStockSystem** — учебный проект, разработанный в рамках производственной практики **ПМ.01 «Разработка модулей программного обеспечения для компьютерных систем»**.

Приложение предназначено для автоматизации складского учёта: ведения номенклатуры товаров, отслеживания поступлений и списаний, разграничения прав доступа и журналирования действий пользователей.

---

## ✨ Возможности

| Раздел | Описание |
|--------|----------|
| 🔐 **Авторизация** | Вход по логину/паролю, хэширование **SHA-256**, роли `Admin` / `Storekeeper` |
| 📦 **Товары** | Просмотр, поиск и фильтрация по категориям |
| ✏️ **CRUD** | Добавление, редактирование и удаление товаров (удаление — только Администратор) |
| 📥 **Складские операции** | Поступление (`IN`) и списание (`OUT`) в транзакциях |
| 🛡️ **Разграничение доступа** | На уровне UI и бизнес-логики |
| 📝 **Журнал действий** | Логирование входов, ошибок входа, CRUD и операций |
| 👤 **Окно «Мои действия»** | Кладовщик видит только свои записи, Администратор — всех |
| 💾 **Резервное копирование** | Бэкап и восстановление БД (`warehouse_db_backup.sql`) |

---

## 🔑 Тестовые учётные записи

| Роль | Логин | Пароль |
|------|-------|--------|
| 👑 Администратор | `admin` | `admin123` |
| 📦 Кладовщик | `sklad1` | `12345` |

---

## 🛠️ Стек технологий

- **C# / .NET** — Windows Forms
- **PostgreSQL** — СУБД
- **Npgsql** — драйвер ADO.NET
- **SHA-256** — хэширование паролей
- **SQL-скрипты** и **pgAdmin 4**

---

## 🗄️ Структура базы данных

### `Users` — пользователи
| Поле | Тип | Описание |
|------|-----|----------|
| `Id` | int | PK |
| `Username` | text | Логин |
| `PasswordHash` | text | SHA-256 хэш |
| `Role` | text | `Admin` / `Storekeeper` |
| `CreatedAt` | timestamp | Дата создания |

### `Products` — товары
| Поле | Описание |
|------|----------|
| `Id` | PK |
| `Name` | Наименование |
| `Category` | Категория |
| `Price` | Цена |
| `Quantity` | Количество |
| `Supplier` | Поставщик |
| `Contacts` | Контакты |

### `Operations` — операции склада
| Поле | Описание |
|------|----------|
| `Id` | PK |
| `ProductId` | FK → `Products` |
| `UserId` | FK → `Users` |
| `Type` | `IN` / `OUT` |
| `Quantity` | Количество |
| `Date` | Дата операции |
| `Comment` | Комментарий |

### `Logs` — журнал действий
| Поле | Описание |
|------|----------|
| `Id` | PK |
| `UserId` | FK → `Users` |
| `Username` | Логин |
| `Time` | Время события |
| `Level` | Уровень (`Info` / `Error`) |
| `Action` | Действие |
| `Details` | Подробности |

**Связи 1:N:** `Users → Operations`, `Products → Operations`, `Users → Logs`.

---

## 📂 Структура проекта

```text
WinFormsApp5/
├── Models.cs                 # Модели: User, Product, LogEntry
├── Db.cs                     # Подключение к PostgreSQL, SQL, хэши, транзакции, логи
├── LoginForm.cs              # Окно входа
├── Form1.cs                  # Главное окно: таблица, поиск, CRUD, операции
├── Form1.Designer.cs         # Базовые контролы главного окна
├── UserActionsForm.cs        # Окно просмотра действий пользователя
├── Program.cs                # Точка входа
└── warehouse_db_backup.sql   # Бэкап базы данных
```

---

## 🚀 Запуск

### 1. Подготовка окружения
- Установите **PostgreSQL** и **pgAdmin 4**
- Создайте базу данных `warehouse_db`

### 2. Восстановление БД
Импортируйте `warehouse_db_backup.sql` через `psql` или **Query Tool** в pgAdmin:

```bash
psql -U postgres -d warehouse_db -f warehouse_db_backup.sql
```

### 3. Настройка подключения
В файле `Db.cs` проверьте строку подключения:

```csharp
"Host=localhost;Port=5432;Database=warehouse_db;Username=postgres;Password=postgres"
```

### 4. Установка зависимостей
Установите NuGet-пакет:

```bash
dotnet add package Npgsql
```

### 5. Сборка и запуск
- Соберите проект в **Visual Studio** (F5)
- Войдите под `admin / admin123` или `sklad1 / 12345`

---

## 👥 Авторы

| Автор | Зона ответственности |
|-------|----------------------|
| **Шишкин** | Backend, БД PostgreSQL, безопасность (SHA-256), логирование, бэкап |
| **Ковалкин** | Frontend (WinForms), UI, валидация, интеграция с БД |

---

## 📚 Учебная практика

> ПМ.01 «Разработка модулей программного обеспечения для компьютерных систем»

---

<div align="center">

**⭐ Если проект оказался полезен — поставьте звёздочку!**

</div>
