<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Period and sources of the unified scadenzario; access is decided by module.access. Without dates it shows the last
 * 30 days (what is overdue) and the next 60.
 */
final class ScadenzarioRequest extends FormRequest
{
    public const array Sources = ['receivables', 'payables', 'f24'];

    public const int MaxDays = 400;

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
            'from' => ['nullable', 'date_format:Y-m-d'],
            'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'],
            'sources' => ['nullable', 'array'],
            'sources.*' => ['string', Rule::in(self::Sources)],
        ];
    }

    /**
     * @return array<int, callable(Validator): void>
     */
    public function after(): array
    {
        return [function (Validator $validator): void {
            if (! $validator->errors()->isEmpty()) {
                return;
            }

            if ($this->from()->diffInDays($this->to()) > self::MaxDays) {
                $validator->errors()->add('to', __('scadenzario.errors.period_too_long', ['days' => self::MaxDays]));
            }
        }];
    }

    public function from(): CarbonImmutable
    {
        return CarbonImmutable::parse($this->input('from') ?? now()->subDays(30)->toDateString())->startOfDay();
    }

    public function to(): CarbonImmutable
    {
        return CarbonImmutable::parse($this->input('to') ?? now()->addDays(60)->toDateString())->startOfDay();
    }

    /**
     * @return list<string>
     */
    public function sources(): array
    {
        $sources = $this->validated('sources');

        return $sources === null || $sources === [] ? self::Sources : array_values($sources);
    }
}
