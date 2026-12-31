// <copyright file="GetLex398MonitorQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Handles <see cref="GetLex398MonitorQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="register">The register.</param>
public sealed class GetLex398MonitorQueryHandler(AssociationCapabilityGate gate, Lex398Register register)
    : IRequestHandler<GetLex398MonitorQuery, Lex398MonitorDto>
{
    /// <inheritdoc/>
    public Task<Lex398MonitorDto> Handle(GetLex398MonitorQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Status(decimal income, decimal? ceiling, decimal? warning, decimal? used)
    {
        return ceiling switch
        {
            null => "not_configured",
            { } limit when income > limit => "exceeded",
            _ => used >= warning ? "warning" : "within_ceiling",
        };
    }

    private async Task<Lex398MonitorDto> HandleCoreAsync(GetLex398MonitorQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var income = (await register.EntriesAsync(request.Year, cancellationToken).ConfigureAwait(false)).Sum(e => e.TaxableAmount);
        var (ceiling, source) = await register.ParameterAsync(Lex398Register.Ceiling, request.Year, cancellationToken).ConfigureAwait(false);
        var (warning, _) = await register.ParameterAsync(Lex398Register.WarningPercent, request.Year, cancellationToken).ConfigureAwait(false);
        decimal? used = ceiling is > 0m ? Math.Round(income * 100m / ceiling.Value, 2, MidpointRounding.ToZero) : null;

        var status = Status(income, ceiling, warning, used);

        return new Lex398MonitorDto(
            await register.EnabledAsync(cancellationToken).ConfigureAwait(false),
            request.Year,
            income,
            ceiling,
            warning,
            used,
            ceiling - income,
            status,
            source);
    }
}
