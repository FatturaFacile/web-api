// <copyright file="ChangeBlanketAgreementStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="ChangeBlanketAgreementStatusCommand"/> (Laravel "BlanketAgreementService::activate", "suspend" and "close"):
/// a move the life cycle does not allow is refused with an error on "status".
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeBlanketAgreementStatusCommandHandler(
    IRepository<BlanketAgreement> agreements,
    BlanketAgreementAssembler assembler,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeBlanketAgreementStatusCommand, BlanketAgreementDto>
{
    /// <inheritdoc/>
    public Task<BlanketAgreementDto> Handle(ChangeBlanketAgreementStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BlanketAgreementDto> HandleCoreAsync(ChangeBlanketAgreementStatusCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BlanketAgreement), command.Id);
        if (!agreement.CanMoveTo(command.Target))
        {
            throw RequestValidationException.ForField(SaveBlanketAgreementCommandHandler.StatusField, $"A blanket agreement cannot go from {agreement.Status} to {command.Target}.");
        }

        agreement.MoveTo(command.Target, clock.UtcNow);
        agreements.Update(agreement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}
