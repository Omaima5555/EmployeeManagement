# TP10 : lancement
Prérequis : Visual Studio 2022 (charge ASP.NET), SDK .NET 8, SQL Server LocalDB.

1. Ouvrir EmployeeManagement.sln et attendre la restauration NuGet.
2. Console du Gestionnaire de package, projet par défaut = EmployeeManagement.Api,
   projet de démarrage = EmployeeManagement.Api :
       Add-Migration InitialCreate
       Update-Database
3. Propriétés de la solution > Plusieurs projets de démarrage : Api et Web (profil https).
4. F5. API : https://localhost:7147/swagger ; application : https://localhost:7000
5. Si le certificat est refusé : dotnet dev-certs https --trust

Les images SVG sont provisoires : remplacez-les par vos photos (et adaptez PhotoPath).
Le CSS Bootstrap est chargé depuis un CDN (connexion Internet nécessaire).
