// <copyright file="MandateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Reads, presents and checks the mandates.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MandateStore(
    IRepository<DirectDebitMandate> mandates,
    IRepository<Contact> contacts,
    IRepository<BankAccount> accounts,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    /// <summary>Checks the data of a mandate (Laravel "MandateService::assertRules").</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="checkBusinessDebtor">Whether the business flag was given and must fit a B2B scheme.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule of the data is broken.</exception>
    public static void Check(DirectDebitMandate mandate, bool checkBusinessDebtor)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        if (!IbanValidator.IsValid(mandate.DebtorIban))
        {
            throw CollectionErrors.InvalidIban();
        }

        if (mandate.DebtorBic is { Length: > 0 } bic && !CollectionIdentifiers.IsValidBic(bic))
        {
            throw CollectionErrors.InvalidBic();
        }

        var sepa = MandateSchemes.IsSepa(mandate.SchemeType);
        var creditorValid = sepa
            ? CollectionIdentifiers.IsValidSepaCreditorId(mandate.CreditorIdentifier)
            : CollectionIdentifiers.IsValidSwissCreditorId(mandate.CreditorIdentifier);
        if (!creditorValid)
        {
            throw CollectionErrors.InvalidCreditorIdentifier();
        }

        if (checkBusinessDebtor && !mandate.DebtorIsBusiness && string.Equals(mandate.SchemeType, MandateSchemes.SepaB2B, StringComparison.Ordinal))
        {
            throw CollectionErrors.BusinessDebtorRequired();
        }

        if (!sepa && !CollectionIdentifiers.HasSwissClearing(mandate.DebtorIban))
        {
            throw CollectionErrors.SwissIbanRequired();
        }
    }

    /// <summary>Copies the sent fields to a mandate and normalizes the identifiers.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(DirectDebitMandate mandate, IMandateBody body)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentNullException.ThrowIfNull(body);
        mandate.CustomerId = body.CustomerId.Value ?? mandate.CustomerId;
        mandate.CompanyBankAccountId = body.CompanyBankAccountId.HasValue ? body.CompanyBankAccountId.Value : mandate.CompanyBankAccountId;
        mandate.SchemeType = body.SchemeType.Value ?? mandate.SchemeType;
        mandate.CreditorIdentifier = body.CreditorIdentifier.Value is { } creditor ? IbanValidator.Normalize(creditor) : mandate.CreditorIdentifier;
        mandate.DebtorIban = body.DebtorIban.Value is { } iban ? IbanValidator.Normalize(iban) : mandate.DebtorIban;
        if (body.DebtorBic.HasValue)
        {
            var bic = body.DebtorBic.Value?.Trim().ToUpperInvariant();
            mandate.DebtorBic = string.IsNullOrEmpty(bic) ? null : bic;
        }

        mandate.DebtorName = body.DebtorName.Value ?? mandate.DebtorName;
        mandate.DebtorAddress = body.DebtorAddress.HasValue ? body.DebtorAddress.Value : mandate.DebtorAddress;
        mandate.SequenceType = body.SequenceType.Value ?? mandate.SequenceType;
        mandate.SignedAt = body.SignedAt.HasValue ? body.SignedAt.Value : mandate.SignedAt;
        mandate.EsrQrrReferencePrefix = body.EsrQrrReferencePrefix.HasValue ? body.EsrQrrReferencePrefix.Value : mandate.EsrQrrReferencePrefix;
        mandate.BankMandateRegistered = body.BankMandateRegistered.Value ?? mandate.BankMandateRegistered;
        mandate.DebtorIsBusiness = body.DebtorIsBusiness.Value ?? mandate.DebtorIsBusiness;
        mandate.EbillDirectDebitActive = body.EbillDirectDebitActive.Value ?? mandate.EbillDirectDebitActive;
        mandate.EbillTransitionStatus = body.EbillTransitionStatus.HasValue ? body.EbillTransitionStatus.Value : mandate.EbillTransitionStatus;
    }

    /// <summary>Gets a mandate of the tenant.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The mandate does not exist.</exception>
    public async Task<DirectDebitMandate> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await mandates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.MandateNotFound();

    /// <summary>Refuses a customer or a bank account of another company.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the references are checked.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule of the data is broken.</exception>
    public Task CheckReferencesAsync(IMandateBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(body, cancellationToken);
    }

    /// <summary>Saves a changed mandate and presents it.</summary>
    /// <param name="mandate">The changed record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented record.</returns>
    public async Task<MandateDto> SaveAsync(DirectDebitMandate mandate, CancellationToken cancellationToken)
    {
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await PresentAsync([mandate], cancellationToken).ConfigureAwait(false))[0];
    }

    /// <summary>Presents mandates with the names of their customers.</summary>
    /// <param name="rows">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented records.</returns>
    public Task<IReadOnlyList<MandateDto>> PresentAsync(IReadOnlyList<DirectDebitMandate> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(IMandateBody body, CancellationToken cancellationToken)
    {
        if (body.CustomerId.Value is { } customer && !await contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            throw CollectionErrors.UnknownCustomer();
        }

        if (body.CompanyBankAccountId.Value is { } account && !await accounts.AnyAsync(a => a.Id == account, cancellationToken).ConfigureAwait(false))
        {
            throw CollectionErrors.UnknownBankAccount();
        }
    }

    private async Task<IReadOnlyList<MandateDto>> PresentCoreAsync(IReadOnlyList<DirectDebitMandate> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.CustomerId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        return [.. rows.Select(r => mapper.Map<MandateDto>(r) with { CustomerName = names.GetValueOrDefault(r.CustomerId) })];
    }
}
