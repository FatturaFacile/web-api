// <copyright file="UpdateOfficeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Replaces an enforcement office.</summary>
public sealed record UpdateOfficeCommand : OfficeFields, ICommand<EnforcementOfficeDto>, ITransactionalRequest
{
    /// <summary>Gets the office.</summary>
    public Guid Id { get; init; }
}
