<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\AssetType;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Create or replace an asset of a technical room.
 */
final class SaveAssetRequest extends FormRequest
{
    use PoolRules;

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
            'asset_type' => ['required', Rule::enum(AssetType::class)],
            'name' => ['required', 'string', 'max:160'],
            'manufacturer' => ['nullable', 'string', 'max:120'],
            'model' => ['nullable', 'string', 'max:120'],
            'serial_number' => ['nullable', 'string', 'max:80'],
            'installed_on' => ['nullable', 'date'],
            'warranty_expires_on' => ['nullable', 'date', 'after_or_equal:installed_on'],
            'maintenance_interval_months' => ['nullable', 'integer', 'between:1,240'],
            'next_maintenance_due' => ['nullable', 'date'],
            'replacement_interval_months' => ['nullable', 'integer', 'between:1,600'],
            'replacement_due_on' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
