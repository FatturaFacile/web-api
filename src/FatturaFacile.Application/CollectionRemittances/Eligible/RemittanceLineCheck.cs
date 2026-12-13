// <copyright file="RemittanceLineCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.CollectionRemittances.Eligible;

/// <summary>
/// What a receivable misses for a remittance type: the bank coordinates and fiscal identifier of the customer, or an active mandate and the
/// scheme rules (Laravel "RemittanceLineBuilder" and the country strategies).
/// </summary>
/// <param name="Errors">The codes of what is missing.</param>
/// <param name="Mandate">The mandate of a direct debit.</param>
/// <param name="DebtorName">The name of the debtor.</param>
public sealed record RemittanceLineCheck(IReadOnlyList<string> Errors, DirectDebitMandate? Mandate, string? DebtorName)
{
    private const int MaxQrrPrefix = 16;

    /// <summary>Checks one receivable.</summary>
    /// <param name="batchType">The remittance type.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="activeMandates">The active mandates of the customers.</param>
    /// <param name="used">The mandates already taken by an earlier receivable; the taken one is added.</param>
    /// <returns>The result.</returns>
    public static RemittanceLineCheck Of(string batchType, Contact? customer, Guid bankAccountId, IReadOnlyList<DirectDebitMandate> activeMandates, ISet<Guid> used)
    {
        ArgumentNullException.ThrowIfNull(activeMandates);
        ArgumentNullException.ThrowIfNull(used);
        List<string> errors = [];
        DirectDebitMandate? mandate = null;
        var iban = IbanValidator.Normalize(customer?.Iban);
        if (CollectionBatchTypes.IsDirectDebit(batchType))
        {
            mandate = MandateFor(batchType, customer?.Id, bankAccountId, activeMandates);
            if (mandate is null)
            {
                errors.Add("missing_active_mandate");
            }
            else
            {
                iban = mandate.DebtorIban;
                errors.AddRange(MandateErrors(mandate, used));
                _ = used.Add(mandate.Id);
            }
        }

        var fiscalId = new[] { customer?.VatNumber, customer?.FiscalCode, customer?.UidNumber }.FirstOrDefault(v => !string.IsNullOrEmpty(v));
        switch (batchType)
        {
            case CollectionBatchTypes.CbiRiba:
                if (CollectionIdentifiers.AbiCab(iban) is not var (abi, cab) || !abi.All(char.IsAsciiDigit) || !cab.All(char.IsAsciiDigit))
                {
                    errors.Add("missing_debtor_bank_coordinates");
                }

                if (fiscalId is null)
                {
                    errors.Add("missing_debtor_fiscal_id");
                }

                break;
            case CollectionBatchTypes.SepaSdd:
                if (mandate is null)
                {
                    errors.Add("scheme_not_sepa");
                }

                if (!IbanValidator.IsValid(iban))
                {
                    errors.Add("invalid_debtor_iban");
                }

                break;
            case CollectionBatchTypes.LsvPlus:
            case CollectionBatchTypes.Bdd:
                if (!IbanValidator.IsValid(iban) || !CollectionIdentifiers.HasSwissClearing(iban))
                {
                    errors.Add("invalid_debtor_iban");
                }

                if (mandate is null || mandate.EsrQrrReferencePrefix?.Length > MaxQrrPrefix)
                {
                    errors.Add("invalid_qrr_reference");
                }

                break;
            default:
                if (fiscalId is null)
                {
                    errors.Add("missing_debtor_fiscal_id");
                }

                break;
        }

        return new RemittanceLineCheck([.. errors.Distinct(StringComparer.Ordinal)], mandate, mandate?.DebtorName ?? customer?.DisplayName);
    }

    private static DirectDebitMandate? MandateFor(string batchType, Guid? customerId, Guid bankAccountId, IReadOnlyList<DirectDebitMandate> activeMandates) =>
        activeMandates
            .Where(m => m.CustomerId == customerId && (m.CompanyBankAccountId ?? bankAccountId) == bankAccountId && Fits(m.SchemeType, batchType))
            .OrderByDescending(m => m.SignedAt)
            .FirstOrDefault();

    private static bool Fits(string scheme, string batchType) => string.Equals(batchType, CollectionBatchTypes.SepaSdd, StringComparison.Ordinal)
        ? MandateSchemes.IsSepa(scheme)
        : string.Equals(scheme, batchType, StringComparison.Ordinal);

    private static IEnumerable<string> MandateErrors(DirectDebitMandate mandate, ISet<Guid> used)
    {
        if (mandate.SignedAt is null || mandate.SignedMandateDocumentPath is null)
        {
            yield return "mandate_not_signed";
        }

        if (mandate.EbillDirectDebitActive)
        {
            yield return "ebill_direct_debit_active";
        }

        if (string.Equals(mandate.SchemeType, MandateSchemes.SepaB2B, StringComparison.Ordinal))
        {
            if (!mandate.DebtorIsBusiness)
            {
                yield return "b2b_requires_business_debtor";
            }

            if (!mandate.BankMandateRegistered)
            {
                yield return "b2b_bank_mandate_not_registered";
            }
        }

        if (MandateSequenceTypes.ClosesMandate(mandate.SequenceType) && used.Contains(mandate.Id))
        {
            yield return "mandate_single_use";
        }
    }
}
