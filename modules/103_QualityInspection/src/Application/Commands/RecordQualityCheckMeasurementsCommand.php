<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

/**
 * Records the measurements of an inspection; with $complete the inspection is evaluated and closed.
 */
final readonly class RecordQualityCheckMeasurementsCommand
{
    /**
     * @param  list<array{parameter_id: string, sample_index?: int, measured_value?: float|string|null, passed?: bool|null, note?: string|null}>  $measurements
     */
    public function __construct(
        public string $inspectionId,
        public array $measurements,
        public bool $complete = false,
        public ?string $inspectorId = null,
    ) {}
}
