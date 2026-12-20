// <copyright file="PrintCompanyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads the company and the brand printed on a document: the legal name, VAT number and address of the company (its "company" preferences), and
/// the letterhead profile (brand name, accounts and the logo pictures) that the template names or, without one, the default profile.
/// </summary>
/// <param name="tenants">The companies.</param>
/// <param name="letterheads">The letterhead profiles.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="assets">The file store of the pictures.</param>
public sealed class PrintCompanyReader(
    IRepository<Tenant> tenants,
    IRepository<TenantLetterheadProfile> letterheads,
    ITenantProvider tenantProvider,
    IPrintAssetStore assets) : IPrintCompanyReader
{
    private const string CompanyGroup = "company";

    /// <inheritdoc/>
    public Task<PrintCompanyData> ReadAsync(Guid? letterheadProfileId, CancellationToken cancellationToken) =>
        ReadCoreAsync(letterheadProfileId, cancellationToken);

    private static void AddCompany(Dictionary<string, string> values, Tenant tenant)
    {
        var company = tenant.Preferences().TryGetValue(CompanyGroup, out var stored) && stored.ValueKind == JsonValueKind.Object ? stored : default;
        string Option(string name) => company.ValueKind == JsonValueKind.Object && company.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!.Trim()
            : string.Empty;
        var street = Option("street").Length > 0 ? Option("street") : Option("address_line_1");
        var name = tenant.LegalName;
        values["Company.Name"] = name;
        values["Company.VatNumber"] = tenant.VatNumber ?? tenant.UidNumber ?? string.Empty;
        values["Company.Address"] = $"{street} {Option("house_number")}".Trim();
        values["Company.Zip"] = Option("postal_code");
        values["Company.City"] = Option("city").Length > 0 ? Option("city") : Option("address_line_2");
        values["Company.Country"] = tenant.Country;
        values["Company.Phone"] = Option("phone");
        values["Company.Email"] = Option("email");
        values["Brand.Name"] = name;
    }

    private static void AddBrand(Dictionary<string, string> values, TenantLetterheadProfile profile)
    {
        values["Brand.Name"] = profile.BrandName;
        values["Brand.IbanChf"] = profile.IbanChf ?? string.Empty;
        values["Brand.IbanEur"] = profile.IbanEur ?? string.Empty;
        values["Brand.QrIban"] = profile.QrIban ?? string.Empty;
    }

    private async Task<PrintCompanyData> ReadCoreAsync(Guid? letterheadProfileId, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        var images = new Dictionary<string, PrintImage>(StringComparer.Ordinal);
        if (tenantProvider.TenantId is not { } tenantId)
        {
            return new PrintCompanyData(values, images);
        }

        if (await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) is { } tenant)
        {
            AddCompany(values, tenant);
        }

        if (await ProfileAsync(letterheadProfileId, cancellationToken).ConfigureAwait(false) is { } profile)
        {
            AddBrand(values, profile);
            await AddLogoAsync(values, images, tenantId, "Brand.Logo", profile.LogoAssetPath, cancellationToken).ConfigureAwait(false);
            await AddLogoAsync(values, images, tenantId, "Brand.SecondaryLogo", profile.SecondaryLogoPath, cancellationToken).ConfigureAwait(false);
        }

        return new PrintCompanyData(values, images);
    }

    private async Task<TenantLetterheadProfile?> ProfileAsync(Guid? id, CancellationToken cancellationToken)
    {
        return id is { } profileId
            ? await letterheads.GetByIdAsync(profileId, cancellationToken).ConfigureAwait(false)
            : (await letterheads.ListAsync(profile => profile.IsDefault, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }

    private async Task AddLogoAsync(Dictionary<string, string> values, Dictionary<string, PrintImage> images, Guid tenantId, string path, string? stored, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return;
        }

        var bytes = await assets.ReadAsync(tenantId, stored, cancellationToken).ConfigureAwait(false);
        if (bytes is { Length: > 0 })
        {
            values[path] = stored;
            images[path] = new PrintImage(Path.GetFileName(stored), bytes);
        }
    }
}
