<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * The fiscal facts of a vehicle (as typed in the form, nothing is saved) for the preview of the monthly fringe benefit and of the VAT
 * and cost deductibility.
 */
final class FleetFiscalPreviewRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'fiscal_jurisdiction' => ['required', Rule::in(FiscalJurisdiction::values())],
            'powertrain_type' => ['required', Rule::in(PowertrainType::values())],
            'acquisition_type' => ['sometimes', Rule::in(AcquisitionType::values())],
            'usage_classification' => ['required', Rule::in(UsageClassification::values())],
            'make' => ['nullable', 'string', 'max:80'],
            'model' => ['nullable', 'string', 'max:80'],
            'co2_emissions_g_per_km' => ['nullable', 'integer', 'min:0', 'max:1000'],
            'aci_annual_tariff_per_km' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'purchase_or_catalog_price_gross' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'purchase_price_net_vat' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'assignment_date' => ['nullable', 'date_format:Y-m-d'],
            'registration_date' => ['nullable', 'date_format:Y-m-d'],
            'employee_monthly_withholding_gross' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'],
            'period' => ['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'assigned_days' => ['nullable', 'integer', 'min:1', 'max:31'],
            'expense_category' => ['nullable', Rule::in(ExpenseCategory::values())],
            'net_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'vat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
        ];
    }
}
