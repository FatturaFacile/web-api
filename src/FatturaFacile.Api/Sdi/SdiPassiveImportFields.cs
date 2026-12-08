// <copyright file="SdiPassiveImportFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// The fields of the supplier file upload besides the file itself.
/// </summary>
public static class SdiPassiveImportFields
{
    /// <summary>
    /// Reads "preview_only".
    /// </summary>
    /// <param name="form">The bound multipart form.</param>
    /// <returns>The value, or <see langword="null"/> when the field is missing.</returns>
    public static string? PreviewOnly(IFormCollection? form) =>
        form is not null && form.TryGetValue("preview_only", out var value) ? value.ToString() : null;
}
