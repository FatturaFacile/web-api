// <copyright file="ConsolidationRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the request body and the query strings of the consolidation runs (Laravel "RunConsolidationRequest" and the "scheme_id" of the
/// reclassified statement). A value that is not a UUID is reported under its field; a missing one is reported by the validator.
/// </summary>
public static class ConsolidationRunPayload
{
    /// <summary>
    /// Reads the body of the creation of a run and validates it.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunConsolidationCommand> ReadRunAsync(Guid groupId, JsonElement body, IValidator<RunConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunConsolidationCommand(groupId) { FiscalPeriodId = reader.ReadGuid(body, "fiscal_period_id").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the query string of the list of the runs of a group ("fiscal_period_id", optional).
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListConsolidationRunsQuery ReadList(Guid groupId, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new ListConsolidationRunsQuery(groupId, reader.ReadGuid("fiscal_period_id"));
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the intercompany reconciliation ("fiscal_period_id").
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetIntercompanyReconciliationQuery ReadReconciliation(Guid groupId, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetIntercompanyReconciliationQuery(groupId) { FiscalPeriodId = reader.ReadGuid("fiscal_period_id") };
        reader.ThrowIfInvalid();
        return result;
    }

    /// <summary>
    /// Reads the query string of the reclassified statement of a run ("scheme_id").
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetConsolidatedReclassifiedQuery ReadReclassified(Guid runId, IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var result = new GetConsolidatedReclassifiedQuery(runId) { SchemeId = reader.ReadGuid("scheme_id") };
        reader.ThrowIfInvalid();
        return result;
    }
}
