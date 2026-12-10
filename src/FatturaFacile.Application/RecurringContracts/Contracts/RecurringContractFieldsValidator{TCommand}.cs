// <copyright file="RecurringContractFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The rules of the recurring contract forms (Laravel "StoreRecurringContractRequest" and "UpdateRecurringContractRequest"):
/// the same fields, required on creation and "sometimes required" on a change.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public abstract class RecurringContractFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : RecurringContractFields
{
    private static readonly string[] Currencies = ["CHF", "EUR"];

    private readonly bool _isCreate;
    private readonly Func<TCommand, Guid?> _currentId;
    private readonly IRepository<Contact> _contacts;
    private readonly IRepository<PaymentTerm> _terms;
    private readonly IRepository<RecurringContract> _contracts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringContractFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the form creates a contract (otherwise it changes one).</param>
    /// <param name="currentId">Gets the contract that is changed, which may keep its own number.</param>
    /// <param name="contacts">The contacts.</param>
    /// <param name="terms">The payment terms.</param>
    /// <param name="contracts">The contracts.</param>
    /// <param name="products">The product lookup.</param>
    protected RecurringContractFieldsValidator(
        bool isCreate,
        Func<TCommand, Guid?> currentId,
        IRepository<Contact> contacts,
        IRepository<PaymentTerm> terms,
        IRepository<RecurringContract> contracts,
        IProductLookup products)
    {
        _isCreate = isCreate;
        _currentId = currentId;
        _contacts = contacts;
        _terms = terms;
        _contracts = contracts;
        _products = products;
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            CheckContract(command, failures);
            CheckLines(command, failures);
            CheckClause(command, failures);
            await CheckReferencesAsync(command, failures, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private Presence Needed => _isCreate ? Presence.Required : Presence.RequiredWhenSent;

    private static void CheckLine(RecurringContractLineInput line, string key, ICollection<ValidationFailure> failures)
    {
        ContractRules.Text(failures, key + ".description", line.Description, Presence.Required, RecurringContractLine.DescriptionMaxLength);
        ContractRules.Amount(failures, key + ".quantity", line.Quantity, Presence.Required, min: 0m, max: null, minExclusive: true);
        ContractRules.Amount(failures, key + ".unit_price", line.UnitPrice, Presence.Required, min: 0m, max: null);
        ContractRules.Amount(failures, key + ".discount_percent", line.DiscountPercent, Presence.Optional, min: 0m, max: 100m);
        ContractRules.Amount(failures, key + ".tax_rate", line.TaxRate, Presence.Optional, min: 0m, max: 100m);
        ContractRules.OneOf(failures, key + ".proration_mode", line.ProrationMode, Presence.Optional, ProrationModes.All);
        ContractRules.WholeNumber(failures, key + ".sort_order", line.SortOrder, Presence.Optional, min: 0);
    }

    private static void CheckClauseFields(IndexationClauseInput clause, ICollection<ValidationFailure> failures)
    {
        const string key = "indexation_clause";
        ContractRules.OneOf(failures, key + ".index_type", clause.IndexType, Presence.Required, PriceIndexTypes.All);
        ContractRules.Amount(failures, key + ".base_index_value", clause.BaseIndexValue, Presence.Required, min: 0m, max: null, minExclusive: true);
        ContractRules.Period(failures, key + ".base_index_period", clause.BaseIndexPeriod, Presence.Required);
        ContractRules.WholeNumber(failures, key + ".adjustment_frequency_months", clause.AdjustmentFrequencyMonths, Presence.Optional, min: 1);
        ContractRules.Amount(failures, key + ".pass_through_percent", clause.PassThroughPercent, Presence.Optional, min: 0m, max: 100m);
        _ = ContractRules.Filled(failures, key + ".next_adjustment_date", clause.NextAdjustmentDate, Presence.Required);
    }

    private static void CheckCreateOnlyRules(TCommand command, ICollection<ValidationFailure> failures)
    {
        if (command.EndDate.Value is { } end && command.StartDate.Value is { } start && end < start)
        {
            ContractRules.Add(failures, "end_date", "The end date field must be a date after or equal to start date.");
        }

        if (string.Equals(command.BillingFrequency.Value, BillingFrequencies.CustomDays, StringComparison.Ordinal) && command.CustomIntervalDays.Value is null)
        {
            ContractRules.Add(failures, "custom_interval_days", "The custom interval days field is required when billing frequency is custom_days.");
        }
    }

    private static void CheckClause(TCommand command, ICollection<ValidationFailure> failures)
    {
        if (command.IndexationClause.Value is { } clause)
        {
            CheckClauseFields(clause, failures);
        }
    }

    private void CheckContract(TCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Needed);
        ContractRules.Text(failures, "contract_number", command.ContractNumber, _isCreate ? Presence.Optional : Presence.RequiredWhenSent, RecurringContract.NumberMaxLength);
        ContractRules.Text(failures, "title", command.Title, Needed, RecurringContract.TitleMaxLength);
        ContractRules.OneOf(failures, "contract_type", command.ContractType, Needed, RecurringContractTypes.All);
        ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, RecurringContractStatuses.All);
        _ = ContractRules.Filled(failures, "start_date", command.StartDate, Needed);
        ContractRules.OneOf(failures, "billing_frequency", command.BillingFrequency, Needed, BillingFrequencies.All);
        ContractRules.WholeNumber(failures, "custom_interval_days", command.CustomIntervalDays, Presence.Optional, min: 1);
        ContractRules.OneOf(failures, "billing_timing", command.BillingTiming, Needed, BillingTimings.All);
        ContractRules.WholeNumber(failures, "renewal_period_months", command.RenewalPeriodMonths, Presence.Optional, min: 1);
        ContractRules.WholeNumber(failures, "notice_period_days", command.NoticePeriodDays, Presence.Optional, min: 0);
        ContractRules.OneOf(failures, "currency", command.Currency, Needed, Currencies);
        ContractRules.Text(failures, "payment_method", command.PaymentMethod, Presence.Optional, RecurringContract.PaymentMethodMaxLength);
        if (_isCreate)
        {
            CheckCreateOnlyRules(command, failures);
        }
    }

    private void CheckLines(TCommand command, ICollection<ValidationFailure> failures)
    {
        if (command.Lines.Value is not { } lines)
        {
            if (_isCreate)
            {
                ContractRules.Add(failures, "lines", "The lines field is required.");
            }

            return;
        }

        if (_isCreate && lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(lines[index], "lines." + index.ToString(CultureInfo.InvariantCulture), failures);
        }
    }

    private async Task CheckReferencesAsync(TCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (command.CustomerId.Value is { } customer
            && !await _contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
        }

        if (command.PaymentTermId.Value is { } term
            && !await _terms.AnyAsync(t => t.Id == term, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "payment_term_id", "The selected payment term id is invalid.");
        }

        if (command.ContractNumber.Value is { } number)
        {
            var except = _currentId(command) ?? Guid.Empty;
            if (await _contracts.AnyAsync(c => c.ContractNumber == number && c.Id != except, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "contract_number", "The contract number has already been taken.");
            }
        }

        if (command.Lines.Value is { } lines)
        {
            for (var index = 0; index < lines.Count; index++)
            {
                if (lines[index].ProductId.Value is { } product
                    && !await _products.ExistsAsync(product, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, $"lines.{index.ToString(CultureInfo.InvariantCulture)}.product_id", "The selected lines product id is invalid.");
                }
            }
        }
    }
}
