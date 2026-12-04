<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StrategicFinancialPlanning\Domain\Enums\OpeningSource;

/**
 * Replaces the opening balance sheet of a plan: re-import from the ledger or manual entry.
 */
final class SetOpeningRequest extends FormRequest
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
            'opening_source' => ['required', Rule::in(OpeningSource::values())],
            'opening_as_of' => ['nullable', 'date'],
            'opening' => ['required_if:opening_source,manual', 'array'],
            'opening.*' => ['nullable', 'numeric'],
        ];
    }
}
