// <copyright file="CreateInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Creates and issues a sales document ("POST /api/v1/sales/invoices", Laravel "StoreInvoiceRequest"). Every field is
/// optional in the type system so that a wrongly typed value can be reported together with the other errors; the
/// validator enforces the required ones. The number is never taken from the client: the series assigns it. The fiscal
/// options of the Laravel request that need the Italian fiscal engine (withholding, pension fund, stamp duty, Enasarco,
/// declaration of intent, public administration data, electronic invoice options) are not read.
/// </summary>
public sealed record CreateInvoiceCommand : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the invoice type (see <see cref="Domain.Sales.InvoiceTypes"/>).
    /// </summary>
    public Optional<string?> InvoiceType { get; init; }

    /// <summary>
    /// Gets the invoice a credit note credits.
    /// </summary>
    public Optional<Guid?> RelatedInvoiceId { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the exchange rate stated by the request.
    /// </summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>
    /// Gets the payment term of the company.
    /// </summary>
    public Optional<Guid?> PaymentTermId { get; init; }

    /// <summary>
    /// Gets the tax jurisdiction ("IT" or "CH").
    /// </summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>
    /// Gets a value indicating whether the VAT is paid to the tax office.
    /// </summary>
    public Optional<bool?> SplitPayment { get; init; }

    /// <summary>
    /// Gets a value indicating whether the reverse charge applies.
    /// </summary>
    public Optional<bool?> ReverseCharge { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the print language.
    /// </summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<IReadOnlyList<InvoiceLineInput>?> Items { get; init; }

    /// <summary>
    /// Gets the declaration of intent of the customer that covers the invoice: issuing the invoice takes its net total from the
    /// ceiling of the declaration (must exist).
    /// </summary>
    public Optional<Guid?> DeclarationOfIntentId { get; init; }

    /// <summary>
    /// Gets the free trade agreement of the origin declaration.
    /// </summary>
    public Optional<Guid?> FreeTradeAgreementId { get; init; }

    /// <summary>
    /// Gets the origin declaration.
    /// </summary>
    public Optional<string?> OriginDeclarationText { get; init; }

    /// <summary>
    /// Gets a value indicating whether the goods qualify for a duty exemption.
    /// </summary>
    public Optional<bool?> DutyExemptionEligible { get; init; }

    /// <summary>
    /// Gets the Incoterm.
    /// </summary>
    public Optional<string?> Incoterm { get; init; }

    /// <summary>
    /// Gets the place of the Incoterm.
    /// </summary>
    public Optional<string?> IncotermPlace { get; init; }

    /// <summary>
    /// Gets the main carriage.
    /// </summary>
    public Optional<decimal?> FreightAmount { get; init; }

    /// <summary>
    /// Gets the insurance.
    /// </summary>
    public Optional<decimal?> InsuranceAmount { get; init; }

    /// <summary>Gets whether the stamp duty is stated as due.</summary>
    public Optional<bool?> StampDutyApplied { get; init; }

    /// <summary>Gets whether the stamp duty is charged to the customer (yes when not stated).</summary>
    public Optional<bool?> StampDutyCharged { get; init; }

    /// <summary>Gets whether the principal withholds the ENASARCO contribution.</summary>
    public Optional<bool?> EnasarcoEnabled { get; init; }

    /// <summary>Gets the ENASARCO mandate type (the one of the company when not stated).</summary>
    public Optional<string?> EnasarcoAgentType { get; init; }

    /// <summary>Gets the VAT nature of the document.</summary>
    public Optional<string?> VatNature { get; init; }
}
