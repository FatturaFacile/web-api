<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use Illuminate\Support\Facades\Http;
use Modules\PublicAdministration\Application\Contracts\IpaDirectory;
use Modules\PublicAdministration\Domain\Exceptions\IpaDirectoryUnavailable;
use Modules\PublicAdministration\Domain\Services\IpaRegistryFileParser;
use Throwable;

/**
 * Queries the datastore (CKAN action API) of the IPA open data: the record of the resource whose Codice Univoco Ufficio matches. The fields of the record go
 * through the same column recognition as the open data files, so the service and the files load the same way.
 */
final class HttpIpaDirectory implements IpaDirectory
{
    public function __construct(private readonly IpaRegistryFileParser $parser) {}

    public function find(string $officeCode): ?array
    {
        $resource = config('public_administration.ipa.resource_id');

        if (! is_string($resource) || $resource === '') {
            throw new IpaDirectoryUnavailable('IPA resource is not configured.');
        }

        try {
            $response = Http::timeout((int) config('public_administration.ipa.timeout_seconds', 5))
                ->acceptJson()
                ->get(rtrim((string) config('public_administration.ipa.base_url'), '/').'/datastore_search', array_filter([
                    'resource_id' => $resource,
                    'q' => $officeCode,
                    'limit' => 5,
                    'auth_id' => config('public_administration.ipa.auth_id'),
                ]));
        } catch (Throwable $e) {
            throw new IpaDirectoryUnavailable($e->getMessage(), 0, $e);
        }

        if (! $response->successful()) {
            throw new IpaDirectoryUnavailable('IPA answered with status '.$response->status().'.');
        }

        /** @var list<array<string, scalar|null>> $records */
        $records = (array) $response->json('result.records', []);

        foreach ($records as $record) {
            $values = array_map(static fn (mixed $value): string => str_replace(["\t", "\r", "\n"], ' ', (string) $value), array_values($record));
            $row = $this->parser->parse([implode("\t", array_keys($record)), implode("\t", $values)])[0] ?? null;

            if ($row !== null && $row['office_code'] === $officeCode) {
                return $row;
            }
        }

        return null;
    }
}
