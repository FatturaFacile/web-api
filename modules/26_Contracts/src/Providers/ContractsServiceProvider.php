<?php

declare(strict_types=1);

namespace Modules\Contracts\Providers;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Contracts\Console\CheckClmDeadlinesCommand;
use Modules\Contracts\Enums\ContractKind;
use Modules\Contracts\Events\ClmContractObligationOverdueEvent;
use Modules\Contracts\Events\ContractAgreementDraftedEvent;
use Modules\Contracts\Events\ContractCancellationDeadlineEscalatedEvent;
use Modules\Contracts\Events\ContractObligationDueEvent;
use Modules\Contracts\Events\ContractRenewedAndIndexedEvent;
use Modules\Contracts\Events\ContractSentForESignatureEvent;
use Modules\Contracts\Events\ContractSignedEvent;
use Modules\Contracts\Events\ContractTerminationNoticeRecordedEvent;
use Modules\Contracts\Listeners\DispatchOutboxOnContractEventListener;
use Modules\Contracts\Listeners\PropagateContractIndexationListener;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractClause;
use Modules\Contracts\Models\ContractClauseTemplate;
use Modules\Contracts\Models\ContractComment;
use Modules\Contracts\Models\ContractDocumentVersion;
use Modules\Contracts\Models\ContractLinkedRecord;
use Modules\Contracts\Models\ContractNegotiationRound;
use Modules\Contracts\Models\ContractSignatureRequest;
use Modules\Contracts\Models\ContractTemplate;
use Modules\Contracts\Models\ContractVersion;
use Modules\Contracts\Policies\ClmContractPolicy;
use Modules\Contracts\Policies\ContractAuthoringPolicy;

/**
 * Registers the routes, gates and event listeners of the Contracts module.
 */
final class ContractsServiceProvider extends ServiceProvider
{
    /**
     * Roles that can terminate a contract regardless of its kind.
     *
     * @var list<string>
     */
    private const array TerminationRoles = ['owner', 'admin', 'accountant'];

    /**
     * Bootstrap the module.
     */
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        if ($this->app->runningInConsole()) {
            $this->commands([CheckClmDeadlinesCommand::class]);
        }

        // Terminating is final: owners, administrators and accountants, plus the manager of that kind of contract.
        Gate::define('contracts.terminate', static function (User $user, ContractKind $kind): bool {
            $role = (string) $user->getRoleInTenant((string) app(TenantContext::class)->getTenantId());

            return in_array($role, self::TerminationRoles, true)
                || ($kind === ContractKind::Supplier && $role === 'procurement_manager')
                || ($kind === ContractKind::Customer && in_array($role, ['sales_manager', 'service_manager'], true));
        });

        foreach ([ContractClause::class, ContractTemplate::class, ContractDocumentVersion::class, ContractComment::class, ContractNegotiationRound::class, ContractSignatureRequest::class] as $model) {
            Gate::policy($model, ContractAuthoringPolicy::class);
        }

        foreach ([ContractAgreement::class, ContractClauseTemplate::class, ClmContractObligation::class, ContractVersion::class, ContractLinkedRecord::class] as $clmModel) {
            Gate::policy($clmModel, ClmContractPolicy::class);
        }

        foreach ([
            ContractObligationDueEvent::class,
            ContractAgreementDraftedEvent::class,
            ContractSentForESignatureEvent::class,
            ContractSignedEvent::class,
            ContractTerminationNoticeRecordedEvent::class,
            ContractRenewedAndIndexedEvent::class,
            ContractCancellationDeadlineEscalatedEvent::class,
            ClmContractObligationOverdueEvent::class,
        ] as $eventClass) {
            Event::listen($eventClass, DispatchOutboxOnContractEventListener::class);
        }

        Event::listen(ContractRenewedAndIndexedEvent::class, PropagateContractIndexationListener::class);
    }
}
