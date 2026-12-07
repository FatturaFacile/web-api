// <copyright file="SaveInputTaxAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Handles <see cref="SaveInputTaxAdjustmentCommand"/>: only a draft can be changed. The amount is the one that was sent or, when
/// none was sent, the one <see cref="InputTaxAdjustmentFormula"/> works out from the original cost and VAT rate; an update keeps
/// the stored amount unless an input of the formula changed.
/// </summary>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveInputTaxAdjustmentCommandHandler(IRepository<SwissVatInputTaxAdjustment> adjustments, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveInputTaxAdjustmentCommand, SwissVatAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<SwissVatAdjustmentDto> Handle(SaveInputTaxAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static InputTaxAdjustmentValues Merge(InputTaxAdjustmentValues current, SaveInputTaxAdjustmentCommand command) => current with
    {
        AdjustmentType = command.AdjustmentType.Or(current.AdjustmentType) ?? current.AdjustmentType,
        EffectiveDate = command.EffectiveDate.Or(current.EffectiveDate) ?? current.EffectiveDate,
        AssetCategory = command.AssetCategory.Or(current.AssetCategory),
        Description = command.Description.Or(current.Description) ?? current.Description,
        ReferenceDocument = command.ReferenceDocument.Or(current.ReferenceDocument),
        OriginalCostChf = command.OriginalCostChf.Or(current.OriginalCostChf),
        OriginalVatRate = command.OriginalVatRate.Or(current.OriginalVatRate),
        YearsElapsed = command.YearsElapsed.Or(current.YearsElapsed),
        PrivateOrExemptRatio = command.PrivateOrExemptRatio.Or(current.PrivateOrExemptRatio),
        Notes = command.Notes.Or(current.Notes),
    };

    private static bool FormulaInputsChanged(InputTaxAdjustmentValues before, InputTaxAdjustmentValues after) =>
        !string.Equals(before.AdjustmentType, after.AdjustmentType, StringComparison.Ordinal)
        || !string.Equals(before.AssetCategory, after.AssetCategory, StringComparison.Ordinal)
        || AmountsDiffer(before, after);

    private static bool AmountsDiffer(InputTaxAdjustmentValues before, InputTaxAdjustmentValues after) =>
        before.OriginalCostChf != after.OriginalCostChf
        || before.OriginalVatRate != after.OriginalVatRate
        || before.YearsElapsed != after.YearsElapsed
        || before.PrivateOrExemptRatio != after.PrivateOrExemptRatio;

    private async Task<SwissVatAdjustmentDto> HandleCoreAsync(SaveInputTaxAdjustmentCommand command, CancellationToken cancellationToken)
    {
        SwissVatInputTaxAdjustment adjustment;
        if (command.Id is { } id)
        {
            adjustment = await adjustments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.AdjustmentMissing();
            if (!adjustment.IsDraft)
            {
                throw SwissVatRefusals.Locked();
            }

            var current = adjustment.ToValues();
            var merged = Merge(current, command);
            var amount = command.AdjustmentAmountChf.Value
                ?? (FormulaInputsChanged(current, merged) ? InputTaxAdjustmentFormula.Compute(merged) : null)
                ?? current.AdjustmentAmountChf;
            adjustment.Revise(merged with { AdjustmentAmountChf = amount });
            adjustments.Update(adjustment);
        }
        else
        {
            var values = new InputTaxAdjustmentValues(
                command.AdjustmentType.Value!,
                command.EffectiveDate.Value.GetValueOrDefault(),
                command.AssetCategory.Value,
                command.Description.Value!,
                command.ReferenceDocument.Value,
                command.OriginalCostChf.Value,
                command.OriginalVatRate.Value,
                command.YearsElapsed.Value,
                command.PrivateOrExemptRatio.Value,
                AdjustmentAmountChf: 0m,
                command.Notes.Value);
            var amount = command.AdjustmentAmountChf.Value
                ?? InputTaxAdjustmentFormula.Compute(values)
                ?? throw SwissVatRefusals.Refuse("adjustment_amount_chf", "The adjustment amount chf field is required when the original cost chf and the original vat rate are not given.");
            adjustment = new SwissVatInputTaxAdjustment(values with { AdjustmentAmountChf = amount });
            await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatAdjustmentDto.From(adjustment);
    }
}
