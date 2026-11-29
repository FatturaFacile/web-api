<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\NotaryVertical\Models\ArchiveReturn;
use Modules\NotaryVertical\Models\BillingDocument;
use Modules\NotaryVertical\Models\ChecklistItem;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\DossierAsset;
use Modules\NotaryVertical\Models\DossierParty;
use Modules\NotaryVertical\Models\EscrowDeposit;
use Modules\NotaryVertical\Models\FeeBracket;
use Modules\NotaryVertical\Models\LedgerMovement;
use Modules\NotaryVertical\Models\MuiSubmission;
use Modules\NotaryVertical\Models\RepertoryEntry;
use Modules\NotaryVertical\Models\RepertorySequence;
use Modules\NotaryVertical\Policies\NotaryPolicy;

/**
 * Mod 361 — notary offices (Italian notaries L. 89/1913 and Swiss Latin-canton notaries): deed dossier with parties, assets, checklist and AML, immutable
 * gap-free repertory, tax and fee engine, MUI / Grundbuch fulfilment, dedicated account L. 147/2013 with price escrow, monthly archive returns and the
 * art. 15 billing (Issue #607).
 */
final class NotaryVerticalServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            DeedDossier::class, DossierParty::class, DossierAsset::class, ChecklistItem::class, RepertorySequence::class, RepertoryEntry::class, MuiSubmission::class,
            LedgerMovement::class, EscrowDeposit::class, ArchiveReturn::class, FeeBracket::class, BillingDocument::class,
        ] as $model) {
            Gate::policy($model, NotaryPolicy::class);
        }
    }
}
