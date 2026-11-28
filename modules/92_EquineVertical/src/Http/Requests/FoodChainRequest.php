<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;

/**
 * Set the food chain status of a horse (NON_DPA is an irreversible legal lock).
 */
final class FoodChainRequest extends FormRequest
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
            'food_chain_status' => ['required', Rule::enum(FoodChainStatus::class)],
        ];
    }
}
