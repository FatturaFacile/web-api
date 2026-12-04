<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Window of the golden signals dashboard.
 */
final class GoldenSignalsRequest extends FormRequest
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
            'window_minutes' => ['sometimes', 'integer', 'min:5', 'max:1440'],
            'points' => ['sometimes', 'integer', 'min:5', 'max:120'],
        ];
    }

    public function windowMinutes(): int
    {
        return (int) $this->validated('window_minutes', 60);
    }

    public function points(): int
    {
        return (int) $this->validated('points', 30);
    }
}
