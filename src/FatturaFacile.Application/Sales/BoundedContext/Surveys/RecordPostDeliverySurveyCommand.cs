// <copyright file="RecordPostDeliverySurveyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Surveys;

/// <summary>
/// Records an NPS, CSAT and CES survey ("POST /api/v1/sales-bounded-context/surveys").
/// </summary>
public sealed record RecordPostDeliverySurveyCommand : ICommand<SbcPostDeliverySurveyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the DDT invoice identifier.
    /// </summary>
    public Optional<Guid?> DdtInvoiceId { get; init; }

    /// <summary>
    /// Gets the survey code.
    /// </summary>
    public Optional<string?> SurveyCode { get; init; }

    /// <summary>
    /// Gets the trigger event.
    /// </summary>
    public Optional<string?> TriggerEvent { get; init; }

    /// <summary>
    /// Gets the NPS score (required).
    /// </summary>
    public Optional<int?> NpsScore { get; init; }

    /// <summary>
    /// Gets the CSAT score (required).
    /// </summary>
    public Optional<int?> CsatScore { get; init; }

    /// <summary>
    /// Gets the CES score.
    /// </summary>
    public Optional<int?> CesScore { get; init; }

    /// <summary>
    /// Gets the recovery action owner.
    /// </summary>
    public Optional<string?> RecoveryActionOwner { get; init; }

    /// <summary>
    /// Gets the ISO 9001 clause ref.
    /// </summary>
    public Optional<string?> Iso9001ClauseRef { get; init; }

    /// <summary>
    /// Gets the verbatim feedback.
    /// </summary>
    public Optional<string?> VerbatimFeedback { get; init; }
}
