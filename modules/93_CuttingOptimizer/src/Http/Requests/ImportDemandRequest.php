<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CuttingOptimizer\Http\Requests\Concerns\CuttingRules;

/**
 * Batch import of the cut lines of several production orders or of a quote.
 */
final class ImportDemandRequest extends FormRequest
{
    use CuttingRules;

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
            'sources' => ['required', 'array', 'min:1', 'max:50'],
            'sources.*.type' => ['required', Rule::in($this->sourceTypes())],
            'sources.*.id' => ['required', 'uuid'],
            'sources.*.lines' => ['required', 'array', 'min:1', 'max:500'],
            ...$this->itemRules('sources.*.lines.*.'),
        ];
    }
}
