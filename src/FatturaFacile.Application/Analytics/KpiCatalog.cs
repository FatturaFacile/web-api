// <copyright file="KpiCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.Analytics;

/// <summary>The registry of the indicators and of who may read them.</summary>
/// <param name="calculators">The calculators.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The company.</param>
public sealed class KpiCatalog(
    IEnumerable<IKpiCalculator> calculators,
    IModuleAccessGate gate,
    ICurrentUserService currentUser,
    ITenantProvider tenants)
{
    private readonly Dictionary<string, IKpiCalculator> _calculators = calculators.ToDictionary(c => c.Key, StringComparer.Ordinal);

    /// <summary>Gets an indicator.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The calculator.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the key is unknown.</exception>
    public IKpiCalculator Get(string key) =>
        _calculators.GetValueOrDefault(key) ?? throw AnalyticsErrors.UnknownIndicator();

    /// <summary>Whether the caller can read the module the indicator is drawn from.</summary>
    /// <param name="calculator">The indicator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when readable.</returns>
    public Task<bool> CanReadAsync(IKpiCalculator calculator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        return gate.AllowsAsync(currentUser.UserId, tenants.TenantId, calculator.RequiredModule, ModuleAccessLevel.Read, cancellationToken);
    }
}
