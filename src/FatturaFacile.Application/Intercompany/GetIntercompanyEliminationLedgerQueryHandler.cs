// <copyright file="GetIntercompanyEliminationLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyEliminationLedgerQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="journal">The journal.</param>
public sealed class GetIntercompanyEliminationLedgerQueryHandler(IntercompanyRunAccess access, IntercompanyJournalReader journal)
    : IRequestHandler<GetIntercompanyEliminationLedgerQuery, IntercompanyEliminationLedgerDto>
{
    /// <inheritdoc />
    public Task<IntercompanyEliminationLedgerDto> Handle(GetIntercompanyEliminationLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyEliminationLedgerDto> HandleCoreAsync(GetIntercompanyEliminationLedgerQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await journal.ReadAsync(run, request.Type, request.EntityTenantId, cancellationToken).ConfigureAwait(false);
    }
}
