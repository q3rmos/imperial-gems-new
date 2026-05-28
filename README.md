# 💎 Imperial Gems

Imperial Gems is a full-stack e-commerce pet project for a jewelry store.  
The main focus is the **backend API**, with a lightweight **single-page frontend** built on Alpine.js and Tailwind CSS.

---

## 🌟 Features

### 🛍 Storefront & UI
- Product catalog with basic listing  
- Open and view the shopping cart  
- Simple, responsive one-page UI using Alpine.js + Tailwind CSS  

### 🧠 Business Logic & Backend
- Add new products (basic product management)  
- Fetch product list and product details via API  
- Cart functionality integrated with backend endpoints  
- User authentication (login + protected actions)  

> The backend is the core part of the project.  
> The frontend is a minimal SPA mainly to demonstrate and interact with the API.

---

## 🛠️ Tech Stack

### Backend

<p align="left">
  <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt=".NET" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/REST%20API-005571?style=for-the-badge&logo=swagger&logoColor=white" alt="REST API" />
  <img src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite" />
</p>

### Frontend

<p align="left">
  <img src="https://img.shields.io/badge/HTML-FF5722?style=for-the-badge&logo=html5&logoColor=white" alt="HTML" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwind-css&logoColor=white" alt="Tailwind CSS" />
  <img src="https://img.shields.io/badge/Alpine.js-8BC0D0?style=for-the-badge&logo=alpine.js&logoColor=white" alt="Alpine.js" />
</p>

### Tools & Workflow

<p align="left">
  <img src="https://img.shields.io/badge/Git-F05033?style=for-the-badge&logo=git&logoColor=white" alt="Git" />
  <img src="https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" />
  <img src="https://img.shields.io/badge/Node.js-339933?style=for-the-badge&logo=node.js&logoColor=white" alt="Node.js" />
  <img src="https://img.shields.io/badge/npm-CB3837?style=for-the-badge&logo=npm&logoColor=white" alt="npm" />
</p>

---

## 📂 Project Structure

```bash
imperial-gems-new/
├── backend/           # Main backend application (API, auth, business logic)
├── frontend/          # Single-page frontend (Alpine.js + Tailwind CSS)
├── ImperialGems.sln   # .NET solution file
└── README.md
```

---

## ⚙️ Getting Started

🐳 Docker Hub: https://hub.docker.com/u/q3rmos

### ✅ Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/en-us/download) installed  
- [Node.js](https://nodejs.org/) & npm installed (for running the frontend with `serve`)  

---

### 🖥 Backend Setup

```bash
# Clone the repository
git clone https://github.com/q3rmos/imperial-gems-new.git
cd imperial-gems-new

# Go to backend
cd backend

# Restore dependencies and run
dotnet restore
dotnet ef migrations add InitialCreate
dotnet run
```

The backend will start on the URL configured in your ASP.NET project.

---

### 💻 Frontend Setup (via `serve`)

The frontend is a single-page app served as static files.

```bash
# From the project root
cd frontend

# (Optional, if you don't have serve installed globally)
npm install -g serve

# Start a static server in the frontend directory
serve .
```

By default, `serve` will start a local server (for example at http://localhost:3000).  
Make sure the frontend is configured to call the correct backend API URL.

---

## 🔐 Configuration & Environment Variables

The backend typically expects some configuration.  
Example (adjust to your real setup):

```text
ASPNETCORE_ENVIRONMENT=Development
CONNECTION_STRING=your-database-connection-string
JWT_SECRET=super-secret-key
```

You can store these in:
- appsettings.Development.json  
- User Secrets  
- Environment variables  

---

## 💬 Author

- **GitHub:** [digrokov](https://github.com/digrokov)  
- **Telegram:** [@nwordbypass](https://t.me/nwordbypass)
