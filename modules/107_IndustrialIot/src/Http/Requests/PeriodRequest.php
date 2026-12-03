<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Period and filters of the analytics and compliance endpoints (default: the last 30 days).
 */
final class PeriodRequest extends FormRequest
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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'work_center_id' => ['nullable', 'uuid'],
            'work_order_id' => ['nullable', 'uuid'],
            'shift_id' => ['nullable', 'uuid'],
            'format' => ['nullable', 'in:json,csv,pdf'],
        ];
    }

    public function from(): CarbonImmutable
    {
        $from = $this->validated('from');

        return $from === null ? CarbonImmutable::now()->subDays(30)->startOfDay() : CarbonImmutable::parse((string) $from)->startOfDay();
    }

    public function to(): CarbonImmutable
    {
        $to = $this->validated('to');

        return $to === null ? CarbonImmutable::now() : CarbonImmutable::parse((string) $to)->endOfDay();
    }

    public function filter(string $key): ?string
    {
        $value = $this->validated($key);

        return is_string($value) && $value !== '' ? $value : null;
    }
}
