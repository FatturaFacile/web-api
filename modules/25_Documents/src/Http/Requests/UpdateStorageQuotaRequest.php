<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Validates the quota of the vault of the tenant (null: unlimited) (authorization is decided by module.access).
 */
final class UpdateStorageQuotaRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware.
     */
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
            'quota_bytes' => ['present', 'nullable', 'integer', 'min:0'],
        ];
    }
}
