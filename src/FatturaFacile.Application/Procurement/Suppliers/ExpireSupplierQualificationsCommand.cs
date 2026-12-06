// <copyright file="ExpireSupplierQualificationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Expires the qualification of every supplier that may order but has a mandatory document that has run out
/// ("POST /procurement/supplier-qualifications/expire").
/// </summary>
public sealed record ExpireSupplierQualificationsCommand : ICommand<ExpiredQualificationsDto>, ITransactionalRequest;
