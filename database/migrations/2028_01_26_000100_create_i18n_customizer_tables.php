<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #377 (Mod 131) — multi-tenant translation override engine and in-context editor (i18n customizer).
 *
 * The system dictionary is the existing `translations` table (rows without tenant): it gains the module scope and the
 * fiscal protection of a text. The customizer adds the per-tenant overrides, the vertical terminology presets, the audit of
 * the presets applied to a tenant and the compiled bundle cache with the delta manifest used by the offline clients.
 * JSON columns (not JSONB) and no engine specific SQL: SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->extendSystemDictionary();
        $this->overrides();
        $this->presets();
        $this->appliedPresets();
        $this->bundleCaches();
    }

    public function down(): void
    {
        foreach (['translation_bundle_caches', 'tenant_applied_presets', 'vertical_terminology_presets', 'tenant_translation_overrides'] as $table) {
            Schema::dropIfExists($table);
        }

        if (Schema::hasTable('translations')) {
            Schema::table('translations', function (Blueprint $table): void {
                foreach (['module_scope', 'protection_mode', 'protection_reason_key'] as $column) {
                    if (Schema::hasColumn('translations', $column)) {
                        $table->dropColumn($column);
                    }
                }
            });
        }
    }

    private function extendSystemDictionary(): void
    {
        if (! Schema::hasTable('translations')) {
            return;
        }

        if (! Schema::hasColumn('translations', 'module_scope')) {
            Schema::table('translations', function (Blueprint $table): void {
                // Null: the scope is the first segment of the key (see ModuleScopeResolver).
                $table->string('module_scope', 60)->nullable();
            });
        }

        if (! Schema::hasColumn('translations', 'protection_mode')) {
            Schema::table('translations', function (Blueprint $table): void {
                // HARD_BLOCK: immutable statutory text. WARN_UI_ONLY: the UI label can be customised after an acknowledgement.
                $table->string('protection_mode', 20)->nullable();
                $table->string('protection_reason_key', 160)->nullable();
            });
        }
    }

    private function overrides(): void
    {
        if (Schema::hasTable('tenant_translation_overrides')) {
            return;
        }

        Schema::create('tenant_translation_overrides', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('locale_code', 5);
            $table->string('resource_key', 255);
            $table->text('default_system_value')->nullable();
            $table->text('custom_tenant_value');
            $table->string('module_scope', 60);
            $table->string('source', 20)->default('manual');
            $table->uuid('updated_by_user_id')->nullable();
            $table->string('version_hash', 64);
            $table->timestamps();

            $table->unique(['tenant_id', 'locale_code', 'resource_key'], 'tenant_translation_overrides_unique');
            $table->index(['tenant_id', 'module_scope']);
            $table->index(['tenant_id', 'updated_at']);
        });
    }

    private function presets(): void
    {
        if (Schema::hasTable('vertical_terminology_presets')) {
            return;
        }

        Schema::create('vertical_terminology_presets', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            // Null: a preset of the platform, shared by every tenant (the only kind the seeders create).
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('vertical_code', 40)->unique();
            $table->string('name_key', 160);
            $table->string('description_key', 160)->nullable();
            // locale code => { resource key => text }
            $table->json('locale_dictionaries_json');
            $table->boolean('auto_apply_on_module_activation')->default(false);
            $table->string('version_hash', 64);
            $table->timestamps();

            $table->index(['tenant_id', 'vertical_code']);
        });
    }

    private function appliedPresets(): void
    {
        if (Schema::hasTable('tenant_applied_presets')) {
            return;
        }

        Schema::create('tenant_applied_presets', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('preset_id')->constrained('vertical_terminology_presets')->cascadeOnDelete();
            $table->string('vertical_code', 40);
            $table->uuid('applied_by_user_id')->nullable();
            $table->boolean('overwrite_manual_overrides')->default(false);
            // locale code => [keys] the preset supplies to the tenant / skipped because the tenant had customised them
            $table->json('applied_keys_json');
            $table->json('skipped_keys_json');
            // locale code => { key => manual text } removed by an overwriting application, restored by the rollback
            $table->json('overwritten_overrides_json');
            $table->string('preset_version_hash', 64);
            $table->timestamp('applied_at');
            $table->timestamp('rolled_back_at')->nullable();
            $table->uuid('rolled_back_by_user_id')->nullable();
            $table->timestamps();

            $table->index(['tenant_id', 'vertical_code']);
            $table->index(['tenant_id', 'rolled_back_at']);
        });
    }

    private function bundleCaches(): void
    {
        if (Schema::hasTable('translation_bundle_caches')) {
            return;
        }

        Schema::create('translation_bundle_caches', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('locale_code', 5);
            $table->string('etag_hash', 64);
            $table->json('compiled_flat_json_payload');
            $table->json('delta_manifest_json');
            $table->timestamp('last_invalidated_at')->nullable();
            $table->timestamps();

            $table->unique(['tenant_id', 'locale_code']);
        });
    }
};
