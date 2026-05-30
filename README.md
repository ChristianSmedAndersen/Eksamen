# ReEksamen – Filmdatabase
Dette projekt er udviklet som en del af min datamatikeruddannelse og demonstrerer brugen af ASP.NET MVC, ASP.NET Web API, Entity Framework Core og Microsoft SQL Server.
Løsningen er opdelt i to projekter:

ReEksamenAPI

Et REST API, som håndterer adgang til databasen og udfører CRUD-operationer (Create, Read, Update, Delete) på filmdata.

ReEksamenOpgave2

En ASP.NET MVC-webapplikation, som fungerer som brugergrænseflade. Applikationen kommunikerer med API'et via HTTP-kald og viser data til brugeren.

Databasen er hostet på Microsoft SQL Server hos Simply.com.
Funktioner
* Visning af filmoversigt
* Oprettelse af nye film
* Sletning af film
* Kommunikation mellem MVC og Web API
* Data gemmes i SQL Server database
* Entity Framework Core migrations

Backend

* C#
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server

Frontend

* ASP.NET Core MVC
* Razor Views

Database

* Microsoft SQL Server
* Entity Framework Core Migrations

Værktøjer

* Visual Studio 2022
* SQL Server Management Studio (SSMS)
* GitHub

---

Installation

1. Klon projekterne

Download eller klon begge repositories:

* ReEksamenAPI
* ReEksamenOpgave2

2. Konfigurer databasen

Opdater connection string i:

appsettings.json

med oplysninger til din SQL Server database.

3. Opret databasen

Kør migrations:

Update-Database

eller:

Add-Migration InitialCreate
Update-Database

4. Start API'et

Start projektet:

ReEksamenAPI

Kontroller at API'et kører på:

https://localhost:7010

5. Start MVC-projektet

Start projektet:

ReEksamenOpgave2

MVC-applikationen henter filmdata fra API'en.


Projektet blev udviklet for at opnå erfaring med:

* Lagdelt softwarearkitektur
* REST API udvikling
* ASP.NET MVC
* Entity Framework Core
* Databaseudvikling
* Kommunikation mellem applikationer via HTTP
* 
Udvikler
Christian Smedegaard Andersen
Datamatikerstuderende ved Erhvervsakademi Dania
LinkedIn:
https://www.linkedin.com/in/christian-smedegaard-andersen/
