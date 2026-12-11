// <copyright file="ContractRegisterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ContractRegister.Obligations;
using FluentValidation;

namespace FatturaFacile.Api.ContractRegister;

/// <summary>
/// Reads the JSON bodies of the contract register forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class ContractRegisterPayload
{
    /// <summary>Reads a new obligation or milestone.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateContractObligationCommand> CreateObligationAsync(string kind, Guid contractId, JsonElement body, IValidator<CreateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new CreateContractObligationCommand(kind, contractId));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an obligation or milestone.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateContractObligationCommand> UpdateObligationAsync(Guid id, JsonElement body, IValidator<UpdateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new UpdateContractObligationCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ContractObligationFields =>
        command with
        {
            Type = reader.ReadString(body, "type"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            ResponsibleParty = reader.ReadString(body, "responsible_party"),
            OwnerUserId = reader.ReadGuid(body, "owner_user_id"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            RemindDaysBefore = reader.ReadInt(body, "remind_days_before"),
        };
}
