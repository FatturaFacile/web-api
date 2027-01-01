// <copyright file="ConvertCrmOpportunityToProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Creates the project of a deal.</summary>
/// <param name="Id">The id.</param>
public sealed record ConvertCrmOpportunityToProjectCommand(Guid Id) : ICommand<CrmProjectLinkDto>, ITransactionalRequest;
