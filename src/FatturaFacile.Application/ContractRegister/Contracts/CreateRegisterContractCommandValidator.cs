// <copyright file="CreateRegisterContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates <see cref="CreateRegisterContractCommand"/>.
/// </summary>
public sealed class CreateRegisterContractCommandValidator : RegisterContractTermsValidator<CreateRegisterContractCommand>
{
    private const int NumberMaxLength = 60;

    private const int TitleMaxLength = 180;

    private const int CurrencyLength = 3;

    private const int ValueDecimals = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRegisterContractCommandValidator"/> class.
    /// </summary>
    /// <param name="suppliers">The suppliers.</param>
    /// <param name="contracts">The supplier contracts.</param>
    public CreateRegisterContractCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts)
        : base(Presence.Optional)
    {
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(contracts);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "kind", command.Kind, Presence.Required, ContractKinds.All);
            _ = ContractRules.Filled(failures, "counterparty_id", command.CounterpartyId, Presence.Required);
            ContractRules.Text(failures, "contract_number", command.ContractNumber, Presence.Required, NumberMaxLength);
            ContractRules.Text(failures, "title", command.Title, Presence.Required, TitleMaxLength);
            _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
            var supplier = string.Equals(command.Kind.Value, ContractKinds.Supplier, StringComparison.Ordinal);
            _ = ContractRules.Filled(failures, "end_date", command.EndDate, supplier ? Presence.Required : Presence.Optional);
            if (command.StartDate.Value is { } start && command.EndDate.Value is { } end && end < start)
            {
                ContractRules.Add(failures, "end_date", "The end date field must be a date after or equal to start date.");
            }

            ContractRules.Amount(failures, "contract_value", command.ContractValue, Presence.Optional, min: 0m, max: null);
            if (command.ContractValue.Value is { } value && decimal.Round(value, ValueDecimals, MidpointRounding.ToEven) != value)
            {
                ContractRules.Add(failures, "contract_value", "The contract value field must have 0 to 2 decimal places.");
            }

            if (command.Currency.Value is { } currency && currency.Length != CurrencyLength)
            {
                ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
            }

            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, [SupplierContractStatuses.Draft, SupplierContractStatuses.Active]);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (!string.Equals(command.Kind.Value, ContractKinds.Supplier, StringComparison.Ordinal))
            {
                return;
            }

            if (command.CounterpartyId.Value is { } supplierId
                && !await suppliers.AnyAsync(s => s.Id == supplierId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "counterparty_id", "The selected counterparty id is invalid.");
            }

            if (command.ContractNumber.Value is { Length: > 0 and <= NumberMaxLength } number
                && await contracts.AnyAsync(c => c.ContractNumber == number, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "contract_number", "The contract number has already been taken.");
            }
        });
    }
}
