<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\DockScheduling\Application\Services\DockNotificationService;
use Modules\DockScheduling\Application\Services\DockSchedulingDictionary;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DockSchedulingSetting;
use Modules\DockScheduling\Models\DwellTimeLog;
use Modules\DockScheduling\Models\LoadingDock;
use Modules\DockScheduling\Models\YardMovement;
use Modules\DockScheduling\Policies\DockSchedulingPolicy;

/**
 * Mod 237 — Dock scheduling and yard management (Issue #483): loading docks and slot calculation, carrier self-booking portal with the QR yard pass,
 * multilingual gate kiosk, yard board with the call to the dock, hash-chained dwell time milestones and the demurrage compliance audit.
 */
final class DockSchedulingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(DockSchedulingDictionary::class);
        $this->app->singleton(DockNotificationService::class, static fn ($app): DockNotificationService => new DockNotificationService(
            $app->make(DockSchedulingDictionary::class),
            DockNotificationService::defaultChannels(),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([LoadingDock::class, DockAppointment::class, YardMovement::class, DwellTimeLog::class, DockSchedulingSetting::class] as $model) {
            Gate::policy($model, DockSchedulingPolicy::class);
        }
    }
}
