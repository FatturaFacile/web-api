<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * Filters of the list of sessions.
 */
final class SessionListRequest extends FormRequest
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
            'user_id' => ['nullable', 'uuid'],
            'client_platform' => ['nullable', Rule::enum(ClientPlatform::class)],
            'ip_address' => ['nullable', 'ip'],
            'status' => ['nullable', Rule::in(['active', 'revoked', 'all'])],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
