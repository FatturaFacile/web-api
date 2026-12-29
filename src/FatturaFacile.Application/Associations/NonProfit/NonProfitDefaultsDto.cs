// <copyright file="NonProfitDefaultsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>What the defaults created.</summary>
/// <param name="MembershipTypes">The membership categories created.</param>
/// <param name="FeePlans">The fee plans created.</param>
/// <param name="FamilyDiscount">A value indicating whether the family discount was created.</param>
/// <param name="Funds">The fund templates created.</param>
public sealed record NonProfitDefaultsDto(int MembershipTypes, int FeePlans, bool FamilyDiscount, int Funds);
