// <copyright file="ListDeliveryNotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Lists the delivery notes ("GET /api/v1/sales/delivery-notes"): newest document date first unless the grid sorts
/// differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Billable">Whether only the notes that can still be invoiced (neither draft nor invoiced) are listed.</param>
/// <param name="CustomFields">The custom field filters and sort.</param>
public sealed record ListDeliveryNotesQuery(GridRequest Grid, bool Billable = false, CustomFieldListQuery? CustomFields = null) : IQuery<GridResult<DeliveryNoteDto>>;
