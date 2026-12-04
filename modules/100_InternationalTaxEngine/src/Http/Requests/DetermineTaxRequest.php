<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\InternationalTaxEngine\Http\Requests\Concerns\DeterminationRules;

/**
 * Facts of a document line for the tax determination (simulator and invoice lines).
 */
final class DetermineTaxRequest extends FormRequest
{
    use DeterminationRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->determinationRules();
    }
}
