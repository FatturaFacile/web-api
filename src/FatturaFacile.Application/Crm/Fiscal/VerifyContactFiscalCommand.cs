// <copyright file="VerifyContactFiscalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Verifies the fiscal identifier of a contact and stamps the verification on it ("POST
/// /api/v1/crm/contacts/{id}/fiscal/verify"). Only Italian and Swiss contacts can be verified.
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
public sealed record VerifyContactFiscalCommand(Guid ContactId) : ICommand<ContactFiscalVerificationDto>, ITransactionalRequest;
