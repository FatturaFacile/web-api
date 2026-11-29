<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CuttingOptimizer\Http\Requests\Concerns\CuttingRules;

/**
 * Add several manual demand items to a job.
 */
final class SaveDemandItemsRequest extends FormRequest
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
        return ['items' => ['required', 'array', 'min:1', 'max:500'], ...$this->itemRules('items.*.')];
    }
}
