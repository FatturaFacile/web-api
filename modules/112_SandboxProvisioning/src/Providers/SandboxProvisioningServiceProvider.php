<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Providers;

use App\Contracts\Sandbox\SandboxGuard;
use App\Contracts\Sms\SmsGateway;
use Illuminate\Cache\RateLimiting\Limit;
use Illuminate\Http\Request;
use Illuminate\Mail\Events\MessageSending;
use Illuminate\Notifications\Events\NotificationSending;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\RateLimiter;
use Illuminate\Support\ServiceProvider;
use Modules\SandboxProvisioning\Application\Services\SandboxContext;
use Modules\SandboxProvisioning\Console\BuildDemoSnapshotsCommand;
use Modules\SandboxProvisioning\Console\PurgeExpiredSandboxesCommandLine;
use Modules\SandboxProvisioning\Infrastructure\Sinkhole\MailSinkholeListener;
use Modules\SandboxProvisioning\Infrastructure\Sinkhole\NotificationSinkholeListener;
use Modules\SandboxProvisioning\Infrastructure\Sinkhole\SinkholeHttpMiddleware;
use Modules\SandboxProvisioning\Infrastructure\Sinkhole\SinkholeSmsGateway;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoHoldingLinker;
use Modules\SandboxProvisioning\Seeding\Holding\HoldingGroupLinker;

/**
 * Mod 105 — tenant sandbox and demo provisioning (Issue #351): one-click Swiss, Italian and two-country holding demos cloned from pre-built template
 * snapshots, masked staging clones of a production tenant, persona switching without logout, reset to the clean seed, the hourly purge of the expired
 * environments, and the outbound sink-hole that keeps every e-mail, SMS, SDI, eBill, banking call and webhook of a sandbox inside the platform.
 */
final class SandboxProvisioningServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(SandboxContext::class);
        $this->app->bind(SandboxGuard::class, static fn ($app): SandboxContext => $app->make(SandboxContext::class));
        $this->app->bind(DemoHoldingLinker::class, HoldingGroupLinker::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        RateLimiter::for('sandbox-demo-launch', fn (Request $request): Limit => Limit::perHour(max(1, (int) config('sandbox_demo.launch_per_hour', 10)))->by('sandbox-launch:'.$request->ip()));
        RateLimiter::for('sandbox-demo-public', fn (Request $request): Limit => Limit::perMinute(240)->by('sandbox-public:'.$request->ip()));

        // The sink-hole: mail and notifications by listener, SMS by decorating the gateway, SDI, eBill and open banking at their gateway factories (see
        // SdiGatewayManager, EbillGatewayFactory, OpenBankingService), and the HTTP client as the net for every other outbound call (webhooks, payment links...).
        Event::listen(MessageSending::class, [MailSinkholeListener::class, 'handle']);
        Event::listen(NotificationSending::class, [NotificationSinkholeListener::class, 'handle']);
        $this->app->extend(SmsGateway::class, static fn (SmsGateway $gateway, $app): SmsGateway => new SinkholeSmsGateway($gateway, $app->make(SandboxGuard::class)));
        SinkholeHttpMiddleware::register();

        if ($this->app->runningInConsole()) {
            $this->commands([PurgeExpiredSandboxesCommandLine::class, BuildDemoSnapshotsCommand::class]);
        }
    }
}
