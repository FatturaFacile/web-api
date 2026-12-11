// <copyright file="QcRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// An incoming quality-control protocol.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ScopeType">The scope: item, item_category or supplier.</param>
/// <param name="ScopeId">The record of the scope.</param>
/// <param name="ScopeLabel">The display label of the record of the scope.</param>
/// <param name="IsRequired">Whether the goods of the scope need an incoming inspection.</param>
/// <param name="Notes">The notes.</param>
public sealed record QcRuleDto(Guid Id, string ScopeType, Guid ScopeId, string? ScopeLabel, bool IsRequired, string? Notes);
