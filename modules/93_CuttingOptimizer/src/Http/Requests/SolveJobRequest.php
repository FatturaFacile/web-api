<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Solve options: simulation (quote what-if, no stock is locked) and the seed of the nesting refinement.
 */
final class SolveJobRequest extends FormRequest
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
        return ['simulate' => ['sometimes', 'boolean'], 'seed' => ['sometimes', 'integer', 'min:1', 'max:2147483647']];
    }
}
