# CourtFinder

Find a court for your next game. CourtFinder lists sports courts in Cebu, Philippines (pickleball, badminton, basketball, volleyball and more) on a map, with prices, amenities, photos, reviews and a link to book. Court owners sign up and list their own courts, and new listings go live immediately.

![Home page](docs/screenshots/home.png)
![Courts list and map](docs/screenshots/courts.png)
![Court details](docs/screenshots/details.png)
![Court editor](docs/screenshots/editor.png)

## Features

- **Browse and filter** courts by sport, search by name, and sort by name, rating or price. Filters live in the URL, so results can be shared.
- **Map view** of courts (Leaflet + OpenStreetMap) next to the list.
- **Court details**: photo gallery, per-sport prices and court counts, amenities, opening hours, booking options, a mini map and "Get directions".
- **Booking links**: booking happens on the owner's own channel (website, Messenger, phone or a walk-in note). CourtFinder is not a booking system.
- **Accounts**: sign up, sign in and sign out, with the session restored after a refresh.
- **Owner tools**: list, edit and delete your courts, pick the location on a map, upload up to 8 photos and choose the cover.
- **Reviews**: signed-in users can post, edit and delete one 1-5 star review per court. Owners can't review their own court.

## Tech stack

- Blazor Web App on .NET 8 (Interactive Server)
- Supabase: PostgreSQL, Auth and Storage (`Supabase` NuGet package)
- Leaflet with OpenStreetMap tiles
- Plain CSS design system (`CourtFinder/wwwroot/app.css`), Inter font

## Getting started

### 1. Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`global.json` pins 8.0.100 and rolls forward to newer 8.0 SDKs)
- A free [Supabase](https://supabase.com) project

### 2. Set up Supabase

1. In the Supabase **SQL Editor**, run `database/schema.sql` on a fresh project. It creates the tables, the `court_cards` view, row level security, the `court-photos` storage bucket and its policies, and the API role grants.
2. Go to **Authentication > Providers** and make sure **Email** is enabled. For local development, turn **Confirm email** off.
3. Optional demo data: sign up once in the app (or add a user under **Authentication > Users**), then run `database/seed.sql`. It adds four sample Cebu courts owned by the first user.

### 3. Add your keys

Keys are stored with [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) and are never committed. Use the project URL and the `anon` public key from **Project Settings > API**:

```bash
cd CourtFinder
dotnet user-secrets set "Supabase:Url" "https://YOUR-PROJECT.supabase.co"
dotnet user-secrets set "Supabase:AnonKey" "YOUR-ANON-KEY"
```

### 4. Run

```bash
dotnet run --project CourtFinder
```

Then open https://localhost:7166.

## Project structure

```
CourtFinder/
  Components/
    Layout/    MainLayout, UserMenu
    Pages/     Home, Courts, CourtDetailsPage, Login, SignUp,
               CourtEditorPage, MyCourtsPage, NotFoundPage, Error
    Shared/    CourtCardView, CourtMap, LocationPicker, ReviewForm
  Models/      database models, view models, form models
  Services/    SupabaseGate, AuthService, CourtService, OwnerCourtService, ReviewService
  wwwroot/     app.css, js/ (Leaflet interop)
database/      schema.sql, seed.sql
```

## How it works

- The whole app runs as **Interactive Server with prerendering off**. The Supabase client keeps the login session in memory, so each visit needs one circuit and one client.
- `SupabaseGate` initializes the scoped Supabase client once. `AuthService` restores the saved session from `ProtectedLocalStorage` and keeps the saved tokens current when they refresh.
- Reads are public. Writes go through row level security, so users can only change their own courts, photos and reviews.
- Photos are stored in the public `court-photos` bucket at `<court_id>/<file>`.

## Troubleshooting

- **"permission denied for table ..."**: the grants at the end of `schema.sql` didn't run. Re-run that section.
- **"new row violates row-level security policy" when uploading photos**: the storage policies on `storage.objects` are missing. Re-run the storage section of `schema.sql`.
- **Sign-up or sign-in fails**: check that the Email provider is enabled in Supabase.

## Map tiles

The maps load tiles from the public OpenStreetMap tile server under the [OSM tile usage policy](https://operations.osmfoundation.org/policies/tiles/). That is fine for development and light use, and the attribution shown on the map must stay. It is not meant for heavy production traffic. Before launching publicly, switch to a hosted tile provider (for example MapTiler or Stadia Maps) or self-host tiles, by changing the tile URL in `wwwroot/js/courtmap.js` and `wwwroot/js/locationpicker.js`.

## Deployment notes

- Set the Supabase keys as environment variables on the host: `Supabase__Url` and `Supabase__AnonKey`.
- `ProtectedLocalStorage` uses ASP.NET Core Data Protection. Persist the data-protection keys (for example to a file share or blob storage), or every restart signs users out.
- Interactive Server needs WebSocket support and HTTPS. Re-enable **Confirm email** in Supabase for production.

## Known limitations

- Updating a court replaces its sports, amenities and booking rows. If the save fails halfway, the owner sees an error and can save again.
- Listings are not moderated, by design.
- Search covers court names only, and there is no pagination yet.

## Credits

Map data © [OpenStreetMap](https://www.openstreetmap.org/copyright) contributors. Maps by [Leaflet](https://leafletjs.com). Backend by [Supabase](https://supabase.com).