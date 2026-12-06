// <copyright file="CreateAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="CreateAlertCommand"/>; the audit interceptor records the creator ("created_by").
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="writer">The field writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateAlertCommandHandler(IRepository<Alert> alerts, AlertWriter writer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateAlertCommand, AlertDto>
{
    /// <inheritdoc/>
    public Task<AlertDto> Handle(CreateAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AlertDto> HandleCoreAsync(CreateAlertCommand command, CancellationToken cancellationToken)
    {
        var alert = new Alert(command.Title.Value!);
        await writer.ApplyAsync(alert, command, cancellationToken).ConfigureAwait(false);
        await alerts.AddAsync(alert, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AlertDto>(alert);
    }
}
