// <copyright file="DmsOcrStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The states of an OCR job.</summary>
public static class DmsOcrStatuses
{
    /// <summary>The job waits for the engine.</summary>
    public const string Queued = "queued";

    /// <summary>The engine is reading the file.</summary>
    public const string Processing = "processing";

    /// <summary>The engine read the file.</summary>
    public const string Completed = "completed";

    /// <summary>The engine could not read the file.</summary>
    public const string Failed = "failed";
}
