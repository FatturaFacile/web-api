// <copyright file="ContractAuthoringPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ContractAuthoring.Clauses;
using FluentValidation;

namespace FatturaFacile.Api.ContractAuthoring;

/// <summary>
/// Reads the JSON bodies of the contract authoring forms that change only the fields that are sent, reporting values of the
/// wrong type with the validation errors.
/// </summary>
public static class ContractAuthoringPayload
{
    /// <summary>Reads the change of a clause.</summary>
    /// <param name="id">The clause.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateContractClauseCommand> UpdateClauseAsync(Guid id, JsonElement body, IValidator<UpdateContractClauseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateContractClauseCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            Category = reader.ReadString(body, "category"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
