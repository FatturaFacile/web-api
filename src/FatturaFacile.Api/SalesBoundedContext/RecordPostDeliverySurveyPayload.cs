// <copyright file="RecordPostDeliverySurveyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Surveys;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/surveys" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class RecordPostDeliverySurveyPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RecordPostDeliverySurveyCommand _command;

    private RecordPostDeliverySurveyPayload(JsonFieldReader reader, RecordPostDeliverySurveyCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static RecordPostDeliverySurveyPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new RecordPostDeliverySurveyCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            DdtInvoiceId = reader.ReadGuid(body, "ddt_invoice_id"),
            SurveyCode = reader.ReadString(body, "survey_code"),
            TriggerEvent = reader.ReadString(body, "trigger_event"),
            NpsScore = reader.ReadInt(body, "nps_score"),
            CsatScore = reader.ReadInt(body, "csat_score"),
            CesScore = reader.ReadInt(body, "ces_score"),
            RecoveryActionOwner = reader.ReadString(body, "recovery_action_owner"),
            Iso9001ClauseRef = reader.ReadString(body, "iso9001_clause_ref"),
            VerbatimFeedback = reader.ReadString(body, "verbatim_feedback"),
        };
        return new RecordPostDeliverySurveyPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordPostDeliverySurveyCommand> EnsureTypesAsync(IValidator<RecordPostDeliverySurveyCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
