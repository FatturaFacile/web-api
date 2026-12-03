<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * One-click rollback of a template to a historical version.
 */
final class RollbackTemplateRequest extends FormRequest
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
        return ['change_summary' => ['nullable', 'string', 'max:255']];
    }
}
