<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;
use Modules\WorkshopTireShop\Domain\ValueObjects\LabelData;

/**
 * ZPL II storage labels of a tire set: one label (^XA..^XZ) per wheel with the plate, the bin, the position (AS, AD, PS, PD), the size, the DOT code, a
 * QR code (^BQ) and a Code 128 barcode (^BC) of the deposit code.
 *
 * Every variable text goes through ^FH with the "_" hex indicator and is escaped byte by byte: "^", "~", "\", "_", every control character and every non
 * ASCII byte (the labels use UTF-8, ^CI28) become _XX, so no data can break out of its field or inject a ZPL command.
 */
final readonly class ZplLabelRenderer
{
    public function __construct(private int $widthMm = 100, private int $heightMm = 50, private int $dotsPerMm = 8)
    {
    }

    /**
     * The four labels in the order FL, FR, RL, RR.
     *
     * @return list<array{position: string, position_code: string, zpl: string}>
     */
    public function renderSet(LabelData $data): array
    {
        $labels = [];

        foreach (WheelPosition::cases() as $position) {
            $labels[] = ['position' => $position->value, 'position_code' => $position->labelCode(), 'zpl' => $this->render($data, $position)];
        }

        return $labels;
    }

    public function render(LabelData $data, WheelPosition $position): string
    {
        $width = $this->widthMm * $this->dotsPerMm;
        $height = $this->heightMm * $this->dotsPerMm;
        $margin = 3 * $this->dotsPerMm;
        $code = $data->depositCode.'|'.$position->labelCode().'|'.$data->licensePlate;
        $qrX = $width - 22 * $this->dotsPerMm;

        $lines = [
            '^XA',
            '^CI28',
            '^PW'.$width,
            '^LL'.$height,
            '^FO'.$margin.','.$margin.'^A0N,'.(6 * $this->dotsPerMm).','.(6 * $this->dotsPerMm).'^FH_^FD'.$this->field($data->licensePlate).'^FS',
            '^FO'.($width - 30 * $this->dotsPerMm).','.$margin.'^A0N,'.(9 * $this->dotsPerMm).','.(9 * $this->dotsPerMm).'^FH_^FD'.$this->field($position->labelCode()).'^FS',
            '^FO'.$margin.','.(11 * $this->dotsPerMm).'^A0N,'.(4 * $this->dotsPerMm).','.(4 * $this->dotsPerMm).'^FH_^FD'.$this->field($data->captions['position'].' '.$position->labelCode().'  '.$data->seasonLabel).'^FS',
            '^FO'.$margin.','.(16 * $this->dotsPerMm).'^A0N,'.(4 * $this->dotsPerMm).','.(4 * $this->dotsPerMm).'^FH_^FD'.$this->field($data->captions['bin'].' '.($data->binCode ?? '-')).'^FS',
            '^FO'.$margin.','.(21 * $this->dotsPerMm).'^A0N,'.(4 * $this->dotsPerMm).','.(4 * $this->dotsPerMm).'^FH_^FD'.$this->field($data->tireSize.'  '.$data->captions['dot'].' '.($data->dotCode ?? '-')).'^FS',
            '^FO'.$margin.','.(28 * $this->dotsPerMm).'^BY2^BCN,'.(10 * $this->dotsPerMm).',Y,N,N^FH_^FD'.$this->field($data->depositCode).'^FS',
            '^FO'.$qrX.','.(14 * $this->dotsPerMm).'^BQN,2,5^FH_^FDQA,'.$this->field($code).'^FS',
            '^XZ',
        ];

        return implode("\n", $lines)."\n";
    }

    /**
     * Escapes a text for a ^FH field (indicator "_").
     */
    public function field(string $text): string
    {
        $text = (string) preg_replace('/[\x00-\x1F\x7F]+/', ' ', $text);
        $escaped = '';

        foreach (str_split($text) as $byte) {
            $ord = ord($byte);
            $escaped .= ($ord >= 0x20 && $ord < 0x7F && ! in_array($byte, ['^', '~', '\\', '_'], true)) ? $byte : sprintf('_%02X', $ord);
        }

        return $escaped;
    }
}
