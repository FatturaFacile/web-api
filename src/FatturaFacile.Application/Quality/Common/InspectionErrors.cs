// <copyright file="InspectionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Common;

/// <summary>The errors of control plans and inspections.</summary>
public static class InspectionErrors
{
    /// <summary>The control plan does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PlanNotFound() => new("quality_control_plan_not_found", "Control plan not found.", parameters: null);

    /// <summary>The inspection does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InspectionNotFound() => new("quality_inspection_not_found", "Inspection not found.", parameters: null);

    /// <summary>The plan code is used.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanCodeTaken() => new("quality_plan_code_taken", "code", "A control plan with this code already exists.");

    /// <summary>The plan cannot change its parameters.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanParametersLocked() =>
        new("quality_plan_parameters_locked", "parameters", "Inspections already used this plan: create a new version to change its parameters.");

    /// <summary>The plan cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanInUse() => new("quality_plan_in_use", "id", "Inspections already used this plan: deactivate it instead.");

    /// <summary>The plan is not active.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanInactive() => new("quality_plan_inactive", "control_plan_id", "The control plan is not active.");

    /// <summary>The plan belongs to another stage.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanStageMismatch() => new("quality_plan_stage_mismatch", "control_plan_id", "The control plan applies to another stage.");

    /// <summary>No active plan applies.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoApplicablePlan() => new("quality_no_applicable_plan", "trigger_stage", "No active control plan applies to this product at this stage.");

    /// <summary>The plan has neither product nor category.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanScopeRequired() => new("quality_plan_scope_required", "product_id", "Choose a product or a product category.");

    /// <summary>The periodic sampling has no interval.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SamplingEveryNRequired() => new("quality_sampling_every_n_required", "sampling_every_n", "Enter every how many units one is checked.");

    /// <summary>The AQL sampling has no valid AQL.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AqlRequired() => new("quality_aql_required", "aql", "Choose an AQL of the ISO 2859-1 series.");

    /// <summary>The lower limit exceeds the upper one.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitsInverted() => new("quality_tolerance_limits_inverted", "parameters", "The lower limit is above the upper limit.");

    /// <summary>The inspection cannot change.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InspectionClosed() => new("quality_inspection_closed", "status", "The inspection is completed or cancelled.");

    /// <summary>Only failed inspections can be conceded.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OnlyFailedConceded() => new("quality_only_failed_conceded", "status", "Only a failed inspection can be conceded.");

    /// <summary>The parameter is not of the plan.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ParameterNotInPlan() => new("quality_parameter_not_in_plan", "measurements", "A parameter does not belong to the control plan.");

    /// <summary>The sample index exceeds the sample.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SampleOutOfRange() => new("quality_sample_out_of_range", "measurements", "A sample index is outside the sample size.");

    /// <summary>A quantitative check has no value.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MeasuredValueRequired() => new("quality_measured_value_required", "measurements", "Enter the measured value.");

    /// <summary>A visual check has no outcome.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PassFailRequired() => new("quality_pass_fail_required", "measurements", "Enter pass or fail.");

    /// <summary>A file check has no file.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EvidenceFileRequired() => new("quality_evidence_file_required", "measurements", "Attach the file before passing this check.");

    /// <summary>Some parameters have no measurement.</summary>
    /// <param name="names">The parameter names.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MeasurementsIncomplete(string names) =>
        new("quality_measurements_incomplete", "complete", $"Some parameters have no measurement: {names}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["parameters"] = names });

    /// <summary>This check takes no file.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ParameterTakesNoFile() => new("quality_parameter_takes_no_file", "parameter_id", "This check takes no file.");

    /// <summary>Only a passed or conceded inspection gets a certificate.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InspectionNotReleased() => new("quality_inspection_not_released", "status", "Only a passed or conceded inspection gets a certificate.");

    /// <summary>The NCR already has a disposition or is closed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NcrAlreadyDispositioned() => new("quality_ncr_already_dispositioned", "disposition", "The NCR already has a disposition or is closed.");

    /// <summary>Decide the disposition before closing the NCR.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NcrNotDispositioned() => new("quality_ncr_not_dispositioned", "status", "Decide the disposition before closing the NCR.");

    /// <summary>A critical NCR needs a concluded 8D analysis before it is closed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CriticalNcrRequiresEightD() => new("quality_critical_ncr_requires_8d", "status", "A critical NCR needs a closed 8D investigation before it is closed.");

    /// <summary>Enter the affected quantity of the NCR.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DispositionQuantityRequired() => new("quality_disposition_quantity_required", "quantity", "Enter the affected quantity of the NCR.");

    /// <summary>A rework needs the product of the NCR.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReworkProductMissing() => new("quality_rework_product_missing", "disposition", "A rework needs the product of the NCR.");

    /// <summary>The product is not a manufactured item.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReworkItemNotManufactured() => new("quality_rework_item_not_manufactured", "disposition", "The product is not a manufactured item.");

    /// <summary>A write-off needs the lot and the bin of the goods.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ScrapStockUnresolved() => new("quality_scrap_stock_unresolved", "disposition", "A write-off needs the lot and the bin of the goods.");

    /// <summary>No goods receipt line can be found for this return.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SupplierReturnSourceMissing() => new("quality_supplier_return_source_missing", "disposition", "No goods receipt line can be found for this return.");

    /// <summary>A control chart needs a quantitative parameter.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ParameterNotQuantitative() => new("quality_parameter_not_quantitative", "parameter_id", "A control chart needs a quantitative parameter.");

    /// <summary>Certificate not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CertificateNotFound() => new("quality_certificate_not_found", "Certificate not found.", parameters: null);

    /// <summary>Parameter not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ParameterNotFound() => new("quality_parameter_not_found", "Parameter not found.", parameters: null);

    /// <summary>The answer to references that do not exist.</summary>
    /// <param name="failures">The failures by field.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException InvalidReferences(IEnumerable<ValidationFailure> failures) =>
        new(failures.GroupBy(f => f.PropertyName, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(f => f.ErrorMessage)], StringComparer.Ordinal));
}
