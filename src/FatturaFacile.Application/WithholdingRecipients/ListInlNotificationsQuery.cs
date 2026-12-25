// <copyright file="ListInlNotificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Lists the INL communications of a recipient, latest work first.</summary>
/// <param name="RecipientId">The recipient.</param>
public sealed record ListInlNotificationsQuery(Guid RecipientId) : IRequest<IReadOnlyList<RecipientInlNotificationDto>>;
