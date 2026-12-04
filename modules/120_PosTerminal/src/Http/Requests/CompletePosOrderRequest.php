<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PosTerminal\Http\Requests\Concerns\PosOrderRules;

/**
 * Checkout of an order with its (split) payments.
 */
final class CompletePosOrderRequest extends FormRequest
{
    use PosOrderRules;

    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return $this->orderRules();
    }
}
