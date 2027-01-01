// <copyright file="ICompanyRegistryGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The public company registries: Zefix (CH) and the EU VIES VAT service.</summary>
public interface ICompanyRegistryGateway
{
    /// <summary>Searches Zefix by UID or name.</summary>
    /// <param name="uid">The nine digits of the UID, or <see langword="null"/>.</param>
    /// <param name="name">The name, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies; <see langword="null"/> when the registry is not available.</returns>
    public Task<IReadOnlyList<RegistryCompany>?> SearchZefixAsync(string? uid, string? name, CancellationToken cancellationToken);

    /// <summary>Checks a VAT number with VIES.</summary>
    /// <param name="countryCode">The country.</param>
    /// <param name="vatNumber">The number without the country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer; <see langword="null"/> when the service is not available.</returns>
    public Task<ViesAnswer?> CheckVatAsync(string countryCode, string vatNumber, CancellationToken cancellationToken);
}
