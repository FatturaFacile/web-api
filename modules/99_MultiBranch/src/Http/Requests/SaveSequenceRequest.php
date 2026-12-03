<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;

/** Create or change a sectional sequence (also used to preview a pattern). */
final class SaveSequenceRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'branch_id' => [$required, 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'separate_vat_activity_art36_id' => ['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)],
            'document_type' => [$required, Rule::in(SequenceDocumentType::values())],
            'fiscal_year' => [$required, 'integer', 'between:2000,2100'],
            'prefix_pattern' => [$required, 'string', 'max:120'],
            'padding_length' => ['sometimes', 'integer', 'between:1,12'],
            'strict_chronological_lock' => ['sometimes', 'boolean'],
            'sdi_series_code' => ['nullable', 'string', 'max:20'],
        ];
    }
}
