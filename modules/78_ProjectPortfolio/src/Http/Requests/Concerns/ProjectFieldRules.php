<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Unique;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;

trait ProjectFieldRules
{
    use ValidatesProjectReferences;

    /**
     * @param  bool  $partial  an update: the required fields may be left out
     * @return array<string, list<mixed>>
     */
    protected function projectFieldRules(bool $partial, ?string $ignoreProjectId = null): array
    {
        $required = $partial ? ['sometimes'] : ['required'];

        return [
            'project_code' => [...$required, 'string', 'max:50', $this->uniqueProjectCode($ignoreProjectId)],
            'name' => [...$required, 'string', 'max:255'],
            'description' => ['nullable', 'string'],
            'project_type' => [...$required, Rule::enum(ProjectType::class)],
            'billing_model' => [...$required, Rule::enum(BillingModel::class)],
            'start_date' => ['nullable', 'date'],
            'target_end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'status' => ['sometimes', Rule::enum(ProjectStatus::class)],
            'cup_code' => ['nullable', 'string', 'max:30'],
            'cig_code' => ['nullable', 'string', 'max:30'],
            'contract_number' => ['nullable', 'string', 'max:64'],
            'convention_code' => ['nullable', 'string', 'max:64'],
            'pa_document_type' => ['nullable', Rule::enum(PaDocumentType::class)],
            ...$this->projectReferenceRules(),
        ];
    }

    private function uniqueProjectCode(?string $ignoreProjectId): Unique
    {
        $rule = Rule::unique('portfolio_projects', 'project_code')->where('tenant_id', app(TenantContext::class)->getTenantId());

        return $ignoreProjectId !== null ? $rule->ignore($ignoreProjectId) : $rule;
    }
}
