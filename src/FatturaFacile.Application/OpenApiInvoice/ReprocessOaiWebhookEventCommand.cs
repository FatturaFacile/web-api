// <copyright file="ReprocessOaiWebhookEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Applies a callback again by hand.</summary>
/// <param name="Id">The identifier.</param>
public sealed record ReprocessOaiWebhookEventCommand(Guid Id) : IRequest<OaiWebhookEventDto>;
