# Home Lab Notes

A seven-page field guide to homelabbing, built with ASP.NET Core MVC and SQL Server. Trace a request from local DNS to a virtual server, then follow a sensor reading into Home Assistant. Additional field notes cover storage recovery and game hosting.

The shared header links to all seven pages, including Home, Hosting & networking, Home automation, Media & storage, Game hosting, Service catalog, and About. On smaller screens, select **Menu** to open the same links. With JavaScript disabled, the links are visible directly.

## Install or update on Debian

Use a fresh **Debian 12 or 13 amd64 VM**, with a suggested 2 vCPUs, 4 GB RAM, 25 GB disk, internet access, and port 80 available. From a **root shell**, paste this line. Paste the same line again to deploy a newer commit from `main`.

```sh
apt-get update && apt-get install -y ca-certificates curl && setup=$(curl -fsSL https://raw.githubusercontent.com/MattTelles7/TELLESCM_HomeLab/main/scripts/install.sh) && bash -c "$setup"
```

The installer sets up Git, Docker Engine, and Compose, checks out the project in `/opt/home-lab-notes`, builds the site, starts SQL Server 2022 Express, and applies the EF Core migrations. Running the SQL Server container accepts Microsoft’s [container license terms](https://aka.ms/useterms). The website uses a read-only database login. A separate setup process handles schema changes.

Open the HTTP address printed after the catalog passes its startup check. For a tunnel on the same VM, the HTTP origin is `http://127.0.0.1:80`. For a connector on another machine, use the VM’s LAN address on port 80.

The database lives in the named Docker volume `homelab-notes_catalog-data`. Generated passwords live in the root-readable `.env` in the checkout. Keep a private backup of that file with your SQL Server backups. From the checkout, `docker compose logs website db` shows logs and `docker compose stop` stops both services. Rerunning the installer preserves the volume and credentials.

## Run on Windows with LocalDB

Install the .NET 10 SDK and SQL Server Express LocalDB. In the project directory, run:

```powershell
dotnet restore
dotnet tool restore
dotnet ef database update
dotnet run
```

Open the address printed by ASP.NET Core. The default connection string in `appsettings.json` uses `(localdb)\MSSQLLocalDB` and creates the `HomeLabNotes` database. Debian uses the same SQL Server provider and migrations with a Compose connection-string override.

## Where to look

- `Controllers/HomeController.cs` serves Home and About. `LabController.cs` serves the four field notes. Each controller has a matching view folder.
- `Controllers/CatalogController.cs` receives `HomeLabContext` through constructor injection and queries SQL Server for search and category filters.
- `Data/HomeLabContext.cs` defines categories, services, field notes, and the many-to-many links between tools and notes. EF Core migrations populate the four tables with services and their related notes.
- `Views/Shared/_Layout.cshtml`, `Views/_ViewStart.cshtml`, and `Views/_ViewImports.cshtml` handle the shared page structure. Bootstrap, jQuery, site CSS, and artwork are bundled under `wwwroot`. Navigation and filtering work with JavaScript disabled.

## Five-minute solo presentation

| Time | Screen and talking point |
| --- | --- |
| 0:00–0:40 | Open Home. Use the rack illustration to identify the switch, host, storage, and UPS. Explain what makes repurposing a machine worth the cost of running it. |
| 0:40–1:35 | Open Hosting & networking. Trace one photo request through DNS, the proxy, and the application. Explain why a VM can boot before its media share is ready. |
| 1:35–2:30 | Open Home automation. Explain how the washer rule avoids duplicate alerts. Follow its catalog link, search for MQTT, and show the matching service. |
| 2:30–3:35 | Show the catalog controller, the context registration in Program.cs, and the initial migration. Trace one catalog row from SQL Server to Razor and explain why categories have their own table. |
| 3:35–4:25 | Show the Debian command and the running site. Explain where the database persists and how a later commit reaches the VM. |
| 4:25–5:00 | End on About. Describe a design decision you can explain from the code and one thing you learned from running the project yourself. |

Record your own narration, review the captions, and check playback using the access your instructor will have. Submit the recording with the [Git repository](https://github.com/MattTelles7/TELLESCM_HomeLab).
