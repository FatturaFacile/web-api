// <copyright file="PortalBlockedWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The warning that orders and payments are on hold.</summary>
/// <param name="IsBlocked">Whether they are.</param>
/// <param name="HasActiveOverride">Whether the buyer lifted the block for now.</param>
/// <param name="MessageKey">The dictionary key of the warning.</param>
/// <param name="Documents">The documents that block.</param>
public sealed record PortalBlockedWarningDto(bool IsBlocked, bool HasActiveOverride, string? MessageKey, IReadOnlyList<BlockingIssueDto> Documents);
