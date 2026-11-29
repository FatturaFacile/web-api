<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\ScaleMode;

/**
 * Payload to create or change a packing station.
 */
final class PackingStationRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('packing_stations', 'code')],
            'name' => ['required', 'string', 'max:120'],
            'scale_mode' => ['string', Rule::enum(ScaleMode::class)],
            'scale_endpoint' => ['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9.\-]+:\d{2,5}$/'],
            'label_printer_name' => ['nullable', 'string', 'max:120'],
            'doc_printer_name' => ['nullable', 'string', 'max:120'],
            'is_active' => ['boolean'],
        ]);

        return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;
    }
}
