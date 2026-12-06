// <copyright file="CaptureLeadPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Leads;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/leads" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class CaptureLeadPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CaptureLeadCommand _command;

    private CaptureLeadPayload(JsonFieldReader reader, CaptureLeadCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CaptureLeadPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CaptureLeadCommand
        {
            LeadCode = reader.ReadString(body, "lead_code"),
            SourceChannel = reader.ReadString(body, "source_channel"),
            FullName = reader.ReadString(body, "full_name"),
            CompanyName = reader.ReadString(body, "company_name"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            Country = reader.ReadString(body, "country"),
            FiscalIdentifier = reader.ReadString(body, "fiscal_identifier"),
            DemographicScore = reader.ReadInt(body, "demographic_score"),
            BehavioralScore = reader.ReadInt(body, "behavioral_score"),
            FirmographicScore = reader.ReadInt(body, "firmographic_score"),
            LifecycleStage = reader.ReadString(body, "lifecycle_stage"),
            AssignedRepName = reader.ReadString(body, "assigned_rep_name"),
            AssignedTerritory = reader.ReadString(body, "assigned_territory"),
            UtmMetadata = reader.ReadStructure(body, "utm_metadata"),
        };
        return new CaptureLeadPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CaptureLeadCommand> EnsureTypesAsync(IValidator<CaptureLeadCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
