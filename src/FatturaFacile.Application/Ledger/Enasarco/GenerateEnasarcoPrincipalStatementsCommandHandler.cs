// <copyright file="GenerateEnasarcoPrincipalStatementsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Handles <see cref="GenerateEnasarcoPrincipalStatementsCommand"/>: needs accounting access (Laravel policy "calculate").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The statement service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateEnasarcoPrincipalStatementsCommandHandler(LedgerAccountingAccess access, EnasarcoPrincipalStatementService service, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateEnasarcoPrincipalStatementsCommand, IReadOnlyList<EnasarcoPrincipalStatementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EnasarcoPrincipalStatementDto>> Handle(GenerateEnasarcoPrincipalStatementsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EnasarcoPrincipalStatementDto>> HandleCoreAsync(GenerateEnasarcoPrincipalStatementsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var statements = await service.GenerateAsync(request.Year.GetValueOrDefault(), request.Quarter.GetValueOrDefault(), request.AgentType!, request.AgentTypes ?? [], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. statements.OrderBy(s => s.AgentType, StringComparer.Ordinal).ThenBy(s => s.ContactId).Select(EnasarcoPrincipalStatementDto.From)];
    }
}
