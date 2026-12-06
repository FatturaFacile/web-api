// <copyright file="CallOffBlanketAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Validates <see cref="CallOffBlanketAgreementCommand"/> with the rules of Laravel "CallOffRequest".
/// </summary>
public sealed class CallOffBlanketAgreementCommandValidator : AbstractValidator<CallOffBlanketAgreementCommand>
{
    private readonly IRepository<BlanketAgreementLine> _agreementLines;

    /// <summary>
    /// Initializes a new instance of the <see cref="CallOffBlanketAgreementCommandValidator"/> class.
    /// </summary>
    /// <param name="agreementLines">The agreement line repository.</param>
    /// <param name="warehouses">The warehouse repository.</param>
    public CallOffBlanketAgreementCommandValidator(IRepository<BlanketAgreementLine> agreementLines, IRepository<Warehouse> warehouses)
    {
        _agreementLines = agreementLines;
        _ = RuleFor(c => c.Lines.Value).NotNull().WithMessage("The lines field is required.").OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = When(c => c.Lines.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Lines.Value).CustomAsync((lines, context, cancellationToken) => ValidateLinesAsync(lines!, context, cancellationToken)));
        _ = RuleFor(c => c.WarehouseId.Value).MustBeTenantWarehouse(warehouses);
    }

    private static string Label(string key) => key.Replace('_', ' ');

    private static void CheckPositive<T>(ValidationContext<T> context, string key, decimal? value)
    {
        if (value is <= 0m)
        {
            context.AddFailure(key, $"The {Label(key)} field must be greater than 0.");
        }
    }

    private async Task ValidateLinesAsync<T>(IReadOnlyList<CallOffLineInput> lines, ValidationContext<T> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            if (line.BlanketAgreementLineId is not { } lineId)
            {
                context.AddFailure(key + ".blanket_agreement_line_id", $"The {Label(key + ".blanket_agreement_line_id")} field is required.");
            }
            else if (!await _agreementLines.AnyAsync(l => l.Id == lineId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".blanket_agreement_line_id", $"The selected {Label(key + ".blanket_agreement_line_id")} is invalid.");
            }

            if (line.Quantity is null && line.Amount is null)
            {
                context.AddFailure(key + ".quantity", $"The {Label(key + ".quantity")} field is required when {Label(key + ".amount")} is not present.");
                context.AddFailure(key + ".amount", $"The {Label(key + ".amount")} field is required when {Label(key + ".quantity")} is not present.");
            }

            CheckPositive(context, key + ".quantity", line.Quantity);
            CheckPositive(context, key + ".amount", line.Amount);
        }
    }
}
