// <copyright file="DmsRetentionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The checks the retention policy commands share.</summary>
public static class DmsRetentionRules
{
    /// <summary>The longest retention, in months.</summary>
    public const int MaxMonths = 1200;

    /// <summary>Checks the fields of a policy.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="name">The name.</param>
    /// <param name="documentType">The type of document.</param>
    /// <param name="retentionMonths">The months.</param>
    /// <param name="action">The action.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(string? name, string? documentType, int? retentionMonths, string? action, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrWhiteSpace(name))
        {
            context.AddFailure("name", "The name field is required.");
        }

        DmsUploadRules.MaxLength(name, "name", 190, context);
        DmsUploadRules.MaxLength(documentType, "document_type", 100, context);
        if (retentionMonths is null)
        {
            context.AddFailure("retention_months", "The retention months field is required.");
        }
        else if (retentionMonths < 1)
        {
            context.AddFailure("retention_months", "The retention months field must be at least 1.");
        }
        else if (retentionMonths > MaxMonths)
        {
            context.AddFailure("retention_months", $"The retention months field must not be greater than {MaxMonths}.");
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            context.AddFailure("action", "The action field is required.");
        }
        else if (!DmsRetentionActions.All.Contains(action, StringComparer.Ordinal))
        {
            context.AddFailure("action", "The selected action is invalid.");
        }
    }
}
