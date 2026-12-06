// <copyright file="CreditStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The credit standing and risk rating values stored on a customer credit profile, and the checks of an order.
/// </summary>
public static class CreditStatuses
{
    /// <summary>The customer is in good standing.</summary>
    public const string Good = "good";

    /// <summary>The customer has overdue invoices but is not blocked.</summary>
    public const string Warning = "warning";

    /// <summary>The exposure is over the credit limit: the customer is on credit hold.</summary>
    public const string Hold = "hold";

    /// <summary>The customer is blocked because of the overdue invoices.</summary>
    public const string Blocked = "blocked";

    /// <summary>Low risk rating.</summary>
    public const string RiskLow = "low";

    /// <summary>Medium risk rating.</summary>
    public const string RiskMedium = "medium";

    /// <summary>High risk rating.</summary>
    public const string RiskHigh = "high";

    /// <summary>Critical risk rating.</summary>
    public const string RiskCritical = "critical";

    /// <summary>The credit check of an order passed.</summary>
    public const string OrderApproved = "approved";

    /// <summary>The credit check of an order failed in "warn" mode.</summary>
    public const string OrderWarning = "warning";

    /// <summary>The credit check of an order failed in "block" mode: the order is on hold.</summary>
    public const string OrderOnHold = "on_hold";

    /// <summary>The credit check mode "block": a failed check puts the order on hold.</summary>
    public const string ModeBlock = "block";

    /// <summary>The credit check mode "warn": a failed check only warns.</summary>
    public const string ModeWarn = "warn";

    /// <summary>The credit check mode "off": no check.</summary>
    public const string ModeOff = "off";

    /// <summary>The type of the holds the credit check places on an order.</summary>
    public const string HoldTypeCreditLimit = "credit_limit";

    /// <summary>The status of a hold that is in force.</summary>
    public const string HoldActive = "active";

    /// <summary>The status of a hold that was released.</summary>
    public const string HoldReleased = "released";
}
