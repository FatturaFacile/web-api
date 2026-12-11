// <copyright file="ContractAuthoringPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.ContractAuthoring.Templates;
using FatturaFacile.Application.Messaging;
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

    /// <summary>Reads the form of a contract template: a creation (no identifier) or the change of the fields that are sent.</summary>
    /// <param name="id">The template to change, or null to create one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveContractTemplateCommand> SaveTemplateAsync(Guid? id, JsonElement body, IValidator<SaveContractTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveContractTemplateCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            ContractKind = reader.ReadString(body, "contract_kind"),
            Status = reader.ReadString(body, "status"),
            Variables = Variables(reader, body),
            Clauses = Clauses(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<ContractTemplateVariableInput>?> Variables(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "variables").Select((item, index) => new ContractTemplateVariableInput(
            reader.ReadString(item, "key", Path("variables", index, "key")).Value,
            reader.ReadString(item, "label", Path("variables", index, "label")).Value,
            reader.ReadBoolean(item, "required", Path("variables", index, "required")).Value,
            reader.ReadString(item, "default", Path("variables", index, "default")).Value));

    private static Optional<IReadOnlyList<ContractTemplateClauseInput>?> Clauses(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "clauses").Select((item, index) => new ContractTemplateClauseInput(
            reader.ReadGuid(item, "clause_id", Path("clauses", index, "clause_id")).Value,
            reader.ReadBoolean(item, "is_optional", Path("clauses", index, "is_optional")).Value));

    private static string Path(string list, int index, string field) =>
        string.Create(CultureInfo.InvariantCulture, $"{list}.{index}.{field}");
}
