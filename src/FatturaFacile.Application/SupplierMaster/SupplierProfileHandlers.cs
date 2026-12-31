// <copyright file="SupplierProfileHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads and saves the dual CH/IT master data (Laravel "SupplierProfileService").</summary>
/// <param name="access">The supplier access.</param>
/// <param name="vault">The vault.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierProfileHandlers(
    SupplierAccess access,
    SupplierVault vault,
    IRepository<SupplierMasterProfile> profiles,
    IRepository<SupplierMasterAddress> addresses,
    IRepository<SupplierMasterContact> contacts,
    SupplierComplianceAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetSupplierProfileQuery, SupplierProfileView>,
      IRequestHandler<SaveSupplierProfileCommand, SupplierProfileView>
{
    /// <inheritdoc/>
    public Task<SupplierProfileView> Handle(GetSupplierProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetSupplierProfileCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierProfileView> Handle(SaveSupplierProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveSupplierProfileCoreAsync(request, cancellationToken);
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Apply(SupplierMasterProfile p, SupplierProfileInput i)
    {
        p.CountryCode = i.CountryCode!;
        p.LegalName = i.LegalName!.Trim();
        p.TradeName = Blank(i.TradeName);
        p.SupplierType = i.SupplierType!;
        p.DefaultPaymentMethod = Blank(i.DefaultPaymentMethod);
        p.MinimumOrderValue = i.MinimumOrderValue;
        p.LeadTimeDays = i.LeadTimeDays;
        p.FrameworkContractId = i.FrameworkContractId;
        p.PriceListId = i.PriceListId;
        p.ChVatLiable = i.ChVatLiable ?? p.ChVatLiable;
        p.ChVatRate = i.ChVatRate;
        p.AvsStatus = Blank(i.AvsStatus);
        p.SuvaNumber = Blank(i.SuvaNumber);
        p.SuvaStatus = Blank(i.SuvaStatus);
        p.LegalForm = Blank(i.LegalForm);
        p.LegalSeat = Blank(i.LegalSeat);
        p.Bic = Blank(i.Bic);
        p.QrReferenceType = Blank(i.QrReferenceType);
        p.PecEmail = Blank(i.PecEmail);
        p.RegimeFiscale = Blank(i.RegimeFiscale);
        ApplyTax(p, i);
        ApplyIdentifiers(p, i);
    }

    private static void ApplyTax(SupplierMasterProfile p, SupplierProfileInput i)
    {
        p.SplitPayment = i.SplitPayment ?? p.SplitPayment;
        p.WithholdingEnabled = i.WithholdingEnabled ?? p.WithholdingEnabled;
        p.WithholdingRate = i.WithholdingRate;
        p.WithholdingTaxableBasePercent = i.WithholdingTaxableBasePercent;
        p.WithholdingReasonCode = Blank(i.WithholdingReasonCode);
        p.PensionFundEnabled = i.PensionFundEnabled ?? p.PensionFundEnabled;
        p.PensionFundType = Blank(i.PensionFundType);
        p.PensionFundRate = i.PensionFundRate;
        p.VirtualStampDuty = i.VirtualStampDuty ?? p.VirtualStampDuty;
    }

    private static void ApplyIdentifiers(SupplierMasterProfile p, SupplierProfileInput i)
    {
        var uid = SupplierIdentifiers.SwissUid(i.UidNumber);
        p.UidNumber = uid?.Number;
        p.UidVatSuffix = uid?.VatSuffix;
        p.PartitaIva = SupplierIdentifiers.PartitaIva(i.PartitaIva);
        p.CodiceFiscale = SupplierIdentifiers.CodiceFiscale(i.CodiceFiscale);
        p.SdiCode = Blank(i.SdiCode)?.ToUpperInvariant();
        p.Iban = SupplierIdentifiers.Iban(i.Iban);
        p.IsQrIban = Common.Validation.IbanValidator.IsSwissQrIban(p.Iban);
        p.ClearingNumber = Blank(i.ClearingNumber) ?? (p.Iban is null ? null : SupplierIdentifiers.ClearingNumber(p.Iban));
    }

    private static void SyncSupplier(Supplier supplier, SupplierMasterProfile p, SupplierProfileInput input)
    {
        var vat = supplier.VatNumber;
        if (string.Equals(p.CountryCode, "CH", StringComparison.Ordinal) && p.UidNumber is not null)
        {
            vat = p.UidVatSuffix is null ? p.UidNumber : p.UidNumber + " " + p.UidVatSuffix;
        }
        else if (p.PartitaIva is not null)
        {
            vat = "IT" + p.PartitaIva;
        }

        supplier.SetIdentity(supplier.SupplierCode, supplier.CompanyName, vat, p.CodiceFiscale ?? supplier.FiscalCode);
        supplier.SetCommercialTerms(
            input.Currency ?? supplier.Currency,
            input.PaymentTermsCode ?? supplier.PaymentTermsCode,
            Blank(input.Incoterms) ?? supplier.Incoterms,
            supplier.CreditLimit,
            supplier.Rating);
    }

    private static async Task RemoveAsync<T>(IRepository<T> repository, IReadOnlyList<T> rows, CancellationToken cancellationToken)
        where T : Domain.Primitives.BaseEnterpriseEntity
    {
        foreach (var row in rows)
        {
            var tracked = await repository.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                repository.Remove(tracked);
            }
        }
    }

    private async Task ReplaceAsync(Guid supplierId, SupplierProfileInput input, CancellationToken cancellationToken)
    {
        if (input.Addresses is { } newAddresses)
        {
            await RemoveAsync(addresses, await addresses.ListAsync(a => a.SupplierId == supplierId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
            foreach (var a in newAddresses)
            {
                await addresses.AddAsync(
                    new SupplierMasterAddress
                    {
                        SupplierId = supplierId,
                        AddressType = a.AddressType!,
                        Street = a.Street!,
                        PostalCode = a.PostalCode!,
                        City = a.City!,
                        Province = Blank(a.Province),
                        CountryCode = a.CountryCode!.ToUpperInvariant(),
                        IsPrimary = a.IsPrimary,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }

        if (input.Contacts is { } newContacts)
        {
            await RemoveAsync(contacts, await contacts.ListAsync(c => c.SupplierId == supplierId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
            foreach (var c in newContacts)
            {
                await contacts.AddAsync(
                    new SupplierMasterContact
                    {
                        SupplierId = supplierId,
                        ContactType = c.ContactType!,
                        Name = c.Name!,
                        Email = Blank(c.Email),
                        Phone = Blank(c.Phone),
                        JobTitle = Blank(c.JobTitle),
                        IsPrimary = c.IsPrimary,
                    },
                    cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<SupplierProfileView> PresentAsync(Supplier s, CancellationToken cancellationToken)
    {
        var id = s.Id;
        var profile = await vault.ProfileAsync(id, cancellationToken).ConfigureAwait(false);
        var homes = await addresses.ListAsync(a => a.SupplierId == id, cancellationToken).ConfigureAwait(false);
        var people = await contacts.ListAsync(c => c.SupplierId == id, cancellationToken).ConfigureAwait(false);
        return new SupplierProfileView(
            id,
            s.SupplierCode,
            s.CompanyName,
            s.Currency,
            s.PaymentTermsCode,
            s.Incoterms,
            s.VatNumber,
            s.FiscalCode,
            s.QualificationStatus,
            MasterStatusMap.Master(s.QualificationStatus),
            s.QualificationReviewDate,
            s.RatingScore,
            s.RatingScore is null ? null : s.Rating,
            profile is null ? null : SupplierProfileDetails.From(profile),
            [.. homes.OrderByDescending(a => a.IsPrimary).Select(a => new SupplierAddressView(a.Id, a.AddressType, a.Street, a.PostalCode, a.City, a.Province, a.CountryCode, a.IsPrimary))],
            [.. people.OrderByDescending(c => c.IsPrimary).Select(c => new SupplierContactView(c.Id, c.ContactType, c.Name, c.Email, c.Phone, c.JobTitle, c.IsPrimary))]);
    }

    private async Task<SupplierProfileView> GetSupplierProfileCoreAsync(GetSupplierProfileQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        return await PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SupplierProfileView> SaveSupplierProfileCoreAsync(SaveSupplierProfileCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var supplier = await access.RequireEditableAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var existing = await vault.ProfileAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        var profile = existing is null ? null : await profiles.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            profile = new SupplierMasterProfile { SupplierId = supplier.Id };
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        Apply(profile, input);
        SyncSupplier(supplier, profile, input);
        await ReplaceAsync(supplier.Id, input, cancellationToken).ConfigureAwait(false);
        if (input.QualificationStatus is { Length: > 0 } status)
        {
            var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
            supplier.Qualify(MasterStatusMap.Procurement(status)[0], input.QualificationReviewDate, today);
        }

        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["country_code"] = profile.CountryCode, ["legal_name"] = profile.LegalName };
        await audit.RecordAsync("SUPPLIER_MASTER_DATA_SAVED", nameof(SupplierMasterProfile), profile.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }
}
