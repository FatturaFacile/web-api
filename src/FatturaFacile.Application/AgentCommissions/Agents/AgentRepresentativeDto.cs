// <copyright file="AgentRepresentativeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// The sales representative of an agent profile.
/// </summary>
/// <param name="Id">The representative.</param>
/// <param name="RepCode">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="DefaultCommissionRate">The default rate, as text with two decimals.</param>
public sealed record AgentRepresentativeDto(Guid Id, string RepCode, string Name, string? Email, string DefaultCommissionRate)
{
    /// <summary>Builds the summary of a representative.</summary>
    /// <param name="representative">The representative.</param>
    /// <returns>The summary.</returns>
    public static AgentRepresentativeDto From(SalesRepresentative representative)
    {
        ArgumentNullException.ThrowIfNull(representative);
        return new AgentRepresentativeDto(
            representative.Id,
            representative.RepCode,
            representative.Name,
            representative.Email,
            DecimalText.Format(representative.DefaultCommissionRate, DecimalText.AmountScale));
    }
}
