// <copyright file="SaveUsTaxNexusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="SaveUsTaxNexusCommand"/>: needs accounting access (Laravel policy "manageSettings"); a nexus cannot end
/// before it starts.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="nexuses">The nexus repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUsTaxNexusCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxNexus> nexuses, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUsTaxNexusCommand, UsTaxNexusDto>
{
    /// <inheritdoc/>
    public Task<UsTaxNexusDto> Handle(SaveUsTaxNexusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxNexusDto> HandleCoreAsync(SaveUsTaxNexusCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        UsTaxNexus nexus;
        if (command.Id is { } id)
        {
            nexus = await nexuses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.NexusMissing();
            var established = command.EstablishedOn.Or(nexus.EstablishedOn) ?? nexus.EstablishedOn;
            var ended = command.EndedOn.Or(nexus.EndedOn);
            if (ended is { } end && end < established)
            {
                throw UsTaxErrors.EndBeforeStart("ended_on", "established_on");
            }

            nexus.Revise(
                command.NexusType.Or(nexus.NexusType) ?? nexus.NexusType,
                established,
                ended,
                command.RegistrationNumber.Or(nexus.RegistrationNumber),
                command.SalesThreshold.Or(nexus.SalesThreshold),
                command.TransactionsThreshold.Or(nexus.TransactionsThreshold));
            nexuses.Update(nexus);
        }
        else
        {
            nexus = new UsTaxNexus(command.State.Value!, command.NexusType.Value!, command.EstablishedOn.Value.GetValueOrDefault());
            nexus.Revise(command.NexusType.Value!, command.EstablishedOn.Value.GetValueOrDefault(), command.EndedOn.Value, command.RegistrationNumber.Value, command.SalesThreshold.Value, command.TransactionsThreshold.Value);
            await nexuses.AddAsync(nexus, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return UsTaxNexusDto.From(nexus);
    }
}
