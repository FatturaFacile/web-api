<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Models\Contact;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Contracts\IEnvironmentalPackagingComplianceStrategy;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceResult;
use Modules\PackagingCompliance\Domain\ValueObjects\ContextLine;
use Modules\PackagingCompliance\Domain\ValueObjects\CustomerEnvironmentalStatus;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;

/**
 * Computes the environmental contributions of document lines: loads the packaging profiles of the products, the status of the customer and the tariffs valid
 * on the document date, and lets the strategy of the fiscal country of the company do the arithmetic.
 */
final class ContributionCalculator
{
    public function __construct(
        private readonly ComplianceStrategyResolver $strategies,
        private readonly PackagingProfileLoader $profiles,
        private readonly PartnerProfileService $partners,
        private readonly TariffBookFactory $tariffs,
    ) {}

    /**
     * @param  array<int, array<string, mixed>>  $items  document lines (product_id, quantity, tax_rate); generated environmental lines are ignored
     * @param  array<string, PackagingProfile>  $overrides  profiles to use instead of the stored ones, by product id (unsaved edits of the product screen)
     * @return array{strategy: IEnvironmentalPackagingComplianceStrategy, result: ComplianceResult}|null null when the country of the company has no rules
     *
     * @throws PackagingComplianceException when a material or tariff code has no tariff valid on the date
     */
    public function compute(string $date, string $currency, ?string $contactId, array $items, array $overrides = [], ?CustomerEnvironmentalStatus $statusOverride = null): ?array
    {
        $strategy = $this->strategies->forTenant();

        if ($strategy === null) {
            return null;
        }

        $productIds = [];

        foreach ($items as $item) {
            if (empty($item['product_id']) || ! empty($item['environmental_line']) || ! empty($item['product_charge_type_id'])) {
                continue;
            }

            $productIds[] = (string) $item['product_id'];
        }

        $profiles = $overrides + $this->profiles->forProducts($productIds);
        $lines = [];

        foreach ($items as $item) {
            $productId = (string) ($item['product_id'] ?? '');
            $profile = $profiles[$productId] ?? null;

            if ($profile === null || $profile->isEmpty() || ! empty($item['environmental_line']) || ! empty($item['product_charge_type_id'])) {
                continue;
            }

            $lines[] = new ContextLine($productId, Dec::of($item['quantity'] ?? '1'), Dec::of($item['tax_rate'] ?? '0'), $profile);
        }

        if ($lines === []) {
            return ['strategy' => $strategy, 'result' => new ComplianceResult($strategy->country(), DisplayMode::Itemized, [], [])];
        }

        $country = $contactId === null ? '' : (string) (Contact::query()->whereKey($contactId)->value('country') ?? '');
        $status = $statusOverride ?? ($contactId === null ? new CustomerEnvironmentalStatus : $this->partners->statusOf($contactId));
        $configured = config('packaging_compliance.display_mode.'.$strategy->country());

        $context = new ComplianceContext(
            $date,
            $currency,
            $country,
            $status,
            $lines,
            $this->tariffs->forDate($date),
            is_string($configured) ? DisplayMode::tryFrom(strtoupper($configured)) : null,
        );

        try {
            return ['strategy' => $strategy, 'result' => $strategy->compute($context)];
        } catch (MissingTariffException $exception) {
            throw PackagingComplianceException::because('missing_tariff', ['scheme' => $exception->scheme, 'code' => $exception->tariffCode, 'date' => $exception->date]);
        }
    }
}
