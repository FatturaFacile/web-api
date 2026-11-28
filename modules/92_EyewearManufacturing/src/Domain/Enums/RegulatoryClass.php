<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * State of the regulatory classification of a model: Class I medical device frame (EU MDR 2017/745, ISO 12870) or sunglasses as PPE (EU 2016/425, ISO 12312-1).
 */
enum RegulatoryClass: string
{
    case MEDICAL_DEVICE_CLASS_I_MDR = 'MEDICAL_DEVICE_CLASS_I_MDR';
    case PPE_SUNGLASSES_ISO12312 = 'PPE_SUNGLASSES_ISO12312';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function standard(): string
    {
        return (string) config('eyewear.standards.'.$this->value);
    }

    public function framework(): ComplianceFramework
    {
        return $this === self::MEDICAL_DEVICE_CLASS_I_MDR ? ComplianceFramework::MDR_2017_745 : ComplianceFramework::PPE_2016_425;
    }
}
