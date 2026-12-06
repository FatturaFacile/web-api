// <copyright file="RenewBlanketAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="RenewBlanketAgreementCommand"/> (Laravel "BlanketAgreementService::renew"): the renewal copies the terms,
/// the lines and the contract prices of the agreement into a new draft linked to it; the old agreement is not changed.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="registrar">The service that numbers and registers a new agreement.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewBlanketAgreementCommandHandler(
    IRepository<BlanketAgreement> agreements,
    BlanketAgreementLineStore lines,
    BlanketAgreementRegistrar registrar,
    BlanketAgreementAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RenewBlanketAgreementCommand, BlanketAgreementDto>
{
    /// <inheritdoc/>
    public Task<BlanketAgreementDto> Handle(RenewBlanketAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BlanketAgreementLineInput ToInput(BlanketAgreementLine line) => new(
        line.ProductId,
        line.Description,
        line.UnitOfMeasure,
        line.TargetQuantity,
        line.UnitPrice,
        line.DiscountPercent,
        line.TaxRate,
        line.TargetAmount,
        line.DeliverySchedule);

    private async Task<BlanketAgreementDto> HandleCoreAsync(RenewBlanketAgreementCommand command, CancellationToken cancellationToken)
    {
        var source = await agreements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BlanketAgreement), command.Id);
        var stored = await lines.ListAsync(source.Id, cancellationToken).ConfigureAwait(false);
        var length = source.ValidTo.DayNumber - source.ValidFrom.DayNumber;
        var validFrom = command.ValidFrom.Value ?? source.ValidTo.AddDays(1);
        var validTo = command.ValidTo.Value ?? validFrom.AddDays(length);
        if (validTo < validFrom)
        {
            throw RequestValidationException.ForField("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        var valueBased = string.Equals(source.AgreementType, BlanketAgreementTypes.ValueBased, StringComparison.Ordinal);
        var renewal = await registrar.RegisterAsync(
            source.ContactId,
            source.AgreementType,
            validFrom,
            validTo,
            created =>
            {
                created.SetTerms(source.CurrencyCode, source.ExchangeRate, source.PricingLockMode, source.OverReleaseTolerancePercent, source.PaymentTerms, source.Incoterms, source.Notes);
                created.LinkRenewal(source.Id);
            },
            [.. stored.Select(ToInput)],
            valueBased ? source.TotalCommittedAmount : null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(renewal, cancellationToken).ConfigureAwait(false);
    }
}
