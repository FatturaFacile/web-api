<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiBranch\Domain\Enums\SurchargeType;

/** Create or change a geographic / regional price list, optionally with its item overrides. */
final class SaveGeoPriceListRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'code' => [$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('geographic_regional_price_lists', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:200'],
            'currency_code' => [$required, Rule::in(['CHF', 'EUR'])],
            'base_price_list_id' => ['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)],
            'region_canton_or_branch_list' => ['nullable', 'array'],
            'region_canton_or_branch_list.countries' => ['nullable', 'array'],
            'region_canton_or_branch_list.countries.*' => ['string', 'size:2'],
            'region_canton_or_branch_list.cantons' => ['nullable', 'array'],
            'region_canton_or_branch_list.cantons.*' => ['string', 'size:2'],
            'region_canton_or_branch_list.regions' => ['nullable', 'array'],
            'region_canton_or_branch_list.regions.*' => ['string', 'max:60'],
            'region_canton_or_branch_list.provinces' => ['nullable', 'array'],
            'region_canton_or_branch_list.provinces.*' => ['string', 'size:2'],
            'region_canton_or_branch_list.branch_ids' => ['nullable', 'array'],
            'region_canton_or_branch_list.branch_ids.*' => ['uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'regional_markup_or_discount_pct' => ['sometimes', 'numeric', 'between:-100,1000'],
            'transport_zone_surcharge_type' => ['sometimes', Rule::in(SurchargeType::values())],
            'transport_zone_surcharge_value' => ['sometimes', 'numeric', 'min:0'],
            'transport_zone_weight_tiers' => ['nullable', 'array'],
            'transport_zone_weight_tiers.*.up_to_kg' => ['nullable', 'numeric', 'gt:0'],
            'transport_zone_weight_tiers.*.amount' => ['required_with:transport_zone_weight_tiers', 'numeric', 'min:0'],
            'priority' => ['sometimes', 'integer', 'between:0,100000'],
            'valid_from' => ['nullable', 'date_format:Y-m-d'],
            'valid_to' => ['nullable', 'date_format:Y-m-d'],
            'is_active' => ['sometimes', 'boolean'],
            'overrides' => ['sometimes', 'array', 'max:5000'],
            'overrides.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'overrides.*.override_unit_price' => ['required', 'numeric', 'min:0'],
            'overrides.*.min_quantity' => ['nullable', 'numeric', 'gt:0'],
        ];
    }
}
