<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #482 (Mod 236) — dangerous goods: the ADR UN catalogue, the mixed loading rules (ADR 7.5.2), the dangerous profile of the products (ADR / CLP / GHS /
 * UFI / OPChim), the safety data sheet revisions, the evidentiary ledger of the sheets sent to the customers (REACH art. 31, OPChim art. 53-55), the ADR
 * certificates of the drivers, the ADR equipment of the vehicles and the ADR snapshot of the delivery notes. Tenant isolation is the application level
 * TenantScope (nullable tenant_id on every row; null rows of the catalogue and of the rules are global read-only reference data). JSON columns instead of
 * JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->catalogue();
        $this->mixedLoadingRules();
        $this->productProfiles();
        $this->sdsRevisions();
        $this->sdsDeliveries();
        $this->driversAndVehicles();
        $this->deliveryNoteSummaries();
    }

    public function down(): void
    {
        foreach ([
            'delivery_note_adr_summaries', 'adr_vehicle_profiles', 'adr_driver_certificates', 'customer_sds_deliveries', 'sds_document_revisions',
            'product_dangerous_profiles', 'adr_mixed_loading_rules', 'adr_un_catalog',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function catalogue(): void
    {
        if (Schema::hasTable('adr_un_catalog')) {
            return;
        }

        Schema::create('adr_un_catalog', function (Blueprint $table): void {
            $this->base($table);
            // UN number plus packing group: the same UN number has one entry per packing group (UN 1263 PG II and PG III).
            $table->string('catalog_key', 40);
            $table->string('un_number', 4);
            $table->string('proper_shipping_name_it', 300);
            $table->string('proper_shipping_name_de', 300);
            $table->string('proper_shipping_name_fr', 300);
            $table->string('proper_shipping_name_en', 300);
            $table->string('hazard_class', 4);
            $table->string('classification_code', 10)->nullable();
            $table->string('packing_group', 3)->nullable();
            $table->json('labels');
            $table->string('tunnel_restriction_code', 12)->nullable();
            $table->unsignedTinyInteger('transport_category')->default(2);
            // Quantity of the 1,000 point rule: net kg for solids and liquefied gases, litres for liquids and compressed gases.
            $table->string('quantity_basis', 2)->default('kg');
            $table->decimal('lq_max_quantity', 12, 3)->nullable();
            $table->string('lq_unit', 2)->nullable();
            $table->string('eq_code', 3)->nullable();
            $table->json('special_provisions')->nullable();
            $table->boolean('environmental_hazard')->default(false);
            // N.O.S. entries need the technical name of the dangerous component (ADR 3.1.2.8).
            $table->boolean('requires_technical_name')->default(false);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'catalog_key'], 'adr_un_key_uq');
            $table->index(['un_number'], 'adr_un_number_idx');
            $table->index(['tenant_id', 'hazard_class'], 'adr_un_class_idx');
        });
    }

    private function mixedLoadingRules(): void
    {
        if (Schema::hasTable('adr_mixed_loading_rules')) {
            return;
        }

        Schema::create('adr_mixed_loading_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->string('class_a', 4);
            $table->string('class_b', 4);
            // allowed | prohibited | conditional_segregation
            $table->string('rule', 30);
            $table->string('reason_code', 60);
            // adr_7_5_2 | suva_vkf | dlgs_81_08
            $table->string('source', 30)->default('adr_7_5_2');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'class_a', 'class_b'], 'adr_mix_pair_idx');
        });
    }

    private function productProfiles(): void
    {
        if (Schema::hasTable('product_dangerous_profiles')) {
            return;
        }

        Schema::create('product_dangerous_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('product_id')->constrained('products')->cascadeOnDelete();
            $table->boolean('is_dangerous_good')->default(false);
            $table->foreignUuid('adr_un_catalog_id')->nullable()->constrained('adr_un_catalog')->nullOnDelete();
            $table->string('custom_technical_name_it', 300)->nullable();
            $table->string('custom_technical_name_de', 300)->nullable();
            $table->string('custom_technical_name_fr', 300)->nullable();
            $table->string('custom_technical_name_en', 300)->nullable();
            $table->decimal('net_explosive_mass_kg', 12, 4)->nullable();
            $table->decimal('density_kg_l', 8, 4)->nullable();
            // Net content of one sales unit (a 5 L tin sold as PZ: 5 L), in kg or l.
            $table->decimal('content_per_unit', 12, 4)->nullable();
            $table->string('content_unit', 2)->nullable();
            $table->boolean('is_limited_quantity')->default(false);
            $table->boolean('is_excepted_quantity')->default(false);
            $table->json('ghs_pictograms')->nullable();
            $table->string('signal_word', 10)->default('none');
            $table->json('hazard_statements')->nullable();
            $table->json('precautionary_statements')->nullable();
            $table->string('ufi_code', 19)->nullable();
            $table->string('swiss_rpc_szid', 40)->nullable();
            $table->json('cas_numbers')->nullable();
            $table->json('ec_numbers')->nullable();
            $table->string('storage_class_trgs510', 20)->nullable();
            $table->text('suva_vkf_notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'product_id'], 'pdp_product_uq');
            $table->index(['tenant_id', 'is_dangerous_good'], 'pdp_dangerous_idx');
            $table->index(['tenant_id', 'ufi_code'], 'pdp_ufi_idx');
        });
    }

    private function sdsRevisions(): void
    {
        if (Schema::hasTable('sds_document_revisions')) {
            return;
        }

        Schema::create('sds_document_revisions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('product_id')->constrained('products')->cascadeOnDelete();
            $table->string('version_number', 12);
            $table->date('revision_date');
            $table->date('effective_date')->nullable();
            $table->string('language', 2);
            $table->string('disk', 50);
            $table->string('file_path', 500);
            $table->string('file_name', 255);
            $table->string('file_hash_sha256', 64);
            $table->boolean('reach_compliant')->default(true);
            $table->boolean('opchim_compliant')->default(false);
            $table->boolean('is_extended_sds')->default(false);
            $table->text('change_summary')->nullable();
            // draft | active | superseded
            $table->string('status', 12)->default('draft');
            $table->uuid('published_by_user_id')->nullable();
            $table->dateTime('published_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'product_id', 'language', 'version_number'], 'sds_rev_version_uq');
            $table->index(['tenant_id', 'product_id', 'language', 'status'], 'sds_rev_active_idx');
        });
    }

    private function sdsDeliveries(): void
    {
        if (Schema::hasTable('customer_sds_deliveries')) {
            return;
        }

        Schema::create('customer_sds_deliveries', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->constrained('contacts')->cascadeOnDelete();
            $table->foreignUuid('product_id')->constrained('products')->cascadeOnDelete();
            $table->foreignUuid('sds_document_revision_id')->constrained('sds_document_revisions')->restrictOnDelete();
            // first_supply_ddt | first_supply_invoice | revision_update_12m | manual_resend
            $table->string('trigger_type', 30);
            $table->string('source_document_type', 20)->nullable();
            $table->uuid('source_document_id')->nullable();
            $table->string('recipient_email', 255)->nullable();
            $table->string('recipient_pec', 255)->nullable();
            // email | pec
            $table->string('dispatch_channel', 5);
            $table->string('language_sent', 2);
            $table->string('sds_sha256_snapshot', 64);
            // queued | sent | delivered | bounced | failed
            $table->string('delivery_status', 12)->default('queued');
            $table->string('provider_message_id', 255)->nullable();
            $table->text('error_message')->nullable();
            $table->dateTime('sent_at')->nullable();
            $table->dateTime('delivered_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'customer_id', 'product_id'], 'csd_customer_product_idx');
            $table->index(['tenant_id', 'sds_document_revision_id', 'customer_id'], 'csd_revision_customer_idx');
            $table->index(['tenant_id', 'delivery_status'], 'csd_status_idx');
            $table->index(['tenant_id', 'trigger_type'], 'csd_trigger_idx');
        });
    }

    private function driversAndVehicles(): void
    {
        if (! Schema::hasTable('adr_driver_certificates')) {
            Schema::create('adr_driver_certificates', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('employee_id')->nullable();
                $table->string('driver_name', 160);
                $table->string('cfp_adr_number', 60);
                // Classes the certificate covers (base course: all but 1 and 7; the specialisations add tanks, class 1 and class 7).
                $table->json('cfp_adr_classes');
                $table->date('cfp_adr_expiry_date');
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'employee_id'], 'adr_drv_employee_idx');
                $table->index(['tenant_id', 'cfp_adr_expiry_date'], 'adr_drv_expiry_idx');
            });
        }

        if (! Schema::hasTable('adr_vehicle_profiles')) {
            Schema::create('adr_vehicle_profiles', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('fleet_vehicle_id')->nullable();
                $table->string('license_plate', 20);
                $table->boolean('has_orange_plates')->default(false);
                $table->boolean('has_adr_equipment_kit')->default(false);
                $table->date('adr_vehicle_certificate_expiry')->nullable();
                // Tunnel category the vehicle may travel (B, C, D, E): the code of the load must not be more restrictive than the permit.
                $table->string('tunnel_permit_category', 1)->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'license_plate'], 'adr_veh_plate_uq');
            });
        }
    }

    private function deliveryNoteSummaries(): void
    {
        if (Schema::hasTable('delivery_note_adr_summaries')) {
            return;
        }

        Schema::create('delivery_note_adr_summaries', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('delivery_note_id')->constrained('delivery_notes')->cascadeOnDelete();
            $table->decimal('total_adr_points', 14, 3)->default(0);
            $table->boolean('is_1000_points_exempt')->default(true);
            $table->boolean('has_mixed_loading_violation')->default(false);
            $table->string('restrictive_tunnel_code', 12)->nullable();
            $table->json('category_breakdown_json')->nullable();
            $table->boolean('driver_adr_valid')->nullable();
            $table->json('adr_validation_warnings_json')->nullable();
            $table->uuid('driver_certificate_id')->nullable();
            $table->uuid('vehicle_profile_id')->nullable();
            $table->dateTime('calculated_at');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'delivery_note_id'], 'dnas_note_uq');
        });
    }
};
