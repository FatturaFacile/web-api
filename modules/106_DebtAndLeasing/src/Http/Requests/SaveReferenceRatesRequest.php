<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;

/**
 * Upsert benchmark fixings (SARON, EURIBOR, TEGM).
 */
final class SaveReferenceRatesRequest extends FormRequest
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
            'rates' => ['required', 'array', 'min:1', 'max:1000'],
            'rates.*.benchmark' => ['required', Rule::enum(ReferenceBenchmark::class)],
            'rates.*.category' => ['nullable', 'string', 'max:40'],
            'rates.*.fixing_date' => ['required', 'date_format:Y-m-d'],
            'rates.*.rate_percent' => ['required', 'numeric', 'min:-10', 'max:100'],
            'rates.*.source' => ['nullable', 'string', 'max:80'],
        ];
    }
}
