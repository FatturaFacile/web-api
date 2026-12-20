// <copyright file="OcrProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>The names of the engines a company can choose for reading its documents.</summary>
public static class OcrProviders
{
    /// <summary>The engine that runs inside the application: the text layer of the file and the extraction rules.</summary>
    public const string Native = "native";

    /// <summary>The Tesseract engine behind a service of the company.</summary>
    public const string Tesseract = "tesseract";

    /// <summary>Azure Document Intelligence.</summary>
    public const string AzureDocumentIntelligence = "azure_document_intelligence";

    /// <summary>Google Document AI.</summary>
    public const string GoogleDocumentAi = "google_document_ai";

    /// <summary>Amazon Textract.</summary>
    public const string AwsTextract = "aws_textract";

    /// <summary>Gets every name a company can configure.</summary>
    public static IReadOnlyList<string> All { get; } = [Native, Tesseract, AzureDocumentIntelligence, GoogleDocumentAi, AwsTextract];
}
