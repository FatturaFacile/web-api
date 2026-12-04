<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

/**
 * Starter alert rules and runbook of the platform (Issue #261): p95 latency, 5xx rate, failed jobs, queue depth, workers, database connections,
 * connectors and health checks. Idempotent (matched by name) and platform-wide; notification channels are left empty on purpose: an
 * administrator adds e-mail / Slack / Teams / webhook targets from the console. Run with
 * `php artisan db:seed --class=ObservabilityAlertingDefaultsSeeder`. Not part of TestingSeeder.
 */
final class ObservabilityAlertingDefaultsSeeder extends Seeder
{
    public function run(): void
    {
        $runbookId = $this->runbook();
        $now = now();

        $rules = [
            ['API latency p95 above 1 s', 'http_p95_ms', '>', 1000, 5, 'warning', 2],
            ['API latency p99 above 3 s', 'http_p99_ms', '>', 3000, 5, 'critical', 3],
            ['HTTP 5xx rate above 5 %', 'http_error_rate', '>', 5, 5, 'critical', 2],
            ['Failed jobs above 10 %', 'queue_failure_rate', '>', 10, 15, 'warning', 2],
            ['Queue backlog above 1000 jobs', 'queue_depth', '>', 1000, 5, 'warning', 3],
            ['No queue worker alive', 'workers_active', '<', 1, 5, 'critical', 3],
            ['Database connections above 85 %', 'db_connection_saturation', '>', 85, 5, 'critical', 2],
            ['Slow queries above 50 in the window', 'db_slow_queries', '>', 50, 10, 'warning', 1],
            ['An institutional connector is unreachable', 'connectors_down', '>', 0, 10, 'warning', 2],
            ['Database or cache health check failing', 'health_check_failures', '>', 0, 5, 'critical', 1],
        ];

        foreach ($rules as [$name, $metric, $operator, $threshold, $window, $severity, $breaches]) {
            if (DB::table('observability_alert_rules')->where('name', $name)->whereNull('tenant_id')->whereNull('deleted_at')->exists()) {
                continue;
            }

            DB::table('observability_alert_rules')->insert([
                'id' => (string) Str::uuid7(), 'tenant_id' => null, 'runbook_id' => $runbookId, 'name' => $name, 'metric' => $metric, 'component' => null,
                'operator' => $operator, 'threshold' => $threshold, 'window_minutes' => $window, 'severity' => $severity, 'cooldown_minutes' => 30,
                'consecutive_breaches' => $breaches, 'channels' => json_encode([]), 'enabled' => true, 'breach_count' => 0, 'created_at' => $now, 'updated_at' => $now,
            ]);
        }
    }

    private function runbook(): string
    {
        $title = 'Platform degradation: first response';
        $existing = DB::table('observability_runbooks')->where('title', $title)->whereNull('tenant_id')->whereNull('deleted_at')->value('id');

        if (is_string($existing)) {
            return $existing;
        }

        $id = (string) Str::uuid7();
        DB::table('observability_runbooks')->insert([
            'id' => $id,
            'tenant_id' => null,
            'title' => $title,
            'summary' => 'Checklist for the first fifteen minutes after a latency, error-rate, queue or database alert.',
            'steps' => json_encode([
                ['title' => 'Acknowledge the incident', 'detail' => 'Acknowledge it in the console so the others know it is being handled.'],
                ['title' => 'Check what changed', 'detail' => 'Last deploy, migrations, feature flags and configuration changes of the last hour.'],
                ['title' => 'Find an affected request', 'detail' => 'Open the trace and log explorer, filter by 5xx and follow the correlation id to the logs and slow queries.'],
                ['title' => 'Look at the saturation', 'detail' => 'Queue depth, active workers and database connections on the golden signals dashboard.'],
                ['title' => 'Mitigate', 'detail' => 'Roll back the last deploy, scale the workers or put the affected connector in maintenance.'],
                ['title' => 'Communicate', 'detail' => 'Publish the incident on the status page with a customer-facing message.'],
            ], JSON_THROW_ON_ERROR),
            'diagnostics' => json_encode([
                ['label' => 'Tail the application log', 'command' => 'php artisan pail'],
                ['label' => 'List failed jobs', 'command' => 'php artisan queue:failed'],
                ['label' => 'Probe the institutional connectors now', 'command' => 'php artisan observability:probe-connectors'],
            ], JSON_THROW_ON_ERROR),
            'escalation' => json_encode([
                ['level' => 1, 'contact' => 'on-call engineer', 'after_minutes' => 0],
                ['level' => 2, 'contact' => 'engineering lead', 'after_minutes' => 30],
            ], JSON_THROW_ON_ERROR),
            'oncall' => json_encode(['rotation' => 'weekly', 'timezone' => 'Europe/Zurich', 'handoff' => 'Monday 09:00', 'members' => []], JSON_THROW_ON_ERROR),
            'created_at' => now(),
            'updated_at' => now(),
        ]);

        return $id;
    }
}
