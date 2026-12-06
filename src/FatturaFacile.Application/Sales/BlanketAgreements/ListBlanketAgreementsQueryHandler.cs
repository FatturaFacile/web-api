// <copyright file="ListBlanketAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="ListBlanketAgreementsQuery"/> (Laravel "BlanketAgreementController::index"): the rows carry the customer
/// name and the days to expiry but no lines; "expiring_within_days" keeps the active agreements ending within that many days.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBlanketAgreementsQueryHandler(
    IRepository<BlanketAgreement> agreements,
    IRepository<Contact> contacts,
    ITenantCalendar calendar,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListBlanketAgreementsQuery, GridResult<BlanketAgreementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BlanketAgreementDto>> Handle(ListBlanketAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BlanketAgreementDto>> HandleCoreAsync(ListBlanketAgreementsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var query = agreements.Query();
        if (request.ContactId is { } contactId)
        {
            query = query.Where(a => a.ContactId == contactId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(a => a.Status == status);
        }

        if (int.TryParse(request.ExpiringWithinDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) && days != 0)
        {
            var limit = today.AddDays(days);
            query = query.Where(a => a.Status == BlanketAgreementStatuses.Active && a.ValidTo <= limit);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(a => a.ValidFrom).ThenBy(a => a.AgreementNumber).ThenBy(a => a.Id),
            BlanketAgreementListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<BlanketAgreementDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var contactIds = page.Items.Select(a => a.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.CompanyName);
        return result.Map(agreement => agreement with
        {
            CustomerName = names.GetValueOrDefault(agreement.ContactId),
            DaysToExpiry = BlanketAgreementAssembler.DaysToExpiry(today, agreement.ValidTo),
        });
    }
}
