// <copyright file="GetRecipientSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets a posted compensation.</summary>
/// <param name="Id">The settlement.</param>
public sealed record GetRecipientSettlementQuery(Guid Id) : IRequest<RecipientSettlementDto>;
