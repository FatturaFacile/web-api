<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Listeners;

use Modules\BondedWarehouses\Application\Services\MrnLotProposalService;
use Modules\Customs\Events\CustomsImportDeclarationAccepted;
use Throwable;

/**
 * Proposes MRN lots when customs accepts an import declaration. A failure here is reported but never undoes the customs
 * submission that triggered it.
 */
final readonly class ProposeMrnLotsFromCustomsDeclaration
{
    public function __construct(private MrnLotProposalService $proposals) {}

    public function handle(CustomsImportDeclarationAccepted $event): void
    {
        try {
            $this->proposals->propose($event->tenantId, $event->declarationId, $event->trigger);
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
