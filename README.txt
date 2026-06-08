1. How is OnInitializedAsync different from OnParametersSetAsync?
OnInitializedAsync executes once when the component lifecycle starts. OnParametersSetAsync triggers every time the parent variables or component route parameter attributes refresh.

2. Why do we usually run DOM-dependent code in OnAfterRenderAsync?
The browser Document Object Model does not fully contain elements during internal calculation stages. Elements only exist physically after the browser rendering sequence concludes.

3. Why should you be careful with state registered as Singleton in Blazor Server?
Singleton instances persist across the entire application runtime process memory, causing distinct user sessions to share identical underlying state details inappropriately.

4. What does a typed client give you compared to calling HttpClient directly in every component?
It centralizes routing paths, abstraction handling, and serialization mechanisms into a single testable layout location instead of duplicating strings.

5. How is NavLink different from a regular link element?
NavLink evaluates current navigation state criteria automatically to append CSS activation classes when current route parameters match target values.

6. What is RenderFragment used for?
It passes custom template layout logic block parameters directly into child layout targets to build highly reusable markup shells.

7. When does JS Interop make sense, and when is it better to stay with Blazor?
It makes sense when accessing explicit browser platform capabilities like hardware clipboards or local storage API architectures. Regular UI mutations should remain inside Blazor.

8. What problem does ErrorBoundary solve, and what should it not replace?
It isolates rendering context failures from crashing the entire browser window process. It should not replace expected business logic error validation routines.