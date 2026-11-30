<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Assign a certified message to a person (a member of the company) and / or a role.
 */
final class AssignMessageRequest extends FormRequest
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
            'user_id' => ['nullable', 'uuid', Rule::exists('users', 'id'), 'required_without:role'],
            'role' => ['nullable', 'string', 'max:40', 'required_without:user_id'],
        ];
    }
}
