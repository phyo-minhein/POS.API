# POS project instructions

- Check what the framework already does in this project's configuration before adding a flag, workaround, or extra step. Prefer the default behavior when it meets the requirement. If an override is necessary, explain what would fail without it.
- For pages rendered as part of a normal HTTP request, use `Navigation.NavigateTo("/dashboard")` for the post-login redirect. Add `forceLoad: true` only when a specific navigation flow needs a full browser page load that the default would skip.
