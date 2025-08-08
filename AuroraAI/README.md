# AURORA AI

**AURORA AI** is a sleek, modern, and minimalist desktop chat application for Windows that allows you to converse with powerful language models running locally on your machine via Ollama.

## Features

- **ChatGPT-like Interface:** Clean, professional, and intuitive user interface.
- **Local First:** All processing is done locally. Your conversations are private.
- **Powered by Ollama:** Connects to any model served by Ollama.
- **Easy to Customize:** Change the model, logo, and icon with minimal effort.
- **Built with C# & WPF:** A native Windows application built on the .NET platform.

## Prerequisites

Before you begin, ensure you have the following installed on your Windows machine:

1.  **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0):** Required to build and run the application.
2.  **[Ollama](https://ollama.com/):** The backend that runs the local language models.

## How to Run the Application

### Step 1: Install and Run Ollama

1.  Download and install Ollama for Windows from the [official website](https://ollama.com/).
2.  Once installed, Ollama will run in the background.

### Step 2: Download a Language Model

You need to have a model downloaded for the application to use. The application is pre-configured to use `gemma:2b`, a lightweight and fast model from Google.

Open a Command Prompt or PowerShell and run the following command:

```bash
ollama pull gemma:2b
```

This will download the model to your machine. You can find other models on the [Ollama Library](https://ollama.com/library).

### Step 3: Compile and Run AURORA AI

1.  Open a Command Prompt or PowerShell in the `AuroraAI` directory.
2.  Run the following command to build and launch the application:

    ```bash
    dotnet run --project AuroraAI.csproj
    ```

The application window should now appear.

### Finding the Executable (.exe)

After you run the application for the first time, an executable file will be created. You can find it in the following directory:

`AuroraAI/bin/Debug/net8.0-windows/AuroraAI.exe`

You can create a shortcut to this file for easy access.

## Customization

### Changing the AI Model

The model name is hardcoded for simplicity. To change it:

1.  Open the file `OllamaApiService.cs`.
2.  Find the line `private const string ModelName = "gemma:2b";`.
3.  Replace `"gemma:2b"` with the name of any other model you have downloaded (e.g., `"llama3"`).
4.  Re-run the application.

### Changing the Logo and Icon

The application logo and icon are located in the `Assets` folder. The current files are placeholders.

1.  **Logo:** Replace `Assets/logo.png` with your own `logo.png` file (a square image works best).
2.  **Icon:** Replace `Assets/icon.ico` with your own `.ico` file. This will change the icon in the window's title bar, the taskbar, and for the `.exe` file.

After replacing the files, simply re-run the application for the changes to take effect.
