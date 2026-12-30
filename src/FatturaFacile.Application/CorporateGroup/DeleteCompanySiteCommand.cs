// <copyright file="DeleteCompanySiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Deletes a site of a company (soft delete).</summary>
/// <param name="CompanyId">The company.</param>
/// <param name="SiteId">The site.</param>
public sealed record DeleteCompanySiteCommand(Guid CompanyId, Guid SiteId) : ICommand<Unit>, ITransactionalRequest;
