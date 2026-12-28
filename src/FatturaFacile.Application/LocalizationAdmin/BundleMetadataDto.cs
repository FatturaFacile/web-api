// <copyright file="BundleMetadataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Details of a customised or protected text.</summary>
/// <param name="DefaultSystemValue">The system text.</param>
/// <param name="CustomTenantValue">The company text.</param>
/// <param name="IsOverridden">Whether the company changed it.</param>
/// <param name="IsFiscalProtected">Whether it is protected.</param>
/// <param name="ProtectionMode">"BLOCK", "WARN" or <see langword="null"/>.</param>
/// <param name="ProtectionReasonKey">The reason.</param>
/// <param name="ModuleScope">The module.</param>
/// <param name="Placeholders">The placeholders.</param>
public sealed record BundleMetadataDto(
    string? DefaultSystemValue,
    string? CustomTenantValue,
    bool IsOverridden,
    bool IsFiscalProtected,
    string? ProtectionMode,
    string? ProtectionReasonKey,
    string ModuleScope,
    IReadOnlyList<string> Placeholders);
