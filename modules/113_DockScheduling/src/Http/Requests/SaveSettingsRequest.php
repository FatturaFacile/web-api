<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Modules\DockScheduling\Models\DockSchedulingSetting;

final class SaveSettingsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('manage', DockSchedulingSetting::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'grace_period_minutes' => ['sometimes', 'integer', 'min:30', 'max:480'],
            'late_arrival_tolerance_minutes' => ['sometimes', 'integer', 'min:0', 'max:240'],
            'booking_link_ttl_hours' => ['sometimes', 'integer', 'min:1', 'max:720'],
        ];
    }
}
