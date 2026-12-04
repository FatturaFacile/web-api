<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Connectors;

use Modules\WorkshopTireShop\Domain\Enums\LookupKeyType;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleSpec;

/**
 * Deterministic demo data of the built-in connector: a few recognisable Swiss and Italian vehicles and, for every other well formed key, a vehicle derived
 * from the key itself (the same key always gives the same vehicle). NOT real registry data: the answers are flagged is_mock.
 */
final class MockVehicleCatalog
{
    /** Recognisable vehicles by normalised plate: [make, model, version, engine, fuel, kW, first registration, VIN, type approval, class]. */
    private const array KNOWN_PLATES = [
        'TI123456' => ['Volkswagen', 'Golf VIII', '1.5 TSI Life', 'DACA', 'petrol', 96, '2021-03-12', 'WVWZZZCDZMW123456', '1AB234', 'passenger'],
        'GE98765' => ['Audi', 'A4 Avant', '35 TDI S line', 'DETA', 'diesel', 120, '2018-06-04', 'WAUZZZF48JA098765', '4821', 'passenger'],
        'ZH654321' => ['Tesla', 'Model 3', 'Long Range AWD', '3D7', 'electric', 211, '2022-09-20', '5YJ3E7EB4NF654321', 'E1*2007/46*1234*05', 'passenger'],
        'FZ123AB' => ['Fiat', 'Panda', '1.0 Hybrid City Life', '55263624', 'petrol_hybrid', 51, '2021-02-10', 'ZFAFN100XM3123456', 'E3*2007/46*0123*07', 'passenger'],
        'GH456CD' => ['Ford', 'Focus', '1.5 EcoBlue ST-Line', 'XWDA', 'diesel', 88, '2019-11-05', 'WF0XXXGCDXKB45678', 'E1*2007/46*0456*09', 'passenger'],
        'EX789ZZ' => ['Renault', 'Clio', '1.0 TCe Intens', 'H4D', 'petrol', 74, '2020-07-15', 'VF15RJL0H67897890', 'E2*2007/46*0789*04', 'passenger'],
    ];

    /** @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: int}> make, model, version, engine, fuel, kW */
    private const array MODELS = [
        ['Volkswagen', 'Polo', '1.0 TSI Style', 'DKLA', 'petrol', 70],
        ['Skoda', 'Octavia', '2.0 TDI Style', 'DFHA', 'diesel', 110],
        ['Fiat', '500', '1.2 Lounge', '169A4000', 'petrol', 51],
        ['Toyota', 'Yaris', '1.5 Hybrid Active', 'M15A-FXE', 'petrol_hybrid', 85],
        ['BMW', '320d', 'xDrive Touring', 'B47D20', 'diesel', 140],
        ['Mercedes-Benz', 'A 200', 'Progressive', 'M282', 'petrol', 120],
        ['Peugeot', '308', '1.2 PureTech Allure', 'EB2ADT', 'petrol', 96],
        ['Opel', 'Corsa', '1.2 Turbo Elegance', 'F12XHL', 'petrol', 74],
        ['Seat', 'Leon', '1.5 eTSI FR', 'DADA', 'petrol', 110],
        ['Hyundai', 'Tucson', '1.6 T-GDi Prime', 'G4FP', 'petrol', 132],
    ];

    /** Tire sizes by model name; other models are sized by their power. */
    private const array TIRE_SIZES = [
        'Golf VIII' => ['205/55 R16 91V', '225/45 R17 94W', '225/40 R18 92Y'],
        'A4 Avant' => ['225/50 R17 94V', '245/40 R18 97Y'],
        'Model 3' => ['235/45 R18 98W', '235/40 R19 96V'],
        'Panda' => ['175/65 R14 82T', '185/55 R15 82H'],
        'Focus' => ['205/60 R16 92H', '215/50 R17 91V'],
        'Clio' => ['175/65 R15 84T', '195/55 R16 87H'],
    ];

    public static function find(LookupKey $key): ?VehicleSpec
    {
        return match ($key->type) {
            LookupKeyType::PLATE => self::byPlate($key),
            LookupKeyType::VIN => self::byVin($key),
            LookupKeyType::TYPE_APPROVAL => self::byTypeApproval($key),
        };
    }

    /**
     * @return list<string>
     */
    public static function tireSizes(VehicleSpec $vehicle): array
    {
        if (isset(self::TIRE_SIZES[$vehicle->model])) {
            return self::TIRE_SIZES[$vehicle->model];
        }

        $kw = $vehicle->kwPower ?? 80;

        return match (true) {
            $kw < 60 => ['175/65 R14 82T', '185/60 R15 84H'],
            $kw < 100 => ['195/65 R15 91H', '205/55 R16 91V'],
            $kw < 140 => ['215/55 R17 94V', '225/45 R17 94W'],
            default => ['225/45 R18 95Y', '245/40 R18 97Y'],
        };
    }

    private static function byPlate(LookupKey $key): ?VehicleSpec
    {
        if (isset(self::KNOWN_PLATES[$key->value])) {
            return self::known($key->value, self::KNOWN_PLATES[$key->value], $key->country?->value ?? 'CH');
        }

        if ($key->country === null) {
            return null;
        }

        return self::derived($key->value, null, $key->country->value);
    }

    private static function byVin(LookupKey $key): VehicleSpec
    {
        foreach (self::KNOWN_PLATES as $plate => $row) {
            if ($row[7] === $key->value) {
                return self::known($plate, $row, preg_match('/^[A-Z]{2}\d{3}[A-Z]{2}$/', $plate) === 1 ? 'IT' : 'CH');
            }
        }

        return self::derived($key->value, $key->value, 'CH');
    }

    private static function byTypeApproval(LookupKey $key): ?VehicleSpec
    {
        foreach (self::KNOWN_PLATES as $plate => $row) {
            if (LookupKey::normalize($row[8]) === $key->value) {
                $country = preg_match('/^[A-Z]{2}\d{3}[A-Z]{2}$/', $plate) === 1 ? 'IT' : 'CH';

                return self::known($plate, $row, $country)->withTireSizes(self::tireSizes(self::known($plate, $row, $country)));
            }
        }

        $isCode = preg_match('/^\d{4}$/', $key->value) === 1 || preg_match('/^E\d{1,2}\*\d{2,4}\/\d{2,4}\*\d{3,5}(\*\d{2,3})?$/', $key->value) === 1;

        return $isCode ? self::derived($key->value, null, 'CH', $key->value) : null;
    }

    /**
     * @param  array{0: string, 1: string, 2: string, 3: string, 4: string, 5: int, 6: string, 7: string, 8: string, 9: string}  $row
     */
    private static function known(string $plate, array $row, string $country): VehicleSpec
    {
        $spec = new VehicleSpec($plate, $row[7], LookupKey::normalize($row[8]), $country, $row[9], $row[0], $row[1], $row[2], $row[3], $row[4], $row[5], $row[6], [], 'local_mock', true);

        return $spec->withTireSizes(self::tireSizes($spec));
    }

    private static function derived(string $seed, ?string $vin, string $country, ?string $typeApproval = null): VehicleSpec
    {
        $hash = crc32($seed);
        [$make, $model, $version, $engine, $fuel, $kw] = self::MODELS[$hash % count(self::MODELS)];
        $year = 2012 + ($hash >> 4) % 13;
        $month = 1 + ($hash >> 8) % 12;
        $day = 1 + ($hash >> 12) % 28;
        $isPlate = $vin === null && $typeApproval === null;
        $spec = new VehicleSpec(
            $isPlate ? $seed : null,
            $vin,
            $typeApproval,
            $country,
            'passenger',
            $make,
            $model,
            $version,
            $engine,
            $fuel,
            $kw,
            sprintf('%04d-%02d-%02d', $year, $month, $day),
            [],
            'local_mock',
            true,
        );

        return $spec->withTireSizes(self::tireSizes($spec));
    }
}
