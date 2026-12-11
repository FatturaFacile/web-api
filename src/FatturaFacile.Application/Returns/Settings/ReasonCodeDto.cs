// <copyright file="ReasonCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// A reason code of the returns settings (Laravel "ReasonCodeResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Label">The label.</param>
/// <param name="IsDefect">Whether the reason is a defect of the goods.</param>
/// <param name="IsActive">Whether a new return can use the code.</param>
public sealed record ReasonCodeDto(Guid Id, string Code, string Label, bool IsDefect, bool IsActive)
{
    /// <summary>
    /// Builds the view of a reason code.
    /// </summary>
    /// <param name="reason">The reason code.</param>
    /// <returns>The view.</returns>
    public static ReasonCodeDto From(ReturnReasonCode reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return new ReasonCodeDto(reason.Id, reason.Code, reason.Label, reason.IsDefect, reason.IsActive);
    }
}
