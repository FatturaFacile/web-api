<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\RimType;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Check a tire set into the hotel: vehicle, season, brand, size, DOT, the tread depth of the four wheels, rims and the storage tariff.
 */
final class CheckInTireSetRequest extends FormRequest
{
    use WorkshopTireShopRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $depth = ['nullable', 'numeric', 'min:0', 'max:15'];

        return [
            'vehicle_id' => ['required', 'uuid', $this->inTenant('wts_vehicles')],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'season_type' => ['required', Rule::enum(SeasonType::class)],
            'tire_brand' => ['nullable', 'string', 'max:80'],
            'tire_model' => ['nullable', 'string', 'max:120'],
            'tire_size' => ['required', 'string', 'max:30'],
            'dot_code' => ['nullable', 'string', 'max:12'],
            'tread_depth_fl_mm' => $depth,
            'tread_depth_fr_mm' => $depth,
            'tread_depth_rl_mm' => $depth,
            'tread_depth_rr_mm' => $depth,
            'with_rims' => ['nullable', 'boolean'],
            'rim_type' => ['nullable', Rule::enum(RimType::class)],
            'rim_condition_notes' => ['nullable', 'string', 'max:2000'],
            'storage_fee_tariff_id' => ['nullable', 'uuid', $this->inTenantOrGlobal('wts_storage_tariffs')],
            'warehouse_location_bin_id' => ['nullable', 'uuid', $this->inTenant('warehouse_bins', false)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
