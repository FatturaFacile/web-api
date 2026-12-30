// <copyright file="ListRecipientCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Lists the reduced-withholding declarations of a recipient.</summary>
/// <param name="RecipientId">The recipient.</param>
public sealed record ListRecipientCertificatesQuery(Guid RecipientId) : IRequest<IReadOnlyList<RecipientCertificateDto>>;
