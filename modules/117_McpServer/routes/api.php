<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\McpServer\Http\Controllers\McpConnectionController;
use Modules\McpServer\Http\Controllers\McpEndpointController;

// Model Context Protocol endpoint: machine access with an MCP connection token, not a user session.
Route::middleware(['api', 'mcp.auth'])->group(function (): void {
    Route::post('api/mcp', [McpEndpointController::class, 'handle'])->name('mcp.endpoint');
    Route::match(['get', 'delete'], 'api/mcp', [McpEndpointController::class, 'unsupported'])->name('mcp.endpoint.unsupported');
});

// Management of connections and audit log, for owners and admins.
Route::prefix('api/v1/mcp')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:mcp_server'])
    ->group(function (): void {
        Route::get('catalog', [McpConnectionController::class, 'catalog'])->name('mcp.catalog');
        Route::get('tool-calls', [McpConnectionController::class, 'toolCalls'])->name('mcp.tool-calls.index');
        Route::get('connections', [McpConnectionController::class, 'index'])->name('mcp.connections.index');
        Route::post('connections', [McpConnectionController::class, 'store'])->name('mcp.connections.store');
        Route::put('connections/{id}', [McpConnectionController::class, 'update'])->whereUuid('id')->name('mcp.connections.update');
        Route::post('connections/{id}/rotate', [McpConnectionController::class, 'rotate'])->whereUuid('id')->name('mcp.connections.rotate');
        Route::delete('connections/{id}', [McpConnectionController::class, 'revoke'])->whereUuid('id')->name('mcp.connections.revoke');
    });
