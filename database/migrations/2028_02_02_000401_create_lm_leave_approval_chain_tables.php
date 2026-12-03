<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Native multi-step leave approval: the configurable chain per leave type (1 to 3 steps: line manager, a role such as
 * HR, or a named user), the step records of each request with the decision, the comment and who decided (possibly as the
 * substitute of the designated approver), and the delegations of an approver to a substitute for a period.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('lm_leave_approval_chains', function (Blueprint $table): void {
            $this->base($table);
            $table->string('name', 160);
            $table->string('leave_type', 64);
            $table->string('country', 2)->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->index(['tenant_id', 'leave_type', 'is_active'], 'lm_chain_type_idx');
        });

        Schema::create('lm_leave_approval_chain_steps', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('chain_id')->constrained('lm_leave_approval_chains')->cascadeOnDelete();
            $table->unsignedSmallInteger('step_order');
            $table->string('label', 120)->nullable();
            $table->string('approver_kind', 16);
            $table->string('approver_role', 32)->nullable();
            $table->uuid('approver_user_id')->nullable();
            $this->audit($table);

            $table->index(['chain_id', 'step_order']);
        });

        Schema::create('lm_leave_request_approval_steps', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('leave_request_id')->constrained('lm_leave_requests')->cascadeOnDelete();
            $table->unsignedSmallInteger('step_order');
            $table->string('label', 120)->nullable();
            $table->string('approver_kind', 16);
            $table->string('approver_role', 32)->nullable();
            $table->uuid('approver_user_id')->nullable();
            $table->string('decision', 12)->default('pending');
            $table->uuid('decided_by_user_id')->nullable();
            $table->uuid('on_behalf_of_user_id')->nullable();
            $table->text('comment')->nullable();
            $table->timestamp('decided_at')->nullable();
            $this->audit($table);

            $table->index(['leave_request_id', 'step_order'], 'lm_req_step_order_idx');
            $table->index(['tenant_id', 'decision', 'approver_user_id'], 'lm_req_step_pending_idx');
        });

        Schema::create('lm_leave_approval_delegations', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('delegator_user_id');
            $table->uuid('delegate_user_id');
            $table->date('valid_from');
            $table->date('valid_to');
            $table->string('reason', 255)->nullable();
            $table->timestamp('revoked_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'delegate_user_id', 'valid_from', 'valid_to'], 'lm_delegation_active_idx');
            $table->index(['tenant_id', 'delegator_user_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('lm_leave_approval_delegations');
        Schema::dropIfExists('lm_leave_request_approval_steps');
        Schema::dropIfExists('lm_leave_approval_chain_steps');
        Schema::dropIfExists('lm_leave_approval_chains');
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }
};
