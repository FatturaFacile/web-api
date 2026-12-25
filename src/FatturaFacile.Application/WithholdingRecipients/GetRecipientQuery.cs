// <copyright file="GetRecipientQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets a recipient with its declarations and INL communications.</summary>
/// <param name="Id">The recipient.</param>
public sealed record GetRecipientQuery(Guid Id) : IRequest<RecipientDto>;
