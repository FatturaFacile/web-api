<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PublicAdministration\Application\Contracts\IpaDirectory;
use Modules\PublicAdministration\Application\Contracts\NsoGateway;
use Modules\PublicAdministration\Application\Services\HttpIpaDirectory;
use Modules\PublicAdministration\Application\Services\PaDictionary;
use Modules\PublicAdministration\Application\Services\RecordingNsoGateway;
use Modules\PublicAdministration\Console\SyncIpaRegistryCommand;
use Modules\PublicAdministration\Models\IpaOffice;
use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderEvent;
use Modules\PublicAdministration\Models\NsoOrderLine;
use Modules\PublicAdministration\Policies\PublicAdministrationPolicy;

/**
 * Issue #285 — invoicing to the Italian public administration: FatturaPA FPA12 with the Codice Univoco Ufficio of IPA verified against the registry, CIG / CUP
 * financial traceability (L. 136/2010) on header and lines, split payment, and the NSO (Nodo Smistamento Ordini) healthcare order cycle with its automatic match
 * to internal sales orders and the DatiOrdineAcquisto block of the invoice.
 */
final class PublicAdministrationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(PaDictionary::class);
        $this->app->bind(IpaDirectory::class, HttpIpaDirectory::class);
        $this->app->bind(NsoGateway::class, RecordingNsoGateway::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([IpaOffice::class, NsoOrder::class, NsoOrderLine::class, NsoOrderEvent::class] as $model) {
            Gate::policy($model, PublicAdministrationPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SyncIpaRegistryCommand::class]);
        }
    }
}
