<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class ManageContractObligationCommand
{
    public const string ACTION_CREATE = 'create';

    public const string ACTION_UPDATE = 'update';

    public const string ACTION_COMPLETE = 'complete';

    public const string ACTION_WAIVE = 'waive';

    public function __construct(
        public string $action,
        public string $tenantId,
        public ?string $contractId = null,
        public ?string $obligationId = null,
        public ?string $title = null,
        public ?string $description = null,
        public ?string $obligationType = null,
        public ?string $ownerUserId = null,
        public ?string $dueDate = null,
        public ?string $recurrenceRule = null,
        public ?string $status = null,
        public ?string $evidenceDocumentId = null,
        public ?string $completionNotes = null,
        public ?string $actorUserId = null,
    ) {}
}
