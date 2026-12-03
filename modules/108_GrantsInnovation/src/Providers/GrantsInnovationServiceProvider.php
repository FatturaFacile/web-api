<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\GrantsInnovation\Application\Services\GrantsDictionary;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\InnovationProject;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;
use Modules\GrantsInnovation\Models\LookupValue;
use Modules\GrantsInnovation\Models\Milestone;
use Modules\GrantsInnovation\Models\PartnerPayment;
use Modules\GrantsInnovation\Models\PurchaseOrderLink;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;
use Modules\GrantsInnovation\Models\Transition50Dossier;
use Modules\GrantsInnovation\Policies\GrantsPolicy;

/**
 * Mod 385 — grants, R&D tax credits, Transizione 5.0 (IT) and Innosuisse projects (CH): subsidised projects, Transizione 5.0 dossiers with the Art. 38
 * D.L. 19/2024 calculator, FatturaPA CUP / clause compliance, R&D and Innosuisse timesheets with the anti double funding guard, OIC 16 deferred income and
 * the F24 quotas (Issue #631).
 */
final class GrantsInnovationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // One dictionary per request: the messages, errors and validation texts of a request all read the same rows.
        $this->app->singleton(GrantsDictionary::class);
        $this->app->alias(GrantsDictionary::class, 'grants.dictionary');
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            InnovationProject::class, Transition50Dossier::class, InvoiceComplianceCheck::class, RdInnosuisseTimesheet::class, DeferredIncomeSchedule::class,
            F24CreditCeiling::class, LookupValue::class, Milestone::class, PartnerPayment::class, PurchaseOrderLink::class,
        ] as $model) {
            Gate::policy($model, GrantsPolicy::class);
        }
    }
}
