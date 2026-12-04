<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\PublicAdministration\Domain\Services\IpaRegistryFileParser;
use Modules\PublicAdministration\Models\IpaOffice;
use RuntimeException;

/**
 * Loads the IPA registry open data file (offices with their Codice Univoco Ufficio) into the local cache, in chunks inside a transaction each. Idempotent: an
 * office is updated by its code; offices missing from the file are left as they are.
 */
final class IpaRegistryImporter
{
    private const int CHUNK = 500;

    public function __construct(private readonly IpaRegistryFileParser $parser, private readonly TenantContext $tenantContext) {}

    /**
     * @return array{read: int, imported: int}
     */
    public function importFile(string $path, string $source = 'import'): array
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            throw new RuntimeException("The IPA file [{$path}] cannot be read.");
        }

        try {
            $lines = (static function () use ($handle): iterable {
                while (($line = fgets($handle)) !== false) {
                    yield $line;
                }
            })();

            return $this->import($lines, $source);
        } finally {
            fclose($handle);
        }
    }

    /**
     * @param  iterable<string>  $lines
     * @return array{read: int, imported: int}
     */
    public function import(iterable $lines, string $source = 'import'): array
    {
        $rows = $this->parser->parse($lines);
        $imported = 0;
        $tenantId = $this->tenantContext->getTenantId();

        foreach (array_chunk($rows, self::CHUNK) as $chunk) {
            DB::transaction(function () use ($chunk, $source, $tenantId, &$imported): void {
                foreach ($chunk as $row) {
                    IpaOffice::query()->ownedBy($tenantId)->updateOrCreate(['office_code' => $row['office_code']], [...$row, 'source' => $source, 'synced_at' => now()]);
                    $imported++;
                }
            });
        }

        return ['read' => count($rows), 'imported' => $imported];
    }
}
