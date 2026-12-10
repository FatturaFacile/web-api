// <copyright file="UpdateTenantPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Changes the plan of a company and the overrides of its people limits. Only the fields sent change.
/// </summary>
/// <param name="TenantId">The company.</param>
public sealed record UpdateTenantPlanCommand(Guid TenantId) : ICommand<TenantPlanDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the plan code.
    /// </summary>
    public Optional<string?> PlanCode { get; init; }

    /// <summary>
    /// Gets the maximum number of active people (1 to 1000000); <see langword="null"/> follows the plan.
    /// </summary>
    public Optional<int?> MaxUsers { get; init; }

    /// <summary>
    /// Gets the maximum number of custom roles (0 to 100000); <see langword="null"/> follows the plan.
    /// </summary>
    public Optional<int?> MaxCustomRoles { get; init; }
}
