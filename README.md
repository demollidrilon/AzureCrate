# AzureCrate — Minimal Azure Blob Cloud Drive

A beautiful, production-ready web app that lets you **browse, preview, and manage Azure Blob Storage** visually - built entirely with **.NET 7** and **Azure SDK**.  
AzureCrate is designed as a dark, minimalist cloud drive with support for blob previews, signed connections, and seamless hierarchy navigation.

---

<p align="center">
  <img src="https://img.shields.io/badge/.NET-7.0-blueviolet?style=flat&logo=dotnet" />
  <img src="https://img.shields.io/badge/Azure-Blob%20Storage-0089D6?style=flat&logo=microsoftazure" />
  <img src="https://img.shields.io/badge/License-MIT-green.svg" />
  <img src="https://img.shields.io/badge/Theme-Dark%20Mode-black.svg" />
</p>

---

## Features

- **Blob Explorer UI** — Navigate containers, folders, and blobs visually.  
- **Thumbnail & Metadata Preview** — Instantly view blob details and previews.  
- **Signed SAS Authentication** — Connect securely with a shared signature.  
- **Download / Delete Actions** — Manage your storage directly from the interface.  
- **Smart Hierarchy** — Automatically groups containers and nested blobs.  
- **Dark Theme Only** — Pure dark elegance, no light mode needed.  
- **Minimal & Fast** — Focused UI, lightweight backend, instant response.

---

## Tech Stack

| Layer | Technology |
|-------|-------------|
| **Backend** | ASP.NET Core 7 (C#) |
| **Storage SDK** | Azure.Storage.Blobs |
| **UI Framework** | Razor Views + Bootstrap 5 |
| **Styling** | Custom dark CSS theme |
| **Logging** | Built-in Microsoft Logging |
| **Architecture** | Clean MVC |

---

## Configuration

### Clone the repository

```bash
git clone https://github.com/demollidrilon/AzureCrate.git
cd AzureCrate
```

### Set your Azure connection string

In `appsettings.json`, replace the sample placeholder with your **SAS-based signed connection string**:

```json
"BlobConnectionString": "BlobEndpoint=https://YOUR_STORAGE_ACCOUNT.blob.core.windows.net/;SharedAccessSignature=sv=YYYY-MM-DD&ss=bftq&srt=sco&sp=rwdlacupiytfkx&se=YYYY-MM-DD&st=YYYY-MM-DD&spr=https&sig=YOUR_SIGNATURE"
```

> **Note:**  
> - Use a **Shared Access Signature (SAS)** connection string, not your full access key.  
> - You can generate one in Azure Portal → *Storage Account → Shared access signature*.  
> - Allow `Read`, `List`, and `Write` permissions for your chosen expiry date.

---

### Run the app

```bash
dotnet run
```

Then visit:

```
https://localhost:7104
```

Your personal cloud explorer will open automatically.

---

## Screenshots
<img width="1916" height="932" alt="Screenshot_2" src="https://github.com/user-attachments/assets/d1d1f77c-b1eb-4046-a806-883728a3daf8" />
<img width="1916" height="933" alt="Screenshot_3" src="https://github.com/user-attachments/assets/0cb0210a-43b2-48cd-9c3b-111a7303738b" />
<img width="1916" height="931" alt="Screenshot_4" src="https://github.com/user-attachments/assets/20544793-7495-467b-8939-3ca0ac0135b3" />
<img width="1911" height="929" alt="Screenshot_5" src="https://github.com/user-attachments/assets/3ce60030-35ea-4058-9dab-403ef2d05776" />

---

## Project Structure

```
AzureCrate/
│
├── Controllers/
│   ├── HomeController.cs
│   ├── BlobController.cs
│   └── ContainerController.cs
│
├── Models/
│   ├── HomeViewModel.cs
│   ├── ErrorViewModel.cs
│   └── Container.cs
│
├── Services/
│   ├── BlobService.cs
│   ├── ContainerService.cs
│   └── IBlobService.cs
│
├── Views/
│   ├── Home/
│   ├── Blob/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
├── AzureCrate.csproj
└── .gitignore
```

---

## License

MIT - free for personal and commercial use.
