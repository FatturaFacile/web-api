// <copyright file="CreateNumberingSeriesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Validates <see cref="CreateNumberingSeriesCommand"/> with the rules of Laravel "StoreNumberingSeriesRequest".
/// </summary>
public sealed class CreateNumberingSeriesCommandValidator : AbstractValidator<CreateNumberingSeriesCommand>
{
    private readonly IRepository<DocumentSequence> _series;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateNumberingSeriesCommandValidator"/> class.
    /// </summary>
    /// <param name="series">The numbering series repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public CreateNumberingSeriesCommandValidator(IRepository<DocumentSequence> series, ITenantProvider tenants)
    {
        _series = series;
        _tenants = tenants;

        _ = RuleFor(c => c.DocumentType.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The document type field is required.")
            .Must(type => DocumentTypes.Numbered.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");

        _ = RuleFor(c => c.FiscalYear.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year field is required.")
            .InclusiveBetween(NumberingSeriesRules.MinFiscalYear, NumberingSeriesRules.MaxFiscalYear)
            .WithMessage("The fiscal year field must be between 2000 and 2100.")
            .MustAsync(IsFreeAsync)
            .WithMessage("A series for this document type and fiscal year already exists.")
            .OverridePropertyName("fiscal_year");

        _ = When(c => c.Prefix.IsFilled(), () =>
            RuleFor(c => c.Prefix.Value)
                .Must(NumberingSeriesRules.IsValidPrefix)
                .WithMessage("The prefix field format is invalid.")
                .OverridePropertyName("prefix"));

        _ = When(c => c.Padding.Value is not null, () =>
            RuleFor(c => c.Padding.Value)
                .InclusiveBetween(1, DocumentSequence.MaxPadding)
                .WithMessage("The padding field must be between 1 and 10.")
                .OverridePropertyName("padding"));

        _ = When(c => c.NextNumber.Value is not null, () =>
            RuleFor(c => c.NextNumber.Value)
                .InclusiveBetween(1, DocumentSequence.MaxNextNumber)
                .WithMessage("The next number field must be between 1 and 999999999.")
                .OverridePropertyName("next_number"));
    }

    private async Task<bool> IsFreeAsync(CreateNumberingSeriesCommand command, int? year, CancellationToken cancellationToken)
    {
        var tenant = _tenants.TenantId;
        var type = command.DocumentType.Value;
        return !await _series.AnyAsync(s => s.TenantId == tenant && s.DocumentType == type && s.FiscalYear == year, cancellationToken).ConfigureAwait(false);
    }
}
