// <copyright file="ContractAuthoringPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Builds the API views of the contract authoring records.
/// </summary>
public static class ContractAuthoringPresenter
{
    /// <summary>The order of the audit events of one save: entries written together get the same time, so the life of the request breaks the tie.</summary>
    private static readonly string[] EventOrder =
    [
        ContractSignatureEvent.CreatedEvent,
        ContractSignatureEvent.SentEvent,
        ContractSignatureEvent.SignedEvent,
        ContractSignatureEvent.DeclinedEvent,
        ContractSignatureEvent.CompletedEvent,
        ContractSignatureEvent.CancelledEvent,
        ContractSignatureEvent.ExpiredEvent,
    ];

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

    /// <summary>Builds the view of a version of a contract text.</summary>
    /// <param name="version">The version.</param>
    /// <param name="openComments">The number of open review comments, or null when the view does not carry it.</param>
    /// <returns>The view.</returns>
    public static ContractDocumentVersionDto PresentVersion(ContractDocumentVersion version, int? openComments = null)
    {
        ArgumentNullException.ThrowIfNull(version);
        return new ContractDocumentVersionDto(
            version.Id,
            version.ContractKind,
            version.ContractId,
            version.VersionNo,
            version.Source,
            version.TemplateId,
            version.RoundId,
            version.AuthorId,
            version.Notes,
            version.BodyHash,
            version.Body,
            openComments,
            version.CreatedAt);
    }

    /// <summary>Builds the view of a signature request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="signers">The signers of the request.</param>
    /// <param name="events">The audit trail, or null when the view does not carry it.</param>
    /// <returns>The view.</returns>
    public static ContractSignatureRequestDto PresentSignatureRequest(ContractSignatureRequest request, IEnumerable<ContractSigner> signers, IEnumerable<ContractSignatureEvent>? events)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(signers);
        return new ContractSignatureRequestDto(
            request.Id,
            request.ContractKind,
            request.ContractId,
            request.DocumentVersionId,
            request.Provider,
            request.ProviderReference,
            request.Status,
            request.OrderMode,
            request.DocumentHash,
            request.ExpiresOn,
            request.SentAt,
            request.CompletedAt,
            [.. signers.OrderBy(s => s.Position).Select(s => new ContractSignerDto(s.Id, s.Name, s.Email, s.Position, s.Status, s.SignedAt, s.SignatureHash, s.DeclineReason))],
            events is null ? null : [.. events.OrderBy(e => e.CreatedAt).ThenBy(e => EventRank(e.Event)).ThenBy(e => e.Id).Select(PresentSignatureEvent)],
            request.CreatedAt);
    }

    /// <summary>Builds the view of a negotiation round.</summary>
    /// <param name="round">The round.</param>
    /// <returns>The view.</returns>
    public static ContractRoundDto PresentRound(ContractNegotiationRound round)
    {
        ArgumentNullException.ThrowIfNull(round);
        return new ContractRoundDto(round.Id, round.ContractKind, round.ContractId, round.RoundNo, round.Status, round.Outcome, round.Summary, round.OpenedBy, round.ClosedAt, round.CreatedAt);
    }

    private static int EventRank(string eventName)
    {
        var rank = Array.IndexOf(EventOrder, eventName);
        return rank < 0 ? EventOrder.Length : rank;
    }

    private static ContractSignatureEventDto PresentSignatureEvent(ContractSignatureEvent entry)
    {
        JsonElement? metadata = null;
        if (!string.IsNullOrWhiteSpace(entry.Metadata))
        {
            using var document = JsonDocument.Parse(entry.Metadata);
            metadata = document.RootElement.Clone();
        }

        return new ContractSignatureEventDto(entry.Id, entry.Event, entry.SignerId, entry.ActorId, metadata, entry.CreatedAt);
    }
}
