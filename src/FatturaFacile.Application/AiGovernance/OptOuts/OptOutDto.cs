// <copyright file="OptOutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// An objection to the AI processing (Laravel "OptOutResource").
/// </summary>
/// <param name="Id">The objection.</param>
/// <param name="SubjectType">The kind of the subject: user, customer, supplier or employee.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Reason">Why the subject objects.</param>
/// <param name="OptedOutBy">Who registered the objection.</param>
/// <param name="OptedOutAt">When the objection started.</param>
/// <param name="RevokedAt">When the objection was withdrawn.</param>
/// <param name="IsActive">Whether the objection is in force.</param>
public sealed record OptOutDto(
    Guid Id,
    string SubjectType,
    Guid SubjectId,
    string? Reason,
    Guid? OptedOutBy,
    DateTime OptedOutAt,
    DateTime? RevokedAt,
    bool IsActive)
{
    /// <summary>Builds the answer from an objection.</summary>
    /// <param name="optOut">The objection.</param>
    /// <returns>The answer.</returns>
    public static OptOutDto From(AiOptOut optOut)
    {
        ArgumentNullException.ThrowIfNull(optOut);
        return new OptOutDto(optOut.Id, optOut.SubjectType, optOut.SubjectId, optOut.Reason, optOut.OptedOutBy, optOut.OptedOutAt, optOut.RevokedAt, optOut.IsActive);
    }
}
