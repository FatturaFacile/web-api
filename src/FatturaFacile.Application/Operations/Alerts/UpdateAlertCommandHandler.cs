// <copyright file="UpdateAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="UpdateAlertCommand"/>.
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="writer">The field writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateAlertCommandHandler(IRepository<Alert> alerts, AlertWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAlertCommand, AlertDto>
{
    /// <inheritdoc/>
    public Task<AlertDto> Handle(UpdateAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AlertDto> HandleCoreAsync(UpdateAlertCommand command, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Alert), command.Id);
        await writer.ApplyAsync(alert, command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AlertDto>(alert);
    }
}
