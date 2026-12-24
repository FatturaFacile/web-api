// <copyright file="TaxInstallmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The lifecycle of a Swiss installment.</summary>
public static class TaxInstallmentStatuses
{
    /// <summary>Planned from the estimate.</summary>
    public const string Planned = "planned";

    /// <summary>Billed by the authority.</summary>
    public const string Billed = "billed";

    /// <summary>Partly paid.</summary>
    public const string PartiallyPaid = "partially_paid";

    /// <summary>Paid.</summary>
    public const string Paid = "paid";

    /// <summary>Past due and open.</summary>
    public const string Overdue = "overdue";
}
