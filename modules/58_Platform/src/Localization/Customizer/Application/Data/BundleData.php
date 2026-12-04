<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Data;

/**
 * The merged translation bundle of a locale for a tenant: the flat dictionary, or the delta since a version of the client.
 */
final readonly class BundleData
{
    /**
     * @param  array<string, string>  $entries  empty in delta mode
     * @param  array{added: array<string, string>, updated: array<string, string>, deleted: list<string>}|null  $delta  set when the client asked for a delta that could be served
     * @param  array<string, array<string, mixed>>|null  $metadata  set in metadata mode
     */
    public function __construct(
        public string $locale,
        public string $versionHash,
        public array $entries,
        public ?array $delta = null,
        public bool $fullResyncRequired = false,
        public ?array $metadata = null,
    ) {}

    public function etag(): string
    {
        return '"'.$this->versionHash.'"';
    }

    /**
     * Whether an If-None-Match header (a list of entity tags, possibly weak) names this version.
     */
    public function matches(?string $ifNoneMatch): bool
    {
        if ($ifNoneMatch === null || trim($ifNoneMatch) === '') {
            return false;
        }

        foreach (explode(',', $ifNoneMatch) as $tag) {
            $tag = trim($tag);

            if ($tag === '*' || trim((string) preg_replace('/^W\//', '', $tag), '"') === $this->versionHash) {
                return true;
            }
        }

        return false;
    }
}
