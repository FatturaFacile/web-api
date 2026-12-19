// <copyright file="PrintTemplateFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.PrintDesigner;
using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The validation rules of the query string of the lists of the print designer.</summary>
public static class PrintTemplateFilterRules
{
    private const int MaxSearch = 100;
    private const int MaxPerPage = 100;

    /// <summary>Checks a query string and reports every failure under its snake_case parameter name.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="filter">The query string.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(PrintTemplateFilter filter, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(context);
        OneOf(context, "document_type", filter.DocumentType, PrintDocumentTypes.All);
        OneOf(context, "page_size", filter.PageSize, PrintPageSizes.All);
        if (filter.Search is { Length: > MaxSearch })
        {
            context.AddFailure("search", "The search field must not be greater than 100 characters.");
        }

        Integer(context, "page", filter.Page, 1, int.MaxValue);
        Integer(context, "per_page", filter.PerPage, 1, MaxPerPage);
    }

    private static void OneOf<T>(ValidationContext<T> context, string key, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrWhiteSpace(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {key.Replace('_', ' ')} is invalid.");
        }
    }

    private static void Integer<T>(ValidationContext<T> context, string key, string? value, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        var label = key.Replace('_', ' ');
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            context.AddFailure(key, $"The {label} field must be an integer.");
        }
        else if (number < min)
        {
            context.AddFailure(key, $"The {label} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (number > max)
        {
            context.AddFailure(key, $"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
