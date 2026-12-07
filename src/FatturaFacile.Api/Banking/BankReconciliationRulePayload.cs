// <copyright file="BankReconciliationRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Banking;

/// <summary>
/// The fields of a reconciliation rule request body (create and update), read with partial-update semantics: a field that is not in
/// the body has no value.
/// </summary>
public sealed class BankReconciliationRulePayload
{
    private readonly JsonFieldReader _reader;
    private readonly Optional<string?> _name;
    private readonly Optional<int?> _priority;
    private readonly Optional<bool?> _isActive;
    private readonly Optional<string?> _direction;
    private readonly Optional<decimal?> _expectedAmount;
    private readonly Optional<decimal?> _amountTolerance;
    private readonly Optional<decimal?> _minAmount;
    private readonly Optional<decimal?> _maxAmount;
    private readonly Optional<string?> _referenceContains;
    private readonly Optional<string?> _descriptionContains;
    private readonly Optional<string?> _counterpartyIban;
    private readonly Optional<string?> _counterpartyNameContains;
    private readonly Optional<string?> _category;
    private readonly Optional<string?> _ledgerAccountCode;

    private BankReconciliationRulePayload(JsonFieldReader reader, JsonElement body)
    {
        _reader = reader;
        _name = reader.ReadString(body, "name");
        _priority = reader.ReadInt(body, "priority");
        _isActive = reader.ReadBoolean(body, "is_active");
        _direction = reader.ReadString(body, "direction");
        _expectedAmount = reader.ReadDecimal(body, "expected_amount");
        _amountTolerance = reader.ReadDecimal(body, "amount_tolerance");
        _minAmount = reader.ReadDecimal(body, "min_amount");
        _maxAmount = reader.ReadDecimal(body, "max_amount");
        _referenceContains = reader.ReadString(body, "reference_contains");
        _descriptionContains = reader.ReadString(body, "description_contains");
        _counterpartyIban = reader.ReadString(body, "counterparty_iban");
        _counterpartyNameContains = reader.ReadString(body, "counterparty_name_contains");
        _category = reader.ReadString(body, "category");
        _ledgerAccountCode = reader.ReadString(body, "ledger_account_code");
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for the EnsureCreateAsync and EnsureUpdateAsync methods.</returns>
    public static BankReconciliationRulePayload Parse(JsonElement body) => new(new JsonFieldReader(), body);

    /// <summary>
    /// Builds the creation command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateBankReconciliationRuleCommand> EnsureCreateAsync(IValidator<CreateBankReconciliationRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(
            new CreateBankReconciliationRuleCommand
            {
                Name = _name,
                Priority = _priority,
                IsActive = _isActive,
                Direction = _direction,
                ExpectedAmount = _expectedAmount,
                AmountTolerance = _amountTolerance,
                MinAmount = _minAmount,
                MaxAmount = _maxAmount,
                ReferenceContains = _referenceContains,
                DescriptionContains = _descriptionContains,
                CounterpartyIban = _counterpartyIban,
                CounterpartyNameContains = _counterpartyNameContains,
                Category = _category,
                LedgerAccountCode = _ledgerAccountCode,
            },
            validator,
            cancellationToken);

    /// <summary>
    /// Builds the update command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The rule to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateBankReconciliationRuleCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateBankReconciliationRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(
            new UpdateBankReconciliationRuleCommand(id)
            {
                Name = _name,
                Priority = _priority,
                IsActive = _isActive,
                Direction = _direction,
                ExpectedAmount = _expectedAmount,
                AmountTolerance = _amountTolerance,
                MinAmount = _minAmount,
                MaxAmount = _maxAmount,
                ReferenceContains = _referenceContains,
                DescriptionContains = _descriptionContains,
                CounterpartyIban = _counterpartyIban,
                CounterpartyNameContains = _counterpartyNameContains,
                Category = _category,
                LedgerAccountCode = _ledgerAccountCode,
            },
            validator,
            cancellationToken);
}
