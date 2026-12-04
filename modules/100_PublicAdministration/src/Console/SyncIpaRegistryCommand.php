<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Console;

use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\PublicAdministration\Application\Services\IpaRegistryImporter;
use Throwable;

/**
 * Loads the open data file of the IPA registry (indicepa.gov.it, "servizi di fatturazione elettronica") into the global cache shared by every company.
 */
final class SyncIpaRegistryCommand extends Command
{
    protected $signature = 'ipa:sync {file : Path of the IPA open data file (tab, semicolon or comma separated, with header row)}';

    protected $description = 'Load the IPA registry (Codice Univoco Ufficio of the public administrations) into the local cache';

    public function handle(IpaRegistryImporter $importer, TenantContext $context): int
    {
        try {
            $counts = $context->runWithoutTenant(fn (): array => $context->runAsGlobal(fn (): array => $importer->importFile((string) $this->argument('file'), 'sync')));
        } catch (Throwable $e) {
            $this->error($e->getMessage());

            return self::FAILURE;
        }

        $this->info("IPA registry: {$counts['imported']} of {$counts['read']} offices loaded.");

        return self::SUCCESS;
    }
}
