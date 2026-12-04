<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Empty pickup request entered by the office. */
final class CreatePickupRequest extends FormRequest
{
    use RtiRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->counterpartyRules() + $this->pickupBodyRules();
    }

    /**
     * @return array<string, mixed>
     */
    private function pickupBodyRules(): array
    {
        return [
            'requested_pickup_date' => ['required', 'date', 'after_or_equal:today'],
            'preferred_time_window' => ['nullable', 'string', 'max:40'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'items' => ['required', 'array', 'min:1', 'max:50'],
            'items.*.container_type_id' => ['required', 'uuid'],
            'items.*.quantity' => ['nullable', 'numeric', 'gt:0', 'max:1000000'],
            'items.*.serials' => ['nullable', 'array', 'max:500'],
            'items.*.serials.*' => ['string', 'max:80'],
        ];
    }
}
