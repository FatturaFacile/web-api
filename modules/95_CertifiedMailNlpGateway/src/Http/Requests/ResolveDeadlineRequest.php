<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Mark a peremptory deadline as resolved (the act was answered, paid or opposed), with an optional note.
 */
final class ResolveDeadlineRequest extends FormRequest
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
        return ['resolution_note' => ['nullable', 'string', 'max:2000']];
    }
}
