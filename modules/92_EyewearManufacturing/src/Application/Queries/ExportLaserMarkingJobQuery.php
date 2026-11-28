<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Queries;

/**
 * Laser engraving job of a lot: the left and right temple strings of every variant of the lot.
 */
final readonly class ExportLaserMarkingJobQuery
{
    public function __construct(
        public string $lotId,
        public string $format = 'CSV',
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data): self
    {
        return new self(lotId: (string) $data['lot_id'], format: strtoupper((string) ($data['format'] ?? 'CSV')));
    }
}
