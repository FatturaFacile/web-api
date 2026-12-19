// <copyright file="SaveRequisitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="SaveRequisitionCommand"/> with the rules of Laravel "StorePurchaseRequisitionRequest" and
/// "UpdatePurchaseRequisitionRequest" (and the legacy Procurement module requests for the legacy routes).
/// </summary>
public sealed class SaveRequisitionCommandValidator : OptionalFieldValidator<SaveRequisitionCommand>
{
    private static readonly string[] V1Urgencies = ["low", "normal", "high", "critical"];

    private static readonly string[] LegacyUrgencies = ["low", "medium", "high", "emergency"];

    private static readonly string[] Currencies = ["CHF", "EUR"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveRequisitionCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock (the legacy delivery date cannot be in the past).</param>
    /// <param name="projects">The projects (the project of the header and of the lines must be of the company).</param>
    public SaveRequisitionCommandValidator(Abstractions.IDateTimeProvider clock, IProjectLookup projects)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(projects);
        Text(c => c.Title, "title", PurchaseRequisition.TitleMaxLength);
        Text(c => c.EconomicJustification, "economic_justification", PurchaseRequisition.TextMaxLength);
        Text(c => c.Notes, "notes", PurchaseRequisition.TextMaxLength);
        _ = RuleFor(c => c.Urgency.Value)
            .Must((c, urgency) => (c.Legacy ? LegacyUrgencies : V1Urgencies).Contains(urgency!, StringComparer.Ordinal))
            .WithMessage("The selected urgency is invalid.")
            .When(c => c.Urgency.Value is not null || (c.Legacy && c.Id is null))
            .OverridePropertyName("urgency");
        _ = RuleFor(c => c.Currency.Value)
            .Must((c, currency) => c.Legacy ? currency!.Length == 3 : Currencies.Contains(currency!, StringComparer.OrdinalIgnoreCase))
            .WithMessage(c => c.Legacy ? "The currency field must be 3 characters." : "The currency must be CHF or EUR.")
            .When(c => c.Currency.Value is not null)
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.RequestedDeliveryDate.Value)
            .NotNull()
            .WithMessage("The required by date field is required.")
            .When(c => c.Legacy && c.Id is null)
            .OverridePropertyName("required_by_date");
        _ = RuleFor(c => c.RequestedDeliveryDate.Value)
            .Must(date => date >= DateOnly.FromDateTime(clock.UtcNow))
            .WithMessage("The required by date field must be a date after or equal to today.")
            .When(c => c.Legacy && c.Id is null && c.RequestedDeliveryDate.Value is not null)
            .OverridePropertyName("required_by_date");
        _ = RuleFor(c => c.Lines.Value)
            .NotNull()
            .WithMessage("The lines field is required.")
            .When(c => c.Id is null || c.Lines.HasValue)
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = When(c => c.Lines.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Lines.Value).Custom((lines, context) => ValidateLines(lines!, context.InstanceToValidate.Legacy, context)));
        this.CheckLookups((command, failures, cancellationToken) => CheckProjectsAsync(projects, command, failures, cancellationToken));
    }

    private static async Task CheckProjectsAsync(IProjectLookup projects, SaveRequisitionCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (command.ProjectId.Value is { } header && !await projects.ExistsAsync(header, cancellationToken).ConfigureAwait(false))
        {
            failures.Add(new ValidationFailure("project_id", "The selected project id is invalid."));
        }

        var lines = command.Lines.Value;
        for (var index = 0; lines is not null && index < lines.Count; index++)
        {
            if (lines[index].ProjectId is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
            {
                failures.Add(new ValidationFailure("lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".project_id", "The selected project id is invalid."));
            }
        }
    }

    private static void ValidateLines(IReadOnlyList<RequisitionLineInput> lines, bool legacy, ValidationContext<SaveRequisitionCommand> context)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var key = "lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
            if (line.ItemType is not null && !RequisitionLineStatuses.ItemTypes.Contains(line.ItemType, StringComparer.Ordinal))
            {
                context.AddFailure(key + "item_type", "The selected item type is invalid.");
            }

            if (StatusMatch.Is(line.ItemType, RequisitionLineStatuses.CatalogItem) && line.CatalogItemId is null)
            {
                context.AddFailure(key + "catalog_item_id", "A catalog item is required for a catalog line.");
            }

            var describable = line.CatalogItemId is not null && !legacy;
            if (!describable && string.IsNullOrWhiteSpace(line.Description))
            {
                context.AddFailure(key + "description", "The description is required.");
            }

            if (line.Quantity is not > 0m)
            {
                context.AddFailure(key + (legacy ? "quantity_requested" : "quantity"), "The quantity must be greater than zero.");
            }

            if (line.EstimatedUnitPrice is < 0m || (legacy && line.EstimatedUnitPrice is null))
            {
                context.AddFailure(key + "estimated_unit_price", "The estimated unit price must be zero or more.");
            }

            if (legacy && string.IsNullOrWhiteSpace(line.UnitOfMeasure))
            {
                context.AddFailure(key + "uom", "The uom field is required.");
            }
        }
    }
}
