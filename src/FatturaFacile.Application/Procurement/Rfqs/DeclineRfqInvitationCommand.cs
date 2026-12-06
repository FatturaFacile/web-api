// <copyright file="DeclineRfqInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Declines an RFQ invitation from the bidding portal (Laravel "DeclineRfqInvitationCommand").
/// </summary>
/// <param name="Token">The invitation token.</param>
/// <param name="Reason">The reason, if any.</param>
public sealed record DeclineRfqInvitationCommand(string? Token, string? Reason) : ICommand<RfqInvitationDto>, ITransactionalRequest;
