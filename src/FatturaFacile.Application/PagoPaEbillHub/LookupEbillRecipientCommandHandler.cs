// <copyright file="LookupEbillRecipientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Handles <see cref="LookupEbillRecipientCommand"/>: the network is asked through the gateway of the biller profile, the answer is
/// kept as the subscription of the customer and written to the eBill directory of the customer, where the payload builder reads it.
/// </summary>
/// <param name="store">The biller profiles.</param>
/// <param name="contacts">The customers.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="gateways">The eBill gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings of the hub.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LookupEbillRecipientCommandHandler(
    EbillBillerStore store,
    IRepository<Contact> contacts,
    IRepository<EbillRecipientSubscription> subscriptions,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    IDateTimeProvider clock,
    IOptions<PagoPaEbillHubOptions> options,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LookupEbillRecipientCommand, EbillSubscriptionDto>
{
    /// <inheritdoc/>
    public Task<EbillSubscriptionDto> Handle(LookupEbillRecipientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StatusOf(ParticipantRecord? record) => record?.Status switch
    {
        EbillParticipantStatuses.Enrolled => EbillSubscriptionStatuses.Active,
        EbillParticipantStatuses.PendingOptIn => EbillSubscriptionStatuses.PendingConsent,
        EbillParticipantStatuses.Suspended => EbillSubscriptionStatuses.Blocked,
        _ => EbillSubscriptionStatuses.NotSubscribed,
    };

    private static ParticipantLookupCriteria Criteria(LookupEbillRecipientCommand request, Contact? customer) => request switch
    {
        { EbillAccountId: { } account } => ParticipantLookupCriteria.Create(EbillLookupTypes.ParticipantId, account) ?? throw HubErrors.NothingToLookUp(),
        { Uid: { } uid } => ParticipantLookupCriteria.Create(EbillLookupTypes.Uid, uid) ?? throw HubErrors.InvalidUid(),
        { Email: { } email } => ParticipantLookupCriteria.Create(EbillLookupTypes.Email, email) ?? throw HubErrors.NothingToLookUp(),
        _ => FromCustomer(customer) ?? throw HubErrors.NothingToLookUp(),
    };

    private static ParticipantLookupCriteria? FromCustomer(Contact? customer) =>
        customer is null
            ? null
            : Candidate(EbillLookupTypes.ParticipantId, customer.EbillRecipientId)
                ?? Candidate(EbillLookupTypes.Uid, customer.UidNumber)
                ?? Candidate(EbillLookupTypes.Email, customer.Email);

    private static ParticipantLookupCriteria? Candidate(string type, string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : ParticipantLookupCriteria.Create(type, value);

    private async Task<EbillSubscriptionDto> HandleCoreAsync(LookupEbillRecipientCommand request, CancellationToken cancellationToken)
    {
        var profile = await store.FindAsync(request.BillerProfileId!.Value, cancellationToken).ConfigureAwait(false) ?? throw HubErrors.InvalidBiller();
        Contact? customer = null;
        if (request.CustomerId is { } customerId)
        {
            customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false);
            if (customer is not { IsDeleted: false })
            {
                throw HubErrors.InvalidCustomer();
            }
        }

        var criteria = Criteria(request, customer);
        var now = clock.UtcNow;
        var existing = await FindSubscriptionAsync(customer, profile, cancellationToken).ConfigureAwait(false);
        if (!request.ForceRefresh && existing?.LastVerifiedAt is { } verified && verified > now.AddHours(-Math.Max(1, options.Value.LookupCacheHours)))
        {
            return mapper.Map<EbillSubscriptionDto>(existing);
        }

        var record = await gateways.For(profile.Provider)
            .LookupParticipantAsync(EbillBillerConnection.Target(profile, secrets), criteria, cancellationToken)
            .ConfigureAwait(false);
        var status = StatusOf(record);
        var answer = existing ?? new EbillRecipientSubscription { BillerProfileId = profile.Id };
        answer.EbillAccountId = record?.ParticipantId;
        answer.LookupEmail = string.Equals(criteria.Type, EbillLookupTypes.Email, StringComparison.Ordinal) ? criteria.Value : answer.LookupEmail;
        answer.LookupUid = string.Equals(criteria.Type, EbillLookupTypes.Uid, StringComparison.Ordinal) ? criteria.Value : answer.LookupUid;
        answer.SubscriptionStatus = status;
        answer.StandingApprovalActive = profile.StandingApprovalEnabled && string.Equals(status, EbillSubscriptionStatuses.Active, StringComparison.Ordinal);
        answer.LastVerifiedAt = now;
        if (customer is null)
        {
            return mapper.Map<EbillSubscriptionDto>(answer) with { Id = null, CustomerId = null };
        }

        answer.CustomerId = customer.Id;
        if (existing is null)
        {
            await subscriptions.AddAsync(answer, cancellationToken).ConfigureAwait(false);
        }

        customer.RecordEbillDirectory(record?.ParticipantId, record?.Status ?? EbillParticipantStatuses.NotEnrolled, record?.ChannelType, now);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EbillSubscriptionDto>(answer);
    }

    private async Task<EbillRecipientSubscription?> FindSubscriptionAsync(Contact? customer, EbillBillerProfile profile, CancellationToken cancellationToken)
    {
        if (customer is null)
        {
            return null;
        }

        var customerId = customer.Id;
        var profileId = profile.Id;
        var rows = await subscriptions.ListAsync(s => s.CustomerId == customerId && s.BillerProfileId == profileId, cancellationToken).ConfigureAwait(false);
        var first = rows.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).FirstOrDefault();
        return first is null ? null : await subscriptions.GetByIdAsync(first.Id, cancellationToken).ConfigureAwait(false);
    }
}
