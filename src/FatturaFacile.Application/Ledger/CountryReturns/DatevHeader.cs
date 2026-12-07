// <copyright file="DatevHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// What the header of a DATEV booking batch file says.
/// </summary>
/// <param name="ConsultantNumber">The DATEV consultant number (Beraternummer).</param>
/// <param name="ClientNumber">The DATEV client number (Mandantennummer).</param>
/// <param name="AccountLength">The length of the general ledger account numbers (4 to 8).</param>
/// <param name="From">The first day of the batch.</param>
/// <param name="To">The last day of the batch.</param>
/// <param name="Created">The instant the file is created at (UTC).</param>
/// <param name="Currency">The accounting currency.</param>
public sealed record DatevHeader(int ConsultantNumber, int ClientNumber, int AccountLength, DateOnly From, DateOnly To, DateTime Created, string Currency);
