// <copyright file="CalendarSyncDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>The directions of a calendar binding.</summary>
public static class CalendarSyncDirections
{
    /// <summary>Events travel both ways.</summary>
    public const string BiDirectional = "bi_directional";

    /// <summary>Events only leave the ERP.</summary>
    public const string ErpToCalendarOnly = "erp_to_calendar_only";

    /// <summary>The longest direction value.</summary>
    public const int MaxLength = 30;
}
