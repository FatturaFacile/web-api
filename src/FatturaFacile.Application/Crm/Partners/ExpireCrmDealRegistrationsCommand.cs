// <copyright file="ExpireCrmDealRegistrationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Expires the approved registrations whose protection ended.</summary>
public sealed record ExpireCrmDealRegistrationsCommand : ICommand<CrmDealsExpiredDto>, ITransactionalRequest;
