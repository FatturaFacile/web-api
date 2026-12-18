// <copyright file="UpdateOvertimeRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="UpdateOvertimeRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="writer">The rule writer.</param>
public sealed class UpdateOvertimeRuleCommandHandler(IRepository<OvertimeRule> rules, OvertimeRuleWriter writer) : IRequestHandler<UpdateOvertimeRuleCommand, OvertimeRuleDto>
{
    /// <inheritdoc/>
    public Task<OvertimeRuleDto> Handle(UpdateOvertimeRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OvertimeRuleDto> HandleCoreAsync(UpdateOvertimeRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TimeRulesErrors.OvertimeRuleNotFound();
        return await writer.SaveAsync(rule, request, creating: false, cancellationToken).ConfigureAwait(false);
    }
}
