<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\CostClassification;

/**
 * Manual reclassification of a cost of a run: an audit note is mandatory.
 */
final class ReclassifyRequest extends FormRequest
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
            'source_reference_id' => ['required', 'string', 'max:64'],
            'classification' => ['required', Rule::enum(CostClassification::class)],
            'note' => ['required', 'string', 'min:3', 'max:1000'],
        ];
    }
}
