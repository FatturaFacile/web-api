// <copyright file="ISupplierComplianceGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The compliance gate of the payments: refuses to pay a supplier that has a blocking document issue (a missing or expired
/// certificate). The supplier qualification module owns the rules; the default implementation lets every payment through.
/// </summary>
public interface ISupplierComplianceGate
{
    /// <summary>
    /// Refuses the payment of a supplier that cannot be paid.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the supplier may be paid.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The supplier cannot be paid.</exception>
    public Task AssertCanBePaidAsync(Guid supplierId, CancellationToken cancellationToken);
}
