<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 114 (#360): the mobile push approval as a second factor. A registered mobile device can be enabled to approve
 * sign-ins; each sign-in creates a short-lived request that the user approves on the phone by choosing the number
 * shown on the sign-in screen (number matching, against approval fatigue).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('mobile_device_sessions', function (Blueprint $table): void {
            $table->boolean('push_approval_enabled')->default(false);
        });

        Schema::create('push_approval_requests', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('user_id')->constrained('users')->cascadeOnDelete();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('challenge_hash', 64);
            $table->unsignedTinyInteger('match_number');
            $table->string('status', 16)->default('pending');
            $table->unsignedTinyInteger('failed_attempts')->default(0);
            $table->timestamp('expires_at');
            $table->timestamp('decided_at')->nullable();
            $table->timestamp('consumed_at')->nullable();
            $table->timestamps();

            $table->index(['user_id', 'status']);
            $table->index('challenge_hash');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('push_approval_requests');

        Schema::table('mobile_device_sessions', function (Blueprint $table): void {
            $table->dropColumn('push_approval_enabled');
        });
    }
};
