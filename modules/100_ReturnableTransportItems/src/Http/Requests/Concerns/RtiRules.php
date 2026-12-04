<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;

/**
 * Validation rules shared by the requests of the module. Every reference is checked inside the active company.
 */
trait RtiRules
{
    private function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    /**
     * @return array<int, mixed>
     */
    private function contactRule(bool $required = true): array
    {
        return [$required ? 'required' : 'nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $this->tenantId())];
    }

    /**
     * @return array<int, mixed>
     */
    private function typeRule(bool $required = true): array
    {
        return [$required ? 'required' : 'nullable', 'uuid', Rule::exists('rti_container_types', 'id')->where('tenant_id', $this->tenantId())];
    }

    /**
     * @return array<int, mixed>
     */
    private function warehouseRule(bool $required = false): array
    {
        return [$required ? 'required' : 'nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $this->tenantId())];
    }

    /**
     * Counterparty of a custody movement.
     *
     * @return array<string, mixed>
     */
    private function counterpartyRules(bool $required = true): array
    {
        return [
            'counterparty_type' => [$required ? 'required' : 'nullable', Rule::in(CounterpartyType::values())],
            'counterparty_id' => $this->contactRule($required),
        ];
    }

    /**
     * Header fields common to every custody movement.
     *
     * @return array<string, mixed>
     */
    private function movementHeaderRules(): array
    {
        return [
            'warehouse_id' => $this->warehouseRule(),
            'movement_date' => ['nullable', 'date'],
            'linked_document_type' => ['nullable', 'string', 'max:40'],
            'linked_document_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }

    /**
     * Lines of a custody movement: a serialized unit by the scanned code, or a pool type with a quantity; what is loaded can be declared per line or in the header.
     *
     * @return array<string, mixed>
     */
    private function itemRules(): array
    {
        return [
            'items' => ['required', 'array', 'min:1', 'max:500'],
            'items.*.unit' => ['nullable', 'string', 'max:120'],
            'items.*.container_type_id' => $this->typeRule(false),
            'items.*.quantity' => ['nullable', 'numeric', 'gt:0', 'max:1000000'],
            'items.*.notes' => ['nullable', 'string', 'max:500'],
            'items.*.quarantine' => ['nullable', 'boolean'],
            'items.*.contained_product_id' => ['nullable', 'uuid'],
            'items.*.hazard_class' => ['nullable', 'string', 'max:40'],
            'items.*.allergen_flags' => ['nullable', 'array', 'max:20'],
            'items.*.allergen_flags.*' => ['string', 'max:40'],
            'items.*.food_contact' => ['nullable', 'boolean'],
        ];
    }

    /**
     * What is going to be loaded (header level).
     *
     * @return array<string, mixed>
     */
    private function loadRules(): array
    {
        return [
            'contained_product_id' => ['nullable', 'uuid'],
            'hazard_class' => ['nullable', 'string', 'max:40'],
            'allergen_flags' => ['nullable', 'array', 'max:20'],
            'allergen_flags.*' => ['string', 'max:40'],
            'food_contact' => ['nullable', 'boolean'],
            'hazard_or_allergen_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
