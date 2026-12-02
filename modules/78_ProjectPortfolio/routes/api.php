<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\ProjectPortfolio\Http\Controllers\ProjectBaselineController;
use Modules\ProjectPortfolio\Http\Controllers\ProjectPortfolioController;
use Modules\ProjectPortfolio\Http\Controllers\TaskDependencyController;
use Modules\ProjectPortfolio\Http\Controllers\WbsNodeController;

Route::prefix('api/v1/project-portfolio')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:projects'])
    ->whereUuid(['project', 'template', 'node', 'dependency', 'baseline'])
    ->group(function (): void {
        Route::get('/', [ProjectPortfolioController::class, 'index']);
        Route::get('/templates', [ProjectPortfolioController::class, 'templates']);
        Route::post('/', [ProjectPortfolioController::class, 'store']);
        Route::post('/templates/{template}/instantiate', [ProjectPortfolioController::class, 'instantiateTemplate']);

        Route::get('/{project}', [ProjectPortfolioController::class, 'show']);
        Route::put('/{project}', [ProjectPortfolioController::class, 'update']);
        Route::delete('/{project}', [ProjectPortfolioController::class, 'destroy']);
        Route::post('/{project}/recalculate-cpm', [ProjectPortfolioController::class, 'recalculateCpm']);

        Route::post('/{project}/wbs-nodes', [WbsNodeController::class, 'store']);
        Route::put('/{project}/wbs-nodes/{node}', [WbsNodeController::class, 'update']);
        Route::post('/{project}/wbs-nodes/{node}/move', [WbsNodeController::class, 'move']);
        Route::delete('/{project}/wbs-nodes/{node}', [WbsNodeController::class, 'destroy']);

        Route::post('/{project}/dependencies', [TaskDependencyController::class, 'store']);
        Route::put('/{project}/dependencies/{dependency}', [TaskDependencyController::class, 'update']);
        Route::delete('/{project}/dependencies/{dependency}', [TaskDependencyController::class, 'destroy']);

        Route::post('/{project}/baselines', [ProjectBaselineController::class, 'store']);
        Route::get('/{project}/baselines/{baseline}/variance', [ProjectBaselineController::class, 'variance']);
    });
