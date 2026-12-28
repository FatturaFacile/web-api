// <copyright file="RetailTerminalListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The columns of the till list.</summary>
public static class RetailTerminalListings
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PosTerminal> Terminals { get; } = new GridColumnMap<PosTerminal>()
        .Add("terminal_code", x => x.TerminalCode)
        .Add("name", x => x.Name)
        .Add("channel", x => x.Channel)
        .Add("is_active", x => x.IsActive);
}
