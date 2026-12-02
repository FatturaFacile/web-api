<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\AssetStatus;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Life cycle transition of a configuration item.
 */
final class TransitionAssetRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['status' => ['required', Rule::enum(AssetStatus::class)]];
    }
}
