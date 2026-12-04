<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Providers;

use App\Events\Auth\AccessTokenRefreshed;
use Illuminate\Auth\Events\Failed;
use Illuminate\Auth\Events\Login;
use Illuminate\Auth\Events\Logout;
use Illuminate\Contracts\Debug\ExceptionHandler;
use Illuminate\Http\Request;
use Illuminate\Queue\Events\JobFailed;
use Illuminate\Routing\Router;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Modules\SiemAccessLogs\Application\Services\TechnicalErrorRecorder;
use Modules\SiemAccessLogs\Http\Middleware\EnforceActiveSession;
use Modules\SiemAccessLogs\Http\Middleware\JournalPersonalDataAccess;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\ConfiguredGeoIpResolver;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\GeoIpResolver;
use Modules\SiemAccessLogs\Infrastructure\Listeners\RecordAuthenticationEvents;
use Throwable;

/**
 * Mod 113 — technical logs, errors and access management (Issue #359): the hash-chained access audit log with brute force and impossible travel
 * detection, the registry of active sessions with immediate revocation, the W3C trace correlated technical error log (exception handler, failed jobs,
 * client telemetry), the personal data access journal (CH nLPD / OFDo art. 4) and the signed inspection packages (IT Garante, CH IFPDT).
 */
final class SiemAccessLogsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(GeoIpResolver::class, ConfiguredGeoIpResolver::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        if (! (bool) config('siem.enabled', true)) {
            return;
        }

        Event::listen(Login::class, [RecordAuthenticationEvents::class, 'handleLogin']);
        Event::listen(Failed::class, [RecordAuthenticationEvents::class, 'handleFailed']);
        Event::listen(Logout::class, [RecordAuthenticationEvents::class, 'handleLogout']);
        Event::listen(AccessTokenRefreshed::class, [RecordAuthenticationEvents::class, 'handleTokenRefreshed']);
        Event::listen(JobFailed::class, fn (JobFailed $event) => $this->app->make(TechnicalErrorRecorder::class)->recordFailedJob($event));

        // The session registry and the personal data journal run for every authenticated tenant request.
        $router = $this->app->make(Router::class);
        $router->pushMiddlewareToGroup('tenant', EnforceActiveSession::class);
        $router->pushMiddlewareToGroup('tenant', JournalPersonalDataAccess::class);

        // Every reported exception of the API is also stored, scrubbed and correlated by its trace id (the default reporting goes on).
        $handler = $this->app->make(ExceptionHandler::class);

        $handler->reportable(function (Throwable $e): void {
            $request = $this->app->bound('request') ? $this->app->make('request') : null;
            $this->app->make(TechnicalErrorRecorder::class)->recordThrowable($e, $request instanceof Request ? $request : null);
        });
    }
}
