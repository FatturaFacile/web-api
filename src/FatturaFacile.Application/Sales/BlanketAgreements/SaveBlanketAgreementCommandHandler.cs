// <copyright file="SaveBlanketAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="SaveBlanketAgreementCommand"/> (Laravel "BlanketAgreementService::create" and "update"): a new agreement
/// is a draft numbered from the gapless series; only a draft can be updated, and sending the lines replaces them.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="registrar">The service that numbers and registers a new agreement.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveBlanketAgreementCommandHandler(
    IRepository<BlanketAgreement> agreements,
    BlanketAgreementLineStore lines,
    BlanketAgreementRegistrar registrar,
    BlanketAgreementAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveBlanketAgreementCommand, BlanketAgreementDto>
{
    /// <summary>
    /// The error key of the life cycle rules.
    /// </summary>
    public const string StatusField = "status";

    /// <inheritdoc/>
    public Task<BlanketAgreementDto> Handle(SaveBlanketAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyTerms(BlanketAgreement agreement, SaveBlanketAgreementCommand command)
    {
        agreement.SetTerms(
            command.CurrencyCode.Value ?? agreement.CurrencyCode,
            command.ExchangeRate.Value ?? agreement.ExchangeRate,
            command.PricingLockMode.Value ?? agreement.PricingLockMode,
            command.OverReleaseTolerancePercent.Value ?? agreement.OverReleaseTolerancePercent,
            command.PaymentTerms.Or(agreement.PaymentTerms),
            command.Incoterms.Or(agreement.Incoterms),
            command.Notes.Or(agreement.Notes));
    }

    private async Task<BlanketAgreementDto> HandleCoreAsync(SaveBlanketAgreementCommand command, CancellationToken cancellationToken)
    {
        BlanketAgreement agreement;
        if (command.Id is { } id)
        {
            agreement = await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(BlanketAgreement), id);
            await UpdateAsync(agreement, command, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            agreement = await registrar.RegisterAsync(
                command.ContactId.Value!.Value,
                command.AgreementType.Value!,
                command.ValidFrom.Value!.Value,
                command.ValidTo.Value!.Value,
                created => ApplyTerms(created, command),
                command.Lines.Value!,
                command.TotalCommittedAmount.Value,
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(agreement, cancellationToken).ConfigureAwait(false);
    }

    private async Task UpdateAsync(BlanketAgreement contract, SaveBlanketAgreementCommand command, CancellationToken cancellationToken)
    {
        if (!string.Equals(contract.Status, BlanketAgreementStatuses.Draft, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(StatusField, "Only a draft blanket agreement can be edited.");
        }

        ApplyTerms(contract, command);
        if (command.ValidFrom.Value is not null || command.ValidTo.Value is not null)
        {
            try
            {
                contract.ChangeValidity(command.ValidFrom.Value ?? contract.ValidFrom, command.ValidTo.Value ?? contract.ValidTo);
            }
            catch (ArgumentException)
            {
                throw RequestValidationException.ForField("valid_to", "The valid to field must be a date after or equal to valid from.");
            }
        }

        if (command.Lines.Value is { } inputs)
        {
            await lines.WriteAsync(contract, inputs, command.TotalCommittedAmount.Value, replace: true, cancellationToken).ConfigureAwait(false);
        }

        agreements.Update(contract);
    }
}
