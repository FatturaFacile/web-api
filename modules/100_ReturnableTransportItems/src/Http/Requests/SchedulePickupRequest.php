<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Put a pickup request on a truck route. */
final class SchedulePickupRequest extends FormRequest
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
        return [
            'scheduled_for' => ['required', 'date', 'after_or_equal:today'],
            'route_reference' => ['nullable', 'string', 'max:80'],
        ];
    }
}
