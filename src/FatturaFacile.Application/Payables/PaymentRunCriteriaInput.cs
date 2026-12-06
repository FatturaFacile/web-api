// <copyright file="PaymentRunCriteriaInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The body of the payment run preview and creation as the client sent it (Laravel "PaymentRunCriteriaRequest"): an absent field
/// stays absent, so the validators can tell a missing field from an empty one.
/// </summary>
public sealed record PaymentRunCriteriaInput
{
    /// <summary>
    /// Gets the currency (three letters).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the cutoff date: the invoices due by then are proposed.
    /// </summary>
    public Optional<string?> CutoffDate { get; init; }

    /// <summary>
    /// Gets the date the transfers are made; today or later.
    /// </summary>
    public Optional<string?> ExecutionDate { get; init; }

    /// <summary>
    /// Gets the bank account the run is paid from.
    /// </summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the cash discount is taken when it is available (true when absent).
    /// </summary>
    public Optional<bool?> IncludeSkonto { get; init; }

    /// <summary>
    /// Gets a value indicating whether the credit notes are offset (true when absent).
    /// </summary>
    public Optional<bool?> NetCreditNotes { get; init; }

    /// <summary>
    /// Gets the suppliers the run is restricted to (UUIDs as text, so a malformed one is reported by its position).
    /// </summary>
    public Optional<IReadOnlyList<string>?> SupplierIds { get; init; }

    /// <summary>
    /// Gets the invoices picked one by one (UUIDs as text).
    /// </summary>
    public Optional<IReadOnlyList<string>?> ItemIds { get; init; }

    /// <summary>
    /// Gets the credit notes that may be offset (UUIDs as text).
    /// </summary>
    public Optional<IReadOnlyList<string>?> SetOffIds { get; init; }

    /// <summary>
    /// Gets the notes of the run.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Resolves the validated body into the criteria of the planner (Laravel "PaymentRunCriteriaRequest::criteria").
    /// </summary>
    /// <returns>The criteria.</returns>
    public PayableBatchCriteria ToCriteria() => new(
        (PayableInputs.Text(Currency.Value) ?? string.Empty).ToUpperInvariant(),
        PayableInputs.Day(CutoffDate.Value)!.Value,
        PayableInputs.Day(ExecutionDate.Value)!.Value,
        !IncludeSkonto.HasValue || IncludeSkonto.Value == true,
        Ids(SupplierIds),
        Ids(ItemIds),
        Ids(SetOffIds),
        !NetCreditNotes.HasValue || NetCreditNotes.Value == true,
        BankAccountId.Value,
        PayableInputs.Text(Notes.Value));

    private static List<Guid>? Ids(Optional<IReadOnlyList<string>?> list) =>
        list.Value is null ? null : [.. list.Value.Select(id => PayableInputs.Id(id)!.Value)];
}
