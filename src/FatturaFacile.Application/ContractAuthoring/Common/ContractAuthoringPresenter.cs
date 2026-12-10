// <copyright file="ContractAuthoringPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Builds the API views of the contract authoring records.
/// </summary>
public static class ContractAuthoringPresenter
{
    /// <summary>Builds a clause view without versions and fallbacks (the list).</summary>
    /// <param name="clause">The clause.</param>
    /// <returns>The view.</returns>
    public static ContractClauseDto PresentClause(ContractClause clause)
    {
        ArgumentNullException.ThrowIfNull(clause);
        return new ContractClauseDto(clause.Id, clause.Code, clause.Title, clause.Category, clause.Status, clause.CurrentVersionNo, CurrentBody: null, Versions: null, Fallbacks: null, clause.CreatedAt, clause.UpdatedAt);
    }

    /// <summary>Builds a clause view with its versions and fallbacks (the detail).</summary>
    /// <param name="clause">The clause.</param>
    /// <param name="versions">The versions of the clause.</param>
    /// <param name="fallbacks">The fallbacks of the clause.</param>
    /// <returns>The view.</returns>
    public static ContractClauseDto PresentClauseDetail(ContractClause clause, IEnumerable<ContractClauseVersion> versions, IEnumerable<ContractClauseFallback> fallbacks)
    {
        ArgumentNullException.ThrowIfNull(clause);
        ArgumentNullException.ThrowIfNull(versions);
        ArgumentNullException.ThrowIfNull(fallbacks);
        var ordered = versions.OrderBy(v => v.VersionNo).ToList();
        var current = ordered.FirstOrDefault(v => v.VersionNo == clause.CurrentVersionNo)?.Body;
        return new ContractClauseDto(
            clause.Id,
            clause.Code,
            clause.Title,
            clause.Category,
            clause.Status,
            clause.CurrentVersionNo,
            current,
            [.. ordered.Select(v => new ContractClauseVersionDto(v.Id, v.VersionNo, v.Body, v.ChangeNote, v.CreatedBy, v.CreatedAt))],
            [.. fallbacks.OrderBy(f => f.Rank).Select(f => new ContractClauseFallbackDto(f.Id, f.Rank, f.Title, f.Body, f.RequiresApproval))],
            clause.CreatedAt,
            clause.UpdatedAt);
    }

    /// <summary>Builds the view of a review comment.</summary>
    /// <param name="comment">The comment.</param>
    /// <returns>The view.</returns>
    public static ContractCommentDto PresentComment(ContractComment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);
        return new ContractCommentDto(comment.Id, comment.DocumentVersionId, comment.AuthorId, comment.LineNumber, comment.Body, comment.Status, comment.ResolvedBy, comment.ResolvedAt, comment.CreatedAt);
    }

    /// <summary>Builds the view of a negotiation round.</summary>
    /// <param name="round">The round.</param>
    /// <returns>The view.</returns>
    public static ContractRoundDto PresentRound(ContractNegotiationRound round)
    {
        ArgumentNullException.ThrowIfNull(round);
        return new ContractRoundDto(round.Id, round.ContractKind, round.ContractId, round.RoundNo, round.Status, round.Outcome, round.Summary, round.OpenedBy, round.ClosedAt, round.CreatedAt);
    }
}
