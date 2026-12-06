// <copyright file="ChangeBlanketAgreementStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Moves a blanket agreement along its life cycle: activates a draft (or resumes a suspended one), suspends an active one or
/// closes it ("POST /api/v1/blanket-agreements/{id}/activate", "suspend" and "close").
/// </summary>
/// <param name="Id">The agreement identifier.</param>
/// <param name="Target">The target status: "active", "suspended" or "closed".</param>
public sealed record ChangeBlanketAgreementStatusCommand(Guid Id, string Target) : ICommand<BlanketAgreementDto>, ITransactionalRequest;
