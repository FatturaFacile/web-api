// <copyright file="DocumentUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>The limits of an uploaded document file.</summary>
public static class DocumentUploadRules
{
    /// <summary>The largest accepted file.</summary>
    public const int MaxBytes = 51200 * 1024;

    /// <summary>Checks that a file was sent and fits the limit.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="file">The file.</param>
    public static void Check(ICollection<ValidationFailure> failures, DocumentFile? file)
    {
        if (file is null || file.Content.Length == 0)
        {
            ContractRules.Add(failures, "file", "The file field is required.");
        }
        else if (file.Content.Length > MaxBytes)
        {
            ContractRules.Add(failures, "file", "The file field must not be greater than 51200 kilobytes.");
        }
    }
}
