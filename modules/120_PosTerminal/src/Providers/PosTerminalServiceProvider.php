<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Providers;

use Illuminate\Support\ServiceProvider;

/**
 * Mod 085 — omnichannel POS terminal (web and WPF, offline-first): terminals and cashier sessions, the till with split payments and CH 0.05 rounding,
 * parked carts, instant FatturaPA / Swiss QR-Bill / commercial document, offline order synchronisation, X and blind Z reports posted to the
 * General Ledger, and the catalog snapshot cached by the clients (Issue #205, incorporates #204).
 */
final class PosTerminalServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
