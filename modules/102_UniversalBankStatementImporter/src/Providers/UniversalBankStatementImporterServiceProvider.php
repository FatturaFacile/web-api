<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;
use Modules\UniversalBankStatementImporter\Policies\BankImportPolicy;

/**
 * Mod 210 — universal bank statement import engine (Issue #456): SWIFT MT940 / MT942, BAI2, OFX, QIF and CSV / Excel statements of banks, credit cards and
 * fintechs, with reusable import profiles (system presets for Viseca, Cornercard, Swisscard, TWINT, Nexi, Amex, PayPal, Stripe, Wise, Revolut), an ordered
 * regex rule engine with auto-learning, SHA-256 anti-duplication, the balance check and the hand-off to the bank reconciliation engine (Mod 012).
 */
final class UniversalBankStatementImporterServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([BankImportProfile::class, BankRegexRule::class, BankStatementImportBatch::class, ImportedStatementLine::class] as $model) {
            Gate::policy($model, BankImportPolicy::class);
        }
    }
}
