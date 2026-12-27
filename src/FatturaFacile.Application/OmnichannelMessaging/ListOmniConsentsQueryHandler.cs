// <copyright file="ListOmniConsentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListOmniConsentsQuery"/>.</summary>
/// <param name="consents">The consents.</param>
/// <param name="register">The consent register.</param>
/// <param name="country">The company country.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListOmniConsentsQueryHandler(IRepository<OmniContactConsent> consents, OmniConsents register, OmniTenantCountry country, IGridQuery grid)
    : IRequestHandler<ListOmniConsentsQuery, GridResult<OmniConsentDto>>
{
    private static readonly GridColumnMap<OmniContactConsent> Columns = new GridColumnMap<OmniContactConsent>()
        .Add("id", c => c.Id)
        .Add("phone_e164", c => c.PhoneE164)
        .Add("channel_type", c => c.ChannelType)
        .Add("utility_opt_in", c => c.UtilityOptIn)
        .Add("marketing_opt_in", c => c.MarketingOptIn)
        .Add("consent_source", c => c.ConsentSource)
        .Add("recorded_at", c => c.RecordedAt);

    /// <inheritdoc/>
    public Task<GridResult<OmniConsentDto>> Handle(ListOmniConsentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OmniConsentDto>> HandleCoreAsync(ListOmniConsentsQuery request, CancellationToken cancellationToken)
    {
        var source = consents.Query();
        if (!string.IsNullOrWhiteSpace(request.PhoneE164))
        {
            var phone = OmniPhoneNumbers.Normalize(request.PhoneE164, await country.GetAsync(cancellationToken).ConfigureAwait(false)) ?? request.PhoneE164;
            source = source.Where(c => c.PhoneE164 == phone);
        }

        if (request.ContactId is { } contact)
        {
            source = source.Where(c => c.ContactId == contact);
        }

        var ordered = source.OrderByDescending(c => c.RecordedAt).ThenByDescending(c => c.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OmniConsentDto>(result.Values!);
        }

        var page = result.Page!;
        var items = page.Items.Select(register.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<OmniConsentDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
