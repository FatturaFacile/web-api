<?php

declare(strict_types=1);

namespace Modules\AccountsPayable\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\AccountsPayable\Services\MatchingHoldGateway;
use Modules\Procurement\Contracts\InvoiceHoldGatewayInterface;

/**
 * Accounts payable (Mod 015): the supplier ledger with disputes and blocks, the cash-discount (Skonto) engine, the payment
 * runs with the CFO approval, and the payables aging with its exports. Loads the routes and gives the procurement matching
 * the port to block, dispute and release the open item of an invoice.
 */
final class AccountsPayableServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(InvoiceHoldGatewayInterface::class, MatchingHoldGateway::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
