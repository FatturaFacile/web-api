// <copyright file="TestMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds the real AutoMapper configuration of the platform module.
/// </summary>
public static class TestMapper
{
    public static MapperConfiguration CreateConfiguration() =>
        new(
            cfg =>
            {
                cfg.AddProfile<PlatformMappingProfile>();
                cfg.AddProfile<CorporateGroupMappingProfile>();
                cfg.AddProfile<OperationsMappingProfile>();
                cfg.AddProfile<SettingsMappingProfile>();
                cfg.AddProfile<CatalogMappingProfile>();
                cfg.AddProfile<CrmMappingProfile>();
                cfg.AddProfile<SalesMappingProfile>();
                cfg.AddProfile<InvoicingMappingProfile>();
                cfg.AddProfile<PurchasesMappingProfile>();
                cfg.AddProfile<BuyingMappingProfile>();
                cfg.AddProfile<InventoryMappingProfile>();
                cfg.AddProfile<PrivacyGovernanceMappingProfile>();
                cfg.AddProfile<IamMappingProfile>();
                cfg.AddProfile<BankingMappingProfile>();
                cfg.AddProfile<ItalianVatMappingProfile>();
                cfg.AddProfile<AiCognitiveMappingProfile>();
                cfg.AddProfile<AuditLedgerMappingProfile>();
                cfg.AddProfile<FatturaFacile.Application.Ledger.Periods.PeriodMappingProfile>();
            },
            NullLoggerFactory.Instance);

    public static IMapper Create() => CreateConfiguration().CreateMapper();
}
