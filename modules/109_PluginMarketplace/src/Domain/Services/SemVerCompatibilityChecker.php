<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;

/**
 * Decides whether a plugin version runs on the current FatturaFacile core and whether a version change is a valid upgrade.
 */
final class SemVerCompatibilityChecker
{
    public function __construct(private readonly string $coreVersion) {}

    public function coreVersion(): string
    {
        return $this->coreVersion;
    }

    public function isCompatible(string $minCoreVersion, ?string $maxCoreVersion): bool
    {
        $core = SemVer::parse($this->coreVersion);

        if ($core->compare(SemVer::parse($minCoreVersion)) < 0) {
            return false;
        }

        return $maxCoreVersion === null || $core->compare(SemVer::parse($maxCoreVersion)) <= 0;
    }

    /**
     * @throws PluginDomainException when the core is outside the declared range
     */
    public function assertCompatible(string $minCoreVersion, ?string $maxCoreVersion): void
    {
        if (! $this->isCompatible($minCoreVersion, $maxCoreVersion)) {
            throw PluginDomainException::because('core_version_incompatible', [
                'core_version' => $this->coreVersion,
                'min_core_version' => $minCoreVersion,
                'max_core_version' => $maxCoreVersion ?? '*',
            ]);
        }
    }

    public function isMajorChange(string $from, string $to): bool
    {
        return SemVer::parse($to)->major !== SemVer::parse($from)->major;
    }

    /**
     * An upgrade goes forward only; a new major version needs the explicit acceptance of the breaking change.
     *
     * @throws PluginDomainException
     */
    public function assertUpgradePath(string $installed, string $target, bool $acceptBreaking): void
    {
        if (! SemVer::parse($target)->isGreaterThan(SemVer::parse($installed))) {
            throw PluginDomainException::because('upgrade_not_newer', ['installed_version' => $installed, 'target_version' => $target]);
        }

        if ($this->isMajorChange($installed, $target) && ! $acceptBreaking) {
            throw PluginDomainException::because('upgrade_breaking_not_accepted', ['installed_version' => $installed, 'target_version' => $target]);
        }
    }
}
