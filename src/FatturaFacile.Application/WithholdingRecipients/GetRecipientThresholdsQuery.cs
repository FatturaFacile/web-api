// <copyright file="GetRecipientThresholdsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets the progress of a recipient against the statutory limits.</summary>
/// <param name="Id">The recipient.</param>
/// <param name="Year">The year; the current one when not set.</param>
public sealed record GetRecipientThresholdsQuery(Guid Id, int? Year) : IRequest<RecipientThresholdsDto>;
