<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use App\Models\Tenant;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;
use Modules\WorkshopTireShop\Domain\Services\ZplLabelRenderer;
use Modules\WorkshopTireShop\Domain\ValueObjects\LabelData;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * The documents of a tire deposit in the language of the user: the four ZPL storage labels, the HTML deposit receipt for the customer and the warning
 * messages. Every text comes from lang/<locale>/workshop_tire_shop.php (translation seeders), none is written here.
 */
final class DepositDocuments
{
    public function __construct(private readonly CompanyContext $company)
    {
    }

    /**
     * @param  list<array<string, mixed>>  $stored  warnings of the deposit (code, severity, position_code, depth_mm, threshold_mm)
     * @return list<array<string, mixed>> the same warnings with their message
     */
    public function warnings(array $stored, ?string $locale = null): array
    {
        $language = $this->company->language($locale);

        return array_map(static fn (array $warning): array => $warning + ['message' => (string) __('workshop_tire_shop.warnings.'.($warning['code'] ?? 'unknown'), [
            'position' => (string) ($warning['position_code'] ?? ''),
            'depth' => isset($warning['depth_mm']) ? number_format((float) $warning['depth_mm'], 1, '.', '') : '',
            'threshold' => isset($warning['threshold_mm']) ? number_format((float) $warning['threshold_mm'], 1, '.', '') : '',
        ], $language)], $stored);
    }

    /**
     * @return list<array{position: string, position_code: string, zpl: string}>
     */
    public function labels(TireDeposit $deposit, ?string $locale = null): array
    {
        $language = $this->company->language($locale);
        $deposit->loadMissing('vehicle');

        $data = new LabelData(
            (string) $deposit->vehicle?->license_plate,
            $deposit->deposit_code,
            $deposit->bin_barcode,
            $deposit->tire_size,
            $deposit->dot_code,
            (string) __('workshop_tire_shop.season.'.$deposit->season_type->value, [], $language),
            [
                'bin' => (string) __('workshop_tire_shop.label.bin', [], $language),
                'position' => (string) __('workshop_tire_shop.label.position', [], $language),
                'dot' => (string) __('workshop_tire_shop.label.dot', [], $language),
                'season' => (string) __('workshop_tire_shop.label.season', [], $language),
            ],
        );

        return (new ZplLabelRenderer(
            (int) config('workshop_tire_shop.label.width_mm', 100),
            (int) config('workshop_tire_shop.label.height_mm', 50),
            (int) config('workshop_tire_shop.label.dots_per_mm', 8),
        ))->renderSet($data);
    }

    public function receipt(TireDeposit $deposit, ?string $locale = null): string
    {
        $language = $this->company->language($locale);
        $deposit->loadMissing(['vehicle', 'customer', 'tariff']);
        $tenant = Tenant::query()->find($this->company->tenantId());
        $treads = [];

        foreach (WheelPosition::cases() as $position) {
            $depth = $deposit->{$position->treadColumn()};
            $treads[] = ['code' => $position->labelCode(), 'depth' => $depth === null ? null : number_format((float) $depth, 1, '.', '')];
        }

        return view('workshop-tire-shop::receipt', [
            'locale' => $language,
            'company' => (string) ($tenant->legal_name ?? $tenant->name ?? ''),
            'deposit' => $deposit,
            'vehicle' => $deposit->vehicle,
            'customerName' => $this->company->customerName($deposit->customer),
            'seasonLabel' => (string) __('workshop_tire_shop.season.'.$deposit->season_type->value, [], $language),
            'rimLabel' => (string) __('workshop_tire_shop.rim.'.$deposit->rim_type->value, [], $language),
            'treads' => $treads,
            'warnings' => $this->warnings((array) $deposit->warnings_json, $language),
            'tariff' => $deposit->tariff,
            'issuedAt' => $deposit->checked_in_at->format('d.m.Y H:i'),
        ])->render();
    }
}
