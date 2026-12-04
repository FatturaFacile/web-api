<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Services;

/**
 * The delta manifest of a tenant bundle. Every change of the bundle is a revision (1, 2, 3, ...). For every text the tenant changed
 * against the system dictionary the manifest keeps a content hash, the revision in which it first appeared (`c`) and the revision of
 * its last change (`t`); the keys that went back to the system text are tombstones with their revision; and the history maps every
 * version hash to its revision and moment. An offline client (WPF SQLite, Flutter SQLite) that holds version H asks for what happened
 * after the revision of H and patches its local store. A change of the system dictionary is not a tenant delta: the client then gets a
 * full resync.
 *
 * @phpstan-type Manifest array{
 *     version: string,
 *     revision: int,
 *     system_version: int,
 *     system_changed_at: int,
 *     generated_at: int,
 *     keys: array<string, array{h: string, c: int, t: int}>,
 *     tombstones: array<string, array{r: int, t: int}>,
 *     history: array<string, array{r: int, t: int, s: int}>
 * }
 */
final class BundleDeltaManifest
{
    private const int TOMBSTONE_RETENTION_SECONDS = 2592000;

    private const int HISTORY_LIMIT = 50;

    /**
     * @param  array<string, mixed>|null  $previous
     * @param  array<string, string>  $effective  the merged bundle of the tenant
     * @param  array<string, string>  $system  the system dictionary alone
     * @return Manifest
     */
    public function build(?array $previous, array $effective, array $system, int $systemVersion, string $versionHash, int $now): array
    {
        $previous = $this->normalise($previous);

        if ($previous !== null && $previous['version'] === $versionHash && $previous['system_version'] === $systemVersion) {
            return $previous;
        }

        $revision = ($previous['revision'] ?? 0) + 1;
        $keys = [];

        foreach ($effective as $key => $value) {
            if (array_key_exists($key, $system) && $system[$key] === $value) {
                continue;
            }

            $hash = substr(hash('sha256', $value), 0, 16);
            $before = $previous['keys'][$key] ?? null;

            $keys[$key] = match (true) {
                $before === null => ['h' => $hash, 'c' => $revision, 't' => $revision],
                $before['h'] === $hash => $before,
                default => ['h' => $hash, 'c' => $before['c'], 't' => $revision],
            };
        }

        $tombstones = $previous['tombstones'] ?? [];

        foreach (array_keys($previous['keys'] ?? []) as $key) {
            if (! isset($keys[$key])) {
                $tombstones[$key] = ['r' => $revision, 't' => $now];
            }
        }

        foreach (array_keys($keys) as $key) {
            unset($tombstones[$key]);
        }

        $tombstones = array_filter($tombstones, static fn (array $tombstone): bool => $tombstone['t'] >= $now - self::TOMBSTONE_RETENTION_SECONDS);

        $history = $previous['history'] ?? [];
        $history[$versionHash] = ['r' => $revision, 't' => $now, 's' => $systemVersion];

        return [
            'version' => $versionHash,
            'revision' => $revision,
            'system_version' => $systemVersion,
            'system_changed_at' => $previous !== null && $previous['system_version'] === $systemVersion ? $previous['system_changed_at'] : $now,
            'generated_at' => $now,
            'keys' => $keys,
            'tombstones' => $tombstones,
            'history' => array_slice($history, -self::HISTORY_LIMIT, null, true),
        ];
    }

    /**
     * What changed since a version (or a unix timestamp) the client holds. Null when the client must download the whole bundle:
     * unknown or expired version, or the system dictionary changed in between.
     *
     * @param  Manifest  $manifest
     * @param  array<string, string>  $effective
     * @return array{added: array<string, string>, updated: array<string, string>, deleted: list<string>}|null
     */
    public function delta(array $manifest, array $effective, ?string $sinceVersion, ?int $sinceTimestamp): ?array
    {
        if ($sinceVersion !== null && $sinceVersion !== '') {
            $known = $manifest['history'][$sinceVersion] ?? null;

            if ($known === null || $known['s'] !== $manifest['system_version']) {
                return null;
            }

            if ($sinceVersion === $manifest['version']) {
                return ['added' => [], 'updated' => [], 'deleted' => []];
            }

            $since = $known['r'];
        } elseif ($sinceTimestamp !== null) {
            $since = $this->revisionAt($manifest, $sinceTimestamp);

            if ($since === null) {
                return null;
            }
        } else {
            return null;
        }

        $added = [];
        $updated = [];

        foreach ($manifest['keys'] as $key => $entry) {
            if (! isset($effective[$key])) {
                continue;
            }

            if ($entry['c'] > $since) {
                $added[$key] = $effective[$key];
            } elseif ($entry['t'] > $since) {
                $updated[$key] = $effective[$key];
            }
        }

        $deleted = [];

        foreach ($manifest['tombstones'] as $key => $tombstone) {
            if ($tombstone['r'] > $since) {
                $deleted[] = $key;
            }
        }

        return ['added' => $added, 'updated' => $updated, 'deleted' => $deleted];
    }

    /**
     * The newest revision the history knows at or before a moment; null when the moment predates the history or the last change of
     * the system dictionary (the client must resync).
     *
     * @param  Manifest  $manifest
     */
    private function revisionAt(array $manifest, int $timestamp): ?int
    {
        if ($timestamp < $manifest['system_changed_at']) {
            return null;
        }

        $revision = null;

        foreach ($manifest['history'] as $entry) {
            if ($entry['t'] <= $timestamp && $entry['s'] === $manifest['system_version'] && ($revision === null || $entry['r'] > $revision)) {
                $revision = $entry['r'];
            }
        }

        return $revision;
    }

    /**
     * @param  array<string, mixed>|null  $manifest
     * @return Manifest|null
     */
    private function normalise(?array $manifest): ?array
    {
        if ($manifest === null || ! isset($manifest['version'], $manifest['system_version'], $manifest['keys'], $manifest['revision'])) {
            return null;
        }

        $manifest['tombstones'] = (array) ($manifest['tombstones'] ?? []);
        $manifest['history'] = (array) ($manifest['history'] ?? []);
        $manifest['system_changed_at'] = (int) ($manifest['system_changed_at'] ?? 0);
        $manifest['generated_at'] = (int) ($manifest['generated_at'] ?? 0);

        /** @var Manifest $manifest */
        return $manifest;
    }
}
