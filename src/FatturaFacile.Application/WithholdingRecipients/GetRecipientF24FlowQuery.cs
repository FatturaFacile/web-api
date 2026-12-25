// <copyright file="GetRecipientF24FlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets the F24 preview of a month.</summary>
/// <param name="Month">The month, "yyyy-MM".</param>
public sealed record GetRecipientF24FlowQuery(string? Month) : IRequest<RecipientF24PreviewDto>;
