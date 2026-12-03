<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Swiss eBill multi-issuer: a company may hold several issuer settings (biller id, provider, credentials). The unique index on
 * ebill_settings.tenant_id is dropped, the settings get a label and a default flag (the existing row stays the default issuer), and
 * every transmission records the issuer setting it was sent with. Works on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('ebill_settings')) {
            if (Schema::hasIndex('ebill_settings', ['tenant_id'], 'unique')) {
                Schema::table('ebill_settings', function (Blueprint $table): void {
                    $table->dropUnique(['tenant_id']);
                });
            }

            Schema::table('ebill_settings', function (Blueprint $table): void {
                if (! Schema::hasColumn('ebill_settings', 'issuer_name')) {
                    $table->string('issuer_name', 120)->nullable();
                }

                if (! Schema::hasColumn('ebill_settings', 'is_default')) {
                    $table->boolean('is_default')->default(true);
                }
            });

            if (! Schema::hasIndex('ebill_settings', ['tenant_id'])) {
                Schema::table('ebill_settings', function (Blueprint $table): void {
                    $table->index('tenant_id', 'ebill_settings_tenant_id_index');
                });
            }
        }

        if (Schema::hasTable('ebill_transmissions') && ! Schema::hasColumn('ebill_transmissions', 'issuer_setting_id')) {
            Schema::table('ebill_transmissions', function (Blueprint $table): void {
                $table->uuid('issuer_setting_id')->nullable()->index();
            });

            // Existing transmissions were sent with the only setting of their company: that setting is their issuer.
            DB::table('ebill_transmissions')->whereNull('issuer_setting_id')->orderBy('id')->chunkById(500, function ($rows): void {
                foreach ($rows as $row) {
                    $issuer = DB::table('ebill_settings')->where('tenant_id', $row->tenant_id)->whereNull('deleted_at')->orderByDesc('is_default')->value('id');

                    if ($issuer !== null) {
                        DB::table('ebill_transmissions')->where('id', $row->id)->update(['issuer_setting_id' => $issuer]);
                    }
                }
            });
        }
    }

    public function down(): void
    {
        if (Schema::hasTable('ebill_transmissions') && Schema::hasColumn('ebill_transmissions', 'issuer_setting_id')) {
            Schema::table('ebill_transmissions', function (Blueprint $table): void {
                $table->dropIndex(['issuer_setting_id']);
                $table->dropColumn('issuer_setting_id');
            });
        }

        if (Schema::hasTable('ebill_settings')) {
            Schema::table('ebill_settings', function (Blueprint $table): void {
                foreach (['issuer_name', 'is_default'] as $column) {
                    if (Schema::hasColumn('ebill_settings', $column)) {
                        $table->dropColumn($column);
                    }
                }
            });
        }
    }
};
