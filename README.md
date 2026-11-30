<div align="center">

# STAP

**Buy, sell and trade second-hand items inside your school community.**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET 9](https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WinForms](https://img.shields.io/badge/WinForms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![MongoDB Atlas](https://img.shields.io/badge/MongoDB%20Atlas-47A248?style=for-the-badge&logo=mongodb&logoColor=white)](https://www.mongodb.com/atlas)

[![Status](https://img.shields.io/badge/status-in%20development-f2c14e?style=for-the-badge&labelColor=0d1117)]()
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-e6e6ea?style=for-the-badge&labelColor=0d1117)]()

</div>

---

> [!NOTE]
> **School project.** STAP started as a school project. The core is fully working and connected to MongoDB Atlas, and new features are still being added.

## Table of contents

- [About](#about)
- [Screenshots](#screenshots)
- [Features](#features)
- [Tech stack](#tech-stack)
- [Getting started](#getting-started)
- [Database](#database)
- [Project structure](#project-structure)
- [Roadmap](#roadmap)
- [Known limitations](#known-limitations)
- [What I learned](#what-i-learned)

---

## About

STAP is a Windows desktop marketplace where students can **sell, buy and swap** used things: tech, school supplies, clothes and more. Anyone can browse ads without an account. With an account you can publish ads with photos, chat with sellers, send trade offers and rate the people you dealt with.

Everything is stored in **MongoDB Atlas**. The interface is drawn with my own custom controls in a black-and-gold palette, with Segoe UI, rounded corners and a full **dark mode**.

STAP also has a companion REST API: [STAP API](https://github.com/yeezy3R/STAP_API).

## Screenshots

<p align="center">
  <img src="docs/screenshots/main-light.png" width="49%" alt="Main page, light mode" />
  <img src="docs/screenshots/main-dark.png" width="49%" alt="Main page, dark mode" />
</p>
<p align="center">
  <img src="docs/screenshots/ad-details.png" width="49%" alt="Ad details" />
  <img src="docs/screenshots/messages.png" width="49%" alt="Messages" />
</p>

<!-- To add screenshots: create the folder docs/screenshots, save the images with the names above and push. -->

## Features

### Browse (no account needed)

| Feature | Description |
|---|---|
| Live search | The list updates while you type. |
| Filters | Category, type (sale or trade), minimum and maximum price, and location. |
| Sorting | Newest, oldest, lowest price or highest price. |
| Pagination | "Load more ads" button (24 at a time) with a result counter. |
| Ad details | Photo gallery, description, contacts with a copy button, and the seller's rating. |

### With an account

| Feature | Description |
|---|---|
| Accounts | Sign up and log in. Passwords are hashed with **PBKDF2-SHA256** (random salt, 100,000 iterations). |
| Ads | Create, edit and delete ads with up to 4 photos (drag and drop). Photos are compressed and a thumbnail is generated for lists. |
| Pricing | Required for **sales**, optional for **trades** (shown as an estimated value). |
| Favourites | Save ads and filter the main page to show only them. |
| Messages | A chat with the seller of each ad. New messages are checked every 4 seconds and unread ones show as a badge. |
| Trade offers | Offer one of your ads in exchange for someone else's. They accept or decline from their profile. |
| Ratings | 1 to 5 stars with a comment. Only people who talked to the seller or completed a trade with them can rate. |
| Profile | Tabs for Ads, Favourites, Offers, Personal data and Security (change password). |
| Dark mode | Moon button on the main page. Your choice is remembered. |

### Keyboard shortcuts (main page)

| Shortcut | Action |
|---|---|
| `Ctrl+F` | Focus search |
| `Ctrl+N` | New ad |
| `Ctrl+M` | Messages |
| `F5` | Refresh the list |
| `Esc` | Clear search |
| `Enter` | Search or submit (in forms) |

## Tech stack

| Layer | Technology |
|---|---|
| Language | C# |
| Framework | .NET 9, Windows Forms (`net9.0-windows`) |
| Database | MongoDB Atlas with `MongoDB.Driver` 3.9 |
| UI | Custom controls (`Controles/StapControls.cs`) that also render in the Visual Studio designer |
| Security | PBKDF2-SHA256 password hashing, secrets kept out of the code |

## Getting started

### Requirements

- Windows 10 or 11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) 17.12 or later with the **.NET desktop development** workload, or the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A MongoDB database (a free [MongoDB Atlas](https://www.mongodb.com/atlas) cluster works)

### Configuration

The database password is **not in the code**. STAP looks for the connection string in this order:

1. The `STAP_MONGO_URI` environment variable
2. `appsettings.json` next to `STAP.exe` (copied automatically from `STAP/appsettings.json`)
3. `%AppData%\STAP\appsettings.json`

Steps:

1. Copy `STAP/appsettings.example.json` to `STAP/appsettings.json`.
2. Add your connection string:

   ```json
   {
     "MongoUri": "mongodb+srv://USER:PASSWORD@server.mongodb.net/STAP?retryWrites=true&w=majority"
   }
   ```

3. In MongoDB Atlas, under **Network Access**, allow your IP address.

> [!WARNING]
> `appsettings.json` is in `.gitignore`. Never commit it. If a password was ever pushed, change it in Atlas (Database Access) and update the file.

If the configuration is missing, the app shows a message explaining what to do and closes.

### Run

**Visual Studio:** open `STAP.sln` and press **F5**.

**Command line:**

```bash
dotnet build STAP.sln -c Release
dotnet run --project STAP
```

> [!TIP]
> If you get `FileLoadException ... 0x800711C7` when opening the app or the designer, Windows **Smart App Control** is blocking the unsigned `STAP.dll` you just built. You can turn it off in Windows Security, under App & browser control. Once it's off, you can only turn it back on by reinstalling Windows.

## Database

The database is called `STAP` (or whatever name is in the connection string). Collections are created automatically the first time they're used.

| Collection | Contents |
|---|---|
| `Users` | Accounts (name, password hash, profile data, favourites) |
| `Ads` | Ads (JPEG photos in base64, thumbnail, price, type) |
| `Conversas` | One conversation per ad and buyer (id `{AdId}_{BuyerId}`) |
| `Mensagens` | Messages in each conversation |
| `Propostas` | Trade offers (Pending, Accepted, Declined or Cancelled) |
| `Avaliacoes` | Seller ratings (id `{SellerId}_{AuthorId}`) |

## Project structure

```
STAP/
├── Program.cs                 # Startup: checks configuration and loads the theme
├── AppTheme.cs                # Colours (light/dark), fonts, icons and vector drawing
├── Navegacao.cs               # Opening screens, login, favourites and error messages
├── Controles/
│   └── StapControls.cs        # Buttons, inputs, cards, stars, chat bubbles...
├── Modelos/
│   ├── Ad.cs                  # Ad
│   ├── User.cs                # User
│   └── Social.cs              # Conversation, Message, Offer, Rating
├── Services/
│   ├── Configuracao.cs        # Reads appsettings.json and local preferences
│   ├── Database.cs            # MongoDB connection
│   ├── MongoDBService.cs      # Ads: search, filters, sorting, pagination
│   ├── UserService.cs         # Accounts, passwords and favourites
│   ├── SocialService.cs       # Messages, offers and ratings
│   ├── ImageHelper.cs         # Photo compression and thumbnails
│   └── Sessao.cs              # Logged-in user
├── MainPage.cs                # Main page (search and filters)
├── Login.cs / Registro.cs     # Log in and sign up
├── Anunciar.cs                # First step to post an ad
├── CriaProduto.cs             # Create or edit an ad
├── DetalhesAnuncio.cs         # Ad details
├── Perfil.cs                  # My profile
├── Mensagens.cs               # Chat
├── PropostaTroca.cs           # Pick the ad to offer in a trade
├── Avaliar.cs                 # Rate a seller
└── appsettings.example.json   # Configuration template (no secrets)
```

Local preferences are saved in `%AppData%\STAP\` (`ultimo_utilizador.txt` for the last username and `tema.txt` for the theme).

## Roadmap

- [x] Accounts with secure password hashing
- [x] Ads with photos, filters, sorting and pagination
- [x] Messages, trade offers, ratings and favourites
- [x] Dark mode
- [ ] Use the [STAP API](https://github.com/yeezy3R/STAP_API) instead of connecting to MongoDB directly
- [ ] Real-time messages instead of polling
- [ ] Downloadable release (`.exe`)

## Known limitations

- Windows only (WinForms).
- The app connects straight to MongoDB, so every installation needs its own connection string.
- Messages are refreshed every 4 seconds rather than pushed in real time.
- The project still references `Guna.UI2.WinForms`, `Supabase` and `System.Data.OleDb`, which the current code doesn't use.

## What I learned

- Modelling a real app in MongoDB: users, ads, conversations, offers and ratings.
- Storing passwords properly with salted PBKDF2 instead of plain text.
- Keeping secrets out of Git with configuration files and environment variables.
- Building reusable custom WinForms controls with a light and dark design system.
- Handling images: compression, thumbnails and drag and drop.

---

<div align="center">

Made by **[Diogo Ferreira](https://github.com/yeezy3R)** · [Portfolio](https://yeezy3R.github.io) · [LinkedIn](https://www.linkedin.com/in/diogo-ferreira-24b298446/)

</div>
