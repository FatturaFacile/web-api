// <copyright file="ListDueOaiWebhookEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the callbacks of the tenant waiting to be applied, oldest first.</summary>
public sealed record ListDueOaiWebhookEventsQuery : IRequest<IReadOnlyList<Guid>>;
