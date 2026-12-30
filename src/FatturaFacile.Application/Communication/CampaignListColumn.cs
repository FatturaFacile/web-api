// <copyright file="CampaignListColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A merge field of a recipient list.</summary>
/// <param name="Name">The name to write between double braces.</param>
/// <param name="Header">The heading of the column as entered.</param>
public sealed record CampaignListColumn(string Name, string Header);
