<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Providers;

use App\Models\Contact;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\MasterDataManagement\Application\Handlers\LookupCompanyInOfficialRegistriesHandler;
use Modules\MasterDataManagement\Application\Registry\ChZefixUidRegistryLookupStrategy;
use Modules\MasterDataManagement\Application\Registry\ItalianBusinessRegisterProviderInterface;
use Modules\MasterDataManagement\Application\Registry\ItRegistroImpreseViesSdiLookupStrategy;
use Modules\MasterDataManagement\Application\Registry\OpenApiItalianBusinessRegisterProvider;
use Modules\MasterDataManagement\Application\Registry\RegistryCircuitBreaker;
use Modules\MasterDataManagement\Application\Services\PartnerSearchKeys;
use Modules\MasterDataManagement\Console\EnrichPartnersCommand;
use Modules\MasterDataManagement\Domain\Services\DuplicateScorer;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;
use Modules\MasterDataManagement\Policies\MasterDataPolicy;

/**
 * Mod 145 — Master Data Management: certified autofill from the official registries (ZEFIX / UID-Register, Registro Imprese / INI-PEC, VIES), duplicate
 * detection before save, the deduplication review queue and the atomic partner merge with its audit trail (Issue #391).
 */
final class MasterDataManagementServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(ItalianBusinessRegisterProviderInterface::class, OpenApiItalianBusinessRegisterProvider::class);
        $this->app->singleton(RegistryCircuitBreaker::class, static fn (): RegistryCircuitBreaker => RegistryCircuitBreaker::fromConfig());

        $this->app->singleton(DuplicateScorer::class, static fn (): DuplicateScorer => new DuplicateScorer(
            (float) config('mdm.duplicates.trigram_floor', 0.45),
            (float) config('mdm.duplicates.corroboration_bonus', 6.0),
        ));

        // The registries a lookup may reach; add a strategy here to certify against another registry.
        $this->app->singleton(LookupCompanyInOfficialRegistriesHandler::class, fn ($app): LookupCompanyInOfficialRegistriesHandler => new LookupCompanyInOfficialRegistriesHandler(
            [new ChZefixUidRegistryLookupStrategy, $app->make(ItRegistroImpreseViesSdiLookupStrategy::class)],
            $app->make(RegistryCircuitBreaker::class),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([MasterDataDeduplicationCandidate::class, PartnerMergeAuditRecord::class] as $model) {
            Gate::policy($model, MasterDataPolicy::class);
        }

        // The search columns follow every save of a partner, whichever module saves it.
        Contact::saving(static function (Contact $contact): void {
            if ($contact->isDirty(['company_name', 'first_name', 'last_name', 'phone', 'email']) || $contact->getAttribute('normalized_legal_name') === null) {
                PartnerSearchKeys::apply($contact);
            }
        });

        if ($this->app->runningInConsole()) {
            $this->commands([EnrichPartnersCommand::class]);
        }
    }
}
