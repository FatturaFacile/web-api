// <copyright file="ImproveAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="ImproveAssetCommand"/> (Laravel "RecordAssetImprovementRequest").</summary>
public sealed class ImproveAssetCommandValidator : AbstractValidator<ImproveAssetCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int DescriptionLimit = 500;
    private const int InvoiceNumberLimit = 100;
    private const int MaxExtensionMonths = 600;

    /// <summary>Initializes a new instance of the <see cref="ImproveAssetCommandValidator"/> class.</summary>
    /// <param name="lookups">The records the identifiers must belong to.</param>
    public ImproveAssetCommandValidator(LifecycleReferenceLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            AssetRules.RequiredDecimalPlaces(failures, "amount", command.Amount, 2, 0m, MaxMoney, minExclusive: true);
            ContractRules.Text(failures, "description", command.Description, Presence.Required, DescriptionLimit);
            ContractRules.Text(failures, "purchase_invoice_number", command.PurchaseInvoiceNumber, Presence.Optional, InvoiceNumberLimit);
            ClmValidation.Whole(failures, "extends_useful_life_months", command.ExtendsUsefulLifeMonths, Presence.Optional, 0, MaxExtensionMonths);
        });
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
