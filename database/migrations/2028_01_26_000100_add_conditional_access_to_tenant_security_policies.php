<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 114 (#360): conditional access (country and IP/CIDR allow lists), the absolute session lifetime, the allowed second
 * factor methods and the grace period of new members, on top of the tenant security policy of #251.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('tenant_security_policies', function (Blueprint $table): void {
            $table->json('allowed_mfa_methods')->nullable();
            $table->unsignedSmallInteger('mfa_grace_period_hours')->default(0);
            $table->unsignedSmallInteger('session_absolute_timeout_hours')->nullable();
            $table->json('allowed_countries_iso')->nullable();
            $table->json('allowed_ip_cidrs')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('tenant_security_policies', function (Blueprint $table): void {
            $table->dropColumn([
                'allowed_mfa_methods',
                'mfa_grace_period_hours',
                'session_absolute_timeout_hours',
                'allowed_countries_iso',
                'allowed_ip_cidrs',
            ]);
        });
    }
};
