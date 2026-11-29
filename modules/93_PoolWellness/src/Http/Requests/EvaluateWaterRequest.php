<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Evaluate a water sample (stateless calculator): readings plus the pool by id or a custom volume.
 */
final class EvaluateWaterRequest extends FormRequest
{
    use PoolRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->evaluationRules();
    }
}
