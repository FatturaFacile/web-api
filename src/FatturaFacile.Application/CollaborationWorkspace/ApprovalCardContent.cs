// <copyright file="ApprovalCardContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The localised content of an approval card, independent of the platform.</summary>
public sealed record ApprovalCardContent
{
    /// <summary>Gets the delivery the buttons refer to.</summary>
    public required Guid DeliveryId { get; init; }

    /// <summary>Gets the heading.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the labelled facts of the document.</summary>
    public required IReadOnlyList<ApprovalCardFact> Facts { get; init; }

    /// <summary>Gets the address of the request in the web application.</summary>
    public required string Url { get; init; }

    /// <summary>Gets the outcome; null while the card can be actioned.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the caption of the comment input.</summary>
    public required string CommentLabel { get; init; }

    /// <summary>Gets the caption of the approve button.</summary>
    public required string ApproveLabel { get; init; }

    /// <summary>Gets the caption of the reject button.</summary>
    public required string RejectLabel { get; init; }

    /// <summary>Gets the caption of the link.</summary>
    public required string OpenLabel { get; init; }
}
