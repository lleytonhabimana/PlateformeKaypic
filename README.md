# PlateformeKaypic



Projet de session — Cégep Rosemont (Applications Web 3)

## 📌 Description

Plateforme web collaborative inspirée de [Kaypic](https://circle.kaypic.com/).  
Elle permet aux organisations sportives et communautaires de **communiquer en temps réel**, gérer leurs événements et centraliser les informations d’équipe.

## 🚀 Fonctionnalités prévues

- Authentification sécurisée (ASP.NET Core Identity, 2FA)
- Chat temps réel (SignalR) : privé & groupe
- Notifications push (Firebase) & SMS (Twilio)
- Gestion des annonces, calendriers & rappels
- CI/CD GitLab (build, tests, déploiement automatisé)
- Tests E2E automatisés (Playwright ou Selenium)

## 🛠️ Technologies utilisées

- **Backend** : ASP.NET Core, Entity Framework Core, SQL Server  
- **Frontend** : Razor Pages (+ possibilité React/Blazor)  
- **Temps réel** : SignalR  
- **Notifications** : Firebase Cloud Messaging, Twilio  
- **Base de données** : SQL Server  
- **CI/CD** : GitLab CI/CD  

## 📂 Structure du projet

- `PlateformeKaypic.sln` → Solution Visual Studio  
- `PlateformeKaypic.API/` → Projet API ASP.NET Core  
- `PlateformeKaypic.Web/` → Frontend Razor Pages  
- `Migrations/` → Migrations EF Core  

## 👥 Équipe

- **Membre A** — Authentification / UI  
- **Membre B** — Backend CRUD / DB  
- **Membre C** — Frontend / UX  
- **Membre D** — Temps réel & DevOps (SignalR, CI/CD, Tests E2E)  

## ⚡ Installation & lancement

1. Cloner le projet :
   ```bash
   git clone https://git.dti.crosemont.quebec/votre_groupe/PlateformeKaypic.git
   ```