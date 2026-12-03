<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #527 (Mod 281) — software house, system integrator and MSP vertical: prepaid-hours (Monte Ore) contracts with an immutable deduction ledger, SLA policy
 * matrices with per-ticket timers, cloud / SaaS subscriptions with seat events and pro-rata, distributor reconciliation, the customer CMDB, release notes and
 * KPI snapshots. Tenant isolation is the application level TenantScope (nullable tenant_id on every row). JSON columns instead of JSONB and no engine specific
 * SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->slaPolicies();
        $this->contracts();
        $this->ledger();
        $this->slaTimers();
        $this->cloud();
        $this->billing();
        $this->distributor();
        $this->cmdb();
        $this->extras();
    }

    public function down(): void
    {
        foreach ([
            'msp_kpi_snapshots', 'msp_release_notes', 'customer_it_asset_links', 'customer_it_assets', 'msp_reconciliation_findings', 'msp_reconciliation_runs',
            'msp_distributor_invoice_lines', 'msp_distributor_invoices', 'msp_billing_lines', 'subscription_seat_events', 'msp_cloud_subscriptions',
            'msp_renewal_proposals', 'msp_sla_credits', 'msp_ticket_slas', 'ticket_time_deductions', 'msp_contracts', 'sla_policy_tiers', 'sla_policy_matrices',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function stamps(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function slaPolicies(): void
    {
        if (! Schema::hasTable('sla_policy_matrices')) {
            Schema::create('sla_policy_matrices', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('name', 160);
                $table->text('description')->nullable();
                // The clock counts business hours of the calendar (holidays included) or the wall clock (24x7 support).
                $table->boolean('uses_business_hours')->default(true);
                $table->uuid('business_hours_calendar_id')->nullable();
                $table->unsignedSmallInteger('warning_percent')->default(80);
                // Ticket statuses that stop the clock, normally "pending_customer" (waiting for the customer).
                $table->json('pause_statuses')->nullable();
                $table->decimal('penalty_cap_percent', 5, 2)->nullable();
                $table->boolean('is_default')->default(false);
                $table->boolean('is_active')->default(true);
                $this->stamps($table);

                $table->unique(['tenant_id', 'code'], 'slamx_code_uq');
                $table->index(['tenant_id', 'is_active'], 'slamx_active_idx');
            });
        }

        if (! Schema::hasTable('sla_policy_tiers')) {
            Schema::create('sla_policy_tiers', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('sla_policy_matrix_id')->constrained('sla_policy_matrices')->cascadeOnDelete();
                $table->string('priority', 2);
                $table->unsignedInteger('frt_minutes');
                $table->unsignedInteger('resolution_minutes');
                $table->string('penalty_type', 20)->default('none');
                $table->decimal('penalty_value', 12, 2)->default(0);
                $this->stamps($table);

                $table->unique(['sla_policy_matrix_id', 'priority'], 'slatier_priority_uq');
            });
        }
    }

    private function contracts(): void
    {
        if (Schema::hasTable('msp_contracts')) {
            return;
        }

        Schema::create('msp_contracts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->foreignUuid('sla_policy_matrix_id')->nullable()->constrained('sla_policy_matrices')->nullOnDelete();
            $table->uuid('service_contract_id')->nullable();
            $table->string('contract_number', 40);
            $table->string('name', 200);
            $table->string('status', 20)->default('draft');
            $table->date('starts_on');
            $table->date('ends_on')->nullable();
            $table->decimal('purchased_hours', 12, 4)->default(0);
            $table->decimal('rollover_hours', 12, 4)->default(0);
            $table->decimal('consumed_hours', 12, 4)->default(0);
            $table->decimal('min_hours_threshold', 10, 2)->default(0);
            $table->unsignedSmallInteger('increment_minutes')->default(15);
            $table->unsignedSmallInteger('grace_minutes')->default(0);
            $table->string('multiplier_mode', 12)->default('highest');
            $table->json('band_multipliers')->nullable();
            $table->json('priority_multipliers')->nullable();
            $table->json('business_hours')->nullable();
            $table->string('timezone', 40)->default('Europe/Rome');
            $table->string('holiday_country', 2)->default('IT');
            $table->string('holiday_region', 8)->nullable();
            $table->string('rollover_policy', 12)->default('none');
            $table->decimal('rollover_cap_hours', 10, 2)->nullable();
            $table->boolean('auto_renewal_proposal')->default(true);
            $table->decimal('renewal_pack_hours', 10, 2)->default(0);
            $table->decimal('renewal_hourly_rate', 12, 2)->default(0);
            $table->decimal('renewal_tax_rate', 5, 2)->default(22);
            $table->decimal('monthly_fee', 12, 2)->default(0);
            $table->decimal('hourly_rate', 12, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->json('financial_links')->nullable();
            $table->dateTime('low_balance_notified_at')->nullable();
            $table->text('notes')->nullable();
            $this->stamps($table);

            $table->unique(['tenant_id', 'contract_number'], 'mspctr_number_uq');
            $table->index(['tenant_id', 'status'], 'mspctr_status_idx');
            $table->index(['tenant_id', 'customer_id'], 'mspctr_customer_idx');
        });
    }

    private function ledger(): void
    {
        if (Schema::hasTable('ticket_time_deductions')) {
            return;
        }

        // Append-only: a correction is a new entry (reversal / adjustment) that points to the one it corrects.
        Schema::create('ticket_time_deductions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('msp_contract_id')->constrained('msp_contracts')->restrictOnDelete();
            $table->uuid('ticket_id')->nullable();
            $table->uuid('time_entry_id')->nullable();
            $table->uuid('technician_id')->nullable();
            $table->uuid('operator_user_id')->nullable();
            $table->uuid('reverses_id')->nullable();
            $table->string('kind', 20);
            $table->dateTime('worked_at');
            $table->unsignedInteger('raw_minutes')->default(0);
            $table->boolean('grace_applied')->default(false);
            $table->unsignedInteger('rounded_minutes')->default(0);
            $table->string('time_band', 20)->nullable();
            $table->string('priority', 2)->nullable();
            $table->decimal('multiplier', 6, 2)->default(1);
            $table->decimal('deducted_hours', 12, 4)->default(0);
            $table->decimal('credited_hours', 12, 4)->default(0);
            $table->decimal('balance_after', 12, 4)->default(0);
            $table->string('description', 300)->nullable();
            $table->text('reason')->nullable();
            $table->string('idempotency_key', 120)->nullable();
            $this->stamps($table);

            $table->unique(['tenant_id', 'idempotency_key'], 'ttd_idem_uq');
            $table->index(['msp_contract_id', 'worked_at'], 'ttd_contract_idx');
            $table->index(['tenant_id', 'ticket_id'], 'ttd_ticket_idx');
            $table->index(['reverses_id'], 'ttd_reverses_idx');
        });
    }

    private function slaTimers(): void
    {
        if (! Schema::hasTable('msp_ticket_slas')) {
            Schema::create('msp_ticket_slas', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('ticket_id');
                $table->foreignUuid('msp_contract_id')->nullable()->constrained('msp_contracts')->nullOnDelete();
                $table->foreignUuid('sla_policy_matrix_id')->nullable()->constrained('sla_policy_matrices')->nullOnDelete();
                $table->uuid('credit_id')->nullable();
                $table->string('priority', 2);
                $table->boolean('uses_business_hours')->default(true);
                $table->unsignedSmallInteger('warning_percent')->default(80);
                $table->unsignedInteger('frt_target_minutes');
                $table->unsignedInteger('resolution_target_minutes');
                $table->string('frt_penalty_type', 20)->default('none');
                $table->decimal('frt_penalty_value', 12, 2)->default(0);
                $table->string('resolution_penalty_type', 20)->default('none');
                $table->decimal('resolution_penalty_value', 12, 2)->default(0);
                $table->dateTime('started_at');
                $table->dateTime('first_response_at')->nullable();
                $table->dateTime('resolved_at')->nullable();
                $table->json('pauses')->nullable();
                $table->string('phase', 12)->default('running');
                $table->string('frt_outcome', 12)->default('pending');
                $table->string('resolution_outcome', 12)->default('pending');
                $table->unsignedInteger('frt_elapsed_minutes')->default(0);
                $table->unsignedInteger('resolution_elapsed_minutes')->default(0);
                $table->dateTime('frt_warning_sent_at')->nullable();
                $table->dateTime('resolution_warning_sent_at')->nullable();
                $table->dateTime('frt_breached_at')->nullable();
                $table->dateTime('resolution_breached_at')->nullable();
                $table->dateTime('frt_breach_notified_at')->nullable();
                $table->dateTime('resolution_breach_notified_at')->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'ticket_id'], 'mspsla_ticket_uq');
                $table->index(['tenant_id', 'phase'], 'mspsla_phase_idx');
                $table->index(['msp_contract_id', 'started_at'], 'mspsla_contract_idx');
            });
        }

        if (! Schema::hasTable('msp_sla_credits')) {
            Schema::create('msp_sla_credits', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('msp_contract_id')->constrained('msp_contracts')->cascadeOnDelete();
                $table->uuid('billing_line_id')->nullable();
                $table->date('period_start');
                $table->date('period_end');
                $table->unsignedInteger('breach_count')->default(0);
                $table->decimal('gross_amount', 12, 2)->default(0);
                $table->decimal('cap_amount', 12, 2)->nullable();
                $table->decimal('credit_amount', 12, 2)->default(0);
                $table->string('status', 12)->default('computed');
                $table->json('detail')->nullable();
                $this->stamps($table);

                $table->unique(['msp_contract_id', 'period_start', 'period_end'], 'mspcred_period_uq');
            });
        }

        if (! Schema::hasTable('msp_renewal_proposals')) {
            Schema::create('msp_renewal_proposals', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('msp_contract_id')->constrained('msp_contracts')->cascadeOnDelete();
                $table->uuid('quote_id')->nullable();
                $table->string('status', 12)->default('proposed');
                $table->string('trigger', 20)->default('manual');
                $table->decimal('pack_hours', 10, 2);
                $table->decimal('unit_price', 12, 2);
                $table->decimal('net_amount', 12, 2);
                $table->string('currency', 3)->default('EUR');
                $table->decimal('balance_at_trigger', 12, 4)->default(0);
                $table->dateTime('notified_at')->nullable();
                $this->stamps($table);

                $table->index(['msp_contract_id', 'status'], 'mspren_contract_idx');
            });
        }
    }

    private function cloud(): void
    {
        if (! Schema::hasTable('msp_cloud_subscriptions')) {
            Schema::create('msp_cloud_subscriptions', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->foreignUuid('msp_contract_id')->nullable()->constrained('msp_contracts')->nullOnDelete();
                // Subscription of the recurring billing module this one mirrors, when the company bills it there.
                $table->uuid('subscription_id')->nullable();
                $table->string('vendor', 24);
                $table->string('sku', 120);
                $table->string('product_name', 200);
                $table->string('distributor_ref', 160)->nullable();
                $table->string('unit', 8)->default('seat');
                $table->decimal('quantity', 14, 2)->default(0);
                $table->decimal('unit_price', 12, 4)->default(0);
                $table->decimal('unit_cost', 12, 4)->default(0);
                $table->string('billing_cycle', 12)->default('monthly');
                $table->date('billing_anchor');
                $table->string('status', 12)->default('active');
                $table->date('started_on');
                $table->date('ended_on')->nullable();
                $table->date('billed_through')->nullable();
                $table->string('currency', 3)->default('EUR');
                $table->decimal('tax_rate', 5, 2)->default(22);
                $table->text('notes')->nullable();
                $this->stamps($table);

                $table->index(['tenant_id', 'status'], 'mspcloud_status_idx');
                $table->index(['tenant_id', 'customer_id'], 'mspcloud_customer_idx');
                $table->index(['tenant_id', 'vendor', 'sku'], 'mspcloud_sku_idx');
            });
        }

        if (! Schema::hasTable('subscription_seat_events')) {
            Schema::create('subscription_seat_events', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('cloud_subscription_id')->constrained('msp_cloud_subscriptions')->cascadeOnDelete();
                $table->uuid('billing_line_id')->nullable();
                $table->uuid('requested_by_contact_id')->nullable();
                $table->uuid('decided_by')->nullable();
                $table->string('event_type', 12);
                $table->string('status', 20)->default('applied');
                $table->string('source', 12)->default('staff');
                $table->decimal('delta_quantity', 14, 2);
                $table->decimal('quantity_before', 14, 2);
                $table->decimal('quantity_after', 14, 2);
                $table->date('effective_date');
                $table->decimal('unit_price', 12, 4);
                $table->date('period_start');
                $table->date('period_end');
                $table->unsignedSmallInteger('period_days');
                $table->unsignedSmallInteger('active_days');
                $table->decimal('prorata_ratio', 9, 6);
                $table->decimal('prorata_amount', 12, 2);
                $table->dateTime('decided_at')->nullable();
                $table->text('reason')->nullable();
                $this->stamps($table);

                $table->index(['cloud_subscription_id', 'effective_date'], 'seatev_sub_idx');
                $table->index(['tenant_id', 'status'], 'seatev_status_idx');
            });
        }
    }

    private function billing(): void
    {
        if (Schema::hasTable('msp_billing_lines')) {
            return;
        }

        Schema::create('msp_billing_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->uuid('cloud_subscription_id')->nullable();
            $table->uuid('msp_contract_id')->nullable();
            $table->uuid('seat_event_id')->nullable();
            $table->uuid('invoice_id')->nullable();
            $table->string('kind', 24);
            $table->string('status', 12)->default('pending');
            $table->string('description', 300);
            $table->decimal('quantity', 14, 4)->default(1);
            $table->decimal('unit_price', 12, 4)->default(0);
            $table->decimal('tax_rate', 5, 2)->default(22);
            $table->decimal('net_amount', 12, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->date('period_start')->nullable();
            $table->date('period_end')->nullable();
            $table->string('source_key', 160);
            $table->dateTime('invoiced_at')->nullable();
            $this->stamps($table);

            $table->unique(['tenant_id', 'source_key'], 'mspline_source_uq');
            $table->index(['tenant_id', 'status', 'customer_id'], 'mspline_pending_idx');
        });
    }

    private function distributor(): void
    {
        if (! Schema::hasTable('msp_distributor_invoices')) {
            Schema::create('msp_distributor_invoices', function (Blueprint $table): void {
                $this->base($table);
                $table->string('vendor', 24);
                $table->string('distributor_name', 160)->nullable();
                $table->string('invoice_number', 80);
                $table->date('period_start');
                $table->date('period_end');
                $table->string('currency', 3)->default('EUR');
                $table->decimal('total_cost', 14, 2)->default(0);
                $table->string('status', 12)->default('imported');
                $this->stamps($table);

                $table->unique(['tenant_id', 'vendor', 'invoice_number'], 'mspdinv_number_uq');
            });
        }

        if (! Schema::hasTable('msp_distributor_invoice_lines')) {
            Schema::create('msp_distributor_invoice_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('distributor_invoice_id')->constrained('msp_distributor_invoices')->cascadeOnDelete();
                $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->uuid('cloud_subscription_id')->nullable();
                $table->string('customer_ref', 160)->nullable();
                $table->string('sku', 120);
                $table->string('description', 300)->nullable();
                $table->decimal('quantity', 14, 2);
                $table->decimal('unit_cost', 12, 4);
                $table->decimal('total_cost', 14, 2);
                $this->stamps($table);

                $table->index(['distributor_invoice_id'], 'mspdline_invoice_idx');
                $table->index(['tenant_id', 'customer_ref'], 'mspdline_ref_idx');
            });
        }

        if (! Schema::hasTable('msp_reconciliation_runs')) {
            Schema::create('msp_reconciliation_runs', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('distributor_invoice_id')->constrained('msp_distributor_invoices')->cascadeOnDelete();
                $table->string('vendor', 24);
                $table->decimal('min_margin_percent', 5, 2)->default(0);
                $table->dateTime('ran_at');
                $table->json('summary')->nullable();
                $this->stamps($table);

                $table->index(['tenant_id', 'ran_at'], 'mspreconrun_idx');
            });
        }

        if (! Schema::hasTable('msp_reconciliation_findings')) {
            Schema::create('msp_reconciliation_findings', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('msp_reconciliation_run_id')->constrained('msp_reconciliation_runs')->cascadeOnDelete();
                $table->uuid('distributor_line_id')->nullable();
                $table->uuid('customer_id')->nullable();
                $table->uuid('cloud_subscription_id')->nullable();
                $table->string('flag', 24);
                $table->string('sku', 120);
                $table->decimal('distributor_quantity', 14, 2)->default(0);
                $table->decimal('billed_quantity', 14, 2)->default(0);
                $table->decimal('unit_cost', 12, 4)->default(0);
                $table->decimal('unit_price', 12, 4)->default(0);
                $table->decimal('cost_total', 14, 2)->default(0);
                $table->decimal('revenue_total', 14, 2)->default(0);
                $table->decimal('margin_percent', 7, 2)->default(0);
                $table->decimal('leakage_amount', 14, 2)->default(0);
                $table->string('resolution', 24)->nullable();
                $table->dateTime('resolved_at')->nullable();
                $table->uuid('resolved_by')->nullable();
                $this->stamps($table);

                $table->index(['msp_reconciliation_run_id', 'flag'], 'mspfind_run_idx');
            });
        }
    }

    private function cmdb(): void
    {
        if (! Schema::hasTable('customer_it_assets')) {
            Schema::create('customer_it_assets', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('asset_tag', 60);
                $table->string('name', 200);
                $table->string('asset_type', 24);
                $table->string('status', 12)->default('active');
                $table->string('criticality', 12)->default('medium');
                $table->string('manufacturer', 120)->nullable();
                $table->string('model', 120)->nullable();
                $table->string('serial_number', 120)->nullable();
                $table->string('hostname', 160)->nullable();
                $table->string('ip_address', 64)->nullable();
                $table->string('location', 200)->nullable();
                $table->date('purchased_on')->nullable();
                $table->date('warranty_expires_on')->nullable();
                $table->date('maintenance_expires_on')->nullable();
                $table->date('warranty_alert_sent_for')->nullable();
                $table->date('maintenance_alert_sent_for')->nullable();
                $table->json('custom_attributes')->nullable();
                $table->text('notes')->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'asset_tag'], 'cita_tag_uq');
                $table->index(['tenant_id', 'customer_id'], 'cita_customer_idx');
                $table->index(['tenant_id', 'asset_type'], 'cita_type_idx');
                $table->index(['tenant_id', 'warranty_expires_on'], 'cita_warranty_idx');
                $table->index(['serial_number'], 'cita_serial_idx');
            });
        }

        if (! Schema::hasTable('customer_it_asset_links')) {
            Schema::create('customer_it_asset_links', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('customer_it_asset_id')->constrained('customer_it_assets')->cascadeOnDelete();
                $table->string('linkable_type', 16);
                $table->uuid('linkable_id');
                $this->stamps($table);

                $table->unique(['customer_it_asset_id', 'linkable_type', 'linkable_id'], 'citalink_uq');
                $table->index(['linkable_type', 'linkable_id'], 'citalink_target_idx');
            });
        }
    }

    private function extras(): void
    {
        if (! Schema::hasTable('msp_release_notes')) {
            Schema::create('msp_release_notes', function (Blueprint $table): void {
                $this->base($table);
                $table->string('product_name', 160);
                $table->string('version', 40);
                $table->string('title', 200);
                $table->text('summary')->nullable();
                $table->text('body');
                $table->string('status', 12)->default('draft');
                $table->dateTime('published_at')->nullable();
                // Customers that see the note; empty / null = every customer of the company.
                $table->json('customer_ids')->nullable();
                $this->stamps($table);

                $table->index(['tenant_id', 'status', 'published_at'], 'mspnote_status_idx');
            });
        }

        if (! Schema::hasTable('msp_kpi_snapshots')) {
            Schema::create('msp_kpi_snapshots', function (Blueprint $table): void {
                $this->base($table);
                $table->date('snapshot_date');
                $table->string('currency', 3)->default('EUR');
                $table->decimal('mrr', 14, 2)->default(0);
                $table->decimal('arr', 14, 2)->default(0);
                $table->unsignedInteger('active_customers')->default(0);
                $table->decimal('logo_churn_percent', 7, 2)->default(0);
                $table->decimal('net_revenue_churn_percent', 7, 2)->default(0);
                $table->decimal('sla_compliance_percent', 7, 2)->default(100);
                $table->decimal('burn_rate_hours_30d', 12, 2)->default(0);
                $table->decimal('hours_balance_total', 14, 4)->default(0);
                $table->json('details')->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'snapshot_date'], 'mspkpi_date_uq');
            });
        }
    }
};
