# Agenda telefónica en Razor

Este es un demo sobre una aplicación web para una agenda telefónica utilizando Razor y Entity Framework.

## Base de datos

La información alojada en la base de datos para los registros iniciales, se descargó de [dummyjson](https://dummyjson.com/docs/users).

## Prerequisitos
1. .NET SDK 8.0
2. VS Code o similar para editar los archivos

## ¿Cómo ejecutar el proyecto?

Descarga el proyecto y navega hasta la carpeta principal:
```shell
cd RazorPhonebook
```

Generar la base de datos con datos dummy:

```shell
dotnet ef database update
```

Ejecutar la aplicación:

```shell
dotnet run
```

Espera a que la salida de la consola muestre la URL que se debe visitar en el navegador (algo como http://localhost:[PUERTO]/).

### Comandos adicionales

Para generar las páginas de creación, modificación y borrado de las personas, se utilizó el auto-generador de código propio de ASP.

```shell
dotnet aspnet-codegenerator razorpage -m Person -dc RazorPhonebook.Data.PhonebookContext -udl -outDir Pages/People --referenceScriptLibraries -dbProvider sqlite
```

# Phonebook with Razor

This is a web application demo for a Phonebook using Razor & Entity Framework.

## Database

The initial records allocated in the database where downloaded from [dummyjson](https://dummyjson.com/docs/users).

## Prerequisites
1. .NET SDK 8.0
2. VS Code or similar to edit the files

## How to run?

Download the project & navigate to the main folder with:
```shell
cd RazorPhonebook
```

Create the database with dummy data:
```shell
dotnet ef database update
```

Run the app:
```shell
dotnet run
```

Wait for the console output to show the URL that needs to be visited using the web browser (something like http://localhost:[PORT]/).

### Additional commands

To generate the People's model CRUD pages, ASP's codegenerator was used:

```shell
dotnet aspnet-codegenerator razorpage -m Person -dc RazorPhonebook.Data.PhonebookContext -udl -outDir Pages/People --referenceScriptLibraries -dbProvider sqlite
```