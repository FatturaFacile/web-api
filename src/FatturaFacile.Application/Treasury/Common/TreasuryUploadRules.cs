// <copyright file="TreasuryUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>The rules of the files of the treasury module.</summary>
public static class TreasuryUploadRules
{
    /// <summary>The largest file, in kilobytes.</summary>
    public const int MaxKilobytes = 10240;

    /// <summary>Checks the extension and the size of a file.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field of the file.</param>
    /// <param name="file">The file.</param>
    /// <param name="extensions">The allowed extensions, without the dot.</param>
    public static void Check(ICollection<ValidationFailure> failures, string field, TreasuryUpload file, params IReadOnlyList<string> extensions)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(extensions);
        var extension = Path.GetExtension(file.FileName).TrimStart('.');
        if (!extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a file of type: {string.Join(", ", extensions)}.");
        }

        if (file.Content.Length is 0 or > MaxKilobytes * 1024)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be between 1 and 10240 kilobytes.");
        }
    }

    /// <summary>Gets the name of a file without any directory, cut to the column length keeping the extension.</summary>
    /// <param name="fileName">The client file name.</param>
    /// <returns>The safe name.</returns>
    public static string SafeName(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        const int max = 100;
        var name = fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..];
        name = string.Concat(name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_' or ' ' ? c : '_'));
        return name.Length <= max ? name : name[^max..];
    }
}
