// <copyright file="SaveConsignmentAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Creates or changes an agreement.
/// </summary>
/// <param name="Id">The agreement to change; null to create.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="Direction">The direction.</param>
/// <param name="AgreementType">The type.</param>
/// <param name="FiscalJurisdiction">The jurisdiction.</param>
/// <param name="StatutoryMaxDaysLimit">The statutory days.</param>
/// <param name="AutoInvoiceOnExpiry">Whether the deadline invoices.</param>
/// <param name="MinStockThreshold">The restock threshold.</param>
/// <param name="MaxStockThreshold">The restock target.</param>
/// <param name="Status">The status.</param>
public sealed record SaveConsignmentAgreementCommand(
    Guid? Id,
    Optional<Guid?> PartnerId,
    Optional<string?> Direction,
    Optional<string?> AgreementType,
    Optional<string?> FiscalJurisdiction,
    Optional<int?> StatutoryMaxDaysLimit,
    Optional<bool?> AutoInvoiceOnExpiry,
    Optional<decimal?> MinStockThreshold,
    Optional<decimal?> MaxStockThreshold,
    Optional<string?> Status)
    : ICommand<ConsignmentAgreementDto>, ITransactionalRequest;
