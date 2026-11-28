<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Queries;

/**
 * Matrix catalogue of the showroom: colorways, caliber pills and the ready stock against the next lot of every variant.
 */
final readonly class GetEyewearMatrixCatalogQuery
{
    public function __construct(
        public ?string $modelId = null,
        public ?string $search = null,
        public ?string $lensType = null,
        public bool $onlyAvailable = false,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data): self
    {
        return new self(
            modelId: isset($data['model_id']) && $data['model_id'] !== '' ? (string) $data['model_id'] : null,
            search: isset($data['search']) && $data['search'] !== '' ? (string) $data['search'] : null,
            lensType: isset($data['lens_type']) && $data['lens_type'] !== '' ? (string) $data['lens_type'] : null,
            onlyAvailable: filter_var($data['only_available'] ?? false, FILTER_VALIDATE_BOOLEAN),
        );
    }
}
