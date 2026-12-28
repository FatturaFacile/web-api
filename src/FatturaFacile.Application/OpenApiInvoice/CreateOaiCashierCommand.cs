// <copyright file="CreateOaiCashierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Creates a cashier at OpenAPI.com.</summary>
/// <param name="Email">The e-mail.</param>
/// <param name="Name">The name.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
public sealed record CreateOaiCashierCommand(string? Email, string? Name, string? FiscalId) : IRequest<OaiCashierDto>
{
    /// <summary>Describes the command without its personal data.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(CreateOaiCashierCommand);
}
