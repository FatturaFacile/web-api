<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;

final class StoreProjectRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        $tenantId = $this->user()?->tenant_id;

        return [
            'legal_entity_id' => ['nullable', 'uuid'],
            'project_code' => [
                'required',
                'string',
                'max:50',
                Rule::unique('projects', 'project_code')->where('tenant_id', $tenantId),
            ],
            'name' => ['required', 'string', 'max:255'],
            'description' => ['nullable', 'string'],
            'customer_id' => ['nullable', 'uuid'],
            'project_manager_id' => ['nullable', 'uuid'],
            'project_type' => ['required', Rule::enum(ProjectType::class)],
            'billing_model' => ['required', Rule::enum(BillingModel::class)],
            'cost_center_id' => ['nullable', 'uuid'],
            'start_date' => ['nullable', 'date'],
            'target_end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'status' => ['sometimes', Rule::enum(ProjectStatus::class)],
            'cup_code' => ['nullable', 'string', 'max:30'],
            'cig_code' => ['nullable', 'string', 'max:30'],
            'contract_number' => ['nullable', 'string', 'max:64'],
            'convention_code' => ['nullable', 'string', 'max:64'],
            'pa_document_type' => ['nullable', Rule::enum(PaDocumentType::class)],
            'is_template' => ['sometimes', 'boolean'],
            'template_name' => ['nullable', 'string', 'max:255'],
        ];
    }
}
