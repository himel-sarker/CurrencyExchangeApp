                                                                      Currency Exchange Application

A full-stack web application featuring JWT authentication and a real-time currency converter. Built with ASP.NET Core 8 (Backend) and React + Vite (Frontend).

📸 Application Screenshots
1. Public Page (No Auth Required)
2. Login Page
3. Secured Currency Converter Page (Auth Required)


🔐 Sample Credentials (Task 1)
You can log in using these predefined credentials stored in appsettings.json:
Username : admin	 
Password : Password@123
	           

🛠️ Tech Stack
    Backend: ASP.NET Core 8 Web API, JWT Bearer Authentication
    Frontend: React 18, Vite, React Router DOM, Axios
    External API: Open Currency API (supports 150+ currencies including BDT)


🚀 Project Setup Instructions
Prerequisites
    .NET 8 SDK installed
    Node.js (v18 or higher) installed

1. Clone the Repository
git clone <your-github-repo-link>cd CurrencyExchangeApp

2. Run the Backend
Open a terminal and navigate to the API folder:
cd CurrencyExchangeApi
dotnet restore
dotnet run

Such as: 
cd ~/Desktop/CurrencyExchangeApp/CurrencyExchangeApi
dotnet run

4. Run the Frontend (in a new terminal tab)
Navigate to the client folder:
cd client
npm install
npm run dev

Such as:
cd ~/Desktop/CurrencyExchangeApp/client
npm run dev
 

