// <copyright file="GetAlertQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="GetAlertQuery"/>.
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAlertQueryHandler(IRepository<Alert> alerts, IMapper mapper) : IRequestHandler<GetAlertQuery, AlertDto>
{
    /// <inheritdoc/>
    public Task<AlertDto> Handle(GetAlertQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<AlertDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Alert), id);
        return mapper.Map<AlertDto>(alert);
    }
}
