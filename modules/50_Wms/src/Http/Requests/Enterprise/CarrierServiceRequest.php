<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Enterprise;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload to create or change the service level of a carrier, with its rate card.
 */
final class CarrierServiceRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carrier_services', 'code')],
            'name' => ['required', 'string', 'max:120'],
            'cutoff_time' => ['nullable', 'date_format:H:i'],
            'volumetric_divisor' => ['required', 'integer', 'min:1000', 'max:20000'],
            'max_weight_kg' => ['nullable', 'numeric', 'gt:0'],
            'transit_days' => ['nullable', 'integer', 'min:0', 'max:60'],
            'tracking_url_template' => ['nullable', 'string', 'max:255'],
            'currency' => ['required', 'string', 'size:3'],
            'rate_card' => ['nullable', 'array', 'max:500'],
            'rate_card.*.zone' => ['required', 'string', 'max:40'],
            'rate_card.*.max_weight_kg' => ['required', 'numeric', 'gt:0'],
            'rate_card.*.price' => ['required', 'numeric', 'min:0'],
            'is_active' => ['boolean'],
        ]);

        return $this->isMethod('POST') ? ['shipping_carrier_id' => ['required', 'uuid', $this->ownRow('shipping_carriers')], ...$rules] : $rules;
    }
}
