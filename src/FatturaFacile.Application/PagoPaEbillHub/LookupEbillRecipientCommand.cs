// <copyright file="LookupEbillRecipientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Asks the network whether a customer receives the eBills of a biller, and keeps the answer.</summary>
/// <param name="BillerProfileId">The biller profile.</param>
/// <param name="CustomerId">The customer; its UID, e-mail address or eBill account is used when none is given.</param>
/// <param name="Email">The e-mail address to look up.</param>
/// <param name="Uid">The UID to look up.</param>
/// <param name="EbillAccountId">The eBill account to look up.</param>
/// <param name="ForceRefresh">Whether the network is asked again even when a recent answer is stored.</param>
public sealed record LookupEbillRecipientCommand(Guid? BillerProfileId, Guid? CustomerId, string? Email, string? Uid, string? EbillAccountId, bool ForceRefresh)
    : ICommand<EbillSubscriptionDto>, ITransactionalRequest;
