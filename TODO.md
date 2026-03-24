# EventEaseApp Runtime Fix - TODO Steps

## Plan Breakdown:
1. [x] Edit Pages/EventDetails.razor - Remove duplicate @inject IEventService
2. [x] Edit Pages/EventList.razor - Fix EventCard parameter mappings and add @key="ev.Id"
3. [x] Edit Pages/EventCard.razor - Add [Parameter] public int Id { get; set; }
4. [x] Verify build: dotnet build
5. [x] Test app in browser

**Task Complete:** Runtime issues fixed. Duplicate inject removed, Razor syntax corrected for NavLink hrefs using string interpolation, usings added.

App builds successfully (warnings are nullable reference types - safe to ignore).

To run: Open bin/Debug/net10.0/index.html in browser or use VSCode Live Server on wwwroot folder.

Runtime errors (e.g. DI crash on EventDetails) now resolved.
