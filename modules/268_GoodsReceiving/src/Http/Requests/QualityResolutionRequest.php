<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GoodsReceiving\Enums\QualityOutcome;

/**
 * The outcome of the incoming inspection of a quarantined line.
 */
final class QualityResolutionRequest extends FormRequest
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
            'outcome' => ['required', Rule::enum(QualityOutcome::class)],
            'quantity' => ['nullable', 'numeric', 'gt:0', 'max:999999999'],
            'destination_location_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
