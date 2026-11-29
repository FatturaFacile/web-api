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
 * Create or change a deed dossier (the code is unique inside the company).
 */
final class SaveDossierRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $id = $this->route('id');

        return $this->scenarioRules() + [
            'dossier_code' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('notary_deed_dossiers', 'dossier_code')->where('tenant_id', $this->tenantId())->ignore($id)],
            'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)],
            'category' => [$required, Rule::enum(DeedCategory::class)],
            'property_scenario' => ['nullable', Rule::enum(PropertyScenario::class)],
            'notary_name' => [$required, 'string', 'max:160'],
            'notary_code' => [$required, 'string', 'max:40'],
            'client_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'declared_value' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
