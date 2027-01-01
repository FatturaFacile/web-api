// <copyright file="ResolveRtiTermsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The terms that would apply to a dispatch.</summary>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="On">The on.</param>
public sealed record ResolveRtiTermsQuery(Guid ContainerTypeId, string CounterpartyType, Guid? CounterpartyId, DateOnly? On) : IQuery<DemurrageTerms>;
