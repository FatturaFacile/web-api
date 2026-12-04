<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('notifications') && ! Schema::hasColumn('notifications', 'archived_at')) {
            Schema::table('notifications', function (Blueprint $table): void {
                $table->timestamp('archived_at')->nullable()->index();
            });
        }

        if (Schema::hasTable('notification_deliveries')) {
            Schema::table('notification_deliveries', function (Blueprint $table): void {
                if (! Schema::hasColumn('notification_deliveries', 'tenant_id')) {
                    $table->uuid('tenant_id')->nullable()->index();
                }
                if (! Schema::hasColumn('notification_deliveries', 'event_key')) {
                    $table->string('event_key', 100)->nullable()->index();
                }
                if (! Schema::hasColumn('notification_deliveries', 'priority')) {
                    $table->string('priority', 20)->default('normal');
                }
                if (! Schema::hasColumn('notification_deliveries', 'provider_id')) {
                    $table->string('provider_id', 120)->nullable();
                }
                if (! Schema::hasColumn('notification_deliveries', 'attempt_count')) {
                    $table->unsignedSmallInteger('attempt_count')->default(1);
                }
                if (! Schema::hasColumn('notification_deliveries', 'delivered_at')) {
                    $table->timestamp('delivered_at')->nullable();
                }
                if (! Schema::hasColumn('notification_deliveries', 'failed_at')) {
                    $table->timestamp('failed_at')->nullable();
                }
                $table->string('status', 30)->default('sent')->change();
            });
        }

        if (! Schema::hasTable('notification_event_definitions')) {
            Schema::create('notification_event_definitions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->string('event_key', 100)->unique();
                $table->string('category', 60)->index();
                $table->string('priority', 20)->default('normal');
                $table->boolean('is_mandatory')->default(false);
                $table->json('default_channels')->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('notification_email_templates')) {
            Schema::create('notification_email_templates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->string('event_key', 100)->index();
                $table->string('locale', 10)->index();
                $table->string('subject', 255);
                $table->text('body_html');
                $table->text('body_text')->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();

                $table->unique(['tenant_id', 'event_key', 'locale'], 'notif_email_tpl_unique');
            });
        }

        if (! Schema::hasTable('notification_branding_settings')) {
            Schema::create('notification_branding_settings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->unique();
                $table->string('logo_url', 500)->nullable();
                $table->string('primary_color', 20)->default('#1890ff');
                $table->string('secondary_color', 20)->default('#001529');
                $table->text('footer_text')->nullable();
                $table->string('sender_name', 120)->nullable();
                $table->string('sender_email', 160)->nullable();
                $table->timestamps();
            });
        }

        if (! Schema::hasTable('notification_webhooks')) {
            Schema::create('notification_webhooks', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('user_id')->nullable()->index();
                $table->string('name', 120);
                $table->string('url', 500);
                $table->string('secret', 120);
                $table->json('event_keys')->nullable();
                $table->unsignedSmallInteger('timeout_seconds')->default(10);
                $table->boolean('is_active')->default(true);
                $table->unsignedSmallInteger('last_status_code')->nullable();
                $table->text('last_response_body')->nullable();
                $table->timestamp('last_triggered_at')->nullable();
                $table->timestamps();
            });
        }
    }

    public function down(): void
    {
        foreach ([
            'notification_webhooks',
            'notification_branding_settings',
            'notification_email_templates',
            'notification_event_definitions',
        ] as $table) {
            Schema::dropIfExists($table);
        }

        if (Schema::hasTable('notifications') && Schema::hasColumn('notifications', 'archived_at')) {
            Schema::table('notifications', function (Blueprint $table): void {
                $table->dropColumn('archived_at');
            });
        }
    }
};
