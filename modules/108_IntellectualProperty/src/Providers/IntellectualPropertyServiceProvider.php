<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\IntellectualProperty\Console\CheckStatutoryDeadlinesCommand;
use Modules\IntellectualProperty\Domain\Services\DossierIntegrity;
use Modules\IntellectualProperty\Domain\Services\InventorAwardCalculator;
use Modules\IntellectualProperty\Domain\Services\PatentBoxCalculator;
use Modules\IntellectualProperty\Domain\Services\RoyaltyCalculator;
use Modules\IntellectualProperty\Domain\Services\StatutoryDeadlineCalculator;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpInventorAward;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use Modules\IntellectualProperty\Models\IpNationalFiling;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;
use Modules\IntellectualProperty\Policies\IntellectualPropertyPolicy;

/**
 * Mod 384 — intellectual property (IPI / UIBM / EPO / EUIPO / WIPO), royalty engine and Patent Box CH / IT 110%: portfolio and statutory deadlines,
 * annuities, employee inventor awards, licensing agreements with royalty statements and the Patent Box ledgers with the documentation dossier (Issue #630).
 */
final class IntellectualPropertyServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // The pure domain services read the reference parameters of the configuration once per request.
        $this->app->singleton(StatutoryDeadlineCalculator::class, static fn (): StatutoryDeadlineCalculator => StatutoryDeadlineCalculator::fromConfig());
        $this->app->singleton(RoyaltyCalculator::class, static fn (): RoyaltyCalculator => RoyaltyCalculator::fromConfig());
        $this->app->singleton(InventorAwardCalculator::class, static fn (): InventorAwardCalculator => InventorAwardCalculator::fromConfig());
        $this->app->singleton(PatentBoxCalculator::class, static fn (): PatentBoxCalculator => PatentBoxCalculator::fromConfig());
        $this->app->singleton(DossierIntegrity::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            IpFamily::class, IpNationalFiling::class, IpAnnuitySchedule::class, IpInventorAward::class, IpLicensingAgreement::class, IpRoyaltyStatement::class,
            IpPatentBoxLedger::class,
        ] as $model) {
            Gate::policy($model, IntellectualPropertyPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([CheckStatutoryDeadlinesCommand::class]);
        }
    }
}
