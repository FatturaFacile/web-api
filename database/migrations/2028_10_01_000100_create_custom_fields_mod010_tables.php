<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 010 (Issue #254): metadata of the no-code custom fields, the form layouts and the print/PDF templates, plus the custom_fields JSON column of the five
 * entities that carry custom fields. JSON columns are jsonb on PostgreSQL (GIN indexed there only) and text on SQLite, so the migration stays portable.
 */
return new class extends Migration
{
    /** @var array<string, string> entity table => short name used in index names */
    private const array ENTITY_TABLES = [
        'contacts' => 'contacts',
        'products' => 'products',
        'quotes' => 'quotes',
        'invoices' => 'invoices',
        'delivery_notes' => 'dnotes',
    ];

    public function up(): void
    {
        Schema::create('custom_field_definitions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('entity_type', 30);
            $table->string('key', 64);
            $table->string('label', 160);
            $table->string('type', 30);
            $table->json('config')->nullable();
            $table->json('default_value')->nullable();
            $table->boolean('is_required')->default(false);
            $table->json('required_rule')->nullable();
            $table->json('visibility_rule')->nullable();
            $table->string('tab_key', 64)->nullable();
            $table->string('section_key', 64)->nullable();
            $table->unsignedInteger('position')->default(0);
            $table->unsignedTinyInteger('grid_span')->default(12);
            $table->boolean('is_active')->default(true);
            $table->boolean('show_in_grid')->default(false);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'entity_type', 'is_active'], 'cfd_tenant_entity_active_idx');
        });

        Schema::create('custom_form_layouts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('entity_type', 30);
            $table->json('layout');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'entity_type'], 'cfl_tenant_entity_unique');
        });

        Schema::create('print_templates', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('document_type', 30);
            $table->string('code', 80);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('language', 5)->nullable();
            $table->string('brand', 120)->nullable();
            $table->string('product_line', 120)->nullable();
            $table->string('page_format', 20)->default('A4');
            $table->string('orientation', 10)->default('portrait');
            $table->json('margins')->nullable();
            $table->json('fonts')->nullable();
            $table->json('palette')->nullable();
            $table->json('blocks');
            $table->longText('custom_css')->nullable();
            $table->boolean('is_default')->default(false);
            $table->boolean('is_system')->default(false);
            $table->boolean('is_active')->default(true);
            $table->unsignedInteger('version')->default(1);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'document_type', 'code'], 'pt_tenant_type_code_unique');
            $table->index(['tenant_id', 'document_type', 'is_default'], 'pt_tenant_type_default_idx');
        });

        foreach (self::ENTITY_TABLES as $name => $short) {
            if (! Schema::hasTable($name)) {
                continue;
            }

            Schema::table($name, function (Blueprint $table) use ($name): void {
                if (! Schema::hasColumn($name, 'custom_fields')) {
                    $table->jsonb('custom_fields')->nullable();
                }

                if (in_array($name, ['quotes', 'invoices', 'delivery_notes'], true) && ! Schema::hasColumn($name, 'print_template_id')) {
                    $table->uuid('print_template_id')->nullable();
                }
            });

            if (DB::getDriverName() === 'pgsql') {
                DB::statement("CREATE INDEX IF NOT EXISTS {$short}_custom_fields_gin ON \"{$name}\" USING GIN (custom_fields jsonb_path_ops)");
            }
        }
    }

    public function down(): void
    {
        foreach (self::ENTITY_TABLES as $name => $short) {
            if (! Schema::hasTable($name)) {
                continue;
            }

            if (DB::getDriverName() === 'pgsql') {
                DB::statement("DROP INDEX IF EXISTS {$short}_custom_fields_gin");
            }

            Schema::table($name, function (Blueprint $table) use ($name): void {
                if (Schema::hasColumn($name, 'custom_fields')) {
                    $table->dropColumn('custom_fields');
                }

                if (Schema::hasColumn($name, 'print_template_id')) {
                    $table->dropColumn('print_template_id');
                }
            });
        }

        Schema::dropIfExists('print_templates');
        Schema::dropIfExists('custom_form_layouts');
        Schema::dropIfExists('custom_field_definitions');
    }
};
