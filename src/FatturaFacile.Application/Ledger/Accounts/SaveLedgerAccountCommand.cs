// <copyright file="SaveLedgerAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Creates an account ("POST /api/v1/general-ledger/accounts") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/general-ledger/accounts/{account}"), like Laravel "StoreChartOfAccountRequest". The account code, the
/// type and the normal balance are required by both routes.
/// </summary>
/// <param name="Id">The account to update, or <see langword="null"/> to create one.</param>
public sealed record SaveLedgerAccountCommand(Guid? Id = null) : ICommand<LedgerAccountDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the account code (required, at most 50 characters, unique among the live accounts of the tenant).
    /// </summary>
    public Optional<string?> AccountCode { get; init; }

    /// <summary>
    /// Gets the name (required unless <see cref="AccountName"/> is sent, at most 255 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the alias of the name; it wins over <see cref="Name"/>.
    /// </summary>
    public Optional<string?> AccountName { get; init; }

    /// <summary>
    /// Gets the description (at most 2000 characters).
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the account class (at most 30 characters).
    /// </summary>
    public Optional<string?> AccountClass { get; init; }

    /// <summary>
    /// Gets the account type (required).
    /// </summary>
    public Optional<string?> AccountType { get; init; }

    /// <summary>
    /// Gets the normal balance (required: debit or credit).
    /// </summary>
    public Optional<string?> NormalBalance { get; init; }

    /// <summary>
    /// Gets the parent account (must exist in the tenant and must not be the account or one of its sub-accounts).
    /// </summary>
    public Optional<Guid?> ParentAccountId { get; init; }

    /// <summary>
    /// Gets the currency (three characters).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the default VAT code.
    /// </summary>
    public Optional<Guid?> VatCodeId { get; init; }

    /// <summary>
    /// Gets the default cost center.
    /// </summary>
    public Optional<Guid?> DefaultCostCenterId { get; init; }

    /// <summary>
    /// Gets a value indicating whether open items are managed.
    /// </summary>
    public Optional<bool?> OpenItemsEnabled { get; init; }

    /// <summary>
    /// Gets the accepted currencies (three letters each).
    /// </summary>
    public Optional<IReadOnlyList<string>?> AllowedCurrencies { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account receives postings.
    /// </summary>
    public Optional<bool?> IsPostable { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account is a reconciliation account.
    /// </summary>
    public Optional<bool?> IsReconciliationAccount { get; init; }

    /// <summary>
    /// Gets the kind of reconciliation (at most 20 characters).
    /// </summary>
    public Optional<string?> ReconciliationType { get; init; }

    /// <summary>
    /// Gets a value indicating whether a user may post by hand.
    /// </summary>
    public Optional<bool?> AllowsManualPosting { get; init; }

    /// <summary>
    /// Gets a value indicating whether a posting must carry a cost center.
    /// </summary>
    public Optional<bool?> IsCostCenterMandatory { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account is in use.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the template key (at most 50 characters).
    /// </summary>
    public Optional<string?> TemplateCode { get; init; }

    /// <summary>
    /// Gets the statutory code (at most 50 characters).
    /// </summary>
    public Optional<string?> StatutoryCode { get; init; }

    /// <summary>
    /// Gets the reporting class.
    /// </summary>
    public Optional<string?> ReportingClass { get; init; }
}
