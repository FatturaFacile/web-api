// <copyright file="GetMessageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// One message with its proof, receipts, deadlines and attachments.
/// </summary>
/// <param name="Id">The message.</param>
public sealed record GetMessageQuery(
    Guid Id) : IRequest<MessageDetailDto>;
