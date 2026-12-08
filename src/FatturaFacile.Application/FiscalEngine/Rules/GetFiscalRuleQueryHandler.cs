// <copyright file="GetFiscalRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Gets a shared rule or a rule of the company.
/// </summary>
/// <param name="rules">The rules.</param>
public sealed class GetFiscalRuleQueryHandler(IRepository<FiscalRule> rules) : IRequestHandler<GetFiscalRuleQuery, FiscalRuleDto>
{
    /// <inheritdoc/>
    public Task<FiscalRuleDto> Handle(GetFiscalRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<FiscalRuleDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalRule), id);
        return FiscalRuleDto.From(rule);
    }
}
