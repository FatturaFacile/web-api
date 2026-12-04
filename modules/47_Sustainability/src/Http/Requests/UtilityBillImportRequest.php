<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Sustainability\Support\ActivityCatalog;

/**
 * The metadata an OCR read of a utility bill produces: consumption, billing period, meter (POD for electricity, PDR for gas),
 * the green tariff and guarantee-of-origin flags and the OCR confidence.
 */
final class UtilityBillImportRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'supplier_name' => ['required', 'string', 'max:190'],
            'document_number' => ['nullable', 'string', 'max:120'],
            'document_id' => ['nullable', 'uuid'],
            'meter_id' => ['nullable', 'string', 'max:40'],
            'billing_period_start' => ['required', 'date_format:Y-m-d'],
            'billing_period_end' => ['required', 'date_format:Y-m-d', 'after_or_equal:billing_period_start'],
            'energy_type' => ['required', Rule::in(['electricity', 'natural_gas', 'district_heating', 'heating_oil', 'lpg'])],
            'quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999999'],
            'unit' => ['required', Rule::in(['kWh', 'Smc', 'l', 'kg'])],
            'region' => ['nullable', Rule::in(ActivityCatalog::Regions)],
            'green_tariff' => ['nullable', 'boolean'],
            'guarantee_of_origin' => ['nullable', 'boolean'],
            'supplier_emission_factor' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'ocr_confidence' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
