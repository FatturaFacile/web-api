<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * End of season reconciliation of a sample bag: returns, sales, gifts and the frames that are missing.
 */
final readonly class ReconcileAgentSampleBagReturnCommand
{
    public function __construct(
        public string $bagId,
        public array $resolutions = [],
        public bool $close = false,
        public ?string $outletWarehouseId = null,
        public ?string $missingResolution = null,
        public ?string $customerContactId = null,
        public string $jurisdiction = 'IT',
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            bagId: (string) $data['bag_id'],
            resolutions: array_values((array) ($data['resolutions'] ?? [])),
            close: (bool) ($data['close'] ?? false),
            outletWarehouseId: isset($data['outlet_warehouse_id']) && $data['outlet_warehouse_id'] !== '' ? (string) $data['outlet_warehouse_id'] : null,
            missingResolution: isset($data['missing_resolution']) && $data['missing_resolution'] !== '' ? (string) $data['missing_resolution'] : null,
            customerContactId: isset($data['customer_contact_id']) && $data['customer_contact_id'] !== '' ? (string) $data['customer_contact_id'] : null,
            jurisdiction: strtoupper((string) ($data['jurisdiction'] ?? 'IT')),
            userId: $userId,
        );
    }
}
