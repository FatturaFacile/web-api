// <copyright file="OcrExtractionMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>How the fields of a job were found.</summary>
public static class OcrExtractionMethods
{
    /// <summary>The extraction rules applied to the recognised text.</summary>
    public const string Rules = "rules";

    /// <summary>The structured answer of an external engine.</summary>
    public const string Provider = "provider";
}
