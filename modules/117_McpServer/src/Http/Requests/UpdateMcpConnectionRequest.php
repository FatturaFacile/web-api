<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\McpServer\Services\McpRegistry;

final class UpdateMcpConnectionRequest extends FormRequest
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
            'name' => ['sometimes', 'string', 'max:100'],
            'scopes' => ['sometimes', 'array'],
            'scopes.*' => ['string', 'in:read,write'],
            'allowed_tools' => ['sometimes', 'array'],
            'allowed_tools.*' => ['string', Rule::in(array_keys(app(McpRegistry::class)->tools()))],
            'expires_at' => ['sometimes', 'nullable', 'date'],
        ];
    }
}
