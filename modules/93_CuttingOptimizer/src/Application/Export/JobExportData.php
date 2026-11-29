<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Export;

use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * Loads a solved job once for every exporter: patterns with placements, demand items and the readable identity of the stock of each pattern.
 */
final class JobExportData
{
    /**
     * @return array{job: OptimizationJob, patterns: list<array<string, mixed>>}
     *
     * @throws CuttingException job_not_found, job_not_solved
     */
    public function load(string $jobId): array
    {
        $job = OptimizationJob::query()->with(['patterns.placements.demandItem'])->find($jobId) ?? throw CuttingException::because('job_not_found', [], 404);

        if ($job->patterns->isEmpty()) {
            throw CuttingException::because('job_not_solved');
        }

        $profiles = StockProfile::query()->whereIn('id', $job->patterns->pluck('stock_profile_id')->filter()->all())->get()->keyBy('id');
        $lots = RemnantLot::query()->whereIn('id', $job->patterns->pluck('remnant_lot_id')->filter()->all())->get()->keyBy('id');
        $patterns = [];

        foreach ($job->patterns as $pattern) {
            $stockLabel = $pattern->remnant_lot_id !== null
                ? (string) ($lots->get($pattern->remnant_lot_id)->barcode ?? 'REMNANT')
                : (string) ($profiles->get($pattern->stock_profile_id)->code ?? 'STOCK');
            $patterns[] = ['pattern' => $pattern, 'placements' => $pattern->placements, 'stock_label' => $stockLabel];
        }

        return ['job' => $job, 'patterns' => $patterns];
    }
}
