# Frontend architecture

The frontend consists of two independently built React 19 + TypeScript + Vite applications and one source-shared package:

- `frontend/admin-portal` — hospital administration and all-resource CRUD workspace.
- `frontend/user-portal` — patient-focused appointments, records, prescriptions, laboratory, billing, notifications, profile, and files.
- `frontend/shared` — theme, resource catalog, API services, auth, route guards, query keys, notifications, error boundary, generic tables/forms, and uploader.

Server state belongs to TanStack Query. Zustand stores only UI theme, authenticated profile claims, and transient notifications. Forms use React Hook Form with Zod validation. Resource services isolate components from URL and Axios details. Abort signals from TanStack Query cancel superseded list/search requests.

## Material UI design system

`frontend/shared/src/theme.ts` is the central Material UI 9 theme. It defines light/dark palettes, typography, spacing, radius, breakpoints, and overrides for buttons, cards, paper, fields, and alerts. Both apps mount `ThemeProvider` and `CssBaseline`. Responsive AppBar, Drawer/navigation, cards, dialogs, tables, forms, breadcrumbs, chips, alerts, snackbars, skeletons, and menus use MUI primitives and `sx` theme tokens. No paid MUI components or competing UI framework is used.

## HTTP / Axios Interceptor Architecture

```text
Request → Request Interceptor → HttpOnly BFF session → Correlation ID
        → Backend API → Response Interceptor → normalized ApiError

401 → shared Refresh Lock → POST /bff/refresh → server-side IdentityServer refresh
    → retry every queued original request once

refresh failure → clear auth profile/CSRF state → IdentityServer login redirect
```

Each app uses the same configured Axios client. JSON, multipart form data, Blob downloads, upload progress, timeouts, validation errors, and `AbortController` cancellation are centralized. The request interceptor adds `Accept`, `X-Correlation-ID`, and CSRF for mutations. Tokens stay in the BFF's secure HttpOnly cookie/ticket and never enter JavaScript or localStorage. The BFF exchanges refresh tokens server-side; a promise lock prevents concurrent refresh storms and `_retry` prevents loops.

## Authorization and errors

`RequireAuth`, `RequireRole`, and `RequirePermission` enforce client navigation from IdentityServer claims; backend policies remain authoritative. Both apps provide 403/404 pages and a root error boundary. Problem Details responses become a shared `ApiError`, including field errors and correlation IDs, and user feedback uses MUI Snackbar/Alert.

## Files

The shared dropzone accepts approved images, PDF, and text up to 20 MB, reports upload progress, and supports retry, download, and deletion. The authenticated API stores generated-name files below its ignored `.appdata/uploads` directory; no client filename is trusted as a path.
