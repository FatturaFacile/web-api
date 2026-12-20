// <copyright file="PrintTablePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>How a table of document lines is spread over pages.</summary>
/// <param name="Pages">The pages the table uses, in order.</param>
/// <param name="EndY">The bottom edge of the table on its last page, in millimetres from the top of the sheet.</param>
internal sealed record PrintTablePlan(IReadOnlyList<PrintTablePage> Pages, double EndY)
{
    /// <summary>The height of a table row.</summary>
    public const double RowHeightMm = 5.5d;

    /// <summary>The distance from the top of a continuation page to its table header.</summary>
    public const double TopMarginMm = 15d;

    /// <summary>Plans a table.</summary>
    /// <param name="firstTop">The top of the table on its first page.</param>
    /// <param name="lines">The number of document lines.</param>
    /// <param name="limit">The lowest position a row may reach.</param>
    /// <param name="carryForward">Whether a page that is followed by another one ends with a carried-forward row, and a continuation page starts with a brought-forward row.</param>
    /// <returns>The plan.</returns>
    public static PrintTablePlan Create(double firstTop, int lines, double limit, bool carryForward)
    {
        var pages = new List<PrintTablePage>();
        var next = Capacity(limit - TopMarginMm);
        var (index, top, capacity, brought) = (0, firstTop, Capacity(limit - firstTop), false);
        while (true)
        {
            var remaining = lines - index;
            var usable = Math.Max(1, capacity - (brought ? 1 : 0));
            if (remaining <= usable)
            {
                pages.Add(new PrintTablePage(index, remaining, brought, CarriedForward: false));
                return new PrintTablePlan(pages, top + ((1 + (brought ? 1 : 0) + remaining) * RowHeightMm));
            }

            var rows = carryForward ? Math.Max(1, usable - 1) : usable;
            pages.Add(new PrintTablePage(index, rows, brought, carryForward));
            (index, top, capacity, brought) = (index + rows, TopMarginMm, next, carryForward);
        }
    }

    private static int Capacity(double heightMm) => Math.Max(1, (int)Math.Floor((heightMm - RowHeightMm) / RowHeightMm));
}
