<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;

/**
 * A manual movement of returnable containers: delivery, return, carrier transfer (a delivery to a carrier) or adjustment.
 */
final class RecordMovementRequest extends FormRequest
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
            'partner_id' => ['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'partner_role' => ['required', Rule::enum(PartnerRole::class)],
            'container_type_id' => ['required', 'uuid', Rule::exists('returnable_container_types', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'movement_type' => ['required', Rule::in(MovementType::manual())],
            'quantity' => ['required', 'numeric', 'max:1000000', $this->input('movement_type') === MovementType::Adjustment->value ? 'not_in:0' : 'gt:0'],
            'document_type' => ['nullable', Rule::in(['manual', 'delivery_note', 'invoice'])],
            'document_id' => ['nullable', 'uuid', 'required_if:document_type,delivery_note,invoice'],
            'document_date' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
