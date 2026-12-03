<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #388 (Mod 142) — print engine and visual document designer: the multi-brand letterhead profiles, the print templates (millimetre layout schema
 * and print styles) with their immutable version history and protected regulatory zones (Swiss QR-bill payment part, Italian courtesy footer), and the
 * catalogue of data-binding fields (standard rows with a null tenant, custom calculated fields per tenant). Tenant isolation is the application level
 * TenantScope (nullable tenant_id on every row; null rows are global read-only data). JSON columns instead of JSONB and no engine specific SQL
 * (SQLite and PostgreSQL); the one default template per tenant and document type is kept by the application in a transaction.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->letterheads();
        $this->templates();
        $this->versions();
        $this->zones();
        $this->bindingFields();
    }

    public function down(): void
    {
        foreach ([
            'template_data_binding_fields', 'protected_regulatory_zones', 'print_document_template_versions', 'print_document_templates', 'tenant_letterhead_profiles',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function letterheads(): void
    {
        if (Schema::hasTable('tenant_letterhead_profiles')) {
            return;
        }

        Schema::create('tenant_letterhead_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->string('brand_name', 120);
            $table->string('logo_asset_path', 255)->nullable();
            $table->string('secondary_logo_path', 255)->nullable();
            $table->json('header_html_json')->nullable();
            $table->json('footer_html_json')->nullable();
            $table->string('primary_color_hex', 9)->nullable();
            $table->string('accent_color_hex', 9)->nullable();
            $table->string('iban_chf', 34)->nullable();
            $table->string('iban_eur', 34)->nullable();
            $table->string('qr_iban', 34)->nullable();
            $table->boolean('is_default')->default(false);
            $this->audit($table);

            $table->index(['tenant_id', 'is_default'], 'prtlh_default_idx');
        });
    }

    private function templates(): void
    {
        if (Schema::hasTable('print_document_templates')) {
            return;
        }

        Schema::create('print_document_templates', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('letterhead_profile_id')->nullable()->constrained('tenant_letterhead_profiles')->nullOnDelete();
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('document_type', 30);
            $table->string('page_size', 20)->default('a4');
            $table->decimal('custom_width_mm', 7, 2)->nullable();
            $table->decimal('custom_height_mm', 7, 2)->nullable();
            $table->string('orientation', 12)->default('portrait');
            $table->json('layout_schema_json');
            $table->longText('css_print_styles')->nullable();
            $table->boolean('is_default_for_tenant')->default(false);
            $table->boolean('is_system')->default(false);
            // Key of the system template in lang `print_designer.system_templates` (name and description in the language of the operator).
            $table->string('system_key', 60)->nullable();
            $table->unsignedInteger('version_number')->default(1);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->index(['tenant_id', 'document_type', 'is_default_for_tenant'], 'prtpl_default_idx');
            $table->index(['tenant_id', 'document_type', 'is_active'], 'prtpl_type_idx');
            $table->index(['system_key'], 'prtpl_system_idx');
        });
    }

    private function versions(): void
    {
        if (Schema::hasTable('print_document_template_versions')) {
            return;
        }

        Schema::create('print_document_template_versions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('template_id')->constrained('print_document_templates')->cascadeOnDelete();
            $table->unsignedInteger('version_number');
            $table->json('layout_schema_json');
            $table->longText('css_print_styles')->nullable();
            $table->json('protected_zones_snapshot_json')->nullable();
            $table->json('geometry_snapshot_json')->nullable();
            $table->string('change_summary', 255)->nullable();
            $this->audit($table);

            $table->unique(['template_id', 'version_number'], 'prtver_number_uq');
        });
    }

    private function zones(): void
    {
        if (Schema::hasTable('protected_regulatory_zones')) {
            return;
        }

        Schema::create('protected_regulatory_zones', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('template_id')->constrained('print_document_templates')->cascadeOnDelete();
            $table->string('zone_type', 40);
            $table->json('locked_dimensions_mm');
            $table->string('enforced_font_family', 40)->default('Liberation Sans');
            $table->boolean('perforation_scissors_line_enabled')->default(true);
            $table->boolean('is_locked')->default(true);
            $this->audit($table);

            $table->unique(['template_id', 'zone_type'], 'prtzone_type_uq');
        });
    }

    private function bindingFields(): void
    {
        if (Schema::hasTable('template_data_binding_fields')) {
            return;
        }

        Schema::create('template_data_binding_fields', function (Blueprint $table): void {
            $this->base($table);
            $table->string('document_type', 30)->default('*');
            $table->string('field_path', 160);
            $table->string('category', 20)->default('calculated');
            $table->string('translation_key', 190);
            $table->string('data_type', 20)->default('string');
            $table->text('calculation_formula')->nullable();
            $table->text('conditional_visibility_expression')->nullable();
            $table->json('localized_format_rule')->nullable();
            $table->boolean('is_system')->default(false);
            $this->audit($table);

            $table->index(['tenant_id', 'document_type'], 'prtfld_type_idx');
            $table->index(['field_path'], 'prtfld_path_idx');
        });
    }
};
