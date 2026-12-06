// <copyright file="AccountingTemplateRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The inputs the user gives to fill a template: the body of the preview (Laravel "PreviewAccountingTemplateRequest") and of the
/// posting (Laravel "InstantiateAccountingTemplateRequest") of a template.
/// </summary>
public sealed class AccountingTemplateRunPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Optional<decimal?> _amount;
    private readonly Optional<decimal?> _taxRate;
    private readonly Optional<IReadOnlyDictionary<string, string?>?> _accounts;
    private readonly Optional<Guid?> _costCenterId;
    private readonly Optional<DateOnly?> _postingDate;
    private readonly Optional<Guid?> _fiscalPeriodId;
    private readonly Optional<string?> _description;
    private readonly Optional<string?> _status;
    private readonly Optional<IReadOnlyList<string>?> _postToLedgers;

    private AccountingTemplateRunPayload(JsonElement body, bool forPosting)
    {
        _reader = new JsonFieldReader();
        _amount = _reader.ReadDecimal(body, "amount");
        _taxRate = _reader.ReadDecimal(body, "tax_rate");
        _accounts = _reader.ReadStringMap(body, "accounts");
        _costCenterId = _reader.ReadGuid(body, "cost_center_id");
        if (forPosting)
        {
            _postingDate = _reader.ReadDateOnly(body, "posting_date");
            _fiscalPeriodId = _reader.ReadGuid(body, "fiscal_period_id");
            _description = _reader.ReadString(body, "description");
            _status = _reader.ReadString(body, "status");
            _postToLedgers = _reader.ReadStringList(body, "post_to_ledgers");
        }
    }

    /// <summary>
    /// Reads the inputs of a preview.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="ToPreviewAsync"/>.</returns>
    public static AccountingTemplateRunPayload ForPreview(JsonElement body) => new(body, forPosting: false);

    /// <summary>
    /// Reads the inputs of a posting.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="ToPostAsync"/>.</returns>
    public static AccountingTemplateRunPayload ForPosting(JsonElement body) => new(body, forPosting: true);

    /// <summary>
    /// Builds the preview query and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<PreviewAccountingTemplateQuery> ToPreviewAsync(Guid id, IValidator<PreviewAccountingTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var query = new PreviewAccountingTemplateQuery(id)
        {
            Amount = _amount.Value,
            TaxRate = _taxRate.Value,
            Accounts = _accounts.Value,
            CostCenterId = _costCenterId.Value,
        };
        return _reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>
    /// Builds the posting command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="locale">The locale of the request.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<PostAccountingTemplateCommand> ToPostAsync(Guid id, string locale, IValidator<PostAccountingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = new PostAccountingTemplateCommand(id, locale)
        {
            Amount = _amount.Value,
            TaxRate = _taxRate.Value,
            Accounts = _accounts.Value,
            CostCenterId = _costCenterId.Value,
            PostingDate = _postingDate.Value,
            FiscalPeriodId = _fiscalPeriodId.Value,
            Description = _description.Value,
            Status = _status.Value,
            PostToLedgers = _postToLedgers.Value,
        };
        return _reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
