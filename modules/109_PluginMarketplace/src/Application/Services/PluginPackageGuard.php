<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Services\PluginManifestValidator;
use Modules\PluginMarketplace\Domain\Services\PluginSignatureVerifier;
use Modules\PluginMarketplace\Domain\Services\SemVerCompatibilityChecker;
use Modules\PluginMarketplace\Domain\ValueObjects\ManifestData;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * The checks that stand before an installation or an upgrade: the manifest is valid, its checksum and signature verify, it runs on this core version and the
 * administrator consented to exactly the scopes and outbound hosts it requests.
 */
final class PluginPackageGuard
{
    public function __construct(
        private readonly PluginManifestValidator $validator,
        private readonly PluginSignatureVerifier $verifier,
        private readonly SemVerCompatibilityChecker $compatibility,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function assertInstallable(MarketplacePluginManifest $manifest): ManifestData
    {
        $array = $manifest->toManifestArray();
        $data = $this->validator->validate($array);
        $this->verifier->verify($array);
        $this->compatibility->assertCompatible($data->minCoreVersion, $data->maxCoreVersion);

        return $data;
    }

    /**
     * @param  list<string>  $acceptedPermissions
     * @param  list<string>  $acceptedDomains
     *
     * @throws PluginDomainException consent_permissions_mismatch, consent_domains_mismatch
     */
    public function assertConsent(ManifestData $data, array $acceptedPermissions, array $acceptedDomains): void
    {
        if ($this->normalized($acceptedPermissions) !== $this->normalized($data->permissionValues())) {
            throw PluginDomainException::because('consent_permissions_mismatch', ['plugin_id' => $data->pluginId]);
        }

        if ($this->normalized(array_map('strtolower', $acceptedDomains)) !== $this->normalized($data->allowedOutboundDomains)) {
            throw PluginDomainException::because('consent_domains_mismatch', ['plugin_id' => $data->pluginId]);
        }
    }

    /**
     * @param  list<string>  $values
     * @return list<string>
     */
    private function normalized(array $values): array
    {
        $values = array_values(array_unique(array_map('strval', $values)));
        sort($values);

        return $values;
    }
}
