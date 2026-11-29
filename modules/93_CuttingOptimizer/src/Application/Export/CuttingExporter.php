<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

use Modules\CuttingOptimizer\Models\OptimizationJob;

/**
 * A shop-floor / CNC export format of a solved job.
 */
interface CuttingExporter
{
    public function extension(): string;

    public function contentType(): string;

    /**
     * @param  array{job: OptimizationJob, patterns: list<array<string, mixed>>}  $data
     */
    public function render(array $data): string;
}
