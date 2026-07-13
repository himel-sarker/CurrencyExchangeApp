Currency Exchange Application

A full-stack web application that provides secure JWT-based authentication and real-time currency conversion. The backend is built with ASP.NET Core 8 Web API, while the frontend uses React 18 with Vite for a fast and modern user experience.

📸 Application Screenshots
1. Public Landing Page
Accessible without authentication.

2. Login Page
Secure user authentication using JWT.

3. Currency Converter Dashboard
Protected page available only to authenticated users.

🔐 Demo Credentials
Use the following credentials to access the application. These are configured in appsettings.json.

Field	        Value
Username	    admin
Password	    Password@123

🛠️ Technology Stack

Backend
ASP.NET Core 8 Web API
JWT Bearer Authentication
RESTful API

Frontend
React 18
Vite
React Router DOM
Axios
External Service
Open Currency API
Supports 150+ international currencies, including BDT (Bangladeshi Taka)

🚀 Getting Started
Prerequisites
Ensure the following software is installed on your machine:

.NET 8 SDK
Node.js (v18 or later)
npm (included with Node.js)
1. Clone the Repository
git clone <your-github-repository-url>
cd CurrencyExchangeApp
2. Run the Backend API

Open a terminal and navigate to the API project.
cd CurrencyExchangeApi
dotnet restore
dotnet run

Example
cd ~/Desktop/CurrencyExchangeApp/CurrencyExchangeApi
dotnet run
The API will start and display its local URL (for example, https://localhost:5001).

3. Run the Frontend
Open a new terminal and navigate to the client application.
cd client
npm install
npm run dev

Example
cd ~/Desktop/CurrencyExchangeApp/client
npm install
npm run dev
The Vite development server will start and display the application URL (typically http://localhost:5173).

📌 Features
JWT-based Authentication
Protected Routes
Real-Time Currency Conversion
Supports 150+ Currencies
Responsive User Interface
React + ASP.NET Core Architecture
RESTful API Integration
Secure Token Validation
