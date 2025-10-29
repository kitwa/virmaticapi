# fixeit

## Project Overview

the goal is to develop a complete API with Socket management to obtain and transmit an device's real-time position. The API will be required to: Receive position data sent by our internal API. Process and manage this data. Use Sockets to transmit this position in real-time for our client who need this.

---

## About the Developer

Hi, I’m Dominique Kiboko Kitwa, a dedicated Software Developer with over 7 years of experience in developing, designing, testing, debugging, and maintaining mobile and web applications. My expertise includes:

- **Programming Languages & Frameworks:** C# .NET, PHP, JavaScript, HTML5, CSS, React.js, Angular, Vue.js
- **Databases:** MySQL, SQL
- **Methodologies:** Agile development

I’m passionate about solving problems and creating efficient, user-friendly solutions. I find C# .NET particularly rewarding due to its robust ecosystem and flexibility.

---

## Preparing the Project

### 1. Download Node.js

1. Visit [Node.js Downloads](https://nodejs.org/en/download/prebuilt-installer)
2. Click "Download Node.js"
3. Install the downloaded file

### 2. Download and Install Docker

1. Visit [Docker Desktop](https://www.docker.com/products/docker-desktop/)
2. Click "Download"
3. Install the downloaded file

### 3. Download and Install .NET SDK Version 8 or Install Latest version of Visual Studio

1. https://dotnet.microsoft.com/en-us/download

### 4. Checkout the Repository

1. Visit the repository: [fixeit GitHub](https://github.com/kitwa/fixeit)
2. Click the "Code" button
3. Select "Download ZIP"

---

## Running the Project

### Backend Setup

1. Open the project in your preferred editor.
2. Rename `appsettings.Development.Template.json` to `appsettings.Development.json`:
   - Update "Your_Database_Name" and "Your_Password" to your values.
3. Rename `appsettings.Template.json` to `appsettings.json`:
   - Update "Your_Database_Name" and "Your_Password" to your values.
   - Update CloudinarySettings to Your Cloudinary Data if you are going to use image functionalities, [visit cloudinary](https://cloudinary.com/)
   - Update the tokenkey with your generatedvalue, you can generate it [Here](https://www.base64encode.org/)
4. Navigate to the API folder:
   ```bash
   cd API
   ```
5. Trust HTTPS certificates (only required once):
   ```bash
   dotnet dev-certs https --trust
   ```
6. Run the MariaDB database in Docker (only required once):
   ```bash
   docker run --detach --name Container_Name --env MARIADB_ROOT_PASSWORD=Your_DB_Password -p 3306:3306 mariadb:latest
   ```
7. Install the Entity Framework CLI tool (if not already installed):
   ```bash
   dotnet tool install --global dotnet-ef
   ```
8. Run migrations (optional if the folder already exists):
   ```bash
   dotnet ef migrations add InitialCreate -o Data/Migrations
   ```
9. Drop existing database (if needed):
   ```bash
   dotnet ef database drop
   ```
10. Update the database:
    ```bash
    dotnet ef database update
    ```
11. Build and run the project:
    ```bash
    dotnet build
    dotnet run
    ```

### Frontend Setup

1. Install dependencies:
   ```bash
   npm install
   ```
2. Build the frontend application:
   ```bash
   ng build
   ```
3. Serve the application locally:
   ```bash
   ng serve
   ```
4. Access the application at: [http://localhost:4200/](http://localhost:4200/)

---

### Publish

dotnet publish -c Release -o ./bin/Publish

## Contribution Guidelines

We welcome contributions! If you want to contribute:

1. Fork the repository
2. Create a new branch
3. Commit your changes
4. Open a pull request

For any questions or issues, feel free to reach out at dominiquekitwa2@gmail.com.

---

## License

This project is licensed under the [MIT License](LICENSE).

---

## Contact

Dominique Kiboko Kitwa  
[GitHub Profile](https://github.com/kitwa)

