// <copyright file="FailOaiWebhookEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Records that a callback could not be applied; sent in a new scope, so no partial change is saved.</summary>
/// <param name="Id">The identifier.</param>
public sealed record FailOaiWebhookEventCommand(Guid Id) : IRequest<bool>;
