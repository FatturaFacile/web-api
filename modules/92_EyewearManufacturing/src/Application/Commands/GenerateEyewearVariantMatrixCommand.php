<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Generation of the variant matrix Model x Colorway x Caliber x Lens: SKUs, barcodes, UDI and laser strings.
 */
final readonly class GenerateEyewearVariantMatrixCommand
{
    public function __construct(
        public string $modelId,
        public ?array $colorwayIds = null,
        public ?array $caliberIds = null,
        public ?array $lensTypes = null,
        public float $unitPrice = 0.0,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            modelId: (string) $data['model_id'],
            colorwayIds: self::ids($data['colorway_ids'] ?? null),
            caliberIds: self::ids($data['caliber_ids'] ?? null),
            lensTypes: isset($data['lens_types']) && is_array($data['lens_types']) && $data['lens_types'] !== [] ? array_values(array_map('strval', $data['lens_types'])) : null,
            unitPrice: (float) ($data['unit_price'] ?? 0),
            userId: $userId,
        );
    }

    /**
     * @return list<string>|null
     */
    private static function ids(mixed $value): ?array
    {
        return is_array($value) && $value !== [] ? array_values(array_map('strval', $value)) : null;
    }
}
