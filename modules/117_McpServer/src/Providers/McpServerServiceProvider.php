<?php

declare(strict_types=1);

namespace Modules\McpServer\Providers;

use Illuminate\Routing\Router;
use Illuminate\Support\ServiceProvider;
use Modules\McpServer\Http\Middleware\AuthenticateMcpConnection;
use Modules\McpServer\Services\McpRegistry;

final class McpServerServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->mergeConfigFrom(__DIR__.'/../../config/mcp_server.php', 'mcp_server');
        $this->app->singleton(McpRegistry::class);
    }

    public function boot(Router $router): void
    {
        $router->aliasMiddleware('mcp.auth', AuthenticateMcpConnection::class);

        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
