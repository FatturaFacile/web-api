// <copyright file="CmmsReorderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Cmms.Reorders;
using FluentValidation;

namespace FatturaFacile.Api.Cmms;

/// <summary>Reads the bodies of the reorder requests.</summary>
public static class CmmsReorderPayload
{
    /// <summary>Reads the body of a new request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CreateCmmsReorderCommand Create(JsonElement body, IValidator<CreateCmmsReorderCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCmmsReorderCommand
        {
            SparePartId = reader.ReadGuid(body, "spare_part_id").Value,
            Quantity = reader.ReadDecimal(body, "quantity").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of an approval.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ApproveCmmsReorderCommand Approve(Guid id, JsonElement? body, IValidator<ApproveCmmsReorderCommand> validator)
    {
        var reader = new JsonFieldReader();
        var convert = body is { ValueKind: JsonValueKind.Object } value ? reader.ReadBoolean(value, "convert").Value : null;
        return reader.EnsureTypes(new ApproveCmmsReorderCommand(id, convert ?? true), validator);
    }

    /// <summary>Reads the body of a refusal.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static RejectCmmsReorderCommand Reject(Guid id, JsonElement? body, IValidator<RejectCmmsReorderCommand> validator)
    {
        var reader = new JsonFieldReader();
        var reason = body is { ValueKind: JsonValueKind.Object } value ? reader.ReadString(value, "reason").Value : null;
        return reader.EnsureTypes(new RejectCmmsReorderCommand(id, reason), validator);
    }
}
