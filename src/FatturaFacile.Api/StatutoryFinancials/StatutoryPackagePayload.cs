// <copyright file="StatutoryPackagePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Api.StatutoryFinancials;

/// <summary>Reads the bodies of the indicator and document requests.</summary>
public static class StatutoryPackagePayload
{
    /// <summary>Reads "what_if"; a missing or empty one simulates nothing.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator of the parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters.</returns>
    /// <exception cref="RequestValidationException">When a value has the wrong type.</exception>
    public static Task<WhatIf> WhatIfAsync(JsonElement body, IValidator<WhatIf> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        return ReadWhatIfAsync(body, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateStatutoryDocumentsCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateStatutoryDocumentsCommand> DocumentsAsync(
        Guid id,
        JsonElement body,
        IValidator<GenerateStatutoryDocumentsCommand> validator,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        return ReadDocumentsAsync(id, body, validator, cancellationToken);
    }

    private static async Task<GenerateStatutoryDocumentsCommand> ReadDocumentsAsync(
        Guid id,
        JsonElement body,
        IValidator<GenerateStatutoryDocumentsCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var meeting = reader.ReadStructure(body, "meeting").Value ?? default;
        var command = new GenerateStatutoryDocumentsCommand(
            id,
            reader.ReadStringList(body, "kinds").Value ?? [],
            new MeetingDetails
            {
                MeetingDate = reader.ReadString(meeting, "meeting_date", "meeting.meeting_date").Value,
                MeetingPlace = reader.ReadString(meeting, "meeting_place", "meeting.meeting_place").Value,
                Chair = reader.ReadString(meeting, "chair", "meeting.chair").Value,
                Secretary = reader.ReadString(meeting, "secretary", "meeting.secretary").Value,
                Attendees = reader.ReadStringList(meeting, "attendees").Value ?? [],
            });
        var checkedCommand = await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
        await validator.ValidateAndThrowAsync(checkedCommand, cancellationToken).ConfigureAwait(false);
        return checkedCommand;
    }

    private static async Task<WhatIf> ReadWhatIfAsync(JsonElement body, IValidator<WhatIf> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var structure = reader.ReadStructure(body, "what_if").Value ?? default;
        var whatIf = new WhatIf
        {
            EbitdaChangePercent = Number(reader, structure, "ebitda_change_percent"),
            RevenueChangePercent = Number(reader, structure, "revenue_change_percent"),
            DebtServiceChangePercent = Number(reader, structure, "debt_service_change_percent"),
            ExtraLiquidity = Number(reader, structure, "extra_liquidity"),
            ExpectedCashFlowSixMonths = Number(reader, structure, "expected_cash_flow_6m"),
            DebtServiceSixMonths = Number(reader, structure, "debt_service_6m"),
            OpeningLiquidity = Number(reader, structure, "opening_liquidity"),
        };
        _ = reader.ReadBoolean(body, "persist");
        if (reader.TypeErrors.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(reader.TypeErrors, StringComparer.Ordinal));
        }

        await validator.ValidateAndThrowAsync(whatIf, cancellationToken).ConfigureAwait(false);
        return whatIf;
    }

    private static decimal? Number(JsonFieldReader reader, JsonElement structure, string name) =>
        reader.ReadDecimal(structure, name, "what_if." + name).Value;
}
