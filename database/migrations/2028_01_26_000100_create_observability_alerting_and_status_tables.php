<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #261 (Mod 202 follow-up) — alerting, runbooks, SLOs and the public status page: periodic snapshots of the cumulative RED/USE counters (the
 * window of an alert rule is the difference of two snapshots), alert rules with their incidents, runbooks with on-call metadata, SLO objectives,
 * scheduled maintenance windows, and the correlation id of the endpoint samples (trace / log explorer). tenant_id is nullable everywhere: null is a
 * platform-wide record, a value scopes a rule or an incident to one company. Dialect-agnostic (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('observability_endpoint_samples') && ! Schema::hasColumn('observability_endpoint_samples', 'correlation_id')) {
            Schema::table('observability_endpoint_samples', function (Blueprint $table): void {
                $table->string('correlation_id', 64)->nullable();
                $table->index('correlation_id', 'obs_endpoint_correlation_idx');
            });
        }

        if (! Schema::hasTable('observability_metric_snapshots')) {
            Schema::create('observability_metric_snapshots', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->unsignedBigInteger('requests_total')->default(0);
                $table->unsignedBigInteger('errors_total')->default(0);
                $table->unsignedBigInteger('duration_count')->default(0);
                $table->decimal('duration_sum', 18, 6)->default(0);
                $table->json('duration_buckets')->nullable();
                $table->unsignedBigInteger('jobs_total')->default(0);
                $table->unsignedBigInteger('jobs_failed_total')->default(0);
                $table->unsignedBigInteger('slow_queries_total')->default(0);
                $table->unsignedBigInteger('cache_hits_total')->default(0);
                $table->unsignedBigInteger('cache_misses_total')->default(0);
                $table->unsignedInteger('queue_depth')->default(0);
                $table->unsignedInteger('workers_active')->default(0);
                $table->unsignedInteger('db_connections')->nullable();
                $table->unsignedInteger('db_max_connections')->nullable();
                $table->unsignedInteger('memory_mb')->default(0);
                $table->unsignedBigInteger('auth_requests_total')->default(0);
                $table->unsignedBigInteger('auth_errors_total')->default(0);
                $table->unsignedSmallInteger('health_failures')->default(0);
                $table->boolean('db_healthy')->default(true);
                $table->json('connectors')->nullable();
                $table->timestamp('recorded_at', 6);

                $table->index('recorded_at', 'obs_snapshot_recorded_idx');
                $table->index(['tenant_id', 'recorded_at'], 'obs_snapshot_tenant_recorded_idx');
            });
        }

        if (! Schema::hasTable('observability_runbooks')) {
            Schema::create('observability_runbooks', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('title', 160);
                $table->text('summary')->nullable();
                $table->json('steps');
                $table->json('diagnostics')->nullable();
                $table->json('escalation')->nullable();
                $table->json('oncall')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'title'], 'obs_runbook_tenant_title_idx');
            });
        }

        if (! Schema::hasTable('observability_alert_rules')) {
            Schema::create('observability_alert_rules', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->uuid('runbook_id')->nullable();
                $table->string('name', 160);
                $table->string('metric', 40);
                $table->string('component', 40)->nullable();
                $table->string('operator', 4)->default('>');
                $table->decimal('threshold', 18, 4);
                $table->unsignedSmallInteger('window_minutes')->default(5);
                $table->string('severity', 12)->default('warning');
                $table->unsignedSmallInteger('cooldown_minutes')->default(15);
                $table->unsignedSmallInteger('consecutive_breaches')->default(1);
                $table->json('channels')->nullable();
                $table->boolean('enabled')->default(true);
                $table->unsignedSmallInteger('breach_count')->default(0);
                $table->timestamp('last_evaluated_at')->nullable();
                $table->timestamp('last_triggered_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'enabled'], 'obs_rule_tenant_enabled_idx');
                $table->index('runbook_id', 'obs_rule_runbook_idx');
            });
        }

        if (! Schema::hasTable('observability_alert_incidents')) {
            Schema::create('observability_alert_incidents', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->uuid('rule_id')->nullable();
                $table->uuid('runbook_id')->nullable();
                $table->string('fingerprint', 64);
                $table->string('title', 190);
                $table->string('metric', 40)->nullable();
                $table->string('severity', 12)->default('warning');
                $table->string('status', 16)->default('open');
                $table->string('component', 40)->nullable();
                $table->decimal('observed_value', 18, 4)->nullable();
                $table->decimal('threshold', 18, 4)->nullable();
                $table->boolean('is_public')->default(false);
                $table->string('public_title', 190)->nullable();
                $table->text('public_message')->nullable();
                $table->unsignedSmallInteger('occurrences')->default(1);
                $table->string('acknowledged_by', 190)->nullable();
                $table->timestamp('opened_at');
                $table->timestamp('acknowledged_at')->nullable();
                $table->timestamp('resolved_at')->nullable();
                $table->timestamp('last_notified_at')->nullable();
                $table->timestamps();

                $table->index(['status', 'severity'], 'obs_incident_status_severity_idx');
                $table->index(['rule_id', 'status'], 'obs_incident_rule_status_idx');
                $table->index(['tenant_id', 'opened_at'], 'obs_incident_tenant_opened_idx');
                $table->index('fingerprint', 'obs_incident_fingerprint_idx');
            });
        }

        if (! Schema::hasTable('observability_maintenance_windows')) {
            Schema::create('observability_maintenance_windows', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('title', 190);
                $table->text('message')->nullable();
                $table->json('components')->nullable();
                $table->timestamp('starts_at');
                $table->timestamp('ends_at');
                $table->timestamps();

                $table->index(['starts_at', 'ends_at'], 'obs_maintenance_window_idx');
                $table->index('tenant_id', 'obs_maintenance_tenant_idx');
            });
        }

        if (! Schema::hasTable('observability_slo_objectives')) {
            Schema::create('observability_slo_objectives', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('component', 40);
                $table->decimal('availability_target', 6, 3)->default(99.9);
                $table->unsignedInteger('latency_target_ms')->default(500);
                $table->decimal('latency_compliance_target', 6, 3)->default(95);
                $table->unsignedSmallInteger('window_days')->default(30);
                $table->timestamps();

                $table->unique('component', 'obs_slo_component_unique');
                $table->index('tenant_id', 'obs_slo_tenant_idx');
            });
        }

        if (! Schema::hasTable('observability_status_daily')) {
            Schema::create('observability_status_daily', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('component', 40);
                $table->date('day');
                $table->decimal('availability', 6, 3);
                $table->timestamps();

                $table->unique(['component', 'day'], 'obs_status_daily_unique');
                $table->index('tenant_id', 'obs_status_daily_tenant_idx');
            });
        }
    }

    public function down(): void
    {
        foreach (['observability_status_daily', 'observability_slo_objectives', 'observability_maintenance_windows', 'observability_alert_incidents', 'observability_alert_rules', 'observability_runbooks', 'observability_metric_snapshots'] as $table) {
            Schema::dropIfExists($table);
        }

        if (Schema::hasColumn('observability_endpoint_samples', 'correlation_id')) {
            Schema::table('observability_endpoint_samples', function (Blueprint $table): void {
                $table->dropIndex('obs_endpoint_correlation_idx');
                $table->dropColumn('correlation_id');
            });
        }
    }
};
