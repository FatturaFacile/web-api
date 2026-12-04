<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;

/**
 * Allocate a contract (all or part of the notional) to an invoice or an order.
 */
final class AllocateContractRequest extends FormRequest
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
            'item_type' => ['required', Rule::enum(CommercialItemType::class)],
            'item_id' => ['required', 'uuid'],
            'allocated_amount' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
