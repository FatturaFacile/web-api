<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CuttingOptimizer\Http\Requests\Concerns\CuttingRules;

/**
 * Change one demand item.
 */
final class UpdateDemandItemRequest extends FormRequest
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
        return $this->itemRules('', false);
    }
}
