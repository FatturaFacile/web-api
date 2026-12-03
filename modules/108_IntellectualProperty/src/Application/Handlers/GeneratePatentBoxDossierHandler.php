<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Handlers;

use Modules\IntellectualProperty\Application\Commands\GeneratePatentBoxDossierCommand;
use Modules\IntellectualProperty\Application\Services\PatentBoxService;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;

final class GeneratePatentBoxDossierHandler
{
    public function __construct(private readonly PatentBoxService $patentBox) {}

    public function handle(GeneratePatentBoxDossierCommand $command): IpPatentBoxLedger
    {
        $ledger = $this->patentBox->generateDossier($command->ledgerId);

        return $command->seal ? $this->patentBox->seal($ledger->id) : $ledger;
    }
}
