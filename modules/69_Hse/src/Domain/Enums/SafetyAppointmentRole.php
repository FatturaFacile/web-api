<?php

declare(strict_types=1);

namespace Modules\Hse\Domain\Enums;

/**
 * The formally appointed safety roles of an employee (D.Lgs. 81/2008 for Italy, ArGV 3 / EKAS 6508 and SUVA for Switzerland),
 * each with the training certificates the appointee must hold.
 */
enum SafetyAppointmentRole: string
{
    case Rspp = 'rspp';
    case Rls = 'rls';
    case FireSafetyOfficer = 'fire_safety_officer';
    case FirstAidOfficer = 'first_aid_officer';
    case Preposto = 'preposto';
    case SafetyOfficerCh = 'safety_officer_ch';
    case AsaMsslContact = 'asa_mssl_contact';
    case SuvaContact = 'suva_contact';

    /**
     * @return list<Jurisdiction>
     */
    public function jurisdictions(): array
    {
        return match ($this) {
            self::Rspp, self::Rls, self::FireSafetyOfficer, self::FirstAidOfficer, self::Preposto => [Jurisdiction::Italy, Jurisdiction::Switzerland],
            self::SafetyOfficerCh, self::AsaMsslContact, self::SuvaContact => [Jurisdiction::Switzerland],
        };
    }

    /**
     * The certificate types of which the appointee needs one valid (not expired, not revoked) at the check date.
     *
     * @return list<CertificateType>
     */
    public function requiredCertificateTypes(): array
    {
        return match ($this) {
            self::Rspp => [CertificateType::RsppAslTraining],
            self::Rls => [],
            self::FireSafetyOfficer => [CertificateType::FireSafety],
            self::FirstAidOfficer => [CertificateType::FirstAid],
            self::Preposto => [CertificateType::GeneralSafety],
            self::SafetyOfficerCh, self::AsaMsslContact => [CertificateType::SiBeEkasTraining],
            self::SuvaContact => [CertificateType::SuvaPsaTraining],
        };
    }
}
