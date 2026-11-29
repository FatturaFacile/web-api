<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Http\Requests\Concerns\NotaryRules;

/**
 * Input of the notarial tax and fee simulator.
 */
final class QuoteRequest extends FormRequest
{
    use NotaryRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->scenarioRules() + [
            'jurisdiction' => ['required', Rule::enum(Jurisdiction::class)],
            'category' => ['required', Rule::enum(DeedCategory::class)],
            'scenario' => ['nullable', Rule::enum(PropertyScenario::class)],
            'price' => ['required', 'numeric', 'min:0', 'max:1000000000'],
            'cadastral_income' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'cadastral_category' => ['nullable', 'string', 'max:10'],
            'appurtenances' => ['nullable', 'array', 'max:10'],
            'appurtenances.*.category' => ['required', 'string', Rule::in((array) config('notary_vertical.italy.appurtenance_categories'))],
            'appurtenances.*.income' => ['required', 'numeric', 'min:0', 'max:100000000'],
        ];
    }
}
