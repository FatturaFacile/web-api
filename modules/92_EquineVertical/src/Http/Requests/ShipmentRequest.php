<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Dispatch (cooled) semen to a recipient.
 */
final class ShipmentRequest extends FormRequest
{
    use EquineRules;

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
            'straw_id' => ['required', 'uuid', $this->inTenant('equine_cryo_straws')],
            'quantity' => ['required', 'integer', 'min:1', 'max:100000'],
            'recipient_name' => ['required', 'string', 'max:160'],
            'carrier' => ['nullable', 'string', 'max:80'],
            'tracking_code' => ['nullable', 'string', 'max:80'],
            'dispatched_at' => ['nullable', 'date'],
            'cooled' => ['nullable', 'boolean'],
        ];
    }
}
