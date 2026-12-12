// <copyright file="CalculateStampDutyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Handles <see cref="CalculateStampDutyQuery"/>.</summary>
/// <param name="stamps">The stamp rules.</param>
/// <param name="clock">The clock.</param>
public sealed class CalculateStampDutyQueryHandler(StampRuleResolver stamps, IDateTimeProvider clock) : IRequestHandler<CalculateStampDutyQuery, StampAssessment>
{
    /// <inheritdoc/>
    public Task<StampAssessment> Handle(CalculateStampDutyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return stamps.AssessAsync(
            request.EffectType.Value!,
            request.Amount.Value!.Value,
            request.StampDutyDeclared.Value,
            request.IssueDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
            request.Country.Value,
            cancellationToken);
    }
}
