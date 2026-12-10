// <copyright file="MobileReadPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.Application.Mobile.Receipts;
using FatturaFacile.Application.Mobile.Sync;
using FluentValidation;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// Reads the parameters of the read-only routes of the mobile app (documents, receipts, sync), reporting values of the wrong type
/// with the validation errors.
/// </summary>
public static class MobileReadPayload
{
    /// <summary>Reads the filters of the document drawer of the employee.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ListPayslipsQuery> ListPayslipsAsync(IQueryCollection query, IValidator<ListPayslipsQuery> validator, CancellationToken cancellationToken)
    {
        var body = MobileQueryBody.Read(query, "type", "year", "page", "per_page");
        var reader = new JsonFieldReader();
        var command = new ListPayslipsQuery(
            reader.ReadString(body, "type").Value,
            reader.ReadInt(body, "year").Value,
            reader.ReadInt(body, "page").Value ?? 1,
            reader.ReadInt(body, "per_page").Value ?? ListPayslipsQuery.DefaultPerPage);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the text of a receipt to parse.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ParseReceiptQuery> ParseReceiptAsync(JsonElement body, IValidator<ParseReceiptQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ParseReceiptQuery(reader.ReadString(body, "text").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the parameters of the delta sync of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="query">The query string.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GetSyncDeltaCommand> SyncDeltaAsync(string entity, IQueryCollection query, IValidator<GetSyncDeltaCommand> validator, CancellationToken cancellationToken)
    {
        var body = MobileQueryBody.Read(query, "updated_since", "cursor", "limit");
        var reader = new JsonFieldReader();
        var command = new GetSyncDeltaCommand(
            entity,
            reader.ReadDate(body, "updated_since").Value,
            reader.ReadString(body, "cursor").Value,
            reader.ReadInt(body, "limit").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
