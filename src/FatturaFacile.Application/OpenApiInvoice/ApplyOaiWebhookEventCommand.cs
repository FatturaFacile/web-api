// <copyright file="ApplyOaiWebhookEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Applies one stored callback; used by the worker.</summary>
/// <param name="Id">The identifier.</param>
public sealed record ApplyOaiWebhookEventCommand(Guid Id) : IRequest<bool>;
