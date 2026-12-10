// <copyright file="AttachClmLinkedRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Handles <see cref="AttachClmLinkedRecordCommand"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="links">The linked records.</param>
/// <param name="resolver">The linked record resolver.</param>
/// <param name="consumed">The consumed value calculator.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachClmLinkedRecordCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmLinkedRecord> links,
    IClmLinkedRecordResolver resolver,
    ClmConsumedValue consumed,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<AttachClmLinkedRecordCommand, ClmLinkedRecordDto>
{
    /// <inheritdoc/>
    public Task<ClmLinkedRecordDto> Handle(AttachClmLinkedRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmLinkedRecordDto> HandleCoreAsync(AttachClmLinkedRecordCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var module = command.ModuleCode!;
        var entityId = command.LinkedEntityId!.Value;
        var snapshot = await resolver.ResolveAsync(module, entityId, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.LinkedRecordUnknown();
        var existing = (await links.ListAsync(l => l.ContractId == contract.Id && l.ModuleCode == module && l.LinkedEntityId == entityId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var link = existing ?? new ClmLinkedRecord(contract.Id, module, entityId);
        link.Refresh(snapshot, command.SyncIndexation ?? true, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        if (existing is null)
        {
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            links.Update(link);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await consumed.RefreshAsync(contract, cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentLink(link);
    }
}
