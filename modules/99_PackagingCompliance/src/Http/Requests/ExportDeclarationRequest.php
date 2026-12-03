<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Export format of a declaration.
 */
final class ExportDeclarationRequest extends FormRequest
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
        return ['format' => ['required', Rule::in(['csv', 'pdf', 'xml'])]];
    }
}
