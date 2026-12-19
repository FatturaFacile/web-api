// <copyright file="PayrollRunEventActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The actions recorded in the trail of a payroll run.</summary>
public static class PayrollRunEventActions
{
    /// <summary>The payslips were calculated.</summary>
    public const string Calculated = "calculated";

    /// <summary>The run was approved.</summary>
    public const string Approved = "approved";

    /// <summary>The run was closed.</summary>
    public const string Finalized = "finalized";

    /// <summary>The run was reopened.</summary>
    public const string Reopened = "reopened";

    /// <summary>The payslips were handed to the employees.</summary>
    public const string PayslipsDelivered = "payslips_delivered";

    /// <summary>The payment batches of the salaries were created.</summary>
    public const string PaymentBatchesCreated = "payment_batches_created";
}
