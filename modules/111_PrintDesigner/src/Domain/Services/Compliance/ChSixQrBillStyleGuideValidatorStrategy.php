<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Compliance;

use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Support\ComplianceContext;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * Swiss Implementation Guidelines for the QR-bill (SIX): the payment part is 210 x 105 mm at the bottom of the last page, split into the receipt
 * (62 x 105 mm, left) and the payment section (148 x 105 mm, right); the Swiss QR code is 46 x 46 mm with a 7 x 7 mm Swiss cross; the typography is
 * Liberation Sans, Arial or Helvetica (title 11 pt bold, headings 6-8 pt bold, values 8-10 pt, at least 6 pt in the receipt and 8 pt in the payment
 * section); the mandatory fields are present. No other element may intrude into the bottom 105 mm (Y + height above 192 mm on a 297 mm sheet).
 */
final class ChSixQrBillStyleGuideValidatorStrategy implements IPrintLayoutComplianceStrategy
{
    public const array FONTS = ['Liberation Sans', 'Arial', 'Helvetica'];

    public const array REQUIRED_FIELDS = ['account', 'reference', 'additional_information', 'payable_by', 'currency', 'amount'];

    public const array REFERENCE_TYPES = ['QRR', 'SCOR', 'NON'];

    public const float RECEIPT_WIDTH_MM = 62.0;

    public const float PAYMENT_WIDTH_MM = 148.0;

    public const float QR_SIZE_MM = 46.0;

    public const float CROSS_SIZE_MM = 7.0;

    public const float TITLE_PT = 11.0;

    private const float TOLERANCE = 0.01;

    public function name(): string
    {
        return 'ch_six_qr_bill_style_guide';
    }

    public function supports(ComplianceContext $context): bool
    {
        return $context->zone(ZoneType::SWISS_QR_BILL) !== null;
    }

    public function check(ComplianceContext $context): array
    {
        $zone = ZoneType::SWISS_QR_BILL->value;
        $spec = $context->zone(ZoneType::SWISS_QR_BILL);
        $violations = [];

        if ($spec === null) {
            return [];
        }

        if (! $context->page->isPortraitA4()) {
            return [Violation::error('qr_bill_requires_a4_portrait', ['width' => $context->page->width, 'height' => $context->page->height], null, $zone)];
        }

        $limit = $context->page->height - ZoneType::QR_BILL_HEIGHT_MM;
        $bills = LayoutWalker::ofType($context->layout, 'swiss_qr_bill');

        if ($bills === []) {
            $violations[] = Violation::error('qr_bill_element_missing', [], null, $zone);
        } elseif (count($bills) > 1) {
            $violations[] = Violation::error('qr_bill_element_duplicate', ['count' => count($bills)], (string) ($bills[1]['id'] ?? ''), $zone);
        }

        foreach ($bills as $bill) {
            array_push($violations, ...$this->checkBill($bill, $limit, $zone, $spec->enforcedFont, $spec->perforationScissorsLine));
        }

        array_push($violations, ...$this->checkIntrusions($context, $limit, $zone));

        return $violations;
    }

    /**
     * @param  array<string, mixed>  $bill
     * @return list<Violation>
     */
    private function checkBill(array $bill, float $limit, string $zone, string $enforcedFont, bool $scissors): array
    {
        $id = (string) ($bill['id'] ?? '');
        $violations = [];
        $x = (float) ($bill['x'] ?? 0);
        $y = (float) ($bill['y'] ?? 0);
        $width = (float) ($bill['width'] ?? 0);
        $height = (float) ($bill['height'] ?? 0);

        if (abs($x) > self::TOLERANCE || abs($y - $limit) > self::TOLERANCE || abs($width - ZoneType::QR_BILL_WIDTH_MM) > self::TOLERANCE || abs($height - ZoneType::QR_BILL_HEIGHT_MM) > self::TOLERANCE) {
            $violations[] = Violation::error('qr_bill_zone_geometry', [
                'expected_x' => 0, 'expected_y' => $limit, 'expected_width' => ZoneType::QR_BILL_WIDTH_MM, 'expected_height' => ZoneType::QR_BILL_HEIGHT_MM,
            ], $id, $zone)->at($x, $y, $width, $height, $limit);
        }

        $config = is_array($bill['qr_bill'] ?? null) ? $bill['qr_bill'] : [];
        $receipt = is_array($config['receipt'] ?? null) ? $config['receipt'] : [];
        $payment = is_array($config['payment'] ?? null) ? $config['payment'] : [];
        $qr = is_array($config['qr'] ?? null) ? $config['qr'] : [];

        if ($this->differs($receipt['width'] ?? null, self::RECEIPT_WIDTH_MM) || $this->differs($receipt['height'] ?? null, ZoneType::QR_BILL_HEIGHT_MM)) {
            $violations[] = Violation::error('qr_bill_receipt_dimensions', ['expected_width' => self::RECEIPT_WIDTH_MM, 'expected_height' => ZoneType::QR_BILL_HEIGHT_MM], $id, $zone);
        }

        if ($this->differs($payment['width'] ?? null, self::PAYMENT_WIDTH_MM) || $this->differs($payment['height'] ?? null, ZoneType::QR_BILL_HEIGHT_MM)) {
            $violations[] = Violation::error('qr_bill_payment_dimensions', ['expected_width' => self::PAYMENT_WIDTH_MM, 'expected_height' => ZoneType::QR_BILL_HEIGHT_MM], $id, $zone);
        }

        if ($this->differs($qr['size'] ?? null, self::QR_SIZE_MM)) {
            $violations[] = Violation::error('qr_bill_qr_size', ['expected' => self::QR_SIZE_MM, 'actual' => is_scalar($qr['size'] ?? null) ? (string) $qr['size'] : ''], $id, $zone);
        }

        if ($this->differs($qr['cross'] ?? null, self::CROSS_SIZE_MM)) {
            $violations[] = Violation::error('qr_bill_cross_size', ['expected' => self::CROSS_SIZE_MM, 'actual' => is_scalar($qr['cross'] ?? null) ? (string) $qr['cross'] : ''], $id, $zone);
        }

        array_push($violations, ...$this->checkTypography($config, $id, $zone, $enforcedFont));

        $fields = is_array($config['fields'] ?? null) ? $config['fields'] : [];

        foreach (self::REQUIRED_FIELDS as $required) {
            if (! in_array($required, $fields, true)) {
                $violations[] = Violation::error('qr_bill_field_missing', ['field' => $required], $id, $zone);
            }
        }

        if (isset($config['reference_type']) && ! in_array($config['reference_type'], self::REFERENCE_TYPES, true)) {
            $violations[] = Violation::error('qr_bill_reference_type', ['type' => (string) $config['reference_type']], $id, $zone);
        }

        if (($config['perforation_scissors_line'] ?? $scissors) !== $scissors) {
            $violations[] = Violation::warning('qr_bill_perforation_mismatch', [], $id, $zone);
        }

        return $violations;
    }

    /**
     * @param  array<string, mixed>  $config
     * @return list<Violation>
     */
    private function checkTypography(array $config, string $id, string $zone, string $enforcedFont): array
    {
        $violations = [];
        $font = (string) ($config['font_family'] ?? $enforcedFont);

        if (! in_array($font, self::FONTS, true) || ! in_array($enforcedFont, self::FONTS, true)) {
            $violations[] = Violation::error('qr_bill_font_not_allowed', ['font' => in_array($font, self::FONTS, true) ? $enforcedFont : $font, 'allowed' => implode(', ', self::FONTS)], $id, $zone);
        }

        $sizes = [
            'title_pt' => [self::TITLE_PT, self::TITLE_PT, 11.0],
            'receipt_heading_pt' => [6.0, 8.0, 6.0],
            'receipt_value_pt' => [8.0, 10.0, 6.0],
            'payment_heading_pt' => [6.0, 8.0, 8.0],
            'payment_value_pt' => [8.0, 10.0, 8.0],
        ];

        foreach ($sizes as $key => [$min, $max, $floor]) {
            $value = $config[$key] ?? null;

            if ($value === null) {
                continue;
            }

            if (! is_numeric($value) || (float) $value < max($min, $floor) - self::TOLERANCE || (float) $value > $max + self::TOLERANCE) {
                $violations[] = Violation::error('qr_bill_font_size', ['field' => $key, 'min' => max($min, $floor), 'max' => $max, 'actual' => is_scalar($value) ? (string) $value : ''], $id, $zone);
            }
        }

        return $violations;
    }

    /**
     * Every other element must end above the payment part on every page.
     *
     * @return list<Violation>
     */
    private function checkIntrusions(ComplianceContext $context, float $limit, string $zone): array
    {
        $violations = [];

        foreach ($context->elements() as $element) {
            if (($element['type'] ?? null) === 'swiss_qr_bill') {
                continue;
            }

            $y = (float) $element['abs_y'];
            $height = (float) ($element['height'] ?? 0);

            if ($y + $height > $limit + self::TOLERANCE) {
                $violations[] = Violation::error('element_intrudes_qr_zone', ['limit' => $limit], (string) ($element['id'] ?? ''), $zone)
                    ->at((float) $element['abs_x'], $y, (float) ($element['width'] ?? 0), $height, $limit);
            }
        }

        return $violations;
    }

    private function differs(mixed $actual, float $expected): bool
    {
        return ! is_numeric($actual) || abs((float) $actual - $expected) > self::TOLERANCE;
    }
}
