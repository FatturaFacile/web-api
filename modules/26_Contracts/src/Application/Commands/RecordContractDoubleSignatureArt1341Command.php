<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class RecordContractDoubleSignatureArt1341Command
{
    /**
     * @param  list<string>  $acknowledgedClauseIds
     */
    public function __construct(
        public string $contractId,
        public array $acknowledgedClauseIds,
        public bool $acknowledgmentConfirmed,
        public ?string $acknowledgmentText = null,
        public ?string $signerName = null,
        public ?string $actorUserId = null,
    ) {}
}
