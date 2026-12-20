# СтройМатериалы (StroyMaterialy — WinForms)

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%20WinForms-0078D4?logo=windows&logoColor=white)
![Database](https://img.shields.io/badge/Database-MS%20SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green.svg)

Настольная информационная система на **C# (Windows Forms)** для **ООО «СтройМатериалы»** (демонстрационный экзамен `09.02.07`, вариант № 3): учёт каталога строительных материалов и клиентских заказов с хранением данных в **Microsoft SQL Server**.

## Скриншоты

### Окно входа
![Окно входа СтройМатериалы](docs/screenshots/login.png)

### Каталог товаров (пример данных из `SQL.sql`)
![Каталог товаров СтройМатериалы](docs/screenshots/catalog.png)

> **Примечание:** это настольная версия на **C# / WinForms + MS SQL Server**, отдельная от Python-проекта `ConstructionMaterialAccounting` (Tkinter + SQLite).

## Возможности

- **Авторизация и гостевой вход**: вход по логину и паролю (с переключателем показа пароля) либо режим гостя.
- **Разграничение прав по ролям**:
  - **Гость / Авторизированный клиент** — просмотр каталога товаров.
  - **Менеджер** — поиск по всем текстовым полям, фильтрация по производителю, сортировка (остаток, цена, скидка, по возрастанию/убыванию), просмотр и поиск заказов.
  - **Администратор** — полный CRUD товаров (с загрузкой и масштабированием фото до `300×200`) и заказов (с несколькими товарными позициями в рамках одной SQL-транзакции).
- **Подсветка строк каталога**:
  - нет в наличии (`stock_quantity <= 0`) — голубой фон (`#ADD8E6`);
  - скидка более `12%` — песочно-оранжевый фон (`#F4A460`);
  - при наличии скидки старая цена перечёркнута красным, итоговая цена выделена жирным чёрным.
- **Фирменное оформление**: шрифт `Calibri`, палитра `#DAA520` / `#B8860B`, логотип и заглушка изображения `picture.png`.
- **Контроль целостности**: запрещено удалять товары, участвующие в заказах; работа с файлами изображений защищена от выхода за пределы каталога и от потери старого фото при ошибке БД.

## Технологический стек

- **Язык и UI**: C#, Windows Forms, .NET Framework 4.7.2
- **Доступ к данным**: ADO.NET (`System.Data.SqlClient`), `System.Configuration`
- **СУБД**: Microsoft SQL Server (SQLEXPRESS / LocalDB)
- **Зависимости**: внешние NuGet-пакеты не используются (`packages.config` пуст)

## Структура проекта

```text
Construction-materials/
├── SQL.sql                         # Создание БД stroymaterialy (3НФ) и тестовых данных
├── StroyMaterialy.sln              # Решение Visual Studio
├── StroyMaterialy/
│   ├── App.config                  # Строка подключения StroyDb и папка изображений
│   ├── AppTheme.cs                 # Цветовая схема, шрифты и загрузка иконки/логотипа
│   ├── Data/
│   │   ├── Database.cs             # Создание подключений к SQL Server
│   │   ├── DataReaderExtensions.cs # Чтение столбцов SqlDataReader по имени
│   │   ├── OrderRepository.cs      # CRUD заказов и позиций (в транзакции)
│   │   ├── ProductImageService.cs  # Масштабирование 300×200, безопасное хранение/удаление фото
│   │   ├── ProductRepository.cs    # Поиск, фильтр, сортировка и CRUD товаров
│   │   ├── ReferenceRepository.cs  # Справочники, пункты выдачи и клиенты
│   │   └── UserRepository.cs       # Авторизация пользователей
│   ├── Forms/
│   │   ├── LoginForm.*             # Окно входа и гостевой режим
│   │   ├── ProductListForm.*       # Каталог товаров с поиском, фильтром и сортировкой
│   │   ├── ProductEditForm.*       # Добавление/редактирование товара и изображения
│   │   ├── OrderListForm.*         # Список и поиск заказов
│   │   └── OrderEditForm.*         # Добавление/редактирование заказа и его позиций
│   ├── Models/                     # Product, Order, OrderItem, Reference, PickupPoint, User
│   ├── Properties/AssemblyInfo.cs
│   ├── Resources/                  # icon.ico, logo.png, picture.png и ProductImages/
│   ├── packages.config
│   └── StroyMaterialy.csproj
├── LICENSE
└── README.md
```

## Требования

- Windows 10/11
- [.NET Framework 4.7.2 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net472) и среда выполнения .NET Framework 4.7.2
- Visual Studio 2019/2022/2026 (с рабочей нагрузкой «Разработка классических приложений .NET») или Build Tools / `MSBuild.exe`
- Microsoft SQL Server (Express или LocalDB)

## Установка и запуск

### 1. Клонирование

```powershell
git clone https://github.com/Crown350/StroyMaterialy-WinForms.git
cd StroyMaterialy-WinForms
```

### 2. Создание базы данных

Выполните [`SQL.sql`](SQL.sql) в **SSMS** либо через `sqlcmd` (кодировка UTF-8 `-f 65001`):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i SQL.sql
```

> **Внимание:** скрипт `SQL.sql` пересоздаёт базу данных `stroymaterialy` (если она уже существует, старая БД будет удалена).

### 3. Настройка подключения

При необходимости измените `Data Source` в [`StroyMaterialy/App.config`](StroyMaterialy/App.config):

```xml
<add name="StroyDb"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=stroymaterialy;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Для LocalDB укажите `Data Source=(localdb)\MSSQLLocalDB`.

### 4. Сборка и запуск

**Через Visual Studio:** откройте `StroyMaterialy.sln`, выберите конфигурацию `Debug` или `Release` и нажмите `F5`.

**Через MSBuild (PowerShell):**

```powershell
msbuild StroyMaterialy.sln /p:Configuration=Release /t:Rebuild
.\StroyMaterialy\bin\Release\StroyMaterialy.exe
```

При сборке папка `StroyMaterialy\Resources` (включая `ProductImages`) автоматически копируется рядом с исполняемым файлом.

## Учебные учётные записи

Скрипт `SQL.sql` заполняет базу тестовыми аккаунтами:

| Роль | Логин | Пароль |
| --- | --- | --- |
| Администратор | `94d5ous@gmail.com` | `uzWC67` |
| Менеджер | `1diph5e@tutanota.com` | `8ntwUp` |
| Авторизированный клиент | `5d4zbu@tutanota.com` | `rwVDh9` |

> **Примечание по безопасности:** проект является учебным. Пароли в таблице `app_user` хранятся в открытом виде согласно схеме демонстрационного экзамена; перед промышленным использованием необходимо внедрить хеширование паролей (PBKDF2/Argon2/BCrypt).

## Проверка и известные ограничения

- **Автоматические тесты** отсутствуют; проверка выполняется сборкой `StroyMaterialy.sln` и ручным тестированием работы с БД.
- **Платформа**: только Windows (Windows Forms / `.NET Framework 4.7.2`).
- **Удаление изображений**: файлы фото товаров удаляются с диска только после успешного удаления/обновления записи в БД.

## Лицензия

Проект распространяется под лицензией [MIT](LICENSE).
