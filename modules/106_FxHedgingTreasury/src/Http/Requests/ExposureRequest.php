<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Net exposure and hedge ratio matrix.
 */
final class ExposureRequest extends FormRequest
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
            'as_of' => ['nullable', 'date'],
            'horizon_months' => ['nullable', 'integer', 'min:1', 'max:36'],
            'currencies' => ['nullable', 'array', 'max:12'],
            'currencies.*' => ['string', 'size:3', 'alpha'],
        ];
    }
}
