// <copyright file="GetItalianVatPlafondMonitorQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Handles <see cref="GetItalianVatPlafondMonitorQuery"/>.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="clock">The clock.</param>
public sealed class GetItalianVatPlafondMonitorQueryHandler(
    IRepository<DeclarationOfIntent> declarations,
    IRepository<Contact> contacts,
    IDateTimeProvider clock) : IRequestHandler<GetItalianVatPlafondMonitorQuery, ItalianVatPlafondMonitorDto>
{
    private const decimal Full = 100m;

    private const decimal WarningThreshold = 80m;

    /// <inheritdoc/>
    public Task<ItalianVatPlafondMonitorDto> Handle(GetItalianVatPlafondMonitorQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StatusOf(DeclarationOfIntent declaration, DateOnly today, decimal usage) => declaration switch
    {
        { IsRevoked: true } => "revoked",
        _ when today > declaration.ValidTo => "expired",
        _ when today < declaration.ValidFrom => "not_yet_valid",
        _ => usage >= Full ? "exhausted" : "active",
    };

    private static string AlertOf(string status, decimal usage) => status switch
    {
        "revoked" or "expired" or "exhausted" => "critical",
        _ => usage >= WarningThreshold ? "warning" : "ok",
    };

    private static ItalianVatPlafondMonitorRowDto RowOf(DeclarationOfIntent declaration, string contactName, DateOnly today)
    {
        var usage = declaration.PlafondAmount > 0m ? ItalianVatMoney.Round2(declaration.ConsumedAmount * Full / declaration.PlafondAmount) : 0m;
        var status = StatusOf(declaration, today, usage);
        return new ItalianVatPlafondMonitorRowDto(
            declaration.Id,
            declaration.ContactId,
            contactName,
            declaration.ProtocolNumber,
            declaration.ValidFrom,
            declaration.ValidTo,
            ItalianVatMoney.Round2(declaration.PlafondAmount),
            ItalianVatMoney.Round2(declaration.ConsumedAmount),
            ItalianVatMoney.Round2(declaration.ResidualAmount),
            usage,
            status,
            AlertOf(status, usage),
            declaration.ValidTo.DayNumber - today.DayNumber);
    }

    private async Task<ItalianVatPlafondMonitorDto> HandleCoreAsync(GetItalianVatPlafondMonitorQuery query, CancellationToken cancellationToken)
    {
        var year = query.Year!.Value;
        var today = query.AsOf ?? DateOnly.FromDateTime(clock.UtcNow);
        var found = await declarations.ListAsync(d => d.Direction == DeclarationDirections.Received && d.Year == year, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(d => d.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var rows = found
            .OrderBy(d => d.ValidFrom)
            .ThenBy(d => d.Id)
            .Select(d => RowOf(d, names.GetValueOrDefault(d.ContactId, string.Empty), today))
            .ToList();
        var plafond = found.Sum(d => d.PlafondAmount);
        var consumed = found.Sum(d => d.ConsumedAmount);
        var totals = new ItalianVatPlafondTotalsDto(
            ItalianVatMoney.Round2(plafond),
            ItalianVatMoney.Round2(consumed),
            ItalianVatMoney.Round2(plafond - consumed));
        return new ItalianVatPlafondMonitorDto(year, today, rows, totals);
    }
}
