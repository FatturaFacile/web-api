// <copyright file="GetSalesRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="GetSalesRegisterQuery"/> (Laravel "SalesRegisterRequest"): both dates are required and valid, the end is
/// not before the start nor more than a year after it, and the document type is a known fiscal type.
/// </summary>
public sealed class GetSalesRegisterQueryValidator : AbstractValidator<GetSalesRegisterQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSalesRegisterQueryValidator"/> class.
    /// </summary>
    public GetSalesRegisterQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .NotEmpty()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.From).ValidDate("from");
        _ = RuleFor(q => q.To)
            .NotEmpty()
            .WithMessage("The to field is required.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To).ValidDate("to");
        _ = When(q => ReceivablesQueryRules.TryParseDate(q.From, out _) && ReceivablesQueryRules.TryParseDate(q.To, out _), () =>
        {
            _ = RuleFor(q => q.To)
                .Must(HasValidOrder)
                .WithMessage("The to field must be a date after or equal to from.")
                .OverridePropertyName("to");
            _ = RuleFor(q => q.To)
                .Must(IsWithinOneYear)
                .WithMessage("The to field must not be more than one year after from.")
                .OverridePropertyName("to");
        });
        _ = RuleFor(q => q.DocumentType)
            .Must(type => string.IsNullOrWhiteSpace(type) || FiscalDocumentTypes.IsKnown(type.Trim()))
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");
    }

    private static bool HasValidOrder(GetSalesRegisterQuery query, string? to) => Range(query).To >= Range(query).From;

    private static bool IsWithinOneYear(GetSalesRegisterQuery query, string? to) => Range(query).To <= Range(query).From.AddYears(1);

    private static (DateOnly From, DateOnly To) Range(GetSalesRegisterQuery query) =>
        (ReceivablesQueryRules.ReadDate(query.From)!.Value, ReceivablesQueryRules.ReadDate(query.To)!.Value);
}
