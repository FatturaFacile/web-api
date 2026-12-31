// <copyright file="SaveAdrDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Creates or updates a driver certificate.</summary>
public sealed record SaveAdrDriverCommand : ICommand<AdrDriverCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the Id value.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the EmployeeId value.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the DriverName value.</summary>
    public Optional<string?> DriverName { get; init; }

    /// <summary>Gets the CfpAdrNumber value.</summary>
    public Optional<string?> CfpAdrNumber { get; init; }

    /// <summary>Gets the CfpAdrClasses value.</summary>
    public Optional<IReadOnlyList<string>?> CfpAdrClasses { get; init; }

    /// <summary>Gets the CfpAdrExpiryDate value.</summary>
    public Optional<DateOnly?> CfpAdrExpiryDate { get; init; }
}
