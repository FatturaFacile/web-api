<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Commands;

/**
 * Build the Patent Box documentation dossier of a ledger; with `seal` the SHA-256 hash is time-stamped and the dossier archived.
 */
final readonly class GeneratePatentBoxDossierCommand
{
    public function __construct(public string $ledgerId, public bool $seal = false) {}
}
