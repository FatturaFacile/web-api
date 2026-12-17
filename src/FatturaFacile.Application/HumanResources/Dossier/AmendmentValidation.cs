// <copyright file="AmendmentValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Field rules of a contract amendment.</summary>
public static class AmendmentValidation
{
    private const decimal MaxSalary = 999_999_999m;

    private static readonly string[] ContractTypes = ["permanent", "fixed_term", "apprenticeship", "contractor", "internship"];

    /// <summary>Checks the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, RecordAmendmentCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "change_type", command.ChangeType, Presence.Optional, 48);
        ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 500);
        ContractRules.Text(failures, "contract_number", command.ContractNumber, Presence.Optional, 80);
        ContractRules.OneOf(failures, "contract_type", command.ContractType, Presence.Optional, ContractTypes);
        ContractRules.Amount(failures, "fte_percentage", command.FtePercentage, Presence.Optional, 1m, 100m);
        ContractRules.Amount(failures, "weekly_hours", command.WeeklyHours, Presence.Optional, 1m, 60m);
        ContractRules.Amount(failures, "base_annual_salary", command.BaseAnnualSalary, Presence.Optional, 0m, MaxSalary);
        ContractRules.Amount(failures, "monthly_gross_salary", command.MonthlyGrossSalary, Presence.Optional, 0m, MaxSalary);
        ContractRules.Amount(failures, "hourly_rate", command.HourlyRate, Presence.Optional, 0m, MaxSalary);
        if (command.Currency.Or(fallback: null) is { } currency && !(currency.Length == 3 && currency.All(char.IsAsciiLetterUpper)))
        {
            ContractRules.Add(failures, "currency", "The currency field must be a three letter currency code.");
        }

        ContractRules.Amount(failures, "ch_ktg_ijm_rate", command.ChKtgIjmRate, Presence.Optional, 0m, 99m);
        ContractRules.Amount(failures, "it_irpef_municipal_surcharge_rate", command.ItIrpefMunicipalSurchargeRate, Presence.Optional, 0m, 99m);
        if (command.InstalmentsCount.Or(fallback: null) is < 12 or > 16)
        {
            ContractRules.Add(failures, "instalments_count", "The instalments count field must be between 12 and 16.");
        }

        Texts(failures, command);
    }

    private static void Texts(ICollection<ValidationFailure> failures, RecordAmendmentCommand command)
    {
        ContractRules.Text(failures, "work_location", command.WorkLocation, Presence.Optional, 160);
        ContractRules.Text(failures, "ch_quellensteuer_tariff_code", command.ChQuellensteuerTariffCode, Presence.Optional, 16);
        ContractRules.Text(failures, "ch_bvg_lpp_plan", command.ChBvgLppPlan, Presence.Optional, 120);
        ContractRules.Text(failures, "ch_uvg_laa_category", command.ChUvgLaaCategory, Presence.Optional, 64);
        ContractRules.Text(failures, "it_ccnl_name", command.ItCcnlName, Presence.Optional, 120);
        ContractRules.Text(failures, "it_ccnl_level", command.ItCcnlLevel, Presence.Optional, 40);
        ContractRules.Text(failures, "it_tfr_destination", command.ItTfrDestination, Presence.Optional, 64);
        ContractRules.Text(failures, "it_inps_matricola", command.ItInpsMatricola, Presence.Optional, 64);
        ContractRules.Text(failures, "it_inail_pat_code", command.ItInailPatCode, Presence.Optional, 64);
    }
}
