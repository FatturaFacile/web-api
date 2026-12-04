<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\McpServer\Services\McpRegistry;

final class StoreMcpConnectionRequest extends FormRequest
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
            'name' => ['required', 'string', 'max:100'],
            'client_type' => ['required', 'string', Rule::in((array) config('mcp_server.client_types'))],
            'scopes' => ['nullable', 'array'],
            'scopes.*' => ['string', 'in:read,write'],
            'allowed_tools' => ['nullable', 'array'],
            'allowed_tools.*' => ['string', Rule::in(array_keys(app(McpRegistry::class)->tools()))],
            'expires_at' => ['nullable', 'date', 'after:now'],
        ];
    }
}
