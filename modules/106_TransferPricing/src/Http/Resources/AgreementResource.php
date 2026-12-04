<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Http\Resources\Concerns\ResolvesEntityNames;
use Modules\TransferPricing\Models\IntercompanyAgreement;

/**
 * @mixin IntercompanyAgreement
 */
final class AgreementResource extends JsonResource
{
    use ResolvesEntityNames;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'group_id' => $this->group_id,
            'provider_company_id' => $this->provider_company_id,
            'provider_tenant_id' => (string) $this->provider_tenant_id,
            'provider_name' => $this->entityName((string) $this->provider_tenant_id),
            'recipient_company_id' => $this->recipient_company_id,
            'recipient_tenant_id' => (string) $this->recipient_tenant_id,
            'recipient_name' => $this->entityName((string) $this->recipient_tenant_id),
            'recipient_contact_id' => $this->recipient_contact_id,
            'contract_code' => $this->contract_code,
            'title' => $this->title,
            'service_category' => $this->service_category->value,
            'tp_method' => $this->tp_method->value,
            'markup_percentage' => (string) $this->markup_percentage,
            'allocation_driver' => $this->allocation_driver->value,
            'driver_certified_values' => $this->driver_certified_values,
            'benefit_test_description' => $this->benefit_test_description,
            'benefit_test_verified' => $this->benefit_test_verified,
            'benefit_test_checklist' => $this->benefit_test_checklist,
            'shared_cost_center_ids' => $this->shared_cost_center_ids ?? [],
            'classification_rules' => $this->classification_rules,
            'currency' => $this->currency,
            'vat_rate' => (string) $this->vat_rate,
            'jurisdiction_axis' => $this->jurisdiction_axis->value,
            'effective_from' => $this->effective_from->toDateString(),
            'effective_to' => $this->effective_to?->toDateString(),
            'status' => $this->status->value,
            'contract_attachment_path' => $this->contract_attachment_path,
            'notes' => $this->notes,
        ];
    }
}
