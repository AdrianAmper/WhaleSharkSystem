# Smart Tourism System – Oslob Whale Shark Watching
## with Feedback Analytics | C# .NET Windows Forms

---

## 📁 Project Files

| File | Description |
|---|---|
| `WhaleSharkDB_Setup.sql` | Run this FIRST in SSMS to create the database & tables |
| `Database.cs` | Shared DB connection helper (edit your connection string here) |
| `Program.cs` | Entry point |
| `MainDashboard.cs` | Main navigation dashboard |
| `TouristForm.cs` | Tourist CRUD++ |
| `TourGuideForm.cs` | Tour Guide CRUD++ |
| `BookingForm.cs` | Booking CRUD++ |
| `FeedbackForm.cs` | Feedback CRUD++ with star rating |
| `AnalyticsForm.cs` | Feedback Analytics Dashboard |
| `WhaleSharkSystem.csproj` | Visual Studio project file |

---

## 🛠️ Setup Steps

### Step 1 – Database
1. Open **SQL Server Management Studio (SSMS)**
2. Open `WhaleSharkDB_Setup.sql`
3. Click **Execute (F5)**
4. This creates the `WhaleSharkDB` database with all tables

### Step 2 – Connection String
Open `Database.cs` and update the connection string:
```csharp
// For Windows Authentication (default):
"Server=localhost;Database=WhaleSharkDB;Integrated Security=True;"

// For SQL Server Authentication:
"Server=YOUR_SERVER;Database=WhaleSharkDB;User Id=sa;Password=YOUR_PASSWORD;"
```

### Step 3 – Open in Visual Studio
1. Open **Visual Studio 2019 / 2022**
2. File → Open → Project/Solution
3. Select `WhaleSharkSystem.csproj`
4. Press **F5** to build and run

---

## 📋 Database Tables

```
Tourist        touristID, fullName, contactNum, email, nationality, dateRegistered
TourGuide      guideID, guideName, contactNum, licenseNo, isAvailable
Booking        bookingID, touristID, guideID, bookingDate, timeSlot, status, dateCreated
Feedback       feedbackID, touristID, bookingID, rating, comments, dateGiven
```

---

## ✅ Features per Module

| Module | Add | View | Edit | Delete | Search | Extra |
|---|:---:|:---:|:---:|:---:|:---:|---|
| Tourist | ✅ | ✅ | ✅ | ✅ | ✅ | Date registered |
| Tour Guide | ✅ | ✅ | ✅ | ✅ | ✅ | Availability toggle |
| Booking | ✅ | ✅ | ✅ | ✅ | — | Status, Time Slot |
| Feedback | ✅ | ✅ | ✅ | ✅ | — | Star rating (1-5) |
| Analytics | — | ✅ | — | — | — | KPI cards, Distribution, Monthly summary |

---

## 🎨 Module Colors
- 🔵 Tourist — Blue `#3498DB`
- 🟢 Tour Guide — Green `#2ECC71`
- 🟠 Booking — Orange `#E67E22`
- 🟣 Feedback — Purple `#9B59B6`
- 🩵 Analytics — Teal `#1ABC9C`
