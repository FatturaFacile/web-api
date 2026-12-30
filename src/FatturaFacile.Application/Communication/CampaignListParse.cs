// <copyright file="CampaignListParse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A recipient list read from text.</summary>
/// <param name="Columns">The merge fields.</param>
/// <param name="EmailColumn">The name of the field of the address.</param>
/// <param name="Rows">The accepted rows, one value per field.</param>
/// <param name="Issues">The refused rows.</param>
/// <param name="Duplicates">The rows left out because the address already appears.</param>
public sealed record CampaignListParse(
    IReadOnlyList<CampaignListColumn> Columns,
    string EmailColumn,
    IReadOnlyList<IReadOnlyList<string>> Rows,
    IReadOnlyList<CampaignListIssue> Issues,
    int Duplicates);
