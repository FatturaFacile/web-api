<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The HCM dashboard window and, optionally, the payroll month whose readiness is shown (default the previous month).
 */
final class HcmDashboardRequest extends FormRequest
{
    public const int DefaultDays = 60;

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
            'days' => ['sometimes', 'integer', 'between:1,365'],
            'year' => ['required_with:month', 'nullable', 'integer', 'between:2000,2100'],
            'month' => ['required_with:year', 'nullable', 'integer', 'between:1,12'],
        ];
    }

    public function days(): int
    {
        return $this->integer('days', self::DefaultDays);
    }
}
