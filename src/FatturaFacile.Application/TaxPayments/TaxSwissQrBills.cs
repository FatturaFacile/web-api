// <copyright file="TaxSwissQrBills.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Links the QR-bill of a tax authority to an installment; the billed amount follows the QR amount.</summary>
public static class TaxSwissQrBills
{
    /// <summary>Attaches a QR-bill.</summary>
    /// <param name="installment">The installment.</param>
    /// <param name="payload">The text of the QR code.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The QR-bill is not valid.</exception>
    public static void Attach(TaxSwissInstallment installment, string payload)
    {
        ArgumentNullException.ThrowIfNull(installment);
        ArgumentNullException.ThrowIfNull(payload);
        var bill = SwissQrBillParser.Parse(payload);
        if (!bill.Valid)
        {
            throw TaxPaymentErrors.QrBillInvalid(string.Join(", ", bill.Errors));
        }

        installment.QrBillPayload = payload;
        installment.QrBillReference = bill.Reference;
        installment.QrBillReferenceType = bill.ReferenceType;
        installment.QrBillCreditorName = bill.CreditorName;
        installment.QrBillIban = bill.Iban;
        installment.QrBillCurrency = bill.Currency;
        if (bill.Amount is { } amount && amount > 0m)
        {
            installment.BilledAmount = amount;
            if (string.Equals(installment.Status, TaxInstallmentStatuses.Planned, StringComparison.Ordinal))
            {
                installment.Status = TaxInstallmentStatuses.Billed;
            }
        }
    }
}
