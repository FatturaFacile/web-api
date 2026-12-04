<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The justification of a buyer who authorises or refuses an out-of-tolerance delivery.
 */
final class ToleranceDecisionRequest extends FormRequest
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
            'notes' => ['required', 'string', 'min:3', 'max:2000'],
        ];
    }
}
