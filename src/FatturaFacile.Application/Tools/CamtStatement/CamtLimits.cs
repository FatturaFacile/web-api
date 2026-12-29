// <copyright file="CamtLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>The limits of the account statement viewer.</summary>
public static class CamtLimits
{
    /// <summary>The largest total size of the files of one request.</summary>
    public const int MaxUploadBytes = 25 * 1024 * 1024;

    /// <summary>The largest size of the request, the multipart envelope included.</summary>
    public const int MaxRequestBytes = MaxUploadBytes + (1024 * 1024);

    /// <summary>The most files of one request.</summary>
    public const int MaxFiles = 50;

    /// <summary>The largest size of one XML document, compressed or not.</summary>
    public const int MaxXmlBytes = 20 * 1024 * 1024;

    /// <summary>The most entries of a ZIP archive.</summary>
    public const int MaxZipEntries = 1000;

    /// <summary>The largest total size of the documents of one request once expanded.</summary>
    public const int MaxExpandedBytes = 100 * 1024 * 1024;

    /// <summary>The most movements of one request.</summary>
    public const int MaxMovements = 20_000;

    /// <summary>The longest name of a person or bank kept.</summary>
    public const int MaxNameLength = 200;

    /// <summary>The longest description kept.</summary>
    public const int MaxDescriptionLength = 1000;
}
