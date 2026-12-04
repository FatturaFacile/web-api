<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Blind Z closure: the counted cash, optionally with the coin and banknote count it comes from.
 */
final class ClosePosSessionRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'counted_closing_cash' => ['required', 'numeric', 'min:0', 'max:99999999'],
            'denominations' => ['nullable', 'array', 'max:40'],
            'denominations.*.value' => ['required_with:denominations', 'numeric', 'gt:0'],
            'denominations.*.count' => ['required_with:denominations', 'integer', 'min:0', 'max:100000'],
            'notes' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
