// <copyright file="ContractRegisterPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// Builds the views of the contract register.
/// </summary>
public static class ContractRegisterPresenter
{
    /// <summary>Builds the view of an obligation or milestone.</summary>
    /// <param name="obligation">The item.</param>
    /// <param name="today">The day on the calendar of the company, which decides whether the item is overdue.</param>
    /// <returns>The view.</returns>
    public static ContractObligationDto PresentObligation(ContractObligation obligation, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        return new ContractObligationDto(
            obligation.Id,
            obligation.ContractKind,
            obligation.ContractId,
            obligation.Type,
            obligation.Title,
            obligation.Description,
            obligation.ResponsibleParty,
            obligation.OwnerUserId,
            obligation.DueDate,
            obligation.Amount,
            obligation.Currency,
            obligation.Status,
            obligation.IsOverdue(today),
            obligation.RemindDaysBefore,
            obligation.RemindedAt,
            obligation.CompletedAt,
            obligation.CompletionNote);
    }

    /// <summary>Builds the view of an alert, labelled with its contract when the contract is known.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="labels">The number and the title of the known contracts by identifier.</param>
    /// <returns>The view.</returns>
    public static ContractAlertDto PresentAlert(ContractAlert alert, IReadOnlyDictionary<Guid, (string Number, string Title)> labels)
    {
        ArgumentNullException.ThrowIfNull(alert);
        ArgumentNullException.ThrowIfNull(labels);
        return labels.TryGetValue(alert.ContractId, out var label)
            ? PresentAlert(alert, label.Number, label.Title)
            : PresentAlert(alert, number: null, title: null);
    }

    /// <summary>Builds the view of an alert.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="number">The number of the contract, or null when it is not known.</param>
    /// <param name="title">The title of the contract, or null when it is not known.</param>
    /// <returns>The view.</returns>
    public static ContractAlertDto PresentAlert(ContractAlert alert, string? number, string? title)
    {
        ArgumentNullException.ThrowIfNull(alert);
        return new ContractAlertDto(
            alert.Id,
            alert.ContractKind,
            alert.ContractId,
            alert.AlertType,
            alert.DueOn,
            alert.Status,
            alert.IsAcknowledged,
            number,
            title,
            alert.AcknowledgedAt);
    }
}
