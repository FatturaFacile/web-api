// <copyright file="SaveBlanketAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Creates a draft blanket agreement (no <see cref="Id"/>) or updates a draft one ("POST" and "PUT" on
/// "/api/v1/blanket-agreements", Laravel "BlanketAgreementRequest"). On update the customer and the type stay as they are and
/// the sent fields are the ones that change.
/// </summary>
/// <param name="Id">The agreement to update, or <see langword="null"/> to create one.</param>
public sealed record SaveBlanketAgreementCommand(Guid? Id = null) : ICommand<BlanketAgreementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer (required on create, must exist).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the way the agreement is consumed (required on create: "quantity_based" or "value_based").
    /// </summary>
    public Optional<string?> AgreementType { get; init; }

    /// <summary>
    /// Gets the first day of validity (required on create).
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity (required on create, not before the first one).
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets the currency (three characters, "EUR" when omitted on create).
    /// </summary>
    public Optional<string?> CurrencyCode { get; init; }

    /// <summary>
    /// Gets the exchange rate (greater than zero, one when omitted on create).
    /// </summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>
    /// Gets how a call-off is priced ("fixed_contract_price" when omitted on create).
    /// </summary>
    public Optional<string?> PricingLockMode { get; init; }

    /// <summary>
    /// Gets the over-release tolerance percentage (0 to 100, zero when omitted on create).
    /// </summary>
    public Optional<decimal?> OverReleaseTolerancePercent { get; init; }

    /// <summary>
    /// Gets the committed amount of a value based agreement (the sum of the lines when omitted).
    /// </summary>
    public Optional<decimal?> TotalCommittedAmount { get; init; }

    /// <summary>
    /// Gets the payment terms (at most 100 characters).
    /// </summary>
    public Optional<string?> PaymentTerms { get; init; }

    /// <summary>
    /// Gets the incoterms (at most 20 characters).
    /// </summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines (required on create with at least one; on update they replace the stored ones).
    /// </summary>
    public Optional<IReadOnlyList<BlanketAgreementLineInput>?> Lines { get; init; }
}
