// <copyright file="OpenSupplierComplianceGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Infrastructure.Payables;

/// <summary>
/// The default compliance gate: the supplier qualification module (certificates, compliance overrides) is not ported, so every
/// supplier may be paid.
/// </summary>
public sealed class OpenSupplierComplianceGate : ISupplierComplianceGate
{
    /// <inheritdoc />
    public Task AssertCanBePaidAsync(Guid supplierId, CancellationToken cancellationToken) => Task.CompletedTask;
}
