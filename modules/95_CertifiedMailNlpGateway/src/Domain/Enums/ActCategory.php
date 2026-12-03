<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

/**
 * Category of a legal act received through a certified channel.
 */
enum ActCategory: string
{
    case TaxAssessmentCartella = 'tax_assessment_cartella';
    case DebtEnforcementPrecetto = 'debt_enforcement_precetto';
    case ThirdPartyGarnishment = 'third_party_garnishment';
    case CourtSummonsDecree = 'court_summons_decree';
    case FormalNoticeDiffida = 'formal_notice_diffida';
    case ContractTermination = 'contract_termination';
    case AuthorityDataRequest = 'authority_data_request';
    case PublicTenderBando = 'public_tender_bando';
    case OrdinaryCertifiedComm = 'ordinary_certified_comm';

    /**
     * Acts that carry a peremptory term or an immediate effect and need a person to take charge.
     */
    public function isLegalAct(): bool
    {
        return $this !== self::OrdinaryCertifiedComm && $this !== self::PublicTenderBando && $this !== self::ContractTermination;
    }
}
