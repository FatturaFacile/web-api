<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierCatalog\Domain\Enums\OriginDocumentType;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;

/**
 * Create or change a proof of origin (EUR.1, REX declaration, approved exporter), with the articles it covers and its scan.
 */
final class SaveOriginDocumentRequest extends FormRequest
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
        $create = $this->route('id') === null;
        $required = $create ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'supplier_id' => [$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'document_type' => [$required, Rule::enum(OriginDocumentType::class)],
            'number' => [$required, 'string', 'max:80'],
            'issue_date' => [$required, 'date'],
            'valid_until' => ['nullable', 'date', 'after_or_equal:issue_date'],
            'issuing_authority' => ['nullable', 'string', 'max:160'],
            'agreement_code' => ['nullable', 'string', 'max:60'],
            'status' => ['sometimes', Rule::in([SupplierOriginDocument::Active, SupplierOriginDocument::Revoked])],
            'notes' => ['nullable', 'string', 'max:2000'],
            'item_ids' => ['sometimes', 'array', 'max:500'],
            'item_ids.*' => ['uuid', 'distinct', Rule::exists('external_catalog_items', 'id')->where('tenant_id', $tenantId)],
            'file' => ['sometimes', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:'.(int) config('supplier_catalog.origin_max_attachment_kb', 10240)],
        ];
    }
}
