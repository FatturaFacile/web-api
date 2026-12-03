<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;

/**
 * Lot size, AQL and inspection level of the ISO 2859-1 sampling plan preview.
 */
final class AqlPreviewRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'lot_size' => ['required', 'integer', 'min:1', 'max:100000000'],
            'aql' => ['required', 'numeric', Rule::in(AqlSamplingPlan::AqlSeries)],
            'level' => ['sometimes', Rule::in(['I', 'II', 'III'])],
        ];
    }
}
