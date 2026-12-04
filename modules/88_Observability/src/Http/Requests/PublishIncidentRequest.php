<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Shows an incident on the public status page, with the wording meant for customers, or hides it.
 */
final class PublishIncidentRequest extends FormRequest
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
            'public' => ['required', 'boolean'],
            'title' => ['nullable', 'string', 'max:190', 'required_if:public,true'],
            'message' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
