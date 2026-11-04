# DevVault Deployment Guide (Render + MongoDB Atlas)

Nothing has been deployed from this repository. This guide is the manual procedure.

**Architecture:** MongoDB Atlas (database) → Render **Web Service** (`DevVault_Node`, Express API) → Render **Static Site** (`DevVault_Angular`, Angular build).

Legend used below:
- 🔍 **From the codebase**: verified in this repo; enter exactly as shown.
- ✍️ **You supply**: depends on your accounts or chosen names.

**Order matters:** Atlas → backend → put the backend URL into the frontend and push → frontend → set `CLIENT_URL` on the backend to the frontend URL.

---

## 1. GitHub connection
1. Push the branch you want to deploy (e.g. `main`) to `https://github.com/Harish-ramasamy/DevVault.git`.
2. In Render: **New → Web Service** (and later **New → Static Site**) → *Connect a repository* → authorize the Render GitHub app for `Harish-ramasamy/DevVault`.
3. ✍️ Choose the branch. Auto-deploy on push is on by default.

Both services come from the **same repo**; the *Root Directory* setting separates them.

## 2. MongoDB Atlas
1. ✍️ Create a cluster and a database user with `readWrite` on one database (e.g. `devvault`). Do not use an Atlas admin user.
2. **Network Access** — two options:
   - Recommended: in Render, open the web service → **Connect → Outbound** and add each listed IP range to the Atlas IP Access List.
   - Simpler: `0.0.0.0/0` (any IP). Security then relies entirely on the DB user's password. Use a long random password.
3. Copy the `mongodb+srv://` string and **insert the database name before `?`**:
   `mongodb+srv://<user>:<password>@<cluster>.mongodb.net/devvault?retryWrites=true&w=majority`
   URL-encode special characters in the password (`@` → `%40`, `:` → `%3A`, `/` → `%2F`).
4. 🔍 Indexes (unique `User.email`, per-resource indexes in `DevVault_Node/models/`) are created by Mongoose on first start.

## 3. Backend: Render Web Service

| Setting | Value | Source |
|---|---|---|
| Name | e.g. `devvault-api` (becomes `https://devvault-api.onrender.com`) | ✍️ |
| Language / Runtime | `Node` | 🔍 |
| Branch | your deploy branch | ✍️ |
| Root Directory | `DevVault_Node` | 🔍 |
| Build Command | `npm ci` | 🔍 (`package-lock.json` is committed; no build step exists) |
| Start Command | `npm start` (runs `node server.js`) | 🔍 |
| Health Check Path | `/api/health` | 🔍 |
| Node version | `24.x`, from `"engines"` in `package.json` | 🔍 |

🔍 The server listens on `process.env.PORT` (Render injects it, default `10000`) on `0.0.0.0`; do not set `PORT` yourself.

### Backend environment variables

| Variable | Value | Required | Source |
|---|---|---|---|
| `NODE_ENV` | `production` | Yes (Render does not set it) | 🔍 value / ✍️ you set it |
| `MONGO_URI` | Atlas string from step 2.3 | Yes, server exits without it | ✍️ |
| `JWT_SECRET` | ≥ 32 random chars. Generate: `node -e "console.log(require('crypto').randomBytes(48).toString('hex'))"` | Yes, server exits without it or if < 32 chars in production | ✍️ |
| `CLIENT_URL` | Exact frontend origin, e.g. `https://devvault.onrender.com`: scheme + host, **no path, no trailing slash** | Yes, server exits without it | ✍️ (known after step 4) |
| `PORT` | Leave unset; Render provides it | No | 🔍 |

For the first deploy, before the frontend exists, set `CLIENT_URL` to the static site URL you plan to use (`https://<static-site-name>.onrender.com`), or to a temporary value and update it after step 4. Changing an env var redeploys the service.

What production mode changes (🔍 `app.js`, `config/env.js`, `middleware/error.middleware.js`):
- `trust proxy` = 1, so the rate limiter sees the client IP behind Render's proxy.
- 500 errors return `"Internal server error"` with no stack or driver details. Full errors go to Render logs only.
- The JWT secret length is enforced.

Local development reads `DevVault_Node/environment.env` (template: `DevVault_Node/environment.env.example`; the real file is git-ignored). On Render the file is absent and variables come from the dashboard.

## 4. Frontend: Render Static Site

**Before creating it:** edit `DevVault_Angular/src/environments/environment.production.ts`. Set `apiUrl` to the backend URL from step 3 **plus `/api`**, then commit and push:

```ts
export const environment = {
  production: true,
  apiUrl: 'https://devvault-api.onrender.com/api', // ✍️ your backend URL
};
```

🔍 It currently contains the placeholder `https://api.devvault.example.com/api`. The value is compiled into the JS bundle at build time, so it must be correct **before** the build. It is public; never put secrets in it.

| Setting | Value | Source |
|---|---|---|
| Name | e.g. `devvault` (becomes `https://devvault.onrender.com`) | ✍️ |
| Branch | your deploy branch | ✍️ |
| Root Directory | `DevVault_Angular` | 🔍 |
| Build Command | `npm ci && npm run build` | 🔍 (`npm run build` = `ng build`; the default configuration is `production`) |
| Publish Directory | `dist/DevVault_Angular/browser` | 🔍 (verified from an actual build) |
| Node version | `24.x`, from `"engines"` in `package.json` (Angular 22 needs `^22.22.3` or `^24.15.0`) | 🔍 |
| Environment variables | none | 🔍 |

### SPA fallback (required)
Render static sites **ignore** `public/_redirects`, which is Netlify-only and harmless here. Add this in the static site → **Redirects/Rewrites**:

| Source | Destination | Action |
|---|---|---|
| `/*` | `/index.html` | `Rewrite` |

Real files (JS/CSS chunks, `favicon.ico`) are still served directly; only unknown paths fall through to `index.html`. Without this rule, refreshing `/notes/123` returns 404.

## 5. CORS
🔍 The API allows exactly one origin: `process.env.CLIENT_URL`. Credentials are on; methods are `GET HEAD POST PUT PATCH DELETE OPTIONS`; headers are `Content-Type` and `Authorization`.
✍️ `CLIENT_URL` must equal the browser's `Origin` header byte-for-byte: `https://devvault.onrender.com`, **not** `https://devvault.onrender.com/` or `http://…`. If you add a custom domain later, update `CLIENT_URL` to that domain.

## 6. Verification (against the deployed URLs, with a throwaway account)
1. `curl https://<api>/api/health` → `200 {"status":"ok","db":"connected"}`.
2. `curl -i -H "Origin: https://<frontend>" https://<api>/api/health` → response includes `Access-Control-Allow-Origin: https://<frontend>`.
3. Open the site → register → log in → dashboard loads. In DevTools Network, API calls go to `https://<api>/api/...`, not `example.com` or `localhost`.
4. Create a folder, a tag, a bookmark (with both), a note and a snippet. Edit one, delete one.
5. Update the profile, change the password, log out, log in with the new password.
6. On `/snippets/<id>`, press F5: the page loads, not a 404.
7. Log out and visit `/dashboard`: it redirects to login.
8. With a second account, the first account's items are not listed. Calling the API with their ids returns 403.
9. 11 wrong passwords in a row → `429 Too many attempts`. From a **different** network, login still works, which confirms the rate limiter keys on the real client IP.

## 7. Troubleshooting

| Symptom | Likely cause / fix |
|---|---|
| Deploy log: `Missing required environment variables: …` | Set the named variable(s) in the web service → Environment |
| Deploy log: `JWT_SECRET must be at least 32 characters in production` | Generate a longer secret (command in section 3) |
| Deploy log: `MongoDB connection failed: …` | Atlas IP access list missing Render's outbound IPs, wrong password (URL-encode it), or DB user lacks access |
| Render: health check failing / service keeps restarting | `/api/health` returns 503 while the DB is disconnected; fix Atlas connectivity |
| Static build fails with an `engine` / Node version error | Render did not honour `engines`. Set env var `NODE_VERSION=24` on the static site |
| Browser console: CORS error | `CLIENT_URL` mismatch (trailing slash, http vs https, old domain). Fix it and wait for the redeploy |
| Frontend calls `api.devvault.example.com` | `environment.production.ts` not updated, or not pushed before the build. Fix, push, redeploy |
| 404 when refreshing a deep link | SPA rewrite rule (section 4) missing |
| `429` for every user at once | Proxy hop count wrong: the limiter sees Render's proxy IP. Check `req.ip` in logs and adjust `app.set('trust proxy', …)` in `app.js` |
| First request takes ~30–60 s | Free-tier web services spin down when idle |
| Logged out after 7 days | JWT lifetime is `7d` (`utils/generateToken.js`); by design |
