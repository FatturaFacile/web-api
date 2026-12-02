<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;

/**
 * Map posting roles to ledger accounts.
 */
final class SaveAccountMappingsRequest extends FormRequest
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
            'mappings' => ['required', 'array', 'min:1', 'max:30'],
            'mappings.*.role' => ['required', Rule::enum(HedgingAccountRole::class)],
            'mappings.*.account_id' => ['required', 'uuid'],
        ];
    }
}
