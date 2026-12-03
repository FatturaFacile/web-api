<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Procurement\Contracts\SupplierComplianceGateInterface;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Policies\SupplierPortalPolicy;
use Modules\SupplierPortal\Services\SupplierComplianceGate;
use Modules\SupplierPortal\Services\SupplierComplianceService;

/**
 * Wiring of the Qualification part of the supplier portal: the compliance dossier and its gate on purchase orders and
 * payments, the emergency overrides, the document expiry scan and the passwordless portal login.
 */
final class QualificationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(SupplierComplianceService::class);
        $this->app->bind(SupplierComplianceStatusInterface::class, SupplierComplianceService::class);

        // Replaces the null gate of the procurement module: blocking documents of the dossier stop orders and payments.
        $this->app->singleton(SupplierComplianceGate::class);
        $this->app->bind(SupplierComplianceGateInterface::class, SupplierComplianceGate::class);
    }

    public function boot(): void
    {
        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/qualification.php');
        });

        foreach ([ComplianceOverride::class, SupplierPortalUser::class] as $model) {
            Gate::policy($model, SupplierPortalPolicy::class);
        }
    }
}
