<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Transportation\Models\TmsTariffSurcharge;

/**
 * Payload to create or change a typed tariff surcharge of a carrier.
 */
final class TariffSurchargeRequest extends TransportationFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'surcharge_type' => ['required', Rule::in(TmsTariffSurcharge::Types)],
            'calc_mode' => ['required', Rule::in(TmsTariffSurcharge::Modes)],
            'value' => ['required', 'numeric', 'min:0', 'max:9999999999'],
            'label' => ['nullable', 'string', 'max:120'],
            'is_active' => ['sometimes', 'boolean'],
            'tariff_table_id' => ['nullable', 'uuid', $this->ownRow('tms_tariff_tables')],
        ]);

        return $this->isMethod('POST') ? ['carrier_id' => ['required', 'uuid', $this->ownRow('tms_carriers')], ...$rules] : $rules;
    }
}
