// <copyright file="ShelfLifeViolationException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A pick breaks a shelf-life or first-expired-first-out rule and no authorised override came with it (the legacy "ShelfLifeViolation"):
/// 422 when the rule is a hard block, 409 when a manager can confirm it, 403 when the override was not authorised. The problem carries the
/// violations, the lots and the requirement, so the client can show what to confirm.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the last one carries the status and the payload.")]
public sealed class ShelfLifeViolationException : DomainException
{
    /// <summary>
    /// The code of a pick that a hard block refuses.
    /// </summary>
    public const string HardBlockCode = "inventory_shelf_life_hard_block";

    /// <summary>
    /// The code of a pick that needs the confirmation of a manager.
    /// </summary>
    public const string ConfirmationRequiredCode = "inventory_shelf_life_confirmation_required";

    /// <summary>
    /// The code of an override that no manager authorised.
    /// </summary>
    public const string NotAuthorizedCode = "inventory_shelf_life_override_not_authorized";

    private const int UnprocessableStatus = 422;

    private const int ConflictStatus = 409;

    private const int ForbiddenStatus = 403;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShelfLifeViolationException"/> class.
    /// </summary>
    public ShelfLifeViolationException()
        : this(HardBlockCode, "Shelf-life or FEFO rule violated.", UnprocessableStatus, CustomerShelfLifeRule.HardBlock, new Dictionary<string, object?>(StringComparer.Ordinal))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShelfLifeViolationException"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    public ShelfLifeViolationException(string message)
        : this(HardBlockCode, message, UnprocessableStatus, CustomerShelfLifeRule.HardBlock, new Dictionary<string, object?>(StringComparer.Ordinal))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShelfLifeViolationException"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public ShelfLifeViolationException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Status = UnprocessableStatus;
        Severity = CustomerShelfLifeRule.HardBlock;
        Payload = new Dictionary<string, object?>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShelfLifeViolationException"/> class.
    /// </summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The message.</param>
    /// <param name="status">The HTTP status of the problem.</param>
    /// <param name="severity">The severity of the violation.</param>
    /// <param name="payload">What the client needs to show the violation.</param>
    public ShelfLifeViolationException(string code, string message, int status, string severity, IReadOnlyDictionary<string, object?> payload)
        : base(code, message, parameters: null)
    {
        Status = status;
        Severity = severity;
        Payload = payload;
    }

    /// <summary>
    /// Gets the HTTP status of the problem.
    /// </summary>
    public int Status { get; }

    /// <summary>
    /// Gets the severity of the violation: "hard_block" or "warn_with_override".
    /// </summary>
    public string Severity { get; }

    /// <summary>
    /// Gets what the client needs to show the violation (violations, selected lot, recommended lot and requirement).
    /// </summary>
    public IReadOnlyDictionary<string, object?> Payload { get; }

    /// <summary>
    /// Creates the refusal of a pick that a hard block forbids.
    /// </summary>
    /// <param name="evaluation">What is wrong with the pick.</param>
    /// <returns>The error (422).</returns>
    public static ShelfLifeViolationException Blocked(PickShelfLifeEvaluation evaluation) =>
        new(HardBlockCode, "This pick breaks a shelf-life or FEFO rule and needs a manager override.", UnprocessableStatus, CustomerShelfLifeRule.HardBlock, PayloadOf(evaluation));

    /// <summary>
    /// Creates the refusal of a pick that needs the confirmation of a manager.
    /// </summary>
    /// <param name="evaluation">What is wrong with the pick.</param>
    /// <returns>The error (409).</returns>
    public static ShelfLifeViolationException ConfirmationRequired(PickShelfLifeEvaluation evaluation) =>
        new(ConfirmationRequiredCode, "This pick breaks a shelf-life or FEFO rule: confirm it with a manager authorization.", ConflictStatus, CustomerShelfLifeRule.WarnWithOverride, PayloadOf(evaluation));

    /// <summary>
    /// Creates the refusal of an override that no manager authorised.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ShelfLifeViolationException NotAuthorized() =>
        new(NotAuthorizedCode, "The override was not authorized by a manager.", ForbiddenStatus, CustomerShelfLifeRule.HardBlock, new Dictionary<string, object?>(StringComparer.Ordinal));

    private static Dictionary<string, object?> PayloadOf(PickShelfLifeEvaluation evaluation) => new(StringComparer.Ordinal)
    {
        ["violations"] = evaluation.Violations,
        ["selected_lot"] = evaluation.SelectedLot,
        ["recommended_lot"] = evaluation.RecommendedLot,
        ["requirement"] = evaluation.Requirement,
    };
}
