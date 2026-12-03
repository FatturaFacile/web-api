<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A state change without a payload (approve, confirm, settle, waive, regenerate...): the module access rules decide who may do it.
 */
final class ActionRequest extends FormRequest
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
        return [];
    }
}
