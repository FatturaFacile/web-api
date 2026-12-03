<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;

/** Allocation of the next number of a sectional sequence, by sequence id or by branch + document type. */
final class AllocateNumberRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'sequence_id' => ['required_without:branch_id', 'nullable', 'uuid', Rule::exists('sectional_document_sequences', 'id')->where('tenant_id', $tenantId)],
            'branch_id' => ['required_without:sequence_id', 'nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'document_type' => ['required_without:sequence_id', 'nullable', Rule::in(SequenceDocumentType::values())],
            'fiscal_year' => ['nullable', 'integer', 'between:2000,2100'],
            'separate_vat_activity_art36_id' => ['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)],
            'document_date' => ['required', 'date_format:Y-m-d'],
        ];
    }
}
