// using System;
// using System.IO;
// using System.Text.RegularExpressions;
// using System.Linq;
// using Azure;
// using Azure.AI.OpenAI;
// using Microsoft.Extensions.AI;
// using Microsoft.Extensions.Configuration;

// var config = new ConfigurationBuilder()
//     .AddUserSecrets<Program>()
//     .Build();

// string endpoint = config["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Endpoint not found.");
// string key = config["AzureOpenAI:Key"] ?? throw new InvalidOperationException("Key not found.");
// string deploymentName = "gpt-4";

// IChatClient client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key))
//     .GetChatClient(deploymentName)
//     .AsIChatClient();

// string filePath = "report.md";
// string text = File.ReadAllText(filePath);

// // === Pre-Check: Input Quality ===
// bool IsInputSuitable(out string qualityWarning)
// {
//     qualityWarning = null;
//     if (string.IsNullOrWhiteSpace(text))
//     {
//         qualityWarning = "Input document is empty.";
//         return false;
//     }
//     if (text.Length < 100)
//     {
//         qualityWarning = "Input document is very short (<100 characters). Summary may be unreliable.";
//         return false;
//     }
//     return true;
// }

// string inputWarning = null;
// bool inputIsSuitable = IsInputSuitable(out inputWarning);

// string rawSummary;
// if (!inputIsSuitable)
// {
//     rawSummary = "⚠️ Summary skipped due to poor input quality.";
// }
// else
// {
//     // --- Step 1: Generate Summary ---
//     string summaryPrompt = $"""
// %%
// {text}
// %%

// Act as a professional summarizer. Create a concise and comprehensive summary of the text enclosed in %% above, while adhering to the guidelines enclosed in [ ] below.

// Guidelines:

// [
// Create a summary that is detailed, thorough, in-depth, and complex, while maintaining clarity and conciseness.
// The summary must cover all the key points and main ideas presented in the original text, while also condensing the information into a concise and easy-to-understand format.
// Ensure that the summary includes relevant details and examples that support the main ideas, while avoiding any unnecessary information or repetition.
// Rely strictly on the provided text, without including external information.
// The length of the summary must be appropriate for the length and complexity of the original text. The length must allow to capture the main points and key details, without being overly long.
// Ensure that the summary is well-organized and easy to read, with clear headings and subheadings to guide the reader through each section. Format each section in paragraph form.
// ]
// """;

//     ChatResponse summaryResponse = await client.GetResponseAsync(
//         summaryPrompt,
//         new ChatOptions { Temperature = 0.1f, TopP = 0.9f }
//     );

//     rawSummary = summaryResponse.Text.Trim();
// }

// // --- Step 2: Validate Summary & Get Confidence + Unsupported Claims ---
// string confidenceLevel = "Unknown";
// string reviewNotes = "";

// if (inputIsSuitable && !string.IsNullOrWhiteSpace(rawSummary))
// {
//     string validationPrompt = $"""
// You are an impartial fact-checker. Evaluate if each sentence in the summary is supported by the source.

// Original source:
// %%
// {text}
// %%

// Summary:
// %%
// {rawSummary}
// %%

// Instructions:
// - Split the summary into sentences (use punctuation like ., !, ? as delimiters).
// - For each sentence, output exactly:
//   [SUPPORTED] Sentence text...
//   or
//   [UNSUPPORTED] Sentence text...
// - Do NOT add explanations or extra text.
// - After all sentences, output ONLY:
// Confidence Level: High
// Confidence Level: Medium
// or
// Confidence Level: Low

// Rules for confidence:
// - High: ≥90% of sentences SUPPORTED
// - Medium: 60–89% SUPPORTED
// - Low: <60% SUPPORTED
// """;

//     ChatResponse validationResponse = await client.GetResponseAsync(
//         validationPrompt,
//         new ChatOptions { Temperature = 0.0f, TopP = 1.0f }
//     );

//     string fullValidation = validationResponse.Text.Trim();

//     // Extract confidence
//     var confMatch = Regex.Match(fullValidation, @"Confidence Level:\s*(High|Medium|Low)", RegexOptions.IgnoreCase);
//     confidenceLevel = confMatch.Success ? confMatch.Groups[1].Value : "Unknown";

//     // Extract unsupported sentences
//     var unsupportedLines = Regex.Matches(fullValidation, @"$$\s*UNSUPPORTED\s*$$\s*(.+?)(?=$$|\z)", 
//         RegexOptions.Multiline | RegexOptions.Singleline)
//         .Cast<Match>()
//         .Select(m => m.Groups[1].Value.Trim())
//         .Where(s => !string.IsNullOrEmpty(s))
//         .ToList();

//     if (unsupportedLines.Count > 0 && confidenceLevel != "High")
//     {
//         reviewNotes = "\n**Review Needed:** The following statements could not be verified in the source:\n";
//         foreach (var line in unsupportedLines)
//         {
//             reviewNotes += $"- {line}\n";
//         }
//     }
// }
// else
// {
//     confidenceLevel = "Low";
//     reviewNotes = inputWarning != null ? $"\n**Review Needed:** {inputWarning}\n" : "";
// }

// // --- Build Final Output ---
// string finalOutput = $"""
// {rawSummary}

// **Confidence Score: {confidenceLevel}**
// {reviewNotes}
// [
// Transparency & Accountability:

// ⚠️ This summary and recommendations were generated by AI.
// Based only on the uploaded document: {Path.GetFileName(filePath)}.
// This AI works best with clear, structured reports. It may miss context in complex or poorly formatted documents. Always review before acting.

// Internal Datasheet Notes:
// - Expected documents: internal project or research reports.
// - No personal or external data was used.
// - AI Model: {deploymentName} via Azure OpenAI API.
// ]
// """;

// // --- Print Final Result ---
// Console.WriteLine("=== AI Summary (Trust-Enhanced) ===\n");
// Console.WriteLine(finalOutput);
// Console.WriteLine("\n---\nSource: " + Path.GetFileName(filePath));
// Console.WriteLine($"Model: {deploymentName} | Temperature: 0.1 (summary), 0.0 (validation)");
// Console.WriteLine("Generated: " + DateTime.UtcNow.ToString("u"));