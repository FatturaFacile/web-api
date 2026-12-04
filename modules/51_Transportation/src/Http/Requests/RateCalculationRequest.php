<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\Transportation\Models\TmsTariffSurcharge;

/**
 * Payload of a rate calculation. Zones can be given by name or resolved from the country and postcode of each address (the postcode wins).
 */
final class RateCalculationRequest extends TransportationFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'carrier_id' => ['required', 'uuid', Rule::exists('tms_carriers', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')],
            'weight_kg' => ['required', 'numeric', 'gt:0', 'max:9999999'],
            'volume_cbm' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'loading_meters' => ['nullable', 'numeric', 'min:0', 'max:9999'],
            'distance_km' => ['nullable', 'numeric', 'min:0', 'max:99999'],
            'origin_zone' => ['nullable', 'string', 'max:30'],
            'destination_zone' => ['nullable', 'string', 'max:30'],
            'origin_country' => ['nullable', 'string', 'size:2'],
            'origin_postcode' => ['nullable', 'string', 'max:12'],
            'destination_country' => ['nullable', 'string', 'size:2'],
            'destination_postcode' => ['nullable', 'string', 'max:12'],
            'surcharges' => ['nullable', 'array', 'max:10'],
            'surcharges.*' => ['string', Rule::in(TmsTariffSurcharge::OnRequest)],
            'date' => ['nullable', 'date_format:Y-m-d'],
            'currency' => ['nullable', 'string', 'size:3'],
        ];
    }
}
