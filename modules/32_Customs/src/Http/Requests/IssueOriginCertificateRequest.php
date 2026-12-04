<?php

declare(strict_types=1);

namespace Modules\Customs\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Customs\Enums\OriginCertificateType;
use Modules\Customs\Enums\OriginCriterion;

/**
 * Payload to issue an origin certificate for an invoice.
 */
final class IssueOriginCertificateRequest extends FormRequest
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
            'invoice_id' => ['required', 'uuid', Rule::exists('invoices', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'certificate_type' => ['required', Rule::in(OriginCertificateType::values())],
            'declaration_id' => ['nullable', 'uuid', CustomsRules::exists('customs_goods_declarations')],
            'certificate_number' => ['nullable', 'string', 'max:40', Rule::unique('customs_origin_certificates', 'certificate_number')->where('tenant_id', $tenantId)],
            'issuing_authority' => ['required', 'string', 'max:160'],
            'issuing_place' => ['nullable', 'string', 'max:120'],
            'issued_on' => ['nullable', 'date'],
            'transport_details' => ['nullable', 'string', 'max:2000'],
            'remarks' => ['nullable', 'string', 'max:2000'],
            'lines' => ['nullable', 'array', 'max:500'],
            'lines.*.invoice_item_id' => ['required', 'uuid', 'distinct'],
            'lines.*.hs_code' => ['nullable', 'string', 'max:12'],
            'lines.*.origin_criterion' => ['nullable', Rule::in(OriginCriterion::values())],
            'lines.*.origin_criterion_detail' => ['nullable', 'string', 'max:120'],
            'lines.*.gross_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
        ];
    }
}
