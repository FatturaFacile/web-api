<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use App\Services\SwissQrBill\GeneratedQrBill;

/**
 * The Swiss QR-bill payment part as HTML positioned in millimetres, unscaled: receipt 62 x 105 mm on the left, payment section 148 x 105 mm on the right,
 * the Swiss QR code of 46 x 46 mm with the 7 x 7 mm Swiss cross (inside the image), the SIX typography, and the separation lines with the scissors symbol.
 * The coordinates follow the SIX Implementation Guidelines (5 mm margins, the payment part starts 62 mm from the left).
 */
final class QrBillSlipHtml
{
    private const float RECEIPT_WIDTH = 62.0;

    private const float MARGIN = 5.0;

    /**
     * @param  array<string, mixed>  $config  the `qr_bill` block of the element
     * @param  bool  $scissorsLine  whether the dashed separation lines and the scissors symbol are drawn (off on pre-perforated paper)
     */
    public function render(GeneratedQrBill $bill, RenderLabels $labels, array $config, float $x, float $y, bool $scissorsLine): string
    {
        $font = $this->fontStack((string) ($config['font_family'] ?? 'Liberation Sans'));
        $size = static fn (string $key, float $default): float => isset($config[$key]) && is_numeric($config[$key]) ? (float) $config[$key] : $default;
        $title = $size('title_pt', 11.0);
        $receiptHeading = $size('receipt_heading_pt', 6.0);
        $receiptValue = $size('receipt_value_pt', 8.0);
        $paymentHeading = $size('payment_heading_pt', 8.0);
        $paymentValue = $size('payment_value_pt', 10.0);

        $html = '<div class="qr-bill" style="position:absolute;left:'.$this->mm($x).';top:'.$this->mm($y).';width:210mm;height:105mm;background:#fff;font-family:'.$font.';color:#000;">';

        if ($scissorsLine) {
            $html .= '<div style="position:absolute;left:0;top:0;width:210mm;height:0;border-top:0.2mm dashed #000;"></div>';
            $html .= '<div style="position:absolute;left:'.$this->mm(self::RECEIPT_WIDTH).';top:0;width:0;height:105mm;border-left:0.2mm dashed #000;"></div>';
            $html .= '<div style="position:absolute;left:3mm;top:0.4mm;font-family:\'DejaVu Sans\';font-size:8pt;line-height:1;">&#9986;</div>';
            $html .= '<div style="position:absolute;left:'.$this->mm(self::RECEIPT_WIDTH + 0.8).';top:3mm;font-family:\'DejaVu Sans\';font-size:8pt;line-height:1;">&#9986;</div>';
        }

        $html .= $this->receipt($bill, $labels, $title, $receiptHeading, $receiptValue);
        $html .= $this->payment($bill, $labels, $title, $paymentHeading, $paymentValue, $config);

        return $html.'</div>';
    }

    private function receipt(GeneratedQrBill $bill, RenderLabels $labels, float $title, float $heading, float $value): string
    {
        $m = self::MARGIN;
        $width = self::RECEIPT_WIDTH - 2 * $m;
        $html = $this->text($labels->qr('receipt'), $m, 5, $width, $title, true);
        $html .= $this->block($labels, $bill, $m, 12, $width, $heading, $value, false);
        $html .= $this->text($labels->qr('currency'), $m, 68, 15, $heading, true);
        $html .= $this->text($bill->currency, $m, 71.5, 15, $value);
        $html .= $this->text($labels->qr('amount'), $m + 17, 68, 30, $heading, true);
        $html .= $this->text($bill->amount > 0 ? $bill->formattedAmount : '', $m + 17, 71.5, 30, $value);
        $html .= '<div style="position:absolute;left:'.$this->mm($m).';top:92mm;width:'.$this->mm($width).';text-align:right;">'.$this->span($labels->qr('acceptance_point'), $heading, true).'</div>';

        return $html;
    }

    /**
     * @param  array<string, mixed>  $config
     */
    private function payment(GeneratedQrBill $bill, RenderLabels $labels, float $title, float $heading, float $value, array $config): string
    {
        $left = self::RECEIPT_WIDTH + self::MARGIN;
        $qr = is_array($config['qr'] ?? null) && is_numeric($config['qr']['size'] ?? null) ? (float) $config['qr']['size'] : 46.0;
        $html = $this->text($labels->qr('payment_part'), $left, 5, 51, $title, true);
        $html .= '<img src="'.htmlspecialchars($bill->pngDataUri, ENT_QUOTES).'" style="position:absolute;left:'.$this->mm($left).';top:17mm;width:'.$this->mm($qr).';height:'.$this->mm($qr).';" alt="">';
        $html .= $this->text($labels->qr('currency'), $left, 68, 15, $heading, true);
        $html .= $this->text($bill->currency, $left, 72, 15, $value);
        $html .= $this->text($labels->qr('amount'), $left + 20, 68, 30, $heading, true);
        $html .= $this->text($bill->amount > 0 ? $bill->formattedAmount : '', $left + 20, 72, 30, $value);

        return $html.$this->block($labels, $bill, $left + 51, 5, 205 - ($left + 51), $heading, $value, true);
    }

    /**
     * The information column: account, reference, additional information, payable by.
     */
    private function block(RenderLabels $labels, GeneratedQrBill $bill, float $x, float $y, float $width, float $heading, float $value, bool $withMessage): string
    {
        $html = '';
        $cursor = $y;
        $line = $value * 0.3528 * 1.15;
        $headingLine = $heading * 0.3528 * 1.25;
        $emit = function (string $caption, array $lines) use (&$html, &$cursor, $x, $width, $heading, $value, $line, $headingLine): void {
            $lines = array_values(array_filter($lines, static fn (string $text): bool => $text !== ''));

            if ($lines === []) {
                return;
            }

            $html .= $this->text($caption, $x, $cursor, $width, $heading, true);
            $cursor += $headingLine;

            foreach ($lines as $text) {
                $html .= $this->text($text, $x, $cursor, $width, $value);
                $cursor += $line;
            }

            $cursor += 1.2;
        };

        $emit($labels->qr('account'), [$bill->formattedIban, ...$bill->creditorLines]);

        if ($bill->referenceType !== 'NON' && $bill->formattedReference !== null) {
            $emit($labels->qr('reference'), [$bill->formattedReference]);
        }

        if ($withMessage) {
            $emit($labels->qr('additional_information'), [(string) $bill->message]);
        }

        if ($bill->debtorLines !== null) {
            $emit($labels->qr('payable_by'), $bill->debtorLines);
        } else {
            $html .= $this->text($labels->qr('payable_by_blank'), $x, $cursor, $width, $heading, true);
            $html .= '<div style="position:absolute;left:'.$this->mm($x).';top:'.$this->mm($cursor + $headingLine + 1).';width:'.$this->mm(min($width, 65)).';height:'.$this->mm(25).';border:0.2mm solid #000;"></div>';
        }

        return $html;
    }

    private function text(string $text, float $x, float $y, float $width, float $pt, bool $bold = false): string
    {
        return '<div style="position:absolute;left:'.$this->mm($x).';top:'.$this->mm($y).';width:'.$this->mm($width).';">'.$this->span($text, $pt, $bold).'</div>';
    }

    private function span(string $text, float $pt, bool $bold): string
    {
        return '<span style="font-size:'.$pt.'pt;line-height:1.15;font-weight:'.($bold ? 'bold' : 'normal').';">'.htmlspecialchars($text, ENT_QUOTES).'</span>';
    }

    private function mm(float $value): string
    {
        return rtrim(rtrim(number_format($value, 3, '.', ''), '0'), '.').'mm';
    }

    private function fontStack(string $font): string
    {
        return in_array($font, ['Liberation Sans', 'Arial', 'Helvetica'], true) ? "'".$font."', Arial, Helvetica, sans-serif" : 'Helvetica, Arial, sans-serif';
    }
}
