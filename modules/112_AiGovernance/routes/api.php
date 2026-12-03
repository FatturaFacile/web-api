<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\AiGovernance\Http\Controllers\AuditLogController;
use Modules\AiGovernance\Http\Controllers\BudgetController;
use Modules\AiGovernance\Http\Controllers\HitlController;
use Modules\AiGovernance\Http\Controllers\OptOutController;
use Modules\AiGovernance\Http\Controllers\PlaygroundController;
use Modules\AiGovernance\Http\Controllers\PolicyController;
use Modules\AiGovernance\Http\Controllers\RoutingPolicyController;

/*
|--------------------------------------------------------------------------
| AI governance and PII gateway (Mod 208 / Issue #454)
|--------------------------------------------------------------------------
*/

// Every member: the own opt-out, the status of a subject and the option lists (module "ai_governance_self").
Route::prefix('api/v1/ai-governance')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:ai_governance_self'])
    ->group(function (): void {
        Route::get('options', [PlaygroundController::class, 'options']);
        Route::get('me/opt-out', [OptOutController::class, 'showSelf']);
        Route::put('me/opt-out', [OptOutController::class, 'updateSelf']);
        Route::get('opt-outs/status', [OptOutController::class, 'status']);
    });

// DPO, owners and administrators (module "ai_governance"); each endpoint asks its own ability of AiGovernancePolicy.
Route::prefix('api/v1/ai-governance')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:ai_governance'])
    ->group(function (): void {
        Route::get('policy', [PolicyController::class, 'show']);
        Route::put('policy', [PolicyController::class, 'update']);

        Route::get('routing-policies', [RoutingPolicyController::class, 'index']);
        Route::post('routing-policies', [RoutingPolicyController::class, 'store']);
        Route::get('routing-policies/{id}', [RoutingPolicyController::class, 'show']);
        Route::put('routing-policies/{id}', [RoutingPolicyController::class, 'update']);
        Route::delete('routing-policies/{id}', [RoutingPolicyController::class, 'destroy']);
        Route::post('routing-policies/{id}/test', [RoutingPolicyController::class, 'test']);

        Route::get('budgets', [BudgetController::class, 'index']);
        Route::post('budgets', [BudgetController::class, 'store']);
        Route::put('budgets/{id}', [BudgetController::class, 'update']);
        Route::delete('budgets/{id}', [BudgetController::class, 'destroy']);
        Route::get('finops/summary', [BudgetController::class, 'summary']);

        Route::get('audit-logs', [AuditLogController::class, 'index']);
        Route::get('audit-logs/verify', [AuditLogController::class, 'verify']);
        Route::get('audit-logs/export', [AuditLogController::class, 'export']);
        Route::get('audit-logs/{id}', [AuditLogController::class, 'show']);

        Route::post('hitl/{auditLogId}/approve', [HitlController::class, 'approve']);
        Route::post('hitl/{auditLogId}/reject', [HitlController::class, 'reject']);

        Route::get('opt-outs', [OptOutController::class, 'index']);
        Route::post('opt-outs', [OptOutController::class, 'store']);
        Route::delete('opt-outs/{id}', [OptOutController::class, 'destroy']);
    });

// The sandbox only reads: a POST that saves nothing needs read access (a DPO with ai_governance.view only).
Route::prefix('api/v1/ai-governance')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:ai_governance,read'])
    ->group(function (): void {
        Route::post('playground/test-redaction', [PlaygroundController::class, 'testRedaction']);
    });
