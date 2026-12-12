// <copyright file="RegisterEffectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>
/// Handles <see cref="RegisterEffectCommand"/> (Laravel "EffectRegistry::register"): checks the party and the number, assesses the stamp
/// duty, links the schedule, books the entry and starts the audit trail.
/// </summary>
/// <param name="effects">The effects.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="events">The audit trail.</param>
/// <param name="stamps">The stamp rules.</param>
/// <param name="coverage">The schedule coverage.</param>
/// <param name="poster">The ledger entry.</param>
/// <param name="reader">The effect reader.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterEffectCommandHandler(
    IRepository<PortfolioEffect> effects,
    IRepository<Contact> contacts,
    IRepository<EffectLifecycleEvent> events,
    StampRuleResolver stamps,
    EffectCoverage coverage,
    EffectRegistrationPoster poster,
    EffectReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterEffectCommand, EffectDto>
{
    /// <inheritdoc/>
    public Task<EffectDto> Handle(RegisterEffectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EffectDto> HandleCoreAsync(RegisterEffectCommand request, CancellationToken cancellationToken)
    {
        var type = request.EffectType.Value!;
        var number = request.EffectNumber.Value!;
        var amount = StampDutyCalculator.Round(request.Amount.Value!.Value);
        var issued = request.IssueDate.Value!.Value;
        var partyId = await PartyAsync(request, type, cancellationToken).ConfigureAwait(false);
        if (await effects.AnyAsync(e => e.EffectType == type && e.EffectNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw BillsPortfolioErrors.DuplicateNumber(number);
        }

        var received = request.ReceivedOn.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var stamp = await stamps.AssessAsync(type, amount, request.StampDutyDeclared.Value, issued, country: null, cancellationToken).ConfigureAwait(false);
        var protocol = await ProtocolAsync(issued.Year, cancellationToken).ConfigureAwait(false);
        var effect = new PortfolioEffect(protocol, type, number, issued, request.DueDate.Value!.Value, amount, request.Currency.Value ?? "EUR");
        effect.SetParty(partyId);
        effect.Describe(EffectDetailRules.Merge(request, effect.Details()));
        effect.SetStamp(stamp);
        await effects.AddAsync(effect, cancellationToken).ConfigureAwait(false);

        await LinkScheduleAsync(effect, request, received, cancellationToken).ConfigureAwait(false);
        var entryId = await poster.PostAsync(effect, received, cancellationToken).ConfigureAwait(false);
        effect.LinkRegistrationEntry(entryId);

        var occurred = received.ToDateTime(TimeOnly.FromDateTime(clock.UtcNow), DateTimeKind.Utc);
        var registered = new EffectLifecycleEvent(effect.Id, EffectLifecycleEvent.Registered, EffectStatuses.InPortfolio, occurred);
        var financials = JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["stamp_duty_expected"] = stamp.Expected,
            ["stamp_duty_declared"] = stamp.Declared,
            ["stamp_duty_status"] = stamp.Status,
        });
        registered.Record(amount, financials, entryId, currentUser.UserId);
        await events.AddAsync(registered, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(effect.Id, cancellationToken).ConfigureAwait(false);
    }

    private Task LinkScheduleAsync(PortfolioEffect effect, RegisterEffectCommand request, DateOnly received, CancellationToken cancellationToken)
    {
        var rows = request.Allocations.Value ?? [];
        return string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal)
            ? coverage.CoverAsync(effect, [.. rows.Select(r => (r.InvoiceInstallmentId!.Value, r.Amount!.Value))], cancellationToken)
            : coverage.SettlePayablesAsync(effect, [.. rows.Select(r => (r.ApOpenItemId!.Value, r.Amount!.Value))], received, cancellationToken);
    }

    private async Task<Guid> PartyAsync(RegisterEffectCommand request, string type, CancellationToken cancellationToken)
    {
        var receivable = string.Equals(EffectTypes.DirectionOf(type), EffectDirections.Receivable, StringComparison.Ordinal);
        var id = (receivable ? request.CustomerId : request.SupplierId).Value!.Value;
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var allowed = receivable ? ContactTypes.ClientSide : ContactTypes.SupplierSide;
        var missing = receivable ? BillsPortfolioErrors.CustomerRequired() : BillsPortfolioErrors.SupplierRequired();
        return contact is not null && allowed.Contains(contact.Type, StringComparer.Ordinal) ? id : throw missing;
    }

    private async Task<string> ProtocolAsync(int year, CancellationToken cancellationToken)
    {
        // A concurrent registration that takes the same number fails on the unique index of the protocol.
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var count = await effects.CountAsync(e => e.IssueDate >= first && e.IssueDate <= last, cancellationToken).ConfigureAwait(false);
        return string.Create(CultureInfo.InvariantCulture, $"EF-{year}-{count + 1:D6}");
    }
}
