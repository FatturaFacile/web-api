// <copyright file="GetLimitProposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Gets the credit limit the latest score of a customer supports.</summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetLimitProposalQuery(Guid CustomerId) : IQuery<LimitProposalDto>;
