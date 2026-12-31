// <copyright file="GetDonationSlipQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using MediatR;
using ITranslator = FatturaFacile.Application.Abstractions.ITranslator;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Handles <see cref="GetDonationSlipQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="jurisdiction">The company.</param>
/// <param name="encoder">The QR code encoder.</param>
/// <param name="translator">The translator of the default message.</param>
public sealed class GetDonationSlipQueryHandler(
    AssociationCapabilityGate gate,
    AssociationJurisdiction jurisdiction,
    IQrCodeEncoder encoder,
    ITranslator translator)
    : IRequestHandler<GetDonationSlipQuery, AssociationFileDto>
{
    private const int MessageMaxLength = 140;

    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetDonationSlipQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetDonationSlipQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var account = SwissCreditorAccounts.Derive(company, "1", company.Id)
            ?? throw AssociationErrors.RuleViolation("association_finance.donation_slip_iban_missing", "The company has no Swiss IBAN.");
        var creditor = SwissCreditorAddresses.From(company)
            ?? throw AssociationErrors.RuleViolation("association_finance.donation_slip_address_missing", "The address of the company is not complete.");
        var message = string.IsNullOrWhiteSpace(request.Message)
            ? await translator.TranslateAsync("associations.nonprofit.donation_slip_default", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? "Donation"
            : request.Message;
        var slip = new SwissQrBillRequest(
            account.Iban,
            creditor,
            Amount: null,
            "CHF",
            Debtor: null,
            account.ReferenceType,
            account.Reference,
            SwissQrText.Clean(message, MessageMaxLength));
        var modules = encoder.Encode(QrBillRules.Payload(slip, billInformation: null));
        return new AssociationFileDto(QrBillSlipPdf.Write(slip, billInformation: null, modules, CultureInfo.CurrentUICulture.TwoLetterISOLanguageName), "application/pdf", "donation-slip.pdf");
    }
}
