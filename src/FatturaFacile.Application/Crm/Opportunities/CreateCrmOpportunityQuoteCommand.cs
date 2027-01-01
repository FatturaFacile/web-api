// <copyright file="CreateCrmOpportunityQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Creates the sales quote of a deal.</summary>
/// <param name="Id">The id.</param>
public sealed record CreateCrmOpportunityQuoteCommand(Guid Id) : ICommand<CrmQuoteLinkDto>, ITransactionalRequest;
