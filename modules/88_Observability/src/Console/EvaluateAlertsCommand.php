<?php

declare(strict_types=1);

namespace Modules\Observability\Console;

use Illuminate\Console\Command;
use Modules\Observability\Alerting\AlertRuleEvaluator;
use Modules\Observability\Snapshots\MetricSnapshotRecorder;
use Modules\Observability\Status\StatusDailyRollup;
use Modules\Observability\Status\StatusPageService;
use Throwable;

/**
 * Every minute: records a metric snapshot, evaluates the alert rules (open, deduplicate, remind, auto-resolve), refreshes the daily uptime of the
 * status page and drops its cache.
 */
final class EvaluateAlertsCommand extends Command
{
    protected $signature = 'observability:evaluate-alerts {--no-snapshot : Evaluate against the existing snapshots only}';

    protected $description = 'Records a metric snapshot and evaluates the observability alert rules';

    public function handle(MetricSnapshotRecorder $snapshots, AlertRuleEvaluator $evaluator, StatusDailyRollup $rollup): int
    {
        if (! $this->option('no-snapshot')) {
            try {
                $snapshots->record();
            } catch (Throwable $exception) {
                $this->error('Snapshot failed: '.$exception->getMessage());

                return self::FAILURE;
            }
        }

        $summary = $evaluator->evaluate();
        $rollup->record();
        StatusPageService::forget();

        $this->line(sprintf('rules evaluated: %d, opened: %d, resolved: %d, reminders: %d, skipped: %d', $summary['evaluated'], $summary['opened'], $summary['resolved'], $summary['reminders'], $summary['skipped']));

        return self::SUCCESS;
    }
}
