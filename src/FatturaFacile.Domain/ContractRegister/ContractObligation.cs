// <copyright file="ContractObligation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// An obligation or a milestone of a contract of the register (table "contract_obligations"), with a due day, an owner and a
/// reminder. A milestone can carry an amount (a payment or the value of a deliverable). The stored state is open, completed or
/// waived; an open item past its due day is overdue, which is derived and never stored.
/// </summary>
public sealed class ContractObligation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>The longest closing note.</summary>
    public const int NoteMaxLength = 1000;

    /// <summary>The number of days before the due day a reminder is raised, when none is given.</summary>
    public const int DefaultRemindDaysBefore = 7;

    /// <summary>The highest number of reminder days.</summary>
    public const int MaxRemindDaysBefore = 365;

    /// <summary>The length of an ISO 4217 currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractObligation"/> class, open.
    /// </summary>
    /// <param name="contractKind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="type">The kind of item, see <see cref="ContractObligationTypes"/>.</param>
    /// <param name="title">The title.</param>
    /// <param name="dueDate">The due day.</param>
    public ContractObligation(string contractKind, Guid contractId, string type, string title, DateOnly dueDate)
    {
        ContractKind = CatalogText.Required(contractKind, ContractAlert.ContractKindMaxLength, nameof(contractKind));
        ContractId = contractId;
        Type = Known(type, ContractObligationTypes.All, nameof(type));
        Title = CatalogText.Required(title, TitleMaxLength, nameof(title));
        DueDate = dueDate;
        ResponsibleParty = ContractObligationTypes.OwnParty;
        RemindDaysBefore = DefaultRemindDaysBefore;
        Status = ContractObligationStatuses.Open;
    }

    /// <summary>Initializes a new instance of the <see cref="ContractObligation"/> class for the persistence layer.</summary>
    private ContractObligation()
    {
        ContractKind = string.Empty;
        Type = ContractObligationTypes.Obligation;
        Title = string.Empty;
        ResponsibleParty = ContractObligationTypes.OwnParty;
        Status = ContractObligationStatuses.Open;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of contract: customer or supplier.</summary>
    public string ContractKind { get; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the kind of item.</summary>
    public string Type { get; private set; }

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets who is in charge: "own" or "counterparty".</summary>
    public string ResponsibleParty { get; private set; }

    /// <summary>Gets the user in charge.</summary>
    public Guid? OwnerUserId { get; private set; }

    /// <summary>Gets the due day.</summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>Gets the amount of a milestone.</summary>
    public decimal? Amount { get; private set; }

    /// <summary>Gets the currency of the amount.</summary>
    public string? Currency { get; private set; }

    /// <summary>Gets the state, see <see cref="ContractObligationStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the number of days before the due day the reminder is raised.</summary>
    public int RemindDaysBefore { get; private set; }

    /// <summary>Gets when the reminder was raised.</summary>
    public DateTime? RemindedAt { get; private set; }

    /// <summary>Gets when the item was completed or waived.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets the user who completed or waived the item.</summary>
    public Guid? CompletedBy { get; private set; }

    /// <summary>Gets the note written when the item was closed.</summary>
    public string? CompletionNote { get; private set; }

    /// <summary>Gets a value indicating whether the item is still open.</summary>
    public bool IsOpen => string.Equals(Status, ContractObligationStatuses.Open, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the details of a new item.</summary>
    /// <param name="details">The details; no party means the company itself and no window means the default.</param>
    public void Describe(ContractObligationDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        Description = details.Description;
        ResponsibleParty = details.ResponsibleParty is null ? ContractObligationTypes.OwnParty : Known(details.ResponsibleParty, ContractObligationTypes.Parties, nameof(details));
        OwnerUserId = details.OwnerUserId;
        Amount = details.Amount;
        Currency = details.Currency;
        RemindDaysBefore = details.RemindDaysBefore ?? DefaultRemindDaysBefore;
    }

    /// <summary>
    /// Changes an open item. A new due day or a new reminder window arms the reminder again.
    /// </summary>
    /// <param name="type">The kind of item.</param>
    /// <param name="title">The title.</param>
    /// <param name="dueDate">The due day.</param>
    /// <param name="details">The details; no party and no window keep the stored values.</param>
    public void Revise(string type, string title, DateOnly dueDate, ContractObligationDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        var window = details.RemindDaysBefore ?? RemindDaysBefore;
        var rearm = DueDate != dueDate || RemindDaysBefore != window;
        Type = Known(type, ContractObligationTypes.All, nameof(type));
        Title = CatalogText.Required(title, TitleMaxLength, nameof(title));
        DueDate = dueDate;
        Description = details.Description;
        ResponsibleParty = details.ResponsibleParty is null ? ResponsibleParty : Known(details.ResponsibleParty, ContractObligationTypes.Parties, nameof(details));
        OwnerUserId = details.OwnerUserId;
        Amount = details.Amount;
        Currency = details.Currency;
        RemindDaysBefore = window;
        RemindedAt = rearm ? null : RemindedAt;
    }

    /// <summary>Closes the item as completed or waived.</summary>
    /// <param name="outcome">"completed" or "waived".</param>
    /// <param name="at">When it was closed.</param>
    /// <param name="by">Who closed it, or null.</param>
    /// <param name="note">The closing note, or null.</param>
    public void Close(string outcome, DateTime at, Guid? by, string? note)
    {
        Status = Known(outcome, [ContractObligationStatuses.Completed, ContractObligationStatuses.Waived], nameof(outcome));
        CompletedAt = at;
        CompletedBy = by;
        CompletionNote = note;
    }

    /// <summary>Checks whether the item is open and past its due day.</summary>
    /// <param name="today">The day on the calendar of the company.</param>
    /// <returns>True when the item is overdue.</returns>
    public bool IsOverdue(DateOnly today) => IsOpen && DueDate < today;

    private static string Known(string value, IReadOnlyList<string> allowed, string parameterName) =>
        allowed.Contains(value, StringComparer.Ordinal) ? value : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not accepted.");
}
