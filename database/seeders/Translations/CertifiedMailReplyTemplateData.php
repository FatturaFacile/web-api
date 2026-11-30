<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Pre-approved reply templates of the certified mail gateway (Mod 306): the standard answers to the acts that arrive on PEC (IT) and on IncaMail /
 * PrivaSphere (CH), in the four languages of the platform (the Italian text serves it-IT and it-CH). The placeholders {{case_number}}, {{protocol}},
 * {{entity_name}}, {{authority}}, {{date}}, {{amount}} and {{company_name}} are filled in from the act. The texts are drafting aids: the company's counsel
 * approves them (and may add its own) before they are used.
 */
final class CertifiedMailReplyTemplateData
{
    /**
     * @return array<string, array{jurisdiction: string, categories: list<string>, texts: array<string, array{name: string, subject: string, body: string}>}>
     */
    public static function templates(): array
    {
        return [
            'opposizione_precetto_lp' => [
                'jurisdiction' => 'CH',
                'categories' => ['debt_enforcement_precetto'],
                'texts' => [
                    'it' => [
                        'name' => 'Opposizione al precetto esecutivo (art. 74 LEF)',
                        'subject' => 'Opposizione al precetto esecutivo n. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\nin relazione al precetto esecutivo n. {{case_number}} (protocollo {{protocol}}), per l’importo di {{amount}}, {{company_name}} formula opposizione ai sensi dell’art. 74 della Legge federale sulla esecuzione e sul fallimento (LEF) entro il termine di dieci giorni dalla notificazione.\n\nSi chiede di prendere atto dell’opposizione e di sospendere l’esecuzione.\n\nDistinti saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Objection to the payment order (art. 74 DEBA)',
                        'subject' => 'Objection to the payment order no. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\nwith reference to the payment order no. {{case_number}} (protocol {{protocol}}) for the amount of {{amount}}, {{company_name}} raises an objection under art. 74 of the Federal Debt Enforcement and Bankruptcy Act (DEBA) within the ten-day term from service.\n\nPlease record the objection and stay the enforcement.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Rechtsvorschlag gegen den Zahlungsbefehl (Art. 74 SchKG)',
                        'subject' => 'Rechtsvorschlag gegen den Zahlungsbefehl Nr. {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\nin Sachen Zahlungsbefehl Nr. {{case_number}} (Protokoll {{protocol}}) über {{amount}} erhebt die {{company_name}} innert der zehntägigen Frist seit Zustellung Rechtsvorschlag gemäss Art. 74 des Bundesgesetzes über Schuldbetreibung und Konkurs (SchKG).\n\nWir bitten Sie, den Rechtsvorschlag vorzumerken und die Betreibung einzustellen.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Opposition au commandement de payer (art. 74 LP)',
                        'subject' => 'Opposition au commandement de payer n° {{case_number}}',
                        'body' => "Madame, Monsieur,\n\nconcernant le commandement de payer n° {{case_number}} (protocole {{protocol}}) d’un montant de {{amount}}, {{company_name}} forme opposition au sens de l’art. 74 de la loi fédérale sur la poursuite pour dettes et la faillite (LP) dans le délai de dix jours dès la notification.\n\nNous vous prions de prendre acte de l’opposition et de suspendre la poursuite.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
            'sgravio_autotutela_cartella' => [
                'jurisdiction' => 'IT',
                'categories' => ['tax_assessment_cartella'],
                'texts' => [
                    'it' => [
                        'name' => 'Istanza di sgravio / autotutela (cartella di pagamento)',
                        'subject' => 'Istanza di sgravio in autotutela - atto n. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\n{{company_name}} presenta istanza di sgravio in autotutela relativamente all’atto n. {{case_number}} (protocollo {{protocol}}) per l’importo di {{amount}}, chiedendone l’annullamento o la rettifica per le ragioni esposte nei documenti allegati e la sospensione della riscossione nelle more dell’esame.\n\nCordiali saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Request for relief / self-redress (tax demand)',
                        'subject' => 'Request for self-redress - notice no. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\n{{company_name}} submits a request for relief by self-redress concerning notice no. {{case_number}} (protocol {{protocol}}) for the amount of {{amount}}, asking for its annulment or correction for the reasons set out in the attached documents and for the suspension of collection while the request is examined.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Antrag auf Entlastung / Selbstkorrektur (Steuerforderung)',
                        'subject' => 'Antrag auf Selbstkorrektur - Akt Nr. {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\ndie {{company_name}} beantragt die Entlastung im Wege der Selbstkorrektur betreffend den Akt Nr. {{case_number}} (Protokoll {{protocol}}) über {{amount}} und ersucht um Aufhebung oder Berichtigung aus den in den beigelegten Unterlagen dargelegten Gründen sowie um Aussetzung der Beitreibung während der Prüfung.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Demande de décharge / auto-correction (créance fiscale)',
                        'subject' => 'Demande d’auto-correction - acte n° {{case_number}}',
                        'body' => "Madame, Monsieur,\n\n{{company_name}} présente une demande de décharge par auto-correction concernant l’acte n° {{case_number}} (protocole {{protocol}}) d’un montant de {{amount}}, en demandant son annulation ou sa rectification pour les motifs exposés dans les documents joints et la suspension du recouvrement pendant l’examen.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
            'riscontro_diffida' => [
                'jurisdiction' => 'IT',
                'categories' => ['formal_notice_diffida'],
                'texts' => [
                    'it' => [
                        'name' => 'Riscontro a diffida ad adempiere',
                        'subject' => 'Riscontro alla diffida - rif. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\nin riscontro alla diffida ricevuta (protocollo {{protocol}}, rif. {{case_number}}), {{company_name}} comunica quanto segue: [indicare l’adempimento effettuato o le contestazioni]. Si riserva ogni diritto e ogni eccezione.\n\nDistinti saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Reply to a formal notice',
                        'subject' => 'Reply to the formal notice - ref. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\nin reply to the formal notice received (protocol {{protocol}}, ref. {{case_number}}), {{company_name}} states the following: [state the performance made or the objections]. All rights and defences are reserved.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Antwort auf eine Mahnung',
                        'subject' => 'Antwort auf die Mahnung - Zeichen {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\nin Beantwortung der erhaltenen Mahnung (Protokoll {{protocol}}, Zeichen {{case_number}}) teilt die {{company_name}} Folgendes mit: [erfolgte Erfüllung oder Einwände angeben]. Alle Rechte und Einreden bleiben vorbehalten.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Réponse à une mise en demeure',
                        'subject' => 'Réponse à la mise en demeure - réf. {{case_number}}',
                        'body' => "Madame, Monsieur,\n\nen réponse à la mise en demeure reçue (protocole {{protocol}}, réf. {{case_number}}), {{company_name}} communique ce qui suit : [indiquer l’exécution effectuée ou les objections]. Tous les droits et exceptions sont réservés.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
            'conferma_ricezione_atti_it' => [
                'jurisdiction' => 'IT',
                'categories' => ['tax_assessment_cartella', 'court_summons_decree', 'third_party_garnishment', 'authority_data_request', 'formal_notice_diffida'],
                'texts' => [
                    'it' => [
                        'name' => 'Conferma di ricezione atti',
                        'subject' => 'Conferma di ricezione - rif. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\nsi conferma la ricezione dell’atto trasmesso via PEC (protocollo {{protocol}}, rif. {{case_number}}). {{company_name}} ne cura l’esame e fornirà riscontro nei termini di legge.\n\nCordiali saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Acknowledgement of receipt of the act',
                        'subject' => 'Acknowledgement of receipt - ref. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\nwe confirm receipt of the act sent by certified e-mail (protocol {{protocol}}, ref. {{case_number}}). {{company_name}} is reviewing it and will reply within the legal terms.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Empfangsbestätigung des Aktes',
                        'subject' => 'Empfangsbestätigung - Zeichen {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\nwir bestätigen den Empfang des per zertifizierter E-Mail übermittelten Aktes (Protokoll {{protocol}}, Zeichen {{case_number}}). Die {{company_name}} prüft ihn und wird innerhalb der gesetzlichen Fristen antworten.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Accusé de réception de l’acte',
                        'subject' => 'Accusé de réception - réf. {{case_number}}',
                        'body' => "Madame, Monsieur,\n\nnous confirmons la réception de l’acte transmis par courrier électronique certifié (protocole {{protocol}}, réf. {{case_number}}). {{company_name}} l’examine et répondra dans les délais légaux.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
            'conferma_ricezione_atti_ch' => [
                'jurisdiction' => 'CH',
                'categories' => ['debt_enforcement_precetto', 'tax_assessment_cartella', 'court_summons_decree', 'third_party_garnishment', 'authority_data_request', 'formal_notice_diffida'],
                'texts' => [
                    'it' => [
                        'name' => 'Conferma di ricezione atti (IncaMail / PrivaSphere)',
                        'subject' => 'Conferma di ricezione - rif. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\nconfermiamo la ricezione dell’atto trasmesso tramite la piattaforma di recapito riconosciuta (protocollo {{protocol}}, rif. {{case_number}}). {{company_name}} ne cura l’esame e darà riscontro nei termini di legge.\n\nDistinti saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Acknowledgement of receipt (IncaMail / PrivaSphere)',
                        'subject' => 'Acknowledgement of receipt - ref. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\nwe confirm receipt of the act sent through the recognized delivery platform (protocol {{protocol}}, ref. {{case_number}}). {{company_name}} is reviewing it and will reply within the legal terms.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Empfangsbestätigung (IncaMail / PrivaSphere)',
                        'subject' => 'Empfangsbestätigung - Zeichen {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\nwir bestätigen den Empfang des über die anerkannte Zustellplattform übermittelten Aktes (Protokoll {{protocol}}, Zeichen {{case_number}}). Die {{company_name}} prüft ihn und wird innerhalb der gesetzlichen Fristen antworten.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Accusé de réception (IncaMail / PrivaSphere)',
                        'subject' => 'Accusé de réception - réf. {{case_number}}',
                        'body' => "Madame, Monsieur,\n\nnous confirmons la réception de l’acte transmis par la plateforme de remise reconnue (protocole {{protocol}}, réf. {{case_number}}). {{company_name}} l’examine et répondra dans les délais légaux.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
            'riscontro_richiesta_dati' => [
                'jurisdiction' => 'IT',
                'categories' => ['authority_data_request'],
                'texts' => [
                    'it' => [
                        'name' => 'Riscontro a richiesta di dati di un ente',
                        'subject' => 'Riscontro alla richiesta di dati - rif. {{case_number}}',
                        'body' => "Spettabile {{entity_name}},\n\nin riscontro alla richiesta di dati e documenti (protocollo {{protocol}}, rif. {{case_number}}), {{company_name}} trasmette in allegato la documentazione richiesta. Si resta a disposizione per ogni chiarimento.\n\nDistinti saluti\n{{company_name}}\n{{date}}",
                    ],
                    'en' => [
                        'name' => 'Reply to an authority’s request for data',
                        'subject' => 'Reply to the request for information - ref. {{case_number}}',
                        'body' => "Dear {{entity_name}},\n\nin reply to the request for data and documents (protocol {{protocol}}, ref. {{case_number}}), {{company_name}} sends the requested documentation attached. We remain available for any clarification.\n\nKind regards\n{{company_name}}\n{{date}}",
                    ],
                    'de' => [
                        'name' => 'Antwort auf ein Auskunftsbegehren einer Behörde',
                        'subject' => 'Antwort auf das Auskunftsbegehren - Zeichen {{case_number}}',
                        'body' => "Sehr geehrte Damen und Herren\n\nin Beantwortung des Begehrens um Auskunft und Unterlagen (Protokoll {{protocol}}, Zeichen {{case_number}}) übermittelt die {{company_name}} die verlangten Unterlagen im Anhang. Für Rückfragen stehen wir gerne zur Verfügung.\n\nFreundliche Grüsse\n{{company_name}}\n{{date}}",
                    ],
                    'fr' => [
                        'name' => 'Réponse à une demande de renseignements d’une autorité',
                        'subject' => 'Réponse à la demande de renseignements - réf. {{case_number}}',
                        'body' => "Madame, Monsieur,\n\nen réponse à la demande de renseignements et de documents (protocole {{protocol}}, réf. {{case_number}}), {{company_name}} transmet en annexe la documentation demandée. Nous restons à disposition pour tout complément.\n\nSalutations distinguées\n{{company_name}}\n{{date}}",
                    ],
                ],
            ],
        ];
    }
}
