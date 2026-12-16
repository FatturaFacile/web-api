// <copyright file="StoreSafeHarbourRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>Validates <see cref="StoreSafeHarbourRateCommand"/>.</summary>
public sealed class StoreSafeHarbourRateCommandValidator : AbstractValidator<StoreSafeHarbourRateCommand>
{
    private const int MinYear = 2000;
    private const int MaxYear = 2100;
    private const decimal MaxRate = 100m;
    private const int CircularMaxLength = 160;
    private const int NotesMaxLength = 255;

    /// <summary>Initializes a new instance of the <see cref="StoreSafeHarbourRateCommandValidator"/> class.</summary>
    public StoreSafeHarbourRateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "fiscal_year", command.FiscalYear, Presence.Required, MinYear, MaxYear);
            FxRules.CurrencyCode(failures, "currency", command.Currency, Presence.Required);
            ContractRules.OneOf(failures, "direction", command.Direction, Presence.Required, FxSafeHarbourDirections.All);
            ContractRules.OneOf(failures, "category", command.Category, Presence.Optional, FxFinancingCategories.All);
            var advance = string.Equals(command.Direction.Value, FxSafeHarbourDirections.AdvanceToRelated, StringComparison.Ordinal);
            var loan = string.Equals(command.Direction.Value, FxSafeHarbourDirections.LoanFromRelated, StringComparison.Ordinal);
            ContractRules.Amount(failures, "min_lending_rate", command.MinLendingRate, advance ? Presence.Required : Presence.Optional, min: 0m, max: MaxRate);
            ContractRules.Amount(failures, "max_borrowing_rate", command.MaxBorrowingRate, loan ? Presence.Required : Presence.Optional, min: 0m, max: MaxRate);
            ContractRules.Text(failures, "circular_reference", command.CircularReference, Presence.Optional, CircularMaxLength);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, NotesMaxLength);
        });
    }
}
