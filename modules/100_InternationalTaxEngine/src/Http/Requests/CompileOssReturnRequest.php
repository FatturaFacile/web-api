<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;

/**
 * Compile the OSS / IOSS return of a quarter.
 */
final class CompileOssReturnRequest extends FormRequest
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
            'regime_type' => ['required', Rule::enum(OssRegimeType::class)],
            'quarter_period' => ['required', 'string', 'regex:/^\d{4}-Q[1-4]$/'],
        ];
    }
}
