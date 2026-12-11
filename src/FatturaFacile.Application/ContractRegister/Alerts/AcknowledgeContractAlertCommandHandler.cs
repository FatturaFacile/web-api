// <copyright file="AcknowledgeContractAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Alerts;

/// <summary>
/// Handles <see cref="AcknowledgeContractAlertCommand"/>.
/// </summary>
/// <param name="alerts">The alerts.</param>
/// <param name="book">The contract register book.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcknowledgeContractAlertCommandHandler(
    IRepository<ContractAlert> alerts,
    ContractRegisterBook book,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<AcknowledgeContractAlertCommand, ContractAlertDto>
{
    /// <inheritdoc/>
    public Task<ContractAlertDto> Handle(AcknowledgeContractAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractAlertDto> HandleCoreAsync(AcknowledgeContractAlertCommand command, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ContractRegisterErrors.AlertNotFound();
        alert.Acknowledge(currentUser.UserId, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        alerts.Update(alert);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var labels = await book.LabelsAsync([alert], cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentAlert(alert, labels);
    }
}
