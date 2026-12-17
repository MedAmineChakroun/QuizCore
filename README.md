# QuizCore

A quiz game built with ASP.NET Core MVC, Entity Framework Core and the Bootswatch Brite theme.

## Screenshots

### Home
![Home page](3.jpg)

### Quizzes
![Quizzes page](1.jpg)

### My attempts
![My attempts page](2.jpg)


## Features

- Register and log in
- Play quizzes one question at a time
- See your best score on each quiz
- Filter and sort your past attempts
- Leaderboard for each quiz
- Admins can create, edit and delete quizzes

## Tech stack

- ASP.NET Core MVC and Identity
- Entity Framework Core with SQL Server
- Bootstrap 5 (Bootswatch Brite), Font Awesome, Google Fonts

## Getting started

1. Clone the repository:

   ```bash
   git clone https://github.com/MedAmineChakroun/QuizCore.git
   cd QuizCore
   ```

2. Check the connection string in `appsettings.json`.

3. Create the database (run this in the folder that contains the `.csproj` file):

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

4. Load the quizzes and questions by running `database/quizzes.sql` against the new database.

5. Start the app:

   ```bash
   dotnet run
   ```

The database script contains quizzes and questions only.

## Author

MedAmine Chakroun
