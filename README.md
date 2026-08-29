# AI Interviewer

This is my entry to the boot.dev hackathon

This is an ASP.NET Core MVC application that uses Google Gemini to simulate a job interview.

The app is hosted at: https://aiinterviewsimulator-c44325af8bef.herokuapp.com/

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- A Gemini API key from https://aistudio.google.com

## Run locally

```bash
export GEMINI_API_KEY=your-api-key
dotnet run
```

Open a web browser and go to http://localhost:5001

## Docker

After Docker is installed, build and run:

```bash
docker build -t ai-interview .
docker run -e GEMINI_API_KEY=your-api-key -p 5001:5001 ai-interview
```

Open a web browser and go to http://localhost:5001
