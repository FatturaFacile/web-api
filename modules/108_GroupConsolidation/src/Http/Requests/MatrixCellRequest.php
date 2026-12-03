<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Selects one cell of the consolidation matrix: a group account and a column.
 */
final class MatrixCellRequest extends FormRequest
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
            'account_code' => ['required', 'string', 'max:20'],
            'column' => ['required', 'string', 'max:60'],
        ];
    }
}
