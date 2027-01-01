// <copyright file="ListOwnRfqAttachmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The tender documents the supplier may see.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
public sealed record ListOwnRfqAttachmentsQuery(string? Token, Guid RfqId) : IRequest<IReadOnlyList<OwnRfqAttachmentDto>>;
