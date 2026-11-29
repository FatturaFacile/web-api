<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Commands;

/**
 * Imports the result of a CEI EN 62446-3 radiometric drone inspection, maps every anomaly on the digital twin and opens the
 * field work orders and the manufacturer warranty dossiers.
 */
final readonly class ImportDroneThermographyAndCreateModuleReplacementOrdersCommand
{
    /**
     * @param  array<string, mixed>  $inspection  inspected_on, code, operator, drone_model, report_reference
     * @param  list<array<string, mixed>>  $defects  the parsed anomalies
     */
    public function __construct(
        public string $plantId,
        public array $inspection,
        public array $defects,
        public ?string $userId = null,
    ) {}
}
