// <copyright file="ListChainsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DownPayments;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Validates <see cref="ListChainsQuery"/> (Laravel "ChainIndexRequest").
/// </summary>
public sealed class ListChainsQueryValidator : AbstractValidator<ListChainsQuery>
{
    private static readonly string[] Countries = ["IT", "CH"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListChainsQueryValidator"/> class.
    /// </summary>
    public ListChainsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            Uuid(failures, "customer_id", query.CustomerId);
            Uuid(failures, "source_id", query.SourceId);
            OneOf(failures, "status", query.Status, ChainStatuses.All);
            OneOf(failures, "source_type", query.SourceType, SourceTypes.All);
            OneOf(failures, "country", query.Country, Countries);
            if (query.Search is { Length: > 100 })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }

            PageSize(failures, query.PerPage);

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void PageSize(List<ValidationFailure> failures, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !(int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) && size is >= 1 and <= GridRequest.MaxPerPage))
        {
            ContractRules.Add(failures, "per_page", $"The per page field must be a number between 1 and {GridRequest.MaxPerPage}.");
        }
    }

    private static void Uuid(List<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    private static void OneOf(List<ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
