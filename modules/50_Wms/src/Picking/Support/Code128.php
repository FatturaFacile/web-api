<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Support;

use InvalidArgumentException;

/**
 * Code 128 subset C encoder for numeric strings (SSCC-18, tracking numbers): the symbol widths and an SVG rendering for
 * the printable labels. Subset C packs two digits per symbol, so an even number of digits is required.
 */
final class Code128
{
    private const int StartC = 105;

    private const int Stop = 106;

    /** Bar and space widths of the symbols 0..105 and the stop symbol, as six digits (the stop has seven). */
    private const array Patterns = [
        '212222', '222122', '222221', '121223', '121322', '131222', '122213', '122312', '132212', '221213',
        '221312', '231212', '112232', '122132', '122231', '113222', '123122', '123221', '223211', '221132',
        '221231', '213212', '223112', '312131', '311222', '321122', '321221', '312212', '322112', '322211',
        '212123', '212321', '232121', '111323', '131123', '131321', '112313', '132113', '132311', '211313',
        '231113', '231311', '112133', '112331', '132131', '113123', '113321', '133121', '313121', '211331',
        '231131', '213113', '213311', '213131', '311123', '311321', '331121', '312113', '312311', '332111',
        '314111', '221411', '431111', '111224', '111422', '121124', '121421', '141122', '141221', '112214',
        '112412', '122114', '122411', '142112', '142211', '241211', '221114', '413111', '241112', '134111',
        '111242', '121142', '121241', '114212', '124112', '124211', '411212', '421112', '421211', '212141',
        '214121', '412121', '111143', '111341', '131141', '114113', '114311', '411113', '411311', '113141',
        '114131', '311141', '411131', '211412', '211214', '211232', '2331112',
    ];

    /**
     * The symbol values of the digits: start C, one value per digit pair, checksum, stop.
     *
     * @return list<int>
     */
    public static function symbols(string $digits): array
    {
        if ($digits === '' || ! ctype_digit($digits) || strlen($digits) % 2 !== 0) {
            throw new InvalidArgumentException('Code 128 subset C needs an even number of digits.');
        }

        $values = [self::StartC];

        foreach (str_split($digits, 2) as $pair) {
            $values[] = (int) $pair;
        }

        $checksum = $values[0];

        foreach (array_slice($values, 1) as $position => $value) {
            $checksum += $value * ($position + 1);
        }

        $values[] = $checksum % 103;
        $values[] = self::Stop;

        return $values;
    }

    /**
     * The modules (1 = bar, 0 = space) of the whole symbol, quiet zones excluded.
     *
     * @return list<int>
     */
    public static function modules(string $digits): array
    {
        $modules = [];

        foreach (self::symbols($digits) as $value) {
            foreach (str_split(self::Patterns[$value]) as $index => $width) {
                for ($i = 0; $i < (int) $width; $i++) {
                    $modules[] = $index % 2 === 0 ? 1 : 0;
                }
            }
        }

        return $modules;
    }

    /**
     * An SVG of the barcode, one unit per module with a ten module quiet zone each side.
     */
    public static function svg(string $digits, int $moduleWidth = 2, int $height = 90): string
    {
        $modules = self::modules($digits);
        $quiet = 10;
        $width = (count($modules) + 2 * $quiet) * $moduleWidth;
        $bars = '';
        $run = null;

        foreach ($modules as $position => $module) {
            if ($module === 1 && $run === null) {
                $run = $position;
            }

            if ($module === 0 && $run !== null) {
                $bars .= self::rect($run + $quiet, $position - $run, $moduleWidth, $height);
                $run = null;
            }
        }

        if ($run !== null) {
            $bars .= self::rect($run + $quiet, count($modules) - $run, $moduleWidth, $height);
        }

        return '<svg xmlns="http://www.w3.org/2000/svg" width="'.$width.'" height="'.$height.'" viewBox="0 0 '.$width.' '.$height.'"><rect width="'.$width.'" height="'.$height.'" fill="#fff"/>'.$bars.'</svg>';
    }

    private static function rect(int $start, int $length, int $moduleWidth, int $height): string
    {
        return '<rect x="'.($start * $moduleWidth).'" y="0" width="'.($length * $moduleWidth).'" height="'.$height.'" fill="#000"/>';
    }
}
