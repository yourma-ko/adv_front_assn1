# Brillouin Lab

Install Node.js with npm, the .NET 10 SDK and MongoDB Community Server. Add `mongod` to PATH.

Open three PowerShell terminals in `BrillouinLab` and run one block in each, in order.

**1. MongoDB**

```powershell
New-Item -ItemType Directory -Force .local/db | Out-Null
mongod --dbpath .local/db --bind_ip 127.0.0.1 --port 27183
```

**2. API**

```powershell
dotnet run --project backend --launch-profile LocalDemo
```

**3. Angular**

```powershell
cd frontend
npm ci
npm start
```

Open [http://127.0.0.1:4217](http://127.0.0.1:4217) and click **Use demo account**.
