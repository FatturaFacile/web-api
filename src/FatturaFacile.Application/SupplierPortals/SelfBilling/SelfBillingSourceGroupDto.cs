// <copyright file="SelfBillingSourceGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The unbilled sources of one agreement.</summary>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="AgreementNumber">The agreement number.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Items">The items.</param>
public sealed record SelfBillingSourceGroupDto(Guid AgreementId, string AgreementNumber, Guid SupplierId, string SourceType, string Currency, IReadOnlyList<SelfBillingSourceDto> Items);
