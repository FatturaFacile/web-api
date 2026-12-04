<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Console;

use Illuminate\Console\Command;
use Modules\DigitalPreservation\Infrastructure\Services\PreservationImmutabilityVerifier;

/**
 * Verifies that sealed preservation evidence was not changed outside the application (raw SQL tampering).
 */
final class PreservationVerifyImmutabilityCommand extends Command
{
    protected $signature = 'fatturafacile:preservation:verify-immutability {--tenant= : Only this tenant id}';

    protected $description = 'Verify the evidence hashes of sealed batches, their Merkle roots and the audit chains against the database rows';

    /**
     * @var list<string>
     */
    protected $aliases = ['preservation:verify-immutability'];

    public function handle(PreservationImmutabilityVerifier $verifier): int
    {
        $result = $verifier->verify($this->option('tenant') ?: null);

        $this->info("Checked {$result['batches_checked']} sealed batches and {$result['tenants_checked']} audit chains.");

        foreach ($result['failures'] as $failure) {
            $this->error($failure['type'].': '.$failure['reference']);
        }

        return $result['ok'] ? self::SUCCESS : self::FAILURE;
    }
}
