<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Revokes every device of a user, or of the tenant.
 */
final class RevokeAllSessionsRequest extends FormRequest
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
            'except_current' => ['nullable', 'boolean'],
        ];
    }
}
