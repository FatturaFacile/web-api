// <copyright file="ClmPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Clm.ClauseTemplates;
using FatturaFacile.Application.Clm.Contracts;
using FatturaFacile.Application.Clm.Obligations;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Clm;

/// <summary>
/// Reads the JSON bodies of the CLM clause templates and contracts, reporting values of the wrong type with the validation
/// errors.
/// </summary>
public static class ClmPayload
{
    /// <summary>Reads a new clause template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateClmClauseTemplateCommand> CreateTemplateAsync(JsonElement body, IValidator<CreateClmClauseTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithTemplateFields(reader, body, new CreateClmClauseTemplateCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a clause template.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateClmClauseTemplateCommand> UpdateTemplateAsync(Guid id, JsonElement body, IValidator<UpdateClmClauseTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithTemplateFields(reader, body, new UpdateClmClauseTemplateCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new contract.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DraftClmContractCommand> DraftAsync(JsonElement body, IValidator<DraftClmContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithContractFields(reader, body, new DraftClmContractCommand()) with
        {
            ContractNumber = reader.ReadString(body, "contract_number"),
            ClauseTemplateIds = reader.ReadStringList(body, "clause_template_ids"),
            CustomClauses = ReadClauses(reader, body, "custom_clauses"),
            Metadata = ReadMetadata(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateClmContractCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateClmContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithContractFields(reader, body, new UpdateClmContractCommand(id)) with
        {
            Status = reader.ReadString(body, "status"),
            ChangeSummary = reader.ReadString(body, "change_summary"),
            Clauses = ReadClauses(reader, body, "clauses"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new obligation.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateClmObligationCommand> CreateObligationAsync(Guid contractId, JsonElement body, IValidator<CreateClmObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithObligationFields(reader, body, new CreateClmObligationCommand(contractId));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an obligation.</summary>
    /// <param name="id">The obligation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateClmObligationCommand> UpdateObligationAsync(Guid id, JsonElement body, IValidator<UpdateClmObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithObligationFields(reader, body, new UpdateClmObligationCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithObligationFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ClmObligationFields =>
        command with
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            ObligationType = reader.ReadString(body, "obligation_type"),
            OwnerUserId = reader.ReadGuid(body, "owner_user_id"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            RecurrenceRule = reader.ReadString(body, "recurrence_rule"),
            Status = reader.ReadString(body, "status"),
        };

    private static T WithTemplateFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ClmClauseTemplateFields =>
        command with
        {
            Code = reader.ReadString(body, "code"),
            Category = reader.ReadString(body, "category"),
            Title = reader.ReadString(body, "title"),
            TitleTranslations = reader.ReadStringMap(body, "title_translations"),
            Body = reader.ReadString(body, "body"),
            BodyTranslations = reader.ReadStringMap(body, "body_translations"),
            IsOnerousArt1341 = reader.ReadBoolean(body, "is_onerous_art_1341"),
            GoverningLaw = reader.ReadString(body, "governing_law"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SortOrder = reader.ReadInt(body, "sort_order"),
        };

    private static T WithContractFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ClmContractFields =>
        command with
        {
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            CounterpartyType = reader.ReadString(body, "counterparty_type"),
            CounterpartyId = reader.ReadGuid(body, "counterparty_id"),
            CounterpartyName = reader.ReadString(body, "counterparty_name"),
            Category = reader.ReadString(body, "category"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            InitialEndDate = reader.ReadDateOnly(body, "initial_end_date"),
            RenewalType = reader.ReadString(body, "renewal_type"),
            RenewalTermMonths = reader.ReadInt(body, "renewal_term_months"),
            TerminationNoticeDays = reader.ReadInt(body, "termination_notice_days"),
            TotalContractValue = reader.ReadDecimal(body, "total_contract_value"),
            Currency = reader.ReadString(body, "currency"),
            IndexationRule = reader.ReadString(body, "indexation_rule"),
            IndexationPercentage = reader.ReadDecimal(body, "indexation_percentage"),
            NextIndexationDate = reader.ReadDateOnly(body, "next_indexation_date"),
            GoverningLaw = reader.ReadString(body, "governing_law"),
            OwnerUserId = reader.ReadGuid(body, "owner_user_id"),
            RequiresDoubleSignatureArt1341 = reader.ReadBoolean(body, "requires_double_signature_art_1341"),
        };

    private static Optional<string?> ReadMetadata(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "metadata");
        return !raw.HasValue ? default : new Optional<string?>(raw.Value?.GetRawText());
    }

    private static Optional<IReadOnlyList<ClmClauseInput>?> ReadClauses(JsonFieldReader reader, JsonElement body, string field)
    {
        var raw = reader.ReadArray(body, field);
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { } items)
        {
            return new Optional<IReadOnlyList<ClmClauseInput>?>(value: null);
        }

        var clauses = new List<ClmClauseInput>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            var key = field + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var item = items[index];
            clauses.Add(new ClmClauseInput(
                reader.ReadGuid(item, "clause_template_id", key + "clause_template_id"),
                reader.ReadString(item, "clause_code", key + "clause_code"),
                reader.ReadString(item, "category", key + "category"),
                reader.ReadString(item, "title", key + "title"),
                reader.ReadString(item, "body", key + "body"),
                reader.ReadBoolean(item, "is_onerous_art_1341", key + "is_onerous_art_1341"),
                reader.ReadBoolean(item, "is_custom_override", key + "is_custom_override")));
        }

        return new Optional<IReadOnlyList<ClmClauseInput>?>(clauses);
    }
}
