<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Period (at most 92 days) and work center of the maintenance / production calendar.
 */
final class CalendarRequest extends FormRequest
{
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
            'from' => ['required', 'date_format:Y-m-d'],
            'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:'.date('Y-m-d', strtotime((string) $this->input('from', 'today').' +92 days'))],
            'work_center_id' => ['nullable', 'uuid'],
        ];
    }
}
