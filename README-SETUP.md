# APICity UI: how to drop these files in

Your project folder is `C:\Dev\APICity` (the one from `dotnet new blazor -o APICity`).

## 1. Clean out the starter pages
Delete these from your project:
- `Components/Pages/Counter.razor`
- `Components/Pages/Weather.razor`
- `Components/Pages/Home.razor` (ours replaces it)
- `Components/Layout/NavMenu.razor`
- `Components/Layout/NavMenu.razor.css`
- `Components/Layout/MainLayout.razor.css`

## 2. Copy these in (same folder names)
| From this pack | Into your project |
|---|---|
| `Models/Models.cs` | `Models/` (new folder) |
| `Services/CatalogServices.cs` | `Services/` (new folder) |
| `Components/SearchBar.razor` | `Components/` |
| `Components/ApiCard.razor` | `Components/` |
| `Components/Layout/MainLayout.razor` | `Components/Layout/` (replace) |
| `Components/Pages/*.razor` | `Components/Pages/` |
| `wwwroot/app.css` | `wwwroot/` (replace) |

## 3. Edit Program.cs
Open `Program.cs` and paste in the lines from `Program.cs.SNIPPET.txt` (the file tells you where).

## 4. Run it
```
dotnet watch
```
It shows fake sample data first, so you can check the look before Supabase is ready.

## 5. Connect Supabase
1. Go to supabase.com, sign in, **New project**.
2. Open **SQL Editor**, paste everything from `supabase/schema.sql`, click **Run**.
3. Open **Project Settings > API**. Copy the **Project URL** and the **anon public** key.
4. Paste them into `appsettings.Development.json` (replace the two `YOUR-...` values).
5. Restart `dotnet watch`. The pages now read from your database.

Only use the **anon** key. Never paste the `service_role` key into this project.
Your categories will appear, but the cards show "0 APIs" until you add rows to the `apis` table.

## 6. Load the API list
In the SQL Editor, run these in order (they live in the `APICity-research` pack):
1. `seed_apis.sql`
2. `seed_apis_round2.sql`

3. `seed_apis_round3.sql` (Music and Gaming)

Already ran an OLD `schema.sql` before? Run `migration_002.sql` (adds the `access` column, renames category 6) and `migration_003.sql` (adds Music and Gaming) before the seed files.
