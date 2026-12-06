// <copyright file="AccountingTemplatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of an accounting template request body: the body of the creation and of the change of a template (Laravel
/// "StoreAccountingTemplateRequest").
/// </summary>
public sealed class AccountingTemplatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveAccountingTemplateCommand _template;

    private AccountingTemplatePayload(JsonFieldReader reader, SaveAccountingTemplateCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="locale">The locale of the request.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static AccountingTemplatePayload Parse(JsonElement body, string locale)
    {
        var reader = new JsonFieldReader();
        var template = new SaveAccountingTemplateCommand(locale)
        {
            Code = reader.ReadString(body, "code"),
            Category = reader.ReadString(body, "category"),
            JournalType = reader.ReadString(body, "journal_type"),
            LedgerType = reader.ReadString(body, "ledger_type"),
            Names = reader.ReadStringMap(body, "names"),
            Descriptions = reader.ReadStringMap(body, "descriptions"),
            Parameters = reader.ReadArray(body, "parameters").Select((item, index) => ReadParameter(reader, item, index)),
            Lines = reader.ReadArray(body, "lines").Select((item, index) => ReadLine(reader, item, index)),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new AccountingTemplatePayload(reader, template);
    }

    /// <summary>
    /// Builds the save command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The template to change, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveAccountingTemplateCommand> EnsureTypesAsync(Guid? id, IValidator<SaveAccountingTemplateCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);

    private static AccountingTemplateParameterInput ReadParameter(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = "parameters." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
        return new AccountingTemplateParameterInput(
            reader.ReadString(item, "key", prefix + "key").Value,
            reader.ReadString(item, "type", prefix + "type").Value);
    }

    private static AccountingTemplateLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = "lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
        return new AccountingTemplateLineInput(
            reader.ReadString(item, "account", prefix + "account").Value,
            reader.ReadString(item, "side", prefix + "side").Value,
            reader.ReadString(item, "amount", prefix + "amount").Value,
            reader.ReadString(item, "description", prefix + "description").Value);
    }
}
