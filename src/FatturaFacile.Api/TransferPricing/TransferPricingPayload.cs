// <copyright file="TransferPricingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Api.TransferPricing;

/// <summary>Reads the bodies of the requests of the transfer pricing module.</summary>
public static class TransferPricingPayload
{
    private const string Driver = "driver_certified_values";

    /// <summary>Reads the body of <see cref="SaveAgreementCommand"/>.</summary>
    /// <param name="id">The agreement to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAgreementCommand> AgreementAsync(Guid? id, JsonElement body, IValidator<SaveAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAgreementCommand
        {
            Id = id,
            GroupId = reader.ReadGuid(body, "group_id"),
            ProviderCompanyId = reader.ReadGuid(body, "provider_company_id"),
            RecipientCompanyId = reader.ReadGuid(body, "recipient_company_id"),
            RecipientTenantId = reader.ReadGuid(body, "recipient_tenant_id"),
            RecipientContactId = reader.ReadGuid(body, "recipient_contact_id"),
            ContractCode = reader.ReadString(body, "contract_code"),
            Title = reader.ReadString(body, "title"),
            ServiceCategory = reader.ReadString(body, "service_category"),
            TpMethod = reader.ReadString(body, "tp_method"),
            MarkupPercentage = reader.ReadDecimal(body, "markup_percentage"),
            AllocationDriver = reader.ReadString(body, "allocation_driver"),
            DriverCertifiedValues = ReadDriver(reader, body),
            BenefitTestDescription = reader.ReadString(body, "benefit_test_description"),
            SharedCostCenterIds = reader.ReadNullableGuidList(body, "shared_cost_center_ids"),
            ClassificationRules = ReadRules(reader, body),
            Currency = reader.ReadString(body, "currency"),
            VatRate = reader.ReadDecimal(body, "vat_rate"),
            JurisdictionAxis = reader.ReadString(body, "jurisdiction_axis"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordBenefitTestCommand"/>.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordBenefitTestCommand> BenefitTestAsync(Guid id, JsonElement body, IValidator<RecordBenefitTestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var verified = reader.ReadBoolean(body, "verified").Value;
        var description = reader.ReadString(body, "description").Value;
        List<BenefitCheckInput>? checklist = null;
        if (reader.ReadArray(body, "checklist").Value is { } items)
        {
            checklist = [];
            for (var index = 0; index < items.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"checklist.{index}.");
                checklist.Add(new BenefitCheckInput(
                    reader.ReadString(items[index], "key", prefix + "key").Value,
                    reader.ReadBoolean(items[index], "checked", prefix + "checked").Value,
                    reader.ReadString(items[index], "evidence_note", prefix + "evidence_note").Value));
            }
        }

        return reader.EnsureTypesAsync(new RecordBenefitTestCommand(id, verified, description, checklist), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveBenchmarkCommand"/>.</summary>
    /// <param name="id">The study to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBenchmarkCommand> BenchmarkAsync(Guid? id, JsonElement body, IValidator<SaveBenchmarkCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveBenchmarkCommand
        {
            Id = id,
            ServiceCategory = reader.ReadString(body, "service_category"),
            TpMethod = reader.ReadString(body, "tp_method"),
            ProfitLevelIndicator = reader.ReadString(body, "profit_level_indicator"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            JurisdictionAxis = reader.ReadString(body, "jurisdiction_axis"),
            StudyReference = reader.ReadString(body, "study_reference"),
            SampleSize = reader.ReadInt(body, "sample_size"),
            MinValue = reader.ReadDecimal(body, "min_value"),
            Q1Value = reader.ReadDecimal(body, "q1_value"),
            MedianValue = reader.ReadDecimal(body, "median_value"),
            Q3Value = reader.ReadDecimal(body, "q3_value"),
            MaxValue = reader.ReadDecimal(body, "max_value"),
            Notes = reader.ReadString(body, "notes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<DriverCertificationDto?> ReadDriver(JsonFieldReader reader, JsonElement body)
    {
        var structure = reader.ReadStructure(body, Driver);
        DriverCertificationDto? driver = null;
        if (structure.Value is { } element)
        {
            driver = new DriverCertificationDto(
                reader.ReadDecimal(element, "value", Driver + ".value").Value,
                reader.ReadString(element, "certified_by", Driver + ".certified_by").Value,
                reader.ReadDateOnly(element, "certified_at", Driver + ".certified_at").Value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                reader.ReadString(element, "period", Driver + ".period").Value,
                reader.ReadString(element, "source", Driver + ".source").Value);
        }

        return structure.HasValue ? new Optional<DriverCertificationDto?>(driver) : default;
    }

    private static Optional<IReadOnlyList<ClassificationRuleDto>?> ReadRules(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "classification_rules");
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is not { } items)
        {
            return new Optional<IReadOnlyList<ClassificationRuleDto>?>(value: null);
        }

        var rules = new List<ClassificationRuleDto>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"classification_rules.{index}.");
            var match = new Dictionary<string, string>(StringComparer.Ordinal);
            if (reader.ReadStructure(items[index], "match", prefix + "match").Value is { } element)
            {
                foreach (var key in TransferPricingVocabulary.RuleMatchKeys)
                {
                    if (reader.ReadString(element, key, prefix + "match." + key).Value is { } value)
                    {
                        match[key] = value;
                    }
                }
            }

            rules.Add(new ClassificationRuleDto(match, reader.ReadString(items[index], "classification", prefix + "classification").Value ?? string.Empty));
        }

        return new Optional<IReadOnlyList<ClassificationRuleDto>?>(rules);
    }
}
