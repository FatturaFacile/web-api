// <copyright file="SupplierContractValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The rules shared by the registration and the update of a supplier contract (Laravel "StoreSupplierContractRequest" and
/// "UpdateSupplierContractRequest"). A registration requires the supplier, the number, the title, the type and the period;
/// an update validates only the fields that were sent, and checks the period against the stored dates when only one of them
/// is sent.
/// </summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class SupplierContractValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierContractValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the contract fields from the request.</param>
    /// <param name="targetId">Reads the contract being updated, or <see langword="null"/> on a registration.</param>
    /// <param name="suppliers">The suppliers.</param>
    /// <param name="contracts">The contracts.</param>
    /// <param name="creating">Whether the request registers a contract.</param>
    protected SupplierContractValidator(Func<T, SupplierContractInput> read, Func<T, Guid?> targetId, IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts, bool creating)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(targetId);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(contracts);
        Identity(read, suppliers, creating);
        Period(read, targetId, contracts, creating);
        Amounts(read);
        Terms(read);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static async Task<bool> PeriodIsValidAsync(IRepository<SupplierContract> contracts, SupplierContractInput input, Guid? targetId, CancellationToken cancellationToken)
    {
        var existing = targetId is { } id ? await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var start = input.StartsAt.HasValue ? input.StartsAt.Value : existing?.StartsAt;
        var end = input.EndsAt.HasValue ? input.EndsAt.Value : existing?.EndsAt;
        return start is null || end is null || end >= start;
    }

    private void Identity(Func<T, SupplierContractInput> read, IRepository<Supplier> suppliers, bool creating)
    {
        if (creating)
        {
            _ = RuleFor(r => read(r).SupplierId.Value)
                .NotNull()
                .WithMessage("The supplier id field is required.")
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierId.Value)
                .MustAsync(async (id, cancellationToken) => await suppliers.AnyAsync(s => s.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected supplier id is invalid.")
                .When(r => read(r).SupplierId.Value is not null)
                .OverridePropertyName("supplier_id");
        }

        Text(r => read(r).ContractNumber, "contract_number", SupplierContract.NumberMaxLength, creating);
        Text(r => read(r).Title, "title", SupplierContract.TitleMaxLength, creating);
        Text(r => read(r).ContractType, "contract_type", maxLength: 0, creating);
        Choice(r => read(r).ContractType.Value, "contract_type", "The selected contract type is invalid.", SupplierContractTypes.IsValid);
        if (!creating)
        {
            Text(r => read(r).Status, "status", maxLength: 0, creating: false);
        }

        Choice(r => read(r).Status.Value, "status", "The selected status is invalid.", SupplierContractStatuses.IsValid);
    }

    private void Period(Func<T, SupplierContractInput> read, Func<T, Guid?> targetId, IRepository<SupplierContract> contracts, bool creating)
    {
        Day(r => read(r).StartsAt, "starts_at", creating);
        Day(r => read(r).EndsAt, "ends_at", creating);
        _ = RuleFor(r => read(r).EndsAt.Value)
            .MustAsync((request, _, cancellationToken) => PeriodIsValidAsync(contracts, read(request), targetId(request), cancellationToken))
            .WithMessage("The ends at field must be a date after or equal to starts at.")
            .When(r => read(r).StartsAt.HasValue || read(r).EndsAt.HasValue)
            .OverridePropertyName("ends_at");
    }

    private void Amounts(Func<T, SupplierContractInput> read)
    {
        NonNegative(r => read(r).TotalCommittedAmount.Value, "total_committed_amount");
        NonNegative(r => read(r).ConsumedAmount.Value, "consumed_amount");
        NonNegative(r => read(r).MinimumSpendAmount.Value, "minimum_spend_amount");
        _ = RuleFor(r => read(r).AlertThresholdPercent.Value)
            .InclusiveBetween(from: 1m, to: 100m)
            .WithMessage("The alert threshold percent field must be between 1 and 100.")
            .When(r => read(r).AlertThresholdPercent.Value is not null)
            .OverridePropertyName("alert_threshold_percent");
    }

    private void Terms(Func<T, SupplierContractInput> read)
    {
        _ = RuleFor(r => read(r).Currency.Value)
            .Length(SupplierContract.CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(r => read(r).PaymentTermsCode.Value)
            .MaximumLength(SupplierContract.PaymentTermsCodeMaxLength)
            .WithMessage("The payment terms code field must not be greater than 50 characters.")
            .OverridePropertyName("payment_terms_code");
        _ = RuleFor(r => read(r).Incoterms.Value)
            .Must(Incoterms.IsValid)
            .WithMessage("The selected incoterms is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Incoterms.Value))
            .OverridePropertyName("incoterms");
    }

    private void Text(Func<T, Optional<string?>> field, string name, int maxLength, bool creating)
    {
        _ = RuleFor(r => field(r).Value)
            .NotEmpty()
            .WithMessage(creating ? $"The {Label(name)} field is required." : $"The {Label(name)} field must be a string.")
            .When(r => creating || field(r).HasValue)
            .OverridePropertyName(name);

        if (maxLength > 0)
        {
            _ = RuleFor(r => field(r).Value)
                .MaximumLength(maxLength)
                .WithMessage($"The {Label(name)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName(name);
        }
    }

    private void Choice(Func<T, string?> value, string name, string message, Func<string?, bool> isValid)
    {
        _ = RuleFor(r => value(r))
            .Must(isValid)
            .WithMessage(message)
            .When(r => !string.IsNullOrWhiteSpace(value(r)))
            .OverridePropertyName(name);
    }

    private void Day(Func<T, Optional<DateOnly?>> field, string name, bool creating)
    {
        if (creating)
        {
            _ = RuleFor(r => field(r).Value)
                .NotNull()
                .WithMessage($"The {Label(name)} field is required.")
                .OverridePropertyName(name);
            return;
        }

        _ = RuleFor(r => field(r))
            .Must(sent => !ProcurementFields.IsExplicitNull(sent))
            .WithMessage($"The {Label(name)} field must be a valid date.")
            .OverridePropertyName(name);
    }

    private void NonNegative(Func<T, decimal?> value, string name)
    {
        _ = RuleFor(r => value(r))
            .GreaterThanOrEqualTo(0m)
            .WithMessage($"The {Label(name)} field must be greater than or equal to 0.")
            .When(r => value(r) is not null)
            .OverridePropertyName(name);
    }
}
