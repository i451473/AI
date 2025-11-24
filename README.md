# Document Summarizer

This project is a C# application that utilizes Azure OpenAI to summarize documents. It reads .docx files and generates concise summaries using AI models.

## Features

- **Document Summarization**: Automatically summarizes the content of .docx files.
- **Azure OpenAI Integration**: Leverages Azure's OpenAI capabilities for generating summaries.
- **User Input**: Allows users to specify file paths for documents to be summarized.
- **Logging**: Logs the summarization process for tracking and debugging.
- **Approval Management**: Manages user approval for the generated summaries.

## Project Structure

```
document-summarizer
├── src
│   ├── Program.cs
│   ├── Services
│   │   └── OpenAIService.cs
│   └── Models
│       └── SummaryResponse.cs
├── tests
│   └── DocumentSummarizer.Tests
│       └── OpenAIServiceTests.cs
├── DocumentSummarizer.sln
└── DocumentSummarizer.csproj
```

## Setup Instructions

1. Clone the repository:
   ```bash
   git clone <repository-url>
   ```

2. Navigate to the project directory:
   ```bash
   cd document-summarizer
   ```

3. Restore the project dependencies:
   ```bash
   dotnet restore
   ```

4. Build the project:
   ```bash
   dotnet build
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

## Usage

- To summarize a document, provide the path to the .docx file when prompted.
- Review the generated summary and approve or request modifications as needed.

## Contributing

Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License

This project is licensed under the MIT License. See the LICENSE file for details.