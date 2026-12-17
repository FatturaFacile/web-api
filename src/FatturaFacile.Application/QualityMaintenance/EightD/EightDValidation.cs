// <copyright file="EightDValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The rules shared by the 8D commands.</summary>
/// <param name="references">The references of the quality module.</param>
public sealed class EightDValidation(NonconformityReferences references)
{
    /// <summary>The most non-conformities of a report.</summary>
    public const int MaxNcrs = 50;

    /// <summary>Checks the header.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The header.</param>
    /// <param name="title">Whether the title is required.</param>
    public static void CheckHeader(ICollection<ValidationFailure> failures, EightDHeaderFields body, Presence title)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "title", body.Title, title, 250);
        ContractRules.OneOf(failures, "kind", body.Kind, Presence.Optional, QmcVocabulary.EightDKinds);
    }

    /// <summary>Checks that a user is a member of the tenant.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task CheckMemberAsync(ICollection<ValidationFailure> failures, string field, Guid? userId, CancellationToken cancellationToken) =>
        references.CheckMemberAsync(failures, field, userId, cancellationToken);
}
