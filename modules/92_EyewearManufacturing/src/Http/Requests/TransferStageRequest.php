<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Complete a stage of a lot and hand the frames over to the next workshop.
 */
final class TransferStageRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'stage_id' => ['required', 'uuid', $this->inTenant('eyewear_lot_stages')],
            'quantity_out' => ['required', 'integer', 'min:1', 'max:1000000'],
            'scrap_quantity' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            'next_subcontractor_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'direct' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:300'],
        ];
    }
}
