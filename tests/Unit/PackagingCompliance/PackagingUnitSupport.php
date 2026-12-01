<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ContextLine;
use Modules\PackagingCompliance\Domain\ValueObjects\CustomerEnvironmentalStatus;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingLevelSpec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffBook;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffRate;

/**
 * Builders of the pure domain tests of the packaging module (Mod 151).
 */
function pkgTariffBook(): TariffBook
{
    $conai = static fn (string $code, string $perTon): TariffRate => new TariffRate(null, TariffScheme::Conai, $code, TariffBasis::Weight, $perTon, null, null, 'EUR');

    return new TariffBook([
        $conai('STEEL', '3.00'), $conai('ALUMINUM', '3.00'), $conai('PAPER', '20.00'), $conai('WOOD', '8.00'), $conai('GLASS', '24.00'),
        $conai('PLASTIC_A1', '150.00'), $conai('PLASTIC_C', '546.00'),
        new TariffRate(null, TariffScheme::Swico, 'SWICO_W3', TariffBasis::Unit, null, null, '2.30', 'CHF'),
        new TariffRate(null, TariffScheme::Sens, 'SENS_LARGE', TariffBasis::Unit, null, null, '4.00', 'CHF'),
        new TariffRate(null, TariffScheme::Inobat, 'INOBAT_PORTABLE', TariffBasis::Weight, '3000.00', '3.000000', null, 'CHF'),
        new TariffRate(null, TariffScheme::VetroSwiss, 'VETROSWISS_BOTTLE', TariffBasis::Unit, null, null, '0.02', 'CHF'),
    ]);
}

/**
 * 12 bottles per carton and 40 cartons per pallet: the bottle in glass, the carton in paper, the pallet in wood.
 */
function pkgItalianProfile(bool $paidUpstream = false): PackagingProfile
{
    return new PackagingProfile([
        new PackagingLevelSpec(PackagingLevel::Primary, PackagingMaterial::Glass, 1, '0.35', conaiPaidUpstream: $paidUpstream),
        new PackagingLevelSpec(PackagingLevel::Secondary, PackagingMaterial::Paper, 12, '0.4'),
        new PackagingLevelSpec(PackagingLevel::Tertiary, PackagingMaterial::Wood, 40, '25'),
    ]);
}

function pkgContext(string $country = 'IT', ?CustomerEnvironmentalStatus $customer = null, string $quantity = '120', ?PackagingProfile $profile = null, string $date = '2026-03-10', string $taxRate = '22'): ComplianceContext
{
    return new ComplianceContext(
        $date,
        $country === 'CH' ? 'CHF' : 'EUR',
        $country,
        $customer ?? new CustomerEnvironmentalStatus,
        [new ContextLine('product-1', $quantity, $taxRate, $profile ?? pkgItalianProfile())],
        pkgTariffBook(),
    );
}

function pkgStatus(ConaiStatus $status, string $plafond = '0', ?string $protocol = null, ?string $validUntil = null, ?DisplayMode $display = null): CustomerEnvironmentalStatus
{
    return new CustomerEnvironmentalStatus($status, $plafond, $protocol, $validUntil, $display);
}
