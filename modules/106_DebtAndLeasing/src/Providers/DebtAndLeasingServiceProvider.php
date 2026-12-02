<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\DebtAndLeasing\Console\CheckBankGuaranteesCommand;
use Modules\DebtAndLeasing\Console\FlagOverdueInstallmentsCommand;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Models\MaxicanonePosting;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;
use Modules\DebtAndLeasing\Policies\DebtAndLeasingPolicy;

/**
 * Mod 147 — loans and mortgages (IT EURIBOR / CH SARON), leasing (OIC 12 / IFRS 16 / FER 13) and bank guarantees
 * (Issue #393), with the net financial position (PFN).
 */
final class DebtAndLeasingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(DebtStrategyResolver::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            FinancialLoanOrMortgage::class, LeasingContractSchedule::class, AmortizationInstallment::class, MaxicanonePosting::class,
            BankGuaranteeSurety::class, BankGuaranteeCommission::class, BankGuaranteeAlert::class, GuaranteeFacilityLine::class, ReferenceInterestRate::class,
        ] as $model) {
            Gate::policy($model, DebtAndLeasingPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([CheckBankGuaranteesCommand::class, FlagOverdueInstallmentsCommand::class]);
        }
    }
}
