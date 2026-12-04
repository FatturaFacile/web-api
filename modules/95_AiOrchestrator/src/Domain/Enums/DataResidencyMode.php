<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Enums;

/**
 * Where the data of a prompt may travel (Swiss nLPD art. 16 and GDPR chapter V).
 *
 *  - CloudAllowed: any provider.
 *  - EuChRegionOnly: a local server, or a cloud provider pinned to a regional endpoint by an explicit endpoint URL (a vendor default
 *    host routes worldwide, so it is not accepted).
 *  - StrictLocalOnPremiseOnly: Ollama and vLLM only, on save and on every call.
 */
enum DataResidencyMode: string
{
    case CloudAllowed = 'CloudAllowed';
    case EuChRegionOnly = 'EuChRegionOnly';
    case StrictLocalOnPremiseOnly = 'StrictLocalOnPremiseOnly';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function allows(AiProvider $provider, ?string $explicitEndpoint): bool
    {
        return match ($this) {
            self::CloudAllowed => true,
            self::EuChRegionOnly => $provider->isLocal() || ($explicitEndpoint !== null && trim($explicitEndpoint) !== ''),
            self::StrictLocalOnPremiseOnly => $provider->isLocal(),
        };
    }
}
