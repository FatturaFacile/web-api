<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\BondedWarehouses\Listeners\ProposeMrnLotsFromCustomsDeclaration;
use Modules\BondedWarehouses\Models\AeoComplianceAudit;
use Modules\BondedWarehouses\Models\BondedMrnLot;
use Modules\BondedWarehouses\Models\BondedMrnLotProposal;
use Modules\BondedWarehouses\Models\CguLedgerEntry;
use Modules\BondedWarehouses\Models\CustomsDischargeMovement;
use Modules\BondedWarehouses\Models\CustomsWarehouseAuthorization;
use Modules\BondedWarehouses\Models\VatDepotRegisterEntry;
use Modules\BondedWarehouses\Policies\BondedWarehousesPolicy;
use Modules\Customs\Events\CustomsImportDeclarationAccepted;

/**
 * Mod 353 — private customs warehouses (CDU 7100 / Swiss OZL and Zollfreilager), IVA warehouses (Art. 50-bis DL 331/93) and AEO (Issue #599).
 */
final class BondedWarehousesServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CustomsWarehouseAuthorization::class, BondedMrnLot::class, CustomsDischargeMovement::class, CguLedgerEntry::class, VatDepotRegisterEntry::class, AeoComplianceAudit::class, BondedMrnLotProposal::class] as $model) {
            Gate::policy($model, BondedWarehousesPolicy::class);
        }

        // One-way link: Customs publishes the event and knows nothing of this module.
        Event::listen(CustomsImportDeclarationAccepted::class, ProposeMrnLotsFromCustomsDeclaration::class);
    }
}
