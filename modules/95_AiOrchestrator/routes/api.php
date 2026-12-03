<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Http\Controllers\DispatchController;
use Modules\AiOrchestrator\Http\Controllers\RagController;
use Modules\AiOrchestrator\Http\Controllers\RoutingPolicyController;
use Modules\AiOrchestrator\Http\Controllers\TelemetryController;

/*
|--------------------------------------------------------------------------
| Multi-AI and LLM orchestrator (Mod 119 / Issue #365)
|--------------------------------------------------------------------------
|
| Two access levels (config/permissions.php):
|  - module "ai_orchestrator": administrators and finance read the policies and the telemetry (GET) and configure (everything else);
|    grants ai.orchestrator.view / ai.orchestrator.configure;
|  - module "ai_orchestrator_invoke": every member who holds ai.orchestrator.invoke (or a role listed there) sends prompts and searches.
|    Indexing records (rag/embeddings/upsert) stays on the configure level, because the writer picks the permission that guards a chunk.
*/

Route::prefix('api/v1/ai-orchestrator')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:ai_orchestrator'])
    ->group(function (): void {
        Route::get('routing-policies', [RoutingPolicyController::class, 'index'])->name('ai-orchestrator.routing-policies.index');
        Route::post('routing-policies/test-connectivity', [RoutingPolicyController::class, 'testConnectivity'])->name('ai-orchestrator.routing-policies.test');
        Route::put('routing-policies/{capability}', [RoutingPolicyController::class, 'update'])
            ->whereIn('capability', TaskCapability::values())
            ->name('ai-orchestrator.routing-policies.update');
        Route::put('residency', [RoutingPolicyController::class, 'residency'])->name('ai-orchestrator.residency');
        Route::put('budget-cap', [RoutingPolicyController::class, 'budgetCap'])->name('ai-orchestrator.budget-cap');
        Route::get('telemetry/consumption', [TelemetryController::class, 'consumption'])->name('ai-orchestrator.telemetry.consumption');
        Route::post('rag/embeddings/upsert', [RagController::class, 'upsert'])->name('ai-orchestrator.rag.upsert');
    });

Route::prefix('api/v1/ai-orchestrator')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:ai_orchestrator_invoke,read'])
    ->group(function (): void {
        Route::post('dispatch', [DispatchController::class, 'dispatch'])->name('ai-orchestrator.dispatch');
        Route::post('rag/search', [RagController::class, 'search'])->name('ai-orchestrator.rag.search');
    });
