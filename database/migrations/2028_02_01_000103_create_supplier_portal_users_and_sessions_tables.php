<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Passwordless supplier portal accounts: the users of a supplier organisation, the one-time login challenges (hashed
     * code and magic link, short expiry, attempt limit) and the bearer sessions (hashed token). New tables only; roles
     * and statuses are validated by the application so the schema runs on every database engine.
     */
    public function up(): void
    {
        Schema::create('supplier_portal_users', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->string('name', 150);
            $table->string('email', 255);
            $table->string('org_role', 20)->default('ADMIN');
            $table->string('status', 12)->default('INVITED');
            $table->string('locale', 5)->nullable();
            $table->boolean('two_factor_enabled')->default(false);
            $table->string('two_factor_method', 10)->nullable();
            $table->text('two_factor_secret')->nullable();
            $table->text('two_factor_pending_secret')->nullable();
            $table->unsignedBigInteger('two_factor_last_step')->nullable();
            $table->uuid('invited_by_user_id')->nullable();
            $table->uuid('invited_by_portal_user_id')->nullable();
            $table->timestamp('invited_at')->nullable();
            $table->timestamp('suspended_at')->nullable();
            $table->timestamp('last_login_at')->nullable();
            $table->string('last_login_ip', 45)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'supplier_id', 'email'], 'sp_users_supplier_email_unique');
            $table->index(['tenant_id', 'email'], 'sp_users_email_idx');
            $table->index(['tenant_id', 'supplier_id', 'status'], 'sp_users_supplier_status_idx');
        });

        Schema::create('supplier_portal_login_challenges', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('portal_user_id')->constrained('supplier_portal_users')->cascadeOnDelete();
            $table->string('purpose', 15);
            $table->string('email', 255);
            $table->string('code_hash', 64)->nullable();
            $table->string('link_token_hash', 64)->nullable();
            $table->unsignedSmallInteger('attempts')->default(0);
            $table->unsignedSmallInteger('max_attempts')->default(5);
            $table->timestamp('expires_at');
            $table->timestamp('consumed_at')->nullable();
            $table->string('ip_address', 45)->nullable();
            $table->string('user_agent', 255)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['email', 'purpose', 'expires_at'], 'sp_challenges_email_idx');
            $table->index('link_token_hash', 'sp_challenges_link_idx');
            $table->index(['tenant_id', 'portal_user_id'], 'sp_challenges_user_idx');
        });

        Schema::create('supplier_portal_sessions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('portal_user_id')->constrained('supplier_portal_users')->cascadeOnDelete();
            $table->string('token_hash', 64)->unique();
            $table->boolean('two_factor_verified')->default(false);
            $table->timestamp('expires_at');
            $table->timestamp('last_used_at')->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->string('ip_address', 45)->nullable();
            $table->string('user_agent', 255)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'portal_user_id'], 'sp_sessions_user_idx');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('supplier_portal_sessions');
        Schema::dropIfExists('supplier_portal_login_challenges');
        Schema::dropIfExists('supplier_portal_users');
    }
};
