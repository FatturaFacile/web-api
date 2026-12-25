// <copyright file="StatutoryFinancialPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Api.StatutoryFinancials;

/// <summary>Reads the bodies of the requests of the statutory financial statements.</summary>
public static class StatutoryFinancialPayload
{
    /// <summary>Reads the body of <see cref="SaveStatutoryDossierCommand"/>.</summary>
    /// <param name="id">The dossier to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveStatutoryDossierCommand> DossierAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveStatutoryDossierCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveStatutoryDossierCommand
        {
            Id = id,
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id"),
            ComparativePriorYearId = reader.ReadGuid(body, "comparative_prior_year_id"),
            Title = reader.ReadString(body, "title"),
            AccountingStandard = reader.ReadString(body, "accounting_standard"),
            RoundingToUnitMode = reader.ReadString(body, "rounding_to_unit_mode"),
            IncomeStatementMethod = reader.ReadString(body, "income_statement_method"),
            CashFlowMethod = reader.ReadString(body, "cash_flow_method"),
            Locale = reader.ReadString(body, "locale"),
            Currency = reader.ReadString(body, "currency"),
            ShareCapital = reader.ReadDecimal(body, "share_capital"),
            Options = reader.ReadStructure(body, "options"),
            Dividends = reader.ReadDecimal(body, "dividends"),
            OtherReserves = reader.ReadDecimal(body, "other_reserves"),
            CarriedForward = reader.ReadDecimal(body, "carried_forward"),
            HiddenReservesConfig = reader.ReadStructure(body, "hidden_reserves_config"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TransitionStatutoryDossierCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransitionStatutoryDossierCommand> TransitionAsync(
        Guid id,
        JsonElement body,
        IValidator<TransitionStatutoryDossierCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransitionStatutoryDossierCommand(id, reader.ReadString(body, "target").Value, reader.ReadString(body, "reference").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateStatutoryCashFlowCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateStatutoryCashFlowCommand> CashFlowAsync(
        Guid id,
        JsonElement body,
        IValidator<GenerateStatutoryCashFlowCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateStatutoryCashFlowCommand(id, reader.ReadString(body, "method").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PopulateStatutoryNotesCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PopulateStatutoryNotesCommand> PopulateAsync(
        Guid id,
        JsonElement body,
        IValidator<PopulateStatutoryNotesCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PopulateStatutoryNotesCommand(id, reader.ReadBoolean(body, "overwrite_narrative").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateStatutoryNotesCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateStatutoryNotesCommand> NotesAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateStatutoryNotesCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateStatutoryNotesCommand(id, reader.ReadStructure(body, "tables").Value, reader.ReadArray(body, "sections").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
