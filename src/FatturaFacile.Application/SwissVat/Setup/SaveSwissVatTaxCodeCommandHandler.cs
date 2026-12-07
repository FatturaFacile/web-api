// <copyright file="SaveSwissVatTaxCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Handles <see cref="SaveSwissVatTaxCodeCommand"/>: a code is unique among the tax codes of the tenant and the shared ones, a code
/// cannot end before it starts, and a shared code cannot be changed (the persistence layer answers 403).
/// </summary>
/// <param name="codes">The tax code repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSwissVatTaxCodeCommandHandler(IRepository<SwissVatTaxCode> codes, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSwissVatTaxCodeCommand, SwissVatTaxCodeDto>
{
    private static readonly DateOnly DefaultStart = new(2024, 1, 1);

    /// <inheritdoc/>
    public Task<SwissVatTaxCodeDto> Handle(SaveSwissVatTaxCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SwissVatTaxCodeValues ForCreation(SaveSwissVatTaxCodeCommand command) => new(
        command.Name.Value!,
        command.Description.Value,
        command.RateType.Value!,
        command.ExemptionType.Value ?? "none",
        command.RatePercent.Value.GetValueOrDefault(),
        command.AfcBox.Value!,
        command.IsBezugsteuer.Value ?? false,
        command.IsInputTaxDeductible.Value ?? true,
        command.SssSectorCode.Value,
        command.EffectiveFrom.Value ?? DefaultStart,
        command.EffectiveTo.Value,
        command.IsActive.Value ?? true);

    private static SwissVatTaxCodeValues Merge(SwissVatTaxCodeValues current, SaveSwissVatTaxCodeCommand command) => current with
    {
        Name = command.Name.Or(current.Name) ?? current.Name,
        Description = command.Description.Or(current.Description),
        RateType = command.RateType.Or(current.RateType) ?? current.RateType,
        ExemptionType = command.ExemptionType.Or(current.ExemptionType) ?? current.ExemptionType,
        RatePercent = command.RatePercent.Or(current.RatePercent) ?? current.RatePercent,
        AfcBox = command.AfcBox.Or(current.AfcBox) ?? current.AfcBox,
        IsBezugsteuer = command.IsBezugsteuer.Or(current.IsBezugsteuer) ?? current.IsBezugsteuer,
        IsInputTaxDeductible = command.IsInputTaxDeductible.Or(current.IsInputTaxDeductible) ?? current.IsInputTaxDeductible,
        SssSectorCode = command.SssSectorCode.Or(current.SssSectorCode),
        EffectiveFrom = command.EffectiveFrom.Or(current.EffectiveFrom) ?? current.EffectiveFrom,
        EffectiveTo = command.EffectiveTo.Or(current.EffectiveTo),
        IsActive = command.IsActive.Or(current.IsActive) ?? current.IsActive,
    };

    private async Task<SwissVatTaxCodeDto> HandleCoreAsync(SaveSwissVatTaxCodeCommand command, CancellationToken cancellationToken)
    {
        SwissVatTaxCode code;
        if (command.Id is { } id)
        {
            code = await codes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.TaxCodeMissing();
            var merged = Merge(code.ToValues(), command);
            if (merged.EffectiveTo is { } end && end < merged.EffectiveFrom)
            {
                throw SwissVatRefusals.Refuse("effective_to", "The effective to field must be a date after or equal to effective from.");
            }

            code.Revise(merged);
            codes.Update(code);
        }
        else
        {
            var number = command.Code.Value!.Trim();
            if (await codes.AnyAsync(c => c.Code == number, cancellationToken).ConfigureAwait(false))
            {
                throw SwissVatRefusals.Refuse("code", "The code has already been taken.");
            }

            code = new SwissVatTaxCode(number);
            code.Revise(ForCreation(command));
            await codes.AddAsync(code, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatTaxCodeDto.From(code);
    }
}
