// <copyright file="CreateOvertimeRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="CreateOvertimeRuleCommand"/>.</summary>
/// <param name="writer">The rule writer.</param>
public sealed class CreateOvertimeRuleCommandHandler(OvertimeRuleWriter writer) : IRequestHandler<CreateOvertimeRuleCommand, OvertimeRuleDto>
{
    /// <inheritdoc/>
    public Task<OvertimeRuleDto> Handle(CreateOvertimeRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(new OvertimeRule(), request, creating: true, cancellationToken);
    }
}
