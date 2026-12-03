<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Uploads the reporting package of an external entity (CSV, Excel or JSON).
 */
final class ImportPackageRequest extends FormRequest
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
            'file' => ['required', 'file', 'max:20480', 'extensions:csv,txt,xlsx,json'],
        ];
    }
}
